using Andre.IO.VFS;
using SoulsFormats;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>Where a merge's other side comes from. Saved as an int in the editor settings (P5).</summary>
public enum EmevdMergeSourceType
{
    /// <summary>Another project of the same game: the files in its own folder</summary>
    Project = 0,

    /// <summary>A mod's folder: its event/ files (DS2 / SotFS: its regulation's)</summary>
    ModFolder = 1,

    /// <summary>One .emevd(.dcx), matched by file name</summary>
    File = 2
}

/// <summary>One file the other side has</summary>
public class EmevdMergeSourceFile
{
    /// <summary>The file name without extensions (lower case for matching: <see cref="EmevdMergeSource.KeyOf"/>)</summary>
    public string Key { get; init; }

    /// <summary>The name as the source has it (m10_00_00_00)</summary>
    public string Name { get; init; }

    /// <summary>Its path in the source (/event/m10_00_00_00.emevd.dcx, or the regulation entry's name)</summary>
    public string Path { get; init; }

    /// <summary>A regulation entry (DS2, SotFS)</summary>
    public bool InRegulation { get; init; }

    /// <summary>The source holds it whole, so a vanilla event it lacks was deleted</summary>
    public bool Whole { get; init; } = true;

    /// <summary>Read on the worker</summary>
    public Func<EmevdMergeFile> Read { get; init; }

    public override string ToString() => Path;
}

/// <summary>
/// The other side of a merge: its files and the problems found reading it (Claude/Documentation/EMEVD Merge Plan.md
/// §6). Owns the file system of a mod folder or file, so dispose it once the merge is done (Add File reads from it).
/// No editor dependencies.
/// </summary>
public class EmevdMergeSource : IDisposable
{
    public const string RegulationPath = "enc_regulation.bnd.dcx";

    public EmevdMergeSourceType Type { get; init; }

    /// <summary>The project's name, the folder or the file</summary>
    public string Name { get; init; }

    public List<EmevdMergeSourceFile> Files { get; } = new();

    public List<EmevdMergeProblem> Problems { get; } = new();

    /// <summary>Why the source couldn't be used at all, or null</summary>
    public EmevdMergeProblem Error { get; init; }

    public bool IsValid => Error == null;

    public VirtualFileSystem FileSystem { get; init; }

    public bool OwnsFileSystem { get; init; }

    public void Dispose()
    {
        if (OwnsFileSystem)
            FileSystem?.Dispose();
        GC.SuppressFinalize(this);
    }

    public static EmevdMergeSource Failed(EmevdMergeSourceType type, string name, string code, string detail = null) =>
        new() { Type = type, Name = name, Error = new EmevdMergeProblem(code, name, detail) };

    private static readonly Regex EmevdName = new(@"\.emevd(\.dcx)?$", RegexOptions.IgnoreCase);

    /// <summary>m10_00_00_00.emevd.dcx / M10_00_00_00 → m10_00_00_00</summary>
    public static string KeyOf(string nameOrPath)
    {
        var name = System.IO.Path.GetFileName((nameOrPath ?? "").Replace('\\', '/'));
        return EmevdName.Replace(name, "").ToLowerInvariant();
    }

    /// <summary>
    /// The files of a file system: its /event/*.emevd(.dcx) (a .dcx preferred when both are there, as the game reads),
    /// or, when <paramref name="regulation"/>, the .emevd entries of its enc_regulation.bnd.dcx
    /// </summary>
    public static EmevdMergeSource FromFileSystem(EmevdMergeSourceType type, string name, VirtualFileSystem fs,
        bool regulation, bool ownsFileSystem)
    {
        var source = new EmevdMergeSource { Type = type, Name = name, FileSystem = fs, OwnsFileSystem = ownsFileSystem };

        if (regulation)
        {
            ReadRegulation(source, fs);
            return source;
        }

        List<string> paths;
        try
        {
            paths = fs.GetFileNamesMatching("/event", @"(?i)\.emevd(\.dcx)?$")
                .Select(p => "/" + p.Replace('\\', '/').TrimStart('/'))
                .ToList();
        }
        catch (Exception)
        {
            paths = new List<string>();
        }

        foreach (var group in paths.GroupBy(KeyOf))
        {
            var path = group.OrderByDescending(p => p.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase)).First();
            var fileName = System.IO.Path.GetFileName(path);

            source.Files.Add(new EmevdMergeSourceFile
            {
                Key = group.Key,
                Name = EmevdName.Replace(fileName, ""),
                Path = path,
                Read = () => ReadFile(fs, path, group.Key)
            });
        }

