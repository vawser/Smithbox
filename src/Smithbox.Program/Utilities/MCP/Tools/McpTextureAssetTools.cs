using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.TextureViewer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// Texture Viewer tools beyond render_texture, P7 of Claude/Documentation/MCP Analysis.md §11: a container's textures
/// with their formats, export to a file, and replace from an image file. Export and replace read or write a path on
/// disk, so they need the 'Allow file access' setting; replace is an edit (undo with undo('textures'), save with
/// save('textures')). The conversion is the Texture Viewer's own (TextureEncoder), with its Replace defaults: the
/// format, header style and mip chain are kept, the size is the image's.
/// </summary>
[McpServerToolType]
public static class McpTextureAssetTools
{
    [McpServerTool(Name = "get_texture_info", Title = "List a texture file's textures", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the textures in a texture file (a .tpf, a binder holding TPFs such as a chrbnd/texbnd, or a " +
                 "packed .tpfbhd): each texture's TPF, size, mip levels, DXGI format, type (texture, cubemap, volume) " +
                 "and whether it can be edited (PC TPFs only). Use render_texture to see one.")]
    public static Task<string> GetTextureInfo(
        [Description("Texture file name or path, e.g. c1000 or /chr/c1000.texbnd.dcx.")] string file,
        [Description("Optional: only textures whose name contains this text.")] string filter = null,
        CancellationToken cancellationToken = default)
    {
        var f = filter?.Trim();

        return WithContainer(file, (key, contents) => ToJson(new
        {
            file = key.Path,
            modified = contents.IsModified ? true : (bool?)null,
            textures = Textures(contents)
                .Where(t => string.IsNullOrEmpty(f) || t.Texture.Name.Contains(f, StringComparison.OrdinalIgnoreCase))
                .Take(1000)
                .Select(t =>
                {
                    var info = TextureFormats.GetInfo(t.Tpf, t.Texture);
                    return new
                    {
                        name = t.Texture.Name,
                        tpf = t.File.Name == null ? null : Path.GetFileName(t.File.Name),
                        width = info.Width,
                        height = info.Height,
                        mips = info.MipLevels,
                        format = info.FormatName,
                        formatByte = t.Texture.Format,
                        type = info.Type.ToString(),
                        editable = TextureFormats.IsEditable(t.Tpf),
                        modified = contents.ModifiedFiles.Contains(t.File) ? true : (bool?)null
                    };
                })
        }), cancellationToken);
    }

    [McpServerTool(Name = "export_texture", Title = "Export a texture to a file", Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Writes a texture to an image file (png, dds, tga, tiff, bmp, jpeg or webp), as the Texture Viewer's " +
                 "export does. Returns the file written. Needs Allow file access.")]
    public static Task<string> ExportTexture(
        [Description("Texture file name or path, as get_texture_info takes.")] string file,
        [Description("Texture name.")] string texture,
        [Description("The folder to write to (the file is named after the texture), or a full file path without extension.")] string path,
        [Description("png (default), dds, tga, tiff, bmp, jpeg or webp.")] string format = "png",
        [Description("Optional: the TPF (binder file) when the name is in several.")] string tpf = null,
        CancellationToken cancellationToken = default)
    {
        RequireFileAccessAllowed();

        if (string.IsNullOrWhiteSpace(path))
            throw Error("A path is required: a folder, or a file path without extension.");

        if (!Enum.TryParse<TextureExportType>(format?.Trim() is { Length: > 0 } fm ? fm : "png", true, out var type))
            throw Error("format must be png, dds, tga, tiff, bmp, jpeg or webp.");

        return WithContainer(file, (key, contents) =>
        {
            var t = RequireTexture(contents, key, texture, tpf);
            var target = path.Trim();
            var stem = Directory.Exists(target) ? Path.Combine(target, Sanitize(t.Texture.Name)) : target;

            var folder = Path.GetDirectoryName(Path.GetFullPath(stem));
            if (folder == null || !Directory.Exists(folder))
                throw Error($"The folder '{folder}' doesn't exist.");

            try
            {
                TexUtils.ExportImage(stem, TexUtils.GetDdsBytes(t.Tpf, t.Texture), type);
            }
            catch (Exception e)
            {
                throw Error($"{t.Texture.Name} could not be exported: {e.Message}");
            }

            var written = stem + TexUtils.GetExportExtension(type);
            if (!File.Exists(written))
                throw Error($"{t.Texture.Name} could not be exported as {type}. Try dds.");

            return ToJson(new { file = key.Path, texture = t.Texture.Name, written = Path.GetFullPath(written), bytes = new FileInfo(written).Length });
        }, cancellationToken);
    }

    [McpServerTool(Name = "replace_texture", Title = "Replace a texture from an image file", Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Replaces a texture with an image file (dds, png, tga, tif, bmp, jpg or webp), as the Texture " +
                 "Viewer's Replace does: converted to the texture's format (or the one given), keeping its header style " +
                 "and mip chain, at the image's size. One undoable edit; save with save('textures'). Needs Allow file " +
                 "access. PC texture files only.")]
    public static Task<string> ReplaceTexture(
        [Description("Texture file name or path, as get_texture_info takes.")] string file,
        [Description("Texture name.")] string texture,
        [Description("The image file to read.")] string path,
        [Description("Optional: a DXGI format to convert to instead (e.g. BC7_UNORM_SRGB, BC1_UNORM).")] string format = null,
        [Description("Optional: 'keep' (default: as the texture has), 'full' (a full mip chain) or 'none' (top level only).")] string mips = null,
        [Description("Optional: resize the image to the texture's current size. Default false.")] bool matchSize = false,
        [Description("Optional: the TPF (binder file) when the name is in several.")] string tpf = null,
        CancellationToken cancellationToken = default)
    {
        RequireEditsAllowed();
        RequireFileAccessAllowed();

        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path.Trim()))
            throw Error($"No file at '{path}'.");

