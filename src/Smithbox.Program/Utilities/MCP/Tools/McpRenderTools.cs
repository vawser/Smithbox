using Andre.Formats;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.ParamEditor;
using StudioCore.Editors.TextureViewer;
using StudioCore.Renderer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// Shared pieces of the image tools (MCP Analysis.md §11.4, V1–V2).
/// </summary>
internal static class McpRenderCommon
{
    public const string MaxSideText = "Longest side of the returned image in pixels (64–1536). Default 768; never scaled up.";
    public const string SaveToText = "Optional: also write the full-size PNG to this absolute path (needs Allow File Access).";

    public static Image<Rgba32> Decode(TPF.Texture texture, TPF tpf)
    {
        var image = DdsDecoder.DecodeToImage(TexUtils.GetDdsBytes(tpf, texture), out var error);

        return image ?? throw Error($"{texture.Name} could not be decoded: {error ?? "unknown format"}.");
    }
}

/// <summary>
/// render_texture: a texture from the project's texture files, as a PNG (V1).
/// </summary>
[McpServerToolType]
public static class McpTextureTools
{
    internal static readonly TimeSpan LoadTimeout = TimeSpan.FromMinutes(1);

    [McpServerTool(Name = "render_texture", Title = "Show a texture", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Returns a texture from one of the project's texture files (as the Texture Viewer lists them) as an " +
                 "image, with unsaved Texture Viewer edits. Without 'texture', lists the file's texture names instead.")]
    public static Task<CallToolResult> RenderTexture(
        [Description("Texture file: its name (e.g. c1000, 00_solo) or path.")] string file,
        [Description("Texture name in the file. Leave out to list them.")] string texture = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        [Description(McpViewportCapture.NameText)] string name = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.RunUntil<CallToolResult>(() =>
        {
            var project = RequireProject();
            var bank = project.Handler?.TextureData?.PrimaryBank
                       ?? throw Error("This project has no Texture Viewer data.");

            if (!string.IsNullOrWhiteSpace(saveTo))
                RequireFileAccessAllowed();

            var (key, packed) = FindFile(bank, file);
            var load = packed ? bank.LoadPackedTextureBinder(key) : bank.LoadTextureBinder(key);

            return () =>
            {
                if (!load.IsCompleted)
                    return McpPoll<CallToolResult>.Wait($"Reading {key.Filename}");

                var contents = (packed ? bank.PackedEntries : bank.Entries).GetValueOrDefault(key);

                if (contents?.Files == null || contents.Files.Count == 0)
                    throw Error($"{key.Filename} could not be read, or holds no textures. Check get_recent_logs.");

                var textures = contents.Files.Values.Where(t => t != null).SelectMany(t => t.Textures.Select(x => (Tpf: t, Texture: x))).ToList();

                if (string.IsNullOrWhiteSpace(texture))
                {
                    return McpPoll<CallToolResult>.Done(new CallToolResult
                    {
                        Content = new List<ContentBlock>
                        {
                            new TextContentBlock
                            {
                                Text = ToJson(new
                                {
                                    file = key.Path,
                                    textures = textures.Select(t => new
                                    {
                                        name = t.Texture.Name,
                                        size = $"{IconIndex.TextureSize(t.Texture).Width}x{IconIndex.TextureSize(t.Texture).Height}"
                                    })
                                })
                            }
                        }
                    });
                }

                var wanted = texture.Trim();
                var match = textures.FirstOrDefault(t => string.Equals(t.Texture.Name, wanted, StringComparison.OrdinalIgnoreCase));

                if (match.Texture == null)
                    throw Error($"{key.Filename} has no texture '{wanted}'. Leave 'texture' out to list them.");

                using var image = McpRenderCommon.Decode(match.Texture, match.Tpf);

                return McpPoll<CallToolResult>.Done(McpImages.Result(image,
                    new { file = key.Path, texture = match.Texture.Name, format = match.Texture.Format }, maxSide, saveTo, name));
            };
        }, LoadTimeout, "The texture file is still being read. Try again in a moment.", progress, cancellationToken);
    }