        if (source.Files.Count == 0)
            source.Problems.Add(new EmevdMergeProblem("No_Files", name));

        return source;
    }

    /// <summary>One loose file, matched to this project's file of the same name</summary>
    public static EmevdMergeSource FromFile(string path)
    {
        if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
            return Failed(EmevdMergeSourceType.File, path ?? "", "Not_Found");

        if (!EmevdName.IsMatch(path))
            return Failed(EmevdMergeSourceType.File, path, "Not_Emevd");

        var folder = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path));
        var fileName = System.IO.Path.GetFileName(path);
        var fs = new RealVirtualFileSystem(folder, true);
        var source = new EmevdMergeSource { Type = EmevdMergeSourceType.File, Name = path, FileSystem = fs, OwnsFileSystem = true };
        var key = KeyOf(fileName);

        source.Files.Add(new EmevdMergeSourceFile
        {
            Key = key,
            Name = EmevdName.Replace(fileName, ""),
            Path = "/" + fileName,
            Read = () => ReadFile(fs, "/" + fileName, key)
        });

        return source;
    }

    private static EmevdMergeFile ReadFile(VirtualFileSystem fs, string path, string key)
    {
        try
        {
            var data = fs.ReadFile(path);
            return data == null ? null : new EmevdMergeFile { Name = key, Bytes = data.Value.ToArray() };
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static void ReadRegulation(EmevdMergeSource source, VirtualFileSystem fs)
    {
        var bnd = ReadRegulationBinder(fs, out var problem);

        if (bnd == null)
        {
            source.Problems.Add(new EmevdMergeProblem(problem, RegulationPath));
            return;
        }

        using (bnd)
        {
            foreach (var entry in bnd.Files.Where(f => f.Name.EndsWith(".emevd", StringComparison.OrdinalIgnoreCase)))
            {
                var entryName = System.IO.Path.GetFileName(entry.Name.Replace('\\', '/'));
                var key = KeyOf(entryName);

                if (source.Files.Any(f => f.Key == key))
                    continue;

                var bytes = entry.Bytes.ToArray();
                source.Files.Add(new EmevdMergeSourceFile
                {
                    Key = key,
                    Name = System.IO.Path.GetFileNameWithoutExtension(entryName),
                    Path = entryName,
                    InRegulation = true,
                    Read = () => new EmevdMergeFile { Name = key, Bytes = bytes }
                });
            }
        }

        if (source.Files.Count == 0)
            source.Problems.Add(new EmevdMergeProblem("No_Files", source.Name));
    }

    /// <summary>A file system's regulation binder, decrypted if it's the game's encrypted copy; null with a problem code</summary>
    public static BND4 ReadRegulationBinder(VirtualFileSystem fs, out string problem)
    {
        problem = null;

        try
        {
            var data = fs?.ReadFile(RegulationPath);
            if (data == null)
            {
                problem = "No_Regulation";
                return null;
            }

            var bytes = data.Value.ToArray();
            return BND4.Is(bytes) ? BND4.Read(bytes) : SFUtil.DecryptDS2Regulation(bytes);
        }
        catch (Exception)
        {
            problem = "Read_Failed";
            return null;
        }
    }

    /// <summary>
    /// A mod folder's root: the folder chosen, its parent or its grandparent, the first holding event/*.emevd (or, for
    /// DS2 / SotFS, enc_regulation.bnd.dcx). Null if none does.
    /// </summary>
    public static string ResolveModRoot(string chosen, bool regulation)
    {
        if (string.IsNullOrEmpty(chosen) || !Directory.Exists(chosen))
            return null;

        // The folder, its parent, its grandparent
        var dir = new DirectoryInfo(chosen);
        for (var depth = 0; depth < 3 && dir != null; depth++, dir = dir.Parent)
        {
            var events = System.IO.Path.Combine(dir.FullName, "event");

            if (regulation ? System.IO.File.Exists(System.IO.Path.Combine(dir.FullName, RegulationPath))
                    : Directory.Exists(events) && Directory.EnumerateFiles(events).Any(f => EmevdName.IsMatch(f)))
                return dir.FullName;
        }

        return null;
    }
}