        var source = path.Trim();
        if (!TextureEncoder.IsImageFile(source))
            throw Error("The file must be a .dds, .png, .tga, .tif, .bmp, .jpg or .webp image.");

        int? dxgi = null;
        if (!string.IsNullOrWhiteSpace(format))
        {
            var name = format.Trim().ToUpperInvariant();
            if (!name.StartsWith("DXGI_FORMAT_"))
                name = "DXGI_FORMAT_" + name;

            if (!Enum.TryParse<DDS.DXGI_FORMAT>(name, true, out var parsed))
                throw Error($"'{format}' is not a DXGI format (e.g. BC7_UNORM_SRGB).");

            dxgi = (int)parsed;
        }

        var mipMode = mips?.Trim().ToLowerInvariant() switch
        {
            null or "" or "keep" => 0,
            "full" => 1,
            "none" => 2,
            _ => throw Error("mips must be 'keep', 'full' or 'none'.")
        };

        return McpMainThread.RunUntil<string>(() =>
        {
            var project = RequireProject();
            var view = project.Handler?.TextureViewer?.ViewHandler?.ActiveView
                       ?? throw Error("The Texture Viewer is not open for this project.");
            var bank = RequireBank(project);
            var (key, packed) = McpTextureTools.FindFile(bank, file);
            var load = packed ? bank.LoadPackedTextureBinder(key) : bank.LoadTextureBinder(key);

            (BinderContents Contents, BinderFile File, TPF Tpf, TPF.Texture Texture, TextureInfo Info, TextureEncodeRequest Request)? job = null;
            Task<TextureEncodeResult> encode = null;

            return () =>
            {
                if (!load.IsCompleted)
                    return McpPoll<string>.Wait($"Reading {key.Filename}");

                if (encode == null)
                {
                    var contents = Contents(bank, key, packed);
                    var t = RequireTexture(contents, key, texture, tpf);

                    if (!TextureFormats.IsEditable(t.Tpf))
                        throw Error($"{key.Filename} is a console texture file; only PC texture files can be edited.");

                    var info = TextureFormats.GetInfo(t.Tpf, t.Texture);
                    var target = dxgi ?? info.Dxgi;
                    var request = new TextureEncodeRequest
                    {
                        TargetFormat = target,
                        ForceDx10Header = info.Dx10Header,
                        LegacyFourCC = target == info.Dxgi ? info.FourCC : null,
                        MipLevels = mipMode switch
                        {
                            1 => 0,
                            2 => 1,
                            _ => info.MipLevels == TextureEncoder.FullChain(info.Width, info.Height) ? 0 : Math.Max(1, info.MipLevels)
                        },
                        ResizeWidth = matchSize ? info.Width : 0,
                        ResizeHeight = matchSize ? info.Height : 0
                    };

                    job = (contents, t.File, t.Tpf, t.Texture, info, request);
                    encode = Task.Run(() => TextureEncoder.Encode(File.ReadAllBytes(source), Path.GetExtension(source), request));
                    return McpPoll<string>.Wait($"Converting {Path.GetFileName(source)}");
                }

                if (!encode.IsCompleted)
                    return McpPoll<string>.Wait($"Converting {Path.GetFileName(source)}");

                if (encode.IsFaulted)
                    throw Error($"The image could not be converted: {encode.Exception?.GetBaseException().Message}");

                var result = encode.Result;
                if (result == null || result.Dds == null)
                    throw Error($"The image could not be converted: {result?.Error ?? "unknown error"}");

                var j = job.Value;
                if (!j.Tpf.Textures.Contains(j.Texture))
                    throw Error($"{j.Texture.Name} was removed while the image was converted.");

                var formatByte = j.Request.TargetFormat == j.Info.Dxgi
                    ? j.Texture.Format
                    : TextureFormats.SuggestFormatByte(project.Descriptor.ProjectType, j.Tpf, j.Request.TargetFormat, j.Texture);

                var before = TextureState.Capture(j.Texture);
                var after = before.Clone();
                after.Bytes = result.Dds;
                after.Format = formatByte;
                after.Mipmaps = (byte)Math.Max(1, result.MipLevels);

                view.ActionManager.ExecuteAction(new TextureChangeAction(view, new TextureTarget(j.Contents, j.File, j.Tpf), j.Texture, before, after));

                var now = TextureFormats.GetInfo(j.Tpf, j.Texture);
                return McpPoll<string>.Done(ToJson(new
                {
                    file = key.Path,
                    texture = j.Texture.Name,
                    before = new { width = j.Info.Width, height = j.Info.Height, mips = j.Info.MipLevels, format = j.Info.FormatName },
                    after = new { width = now.Width, height = now.Height, mips = now.MipLevels, format = now.FormatName },
                    passedThrough = result.PassedThrough ? true : (bool?)null,
                    note = "Undo with undo('textures'); save with save('textures')."
                }));
            };
        }, TimeSpan.FromMinutes(3), "The texture is still being read or converted. Try again in a moment.", cancellationToken: cancellationToken);
    }

    #region Helpers
    private static TextureBank RequireBank(ProjectEntry project) =>
        project.Handler?.TextureData?.PrimaryBank ?? throw Error("This project has no Texture Viewer data.");

    private static BinderContents Contents(TextureBank bank, FileDictionaryEntry key, bool packed)
    {
        var contents = (packed ? bank.PackedEntries : bank.Entries).GetValueOrDefault(key);

        if (contents?.Files == null || contents.Files.Count == 0)
            throw Error($"{key.Filename} could not be read, or holds no textures. Check get_recent_logs.");

        return contents;
    }

    /// <summary>Loads the container (on the main thread, polled) and runs body on it</summary>
    private static Task<string> WithContainer(string file, Func<FileDictionaryEntry, BinderContents, string> body, CancellationToken ct)
    {
        return McpMainThread.RunUntil<string>(() =>
        {
            var bank = RequireBank(RequireProject());
            var (key, packed) = McpTextureTools.FindFile(bank, file);
            var load = packed ? bank.LoadPackedTextureBinder(key) : bank.LoadTextureBinder(key);

            return () => !load.IsCompleted
                ? McpPoll<string>.Wait($"Reading {key.Filename}")
                : McpPoll<string>.Done(body(key, Contents(bank, key, packed)));
        }, McpTextureTools.LoadTimeout, "The texture file is still being read. Try again in a moment.", cancellationToken: ct);
    }

    private static IEnumerable<(BinderFile File, TPF Tpf, TPF.Texture Texture)> Textures(BinderContents contents) =>
        contents.OrderedFiles()
            .Select(f => (File: f, Tpf: contents.Files.GetValueOrDefault(f)))
            .Where(x => x.Tpf != null)
            .SelectMany(x => x.Tpf.Textures.Select(t => (x.File, x.Tpf, t)));

    private static (BinderFile File, TPF Tpf, TPF.Texture Texture) RequireTexture(BinderContents contents, FileDictionaryEntry key, string texture, string tpf)
    {
        if (string.IsNullOrWhiteSpace(texture))
            throw Error("A texture name is required. Use get_texture_info.");

        var matches = Textures(contents)
            .Where(t => string.Equals(t.Texture.Name, texture.Trim(), StringComparison.OrdinalIgnoreCase))
            .Where(t => string.IsNullOrWhiteSpace(tpf) || string.Equals(Path.GetFileName(t.File.Name ?? ""), tpf.Trim(), StringComparison.OrdinalIgnoreCase)
                        || (t.File.Name ?? "").Contains(tpf.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matches.Count == 0)
            throw Error($"{key.Filename} has no texture '{texture}'{(string.IsNullOrWhiteSpace(tpf) ? "" : $" in {tpf}")}. Use get_texture_info.");

        if (matches.Count > 1)
            throw Error($"'{texture}' is in {matches.Count} TPFs of {key.Filename}; give tpf: " +
                        string.Join(", ", matches.Select(m => Path.GetFileName(m.File.Name ?? "?"))));

        return matches[0];
    }

    private static string Sanitize(string name) =>
        string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
    #endregion
}