    internal static (FileDictionaryEntry Key, bool Packed) FindFile(TextureBank bank, string file)
    {
        if (string.IsNullOrWhiteSpace(file))
            throw Error("A texture file is required (e.g. c1000).");

        var wanted = file.Trim().Replace('\\', '/');

        var all = bank.Entries.Keys.Select(k => (Key: k, Packed: false))
            .Concat(bank.PackedEntries.Keys.Select(k => (Key: k, Packed: true)))
            .ToList();

        var byPath = all.Where(e => string.Equals(e.Key.Path?.Replace('\\', '/').TrimStart('/'), wanted.TrimStart('/'),
            StringComparison.OrdinalIgnoreCase)).ToList();

        if (byPath.Count == 1)
            return byPath[0];

        var byName = all.Where(e => string.Equals(e.Key.Filename, wanted, StringComparison.OrdinalIgnoreCase)).ToList();

        if (byName.Count == 1)
            return byName[0];

        if (byName.Count > 1)
            throw Error($"'{file}' matches {byName.Count} files; give the path: " +
                        string.Join(", ", byName.Select(e => e.Key.Path).Take(12)));

        // Elden Ring and later keep a character's textures in c1234_h / c1234_l texbnds: suggest names that start with it
        var like = all.Where(e => e.Key.Filename?.StartsWith(wanted, StringComparison.OrdinalIgnoreCase) == true)
            .Select(e => e.Key.Filename).Distinct(StringComparer.OrdinalIgnoreCase).Take(12).ToList();

        throw Error(like.Count > 0
            ? $"Texture file '{file}' not found. Did you mean: {string.Join(", ", like)}?"
            : $"Texture file '{file}' not found.");
    }
}

/// <summary>
/// render_icon: the icon a param row's field shows in the param editor, as a PNG (V1).
/// </summary>
[McpServerToolType]
public static class McpIconTools
{
    private static readonly TimeSpan LookupTimeout = TimeSpan.FromSeconds(20);

    [McpServerTool(Name = "render_icon", Title = "Show a row's icon", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Returns the icon a param row's icon field shows in the param editor (e.g. an item's iconId), cut " +
                 "from its icon sheet, as an image. 'field' picks the field when a row has several icon fields.")]
    public static Task<CallToolResult> RenderIcon(
        [Description("Param name.")] string param,
        [Description("Row ID.")] int id,
        [Description("Optional: the icon field (internal name). Default: the row's first icon field.")] string field = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        [Description(McpViewportCapture.NameText)] string name = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.RunUntil<CallToolResult>(() =>
        {
            var project = RequireProject();
            var editor = RequireParamEditor(project);
            var p = RequireParam(Bank(editor), param);
            var row = RequireRow(p, id);
            var meta = GetParamMeta(editor, p);

            if (!string.IsNullOrWhiteSpace(saveTo))
                RequireFileAccessAllowed();

            var iconFields = p.Columns
                .Select((col, index) => (Column: col, Index: index, Icon: GetFieldMeta(editor, meta, col.Def)?.IconConfig))
                .Where(c => c.Icon != null)
                .ToList();

            if (iconFields.Count == 0)
                throw Error($"{p.ParamType} has no icon fields.");

            var chosen = string.IsNullOrWhiteSpace(field)
                ? iconFields[0]
                : iconFields.FirstOrDefault(c => string.Equals(c.Column.Def.InternalName, field.Trim(), StringComparison.OrdinalIgnoreCase));

            if (chosen.Column == null)
                throw Error($"'{field}' is not an icon field of {p.ParamType}. Icon fields: " +
                            string.Join(", ", iconFields.Select(c => c.Column.Def.InternalName)));

            var fieldName = chosen.Column.Def.InternalName;
            var value = row[chosen.Column].Value;
            var icons = Smithbox.TextureManager.IconManager;

            return () =>
            {
                // A miss and a sheet still loading both return null: the timeout tells them apart
                var icon = icons.HandleIcon(row, chosen.Icon, value, fieldName, chosen.Index);

                if (icon?.Source?.ShownFrom == null || icon.SubTexture == null)
                    return McpPoll<CallToolResult>.Wait("Finding the icon");

                return McpPoll<CallToolResult>.Done(Crop(project, icon, new
                {
                    param = p.ParamType,
                    id = row.ID,
                    field = fieldName,
                    value = $"{value}",
                    sheet = icon.Source.Sheet,
                    file = icon.Source.ShownFrom,
                    layout = icon.Source.Layout
                }, maxSide, saveTo, name));
            };
        }, LookupTimeout, "No icon was found for this row's value (the param editor shows none either), or its sheet is still loading.",
            progress, cancellationToken);
    }

    private static CallToolResult Crop(ProjectEntry project, CachedTexture icon, object info, int? maxSide, string saveTo, string name)
    {
        var path = icon.Source.ShownFrom;

        // The Texture Viewer's copy when it has the file loaded, so its unsaved edits show
        var tpf = project.Handler?.TextureData?.PrimaryBank?.Entries
                      .FirstOrDefault(e => string.Equals(e.Key.Path, path, StringComparison.OrdinalIgnoreCase)).Value?
                      .Files?.Values.FirstOrDefault()
                  ?? TPF.Read(project.VFS.FS.ReadFileOrThrow(path));

        var texture = tpf.Textures.FirstOrDefault(t => string.Equals(t.Name, icon.Source.Sheet, StringComparison.OrdinalIgnoreCase))
                      ?? tpf.Textures.FirstOrDefault()
                      ?? throw Error($"{path} has no sheet {icon.Source.Sheet}.");

        using var sheet = McpRenderCommon.Decode(texture, tpf);

        var sub = icon.SubTexture;
        int.TryParse(sub.X, out var x);
        int.TryParse(sub.Y, out var y);

        if (!int.TryParse(sub.Width, out var w) || w <= 0)
            w = sheet.Width - x;
        if (!int.TryParse(sub.Height, out var h) || h <= 0)
            h = sheet.Height - y;

        var rect = Rectangle.Intersect(new Rectangle(x, y, w, h), new Rectangle(0, 0, sheet.Width, sheet.Height));

        if (rect.Width <= 0 || rect.Height <= 0)
            throw Error($"The icon's cell ({x}, {y}, {w}x{h}) is outside its sheet ({sheet.Width}x{sheet.Height}).");

        using var cell = sheet.Clone(c => c.Crop(rect));

        return McpImages.Result(cell, info, maxSide, saveTo, name);
    }
}

