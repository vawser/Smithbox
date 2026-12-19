using Andre.IO.VFS;
using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.FileBrowser;
using StudioCore.Editors.MetadataEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// Read tools for the project's files and the project itself, P7 of Claude/Documentation/MCP Analysis.md §11: the
/// virtual file system the editors read from (the project folder over the game's archives and loose files), a file's
/// source, compression and contents, and the project's settings and aliases. Nothing here writes; reading through the
/// VFS is not file access in the 'Allow file access' sense (no path outside the project and game is touched).
/// </summary>
[McpServerToolType]
public static class McpFileTools
{
    private const int MaxRead = 64 * 1024;

    [McpServerTool(Name = "list_files", Title = "List a folder of the game and project files", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists a folder of the files the editors see: the project folder laid over the game's archives and " +
                 "loose files. Each file says where it comes from (project, archive or loose). Paths are like /chr or " +
                 "/map/m10_00_00_00.")]
    public static Task<string> ListFiles(
        [Description("Folder path. Default / (the root).")] string folder = "/",
        [Description("Optional: only names containing this text.")] string filter = null,
        [Description("Skip this many files. Default 0.")] int offset = 0,
        [Description("At most this many files. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var path = NormalizeFolder(folder);
            var dir = project.VFS.FS.GetDirectory(path) ?? throw Error($"No folder '{path}'.");
            var f = filter?.Trim();

            bool Match(string n) => string.IsNullOrEmpty(f) || n.Contains(f, StringComparison.OrdinalIgnoreCase);

            var folders = dir.EnumerateDirectoryNames().Where(Match).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
            var files = dir.EnumerateFileNames().Where(Match).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();

            return ToJson(new
            {
                folder = path,
                folders = folders.Take(1000),
                fileCount = files.Count,
                offset,
                files = files.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).Select(n =>
                {
                    var full = path == "/" ? "/" + n : path + "/" + n;
                    return new { name = n, source = Source(project, full) };
                })
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "find_files", Title = "Find files by name", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Finds files by name in the project's file dictionary (every game file Smithbox knows, plus the " +
                 "project's own new files): by part of the name and/or extension.")]
    public static Task<string> FindFiles(
        [Description("Optional: part of the file name, e.g. c3000 or m10_00.")] string name = null,
        [Description("Optional: the extension, e.g. chrbnd, msb, fmg (without dcx).")] string extension = null,
        [Description("Optional: only files under this folder, e.g. /chr.")] string folder = null,
        [Description("At most this many. Default 200.")] int limit = 200,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(extension) && string.IsNullOrWhiteSpace(folder))
            throw Error("Give a name, an extension or a folder.");

        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var n = name?.Trim();
            var ext = extension?.Trim().TrimStart('.');
            var dir = string.IsNullOrWhiteSpace(folder) ? null : NormalizeFolder(folder);

            var found = project.Locator.FileDictionary.Entries
                .Where(e => string.IsNullOrEmpty(n) || (e.Filename ?? "").Contains(n, StringComparison.OrdinalIgnoreCase) || (e.Path ?? "").Contains(n, StringComparison.OrdinalIgnoreCase))
                .Where(e => string.IsNullOrEmpty(ext) || string.Equals(e.Extension, ext, StringComparison.OrdinalIgnoreCase))
                .Where(e => dir == null || (e.Folder ?? "").StartsWith(dir, StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Path, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return ToJson(new
            {
                count = found.Count,
                files = found.Take(Math.Clamp(limit, 1, 2000)).Select(e => new { path = e.Path, archive = string.IsNullOrEmpty(e.Archive) ? null : e.Archive })
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_file_info", Title = "Read a file's details", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("A file's details: where it comes from (project, which game archive, or loose), size, DCX " +
                 "compression, the format from its magic, whether the project's copy differs from the game's, and for " +
                 "a container (BND, BXF, TPF) the files inside. A file inside a container is given as entry, nested " +
                 "with | (e.g. c0000.chrtpfbhd|c0000_a.tpf).")]
    public static async Task<string> GetFileInfo(
        [Description("File path, e.g. /chr/c3000.chrbnd.dcx.")] string path,
        [Description("Optional: a file inside the container, nested with |.")] string entry = null,
        [Description("At most this many container entries. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        var (project, p, source, status) = await McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var p = NormalizeFile(path);

            if (!project.VFS.FS.FileExists(p))
                throw Error($"No file '{p}'. Use list_files or find_files.");

            return (project, p, Source(project, p), project.VFS.FileStatus(p));
        }, cancellationToken);

        return await Task.Run(() =>
        {
            var raw = project.VFS.FS.ReadFile(p) ?? throw Error($"{p} could not be read.");
            var name = p;
            var bytes = raw;

            if (!string.IsNullOrWhiteSpace(entry))
            {
                var root = OpenContainer(raw, p, project.VFS.FS) ?? throw Error($"{p} is not a container.");
                bytes = FileContainerReader.ReadByKey(root, entry.Trim()) ?? throw Error($"{p} has no entry '{entry}' (nest with |).");
                name = entry.Trim().Split(FileContainerReader.KeySeparator)[^1];
            }

            var compression = DCX.Type.None;
            var data = bytes;
            if (DCX.Is(bytes))
                data = DCX.Decompress(bytes, out compression);

            FileContainer container = null;
            string containerError = null;
            try
            {
                container = OpenContainer(bytes, name, project.VFS.FS);
            }
            catch (Exception e)
            {
                containerError = e.Message;
            }

            return ToJson(new
            {
                path = p,
                entry = string.IsNullOrWhiteSpace(entry) ? null : entry.Trim(),
                source = string.IsNullOrWhiteSpace(entry) ? source : null,
                status = string.IsNullOrWhiteSpace(entry) ? (status == VanillaStatus.None ? "unknown (being compared; ask again)" : status.ToString()) : null,
                size = bytes.Length,
                compression = compression == DCX.Type.None ? null : compression.ToString(),
                uncompressedSize = compression == DCX.Type.None ? (int?)null : data.Length,
                magic = Magic(data.Span),
                container = container == null ? null : new
                {
                    kind = container.Kind.ToString(),
                    format = container.Format,
                    count = container.Files.Count,
                    files = container.Files.Take(Math.Clamp(limit, 1, 2000)).Select(x => x.Name)
                },
                containerError
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "read_file", Title = "Read a file's bytes or text", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads part of a file (or of a file inside a container), DCX-decompressed: as text (UTF-8, or UTF-16 " +
                 "with a BOM) for text files such as .lua, .xml, .txt, .json, or as hex. At most 64 KB per call; " +
                 "page with offset.")]
    public static async Task<string> ReadFile(
        [Description("File path, e.g. /script/aicommon.luabnd.dcx.")] string path,
        [Description("Optional: a file inside the container, nested with |.")] string entry = null,
        [Description("'text' (default for known text extensions) or 'hex'.")] string mode = null,
        [Description("Byte offset. Default 0.")] int offset = 0,
        [Description("Bytes to read, at most 65536. Default 4096 for hex, 65536 for text.")] int? length = null,
        CancellationToken cancellationToken = default)
    {
        var (project, p) = await McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var p = NormalizeFile(path);

            if (!project.VFS.FS.FileExists(p))
                throw Error($"No file '{p}'. Use list_files or find_files.");

            return (project, p);
        }, cancellationToken);

        return await Task.Run(() =>
        {
            var bytes = project.VFS.FS.ReadFile(p) ?? throw Error($"{p} could not be read.");
            var name = p;

            if (!string.IsNullOrWhiteSpace(entry))
            {
                var root = OpenContainer(bytes, p, project.VFS.FS) ?? throw Error($"{p} is not a container.");
                bytes = FileContainerReader.ReadByKey(root, entry.Trim()) ?? throw Error($"{p} has no entry '{entry}' (nest with |).");
                name = entry.Trim().Split(FileContainerReader.KeySeparator)[^1];
            }

            if (DCX.Is(bytes))
                bytes = DCX.Decompress(bytes);

            var ext = Path.GetExtension(name.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase) ? name[..^4] : name).ToLowerInvariant();
            var text = (mode?.Trim().ToLowerInvariant()) switch
            {
                "text" => true,
                "hex" => false,
                null or "" => ext is ".lua" or ".xml" or ".txt" or ".json" or ".csv" or ".ini" or ".hks" or ".py" or ".md" or ".fx" or ".hlsl",
                _ => throw Error("mode must be 'text' or 'hex'.")
            };

            var start = Math.Clamp(offset, 0, bytes.Length);
            var count = Math.Clamp(length ?? (text ? MaxRead : 4096), 0, Math.Min(MaxRead, bytes.Length - start));
            var span = bytes.Span.Slice(start, count);

            string content;
            if (text)
            {
                if (start == 0 && span.Length >= 2 && span[0] == 0xFF && span[1] == 0xFE)
                    content = Encoding.Unicode.GetString(span[2..]);
                else if (start == 0 && span.Length >= 3 && span[0] == 0xEF && span[1] == 0xBB && span[2] == 0xBF)
                    content = Encoding.UTF8.GetString(span[3..]);
                else
                    content = Encoding.UTF8.GetString(span);
            }
            else
            {
                var sb = new StringBuilder(count * 3);
                for (var i = 0; i < span.Length; i++)
                {
                    if (i % 16 == 0)
                        sb.Append(i == 0 ? "" : "\n").Append((start + i).ToString("X8")).Append(": ");
                    sb.Append(span[i].ToString("X2")).Append(' ');
                }
                content = sb.ToString();
            }

            return ToJson(new
            {
                path = p,
                entry = string.IsNullOrWhiteSpace(entry) ? null : entry.Trim(),
                size = bytes.Length,
                offset = start,
                length = count,
                more = start + count < bytes.Length ? true : (bool?)null,
                mode = text ? "text" : "hex",
                content
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_project_info", Title = "Read the project's setup", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("The project's setup: name, game, project and game folders, which editors it enables, the project " +
                 "settings that change how files are found and saved, and how many aliases of each type it has. " +
                 "get_status has the editors' load state and unsaved files.")]
    public static Task<string> GetProjectInfo(CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var d = project.Descriptor;
            var s = CFG.Current.Project;

            var enabled = new SortedDictionary<string, bool>();
            foreach (var m in d.GetType().GetMembers(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!m.Name.StartsWith("Enable") || m.Name == "EnableExternalMaterialData")
                    continue;

                var value = m switch
                {
                    PropertyInfo pi when pi.PropertyType == typeof(bool) => (bool?)pi.GetValue(d),
                    FieldInfo fi when fi.FieldType == typeof(bool) => (bool?)fi.GetValue(d),
                    _ => null
                };

                if (value != null)
                    enabled[m.Name["Enable".Length..]] = value.Value;
            }

            var aliases = project.Handler?.ProjectData?.Aliases;

            return ToJson(new
            {
                name = d.ProjectName,
                game = d.ProjectType.ToString(),
                projectFolder = d.ProjectPath,
                gameFolder = d.DataPath,
                profile = project.Profile?.FileDictionaryName,
                enabledEditors = enabled,
                settings = new
                {
                    scanProjectForNewFiles = s.Project_Scan_Directory_For_Additions,
                    preferLooseFiles = s.Project_VFS_Prefer_Loose_Files,
                    backupSaves = s.Project_Enable_Backup_Saves,
                    automaticSave = s.Project_Enable_Automatic_Save
                },
                aliases = aliases?.Where(a => a.Value?.Count > 0).ToDictionary(a => a.Key.ToString(), a => a.Value.Count),
                files = project.Locator?.FileDictionary?.Entries?.Count
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "list_aliases", Title = "List the project's aliases", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists one type of alias (the display names Smithbox gives IDs): Characters, Assets, MapPieces, " +
                 "MapNames, Parts, Cutscenes, EventFlags, Gparams, Movies, Particles, Sounds, TalkScripts, TimeActs, " +
                 "Animations, Events, EsdFiles, EsdMachines.")]
    public static Task<string> ListAliases(
        [Description("Alias type, e.g. Characters.")] string type,
        [Description("Optional: only IDs, names or tags containing this text.")] string filter = null,
        [Description("At most this many. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var store = project.Handler?.ProjectData?.Aliases ?? throw Error("The project's aliases aren't loaded.");

            if (!Enum.TryParse<ProjectAliasType>(type?.Trim(), true, out var t) || t == ProjectAliasType.None)
                throw Error($"Unknown alias type '{type}'. Use one of: {string.Join(", ", Enum.GetNames<ProjectAliasType>().Where(n => n != "None"))}.");

            var f = filter?.Trim();
            var list = (store.GetValueOrDefault(t) ?? new List<AliasEntry>())
                .Where(a => string.IsNullOrEmpty(f) || a.ID.Contains(f, StringComparison.OrdinalIgnoreCase)
                                                    || a.Name.Contains(f, StringComparison.OrdinalIgnoreCase)
                                                    || a.Tags.Any(x => x.Contains(f, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            return ToJson(new
            {
                type = t.ToString(),
                count = list.Count,
                aliases = list.Take(Math.Clamp(limit, 1, 5000)).Select(a => new
                {
                    id = a.ID,
                    name = a.Name,
                    description = string.IsNullOrEmpty(a.Description) ? null : a.Description,
                    tags = a.Tags.Count > 0 ? a.Tags : null
                })
            });
        }, cancellationToken);
    }

    #region Helpers
    private static string NormalizeFolder(string folder)
    {
        var p = (folder ?? "/").Trim().Replace('\\', '/').TrimEnd('/');
        return p.Length == 0 ? "/" : p.StartsWith('/') ? p : "/" + p;
    }

    private static string NormalizeFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw Error("A file path is required, e.g. /chr/c3000.chrbnd.dcx.");

        var p = path.Trim().Replace('\\', '/');
        return p.StartsWith('/') ? p : "/" + p;
    }

    /// <summary>Where the editors read a file from: the project folder, a game archive (by name), or the game's loose files</summary>
    private static string Source(ProjectEntry project, string path)
    {
        var vfs = project.VFS;

        if (vfs.ProjectFS.FileExists(path))
            return "project";

        if (FileContainerReader.FindArchiveFile(project, path) is { } archived)
            return archived.Bdt?.Name is { } bdt ? $"archive {Path.GetFileName(bdt)}" : "archive";

        if (vfs.VanillaRealFS.FileExists(path))
            return "loose";

        return vfs.VanillaBinderFS.FileExists(path) ? "archive" : null;
    }

    private static FileContainer OpenContainer(Memory<byte> raw, string name, VirtualFileSystem fs) =>
        FileContainerReader.OpenBytes(raw, name, sibling => fs.ReadFile(sibling));

    private static string Magic(ReadOnlySpan<byte> data)
    {
        var n = Math.Min(4, data.Length);
        var sb = new StringBuilder();
        for (var i = 0; i < n; i++)
        {
            var c = (char)data[i];
            if (c < 0x20 || c > 0x7E)
                return null;
            sb.Append(c);
        }
        return sb.Length == 4 ? sb.ToString() : null;
    }
    #endregion
}