/// <summary>
/// render_model_thumbnail: a model rendered offscreen by the model preview renderer, as a PNG (V2).
/// </summary>
[McpServerToolType]
public static class McpModelRenderTools
{
    private static readonly TimeSpan RenderTimeout = TimeSpan.FromSeconds(60);

    [McpServerTool(Name = "render_model_thumbnail", Title = "Show a model thumbnail", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders a character, asset or map piece model offscreen (256x256, flat shading: it shows the shape, " +
                 "not the materials or textures) and returns the image. Nothing is opened in the editors. Uses the " +
                 "project's files as saved.")]
    public static Task<CallToolResult> RenderModelThumbnail(
        [Description("Model name: a character (c1000), an asset (aeg099_001, o000100) or a map piece (m000100).")] string model,
        [Description("Map pieces only: the map ID (e.g. m10_00_00_00).")] string map = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        [Description(McpViewportCapture.NameText)] string name = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.RunUntil<CallToolResult>(() =>
        {
            var project = RequireProject();

            if (!ModelPreviewCache.IsSupported)
                throw Error("Model thumbnails need the Vulkan renderer.");

            if (!string.IsNullOrWhiteSpace(saveTo))
                RequireFileAccessAllowed();

            if (string.IsNullOrWhiteSpace(model))
                throw Error("A model name is required (e.g. c1000).");

            var id = model.Trim().ToLowerInvariant();

            var kind = id[0] switch
            {
                'c' => ModelPreviewKind.Character,
                'a' or 'o' => ModelPreviewKind.Asset,
                'm' => ModelPreviewKind.MapPiece,
                _ => throw Error($"'{model}' is not a character (c), asset (aeg / o) or map piece (m) model name.")
            };

            if (kind == ModelPreviewKind.MapPiece && string.IsNullOrWhiteSpace(map))
                throw Error("A map piece needs 'map' (e.g. m10_00_00_00).");

            // Lower case, as the alias lists the renderer expects (it restores AEG itself)
            var entry = new ModelPreviewEntry(id, "", kind, map?.Trim() ?? "");

            var done = false;
            SnapshotPixels pixels = null;

            ModelPreviewCache.Get(project).Capture(entry, px =>
            {
                pixels = px;
                done = true;
            });

            return () =>
            {
                if (!done)
                    return McpPoll<CallToolResult>.Wait($"Rendering {id}");

                if (pixels == null)
                    throw Error($"{model} could not be rendered: {ModelPreviewCache.Get(project).LastFailure ?? "no such model, or it failed to load"}. Check get_recent_logs.");

                return McpPoll<CallToolResult>.Done(McpImages.Result(pixels,
                    new { model = id, kind = kind.ToString(), map = string.IsNullOrWhiteSpace(map) ? null : map.Trim(), shading = "flat" },
                    maxSide, saveTo, name));
            };
        }, RenderTimeout, "The model is taking too long to load. Try again in a moment.", progress, cancellationToken);
    }
}
