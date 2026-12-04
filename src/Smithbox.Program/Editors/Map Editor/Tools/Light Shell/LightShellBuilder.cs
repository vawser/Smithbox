using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.TextureViewer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.MapEditor;

/// <summary>A map piece file the shell can be built on: its path, file stem and the map folder it is in.</summary>
public record LightShellTemplate(string Path, string Stem, string AssetMap, bool IsVanillaShell);

/// <summary>What the Light Shell tool asks the builder for, gathered on the main thread.</summary>
public sealed class LightShellRequest
{
    public ProjectEntry Project;
    public ProjectType Type;

    /// <summary>The map folder the new piece goes in (DS3's sub maps share their main map's), and the piece's stem.</summary>
    public string AssetMap;
    public string Stem;

    /// <summary>Where the file goes (the renderer's folder), without extensions: they are the template's.</summary>
    public string TargetFolder;

    /// <summary>The templates to try in order: the game's own shell first, if it has one, then the map's pieces.</summary>
    public List<LightShellTemplate> Templates = new();

    /// <summary>The shell's triangles in the new part's space, three corners each.</summary>
    public List<Vector3> Triangles = new();

    /// <summary>The Texture Editor's bank, for the games whose map textures are in area binders (null for the rest).</summary>
    public TextureBank Bank;
}

public sealed class LightShellResult
{
    public string Error;
    public string TargetPath;
    public LightShellTemplate Template;

    /// <summary>The texture the shell's material uses, and whether it was added by this run.</summary>
    public string TextureName;
    public bool TextureAdded;
    public string TextureNote;

    /// <summary>The texture binders written, for the bank to refresh the scenes (main thread).</summary>
    public List<KeyValuePair<FileDictionaryEntry, BinderContents>> SavedTextures = new();
}

/// <summary>
/// Builds a light shell: a closed, double-sided map piece placed shadow-only, which keeps the sun out of the space it
/// encloses, as the games' own shells do (ER's catacombs m000000, Claude/Documentation/Map Editor.md (Light Shell)).
/// The FLVER is the template's (header, material, GX list, vertex layout and a prototype vertex), its one mesh rebuilt
/// from the shape's triangles, written in the map's own container under the new stem. In the games whose map
/// textures sit in area binders (DS1, DS1R, BB, DS3, SDT) the material's albedo is pointed at a black texture made in
/// the area's binders; ER, NR and AC6 take their textures from the template's MATBIN, and DES keeps the template's.
/// </summary>
public static class LightShellBuilder
{
    /// <summary>
    /// The game's own shadow-only shells, used as the template where present (LightShellSurvey): ER's catacomb shell
    /// (MATBIN m39_12_001, the setup most ER shells use), DS3's and SDT's black shells and DS1's m18 shell.
    /// </summary>
    private static readonly Dictionary<ProjectType, (string AssetMap, string Stem)> VanillaShells = new()
    {
        [ProjectType.ER] = ("m31_00_00_00", "m31_00_00_00_000000"),
        [ProjectType.DS3] = ("m30_00_00_00", "m30_00_00_00_999992"),
        [ProjectType.SDT] = ("m11_01_00_00", "m11_01_00_00_015094"),
        [ProjectType.DS1] = ("m18_01_00_00", "m9999B1A18"),
        [ProjectType.DS1R] = ("m18_01_00_00", "m9999B1A18"),
    };

    /// <summary>How many of the map's own pieces are tried as a template, when the game has no shell of its own.</summary>
    private const int MaxMapTemplates = 40;

    /// <summary>The games whose map pieces have a file of their own (not DS2's mapbhd).</summary>
    public static bool IsSupported(ProjectType type) => MapPiecePort.IsSupported(type);

    /// <summary>The games whose shell gets a texture of its own in the area's texture binders.</summary>
    public static bool MakesTexture(ProjectType type) => MapPiecePort.CanCopyTextures(type);

    /// <summary>The name of the black texture of an area: m30_lightshell_black_a.</summary>
    public static string TextureName(string mapId) => $"{mapId[..3].ToLowerInvariant()}_lightshell_black_a";

    #region Naming

    /// <summary>
    /// How the map's pieces are named, taken from the most common shape of its own files: m10_00_00_00_ + 6 digits,
    /// m + 4 digits + B0 (+ A10) in DS1, m + 4 digits + b0 in DES.
    /// </summary>
    public static MapPieceName GetNameShape(ProjectEntry project, string assetMap)
    {
        var type = project.Descriptor.ProjectType;

        var shape = MapPiecePort.ExistingStems(project, assetMap)
            .Select(s => MapPiecePort.Split(type, s))
            .Where(n => n != null)
            .GroupBy(n => (n.Prefix.ToLowerInvariant(), n.Number.Length, n.Suffix))
            .OrderByDescending(g => g.Count())
            .Select(g => g.First())
            .FirstOrDefault();

        if (shape != null)
            return shape;

        return type switch
        {
            ProjectType.DS1 or ProjectType.DS1R => new MapPieceName("m", "0000", "B0"),
            ProjectType.DES => new MapPieceName("m", "0000", "b0"),
            _ => new MapPieceName($"{assetMap}_", "000000", "")
        };
    }

    public static string GetStem(ProjectType type, MapPieceName shape, string assetMap, string number)
        => MapPiecePort.TargetStem(type, shape, assetMap, number);

    /// <summary>The first free number from 9 followed by zeros (900000, 9000), or null if every one is used.</summary>
    public static string SuggestNumber(ProjectEntry project, MapPieceName shape, string assetMap)
    {
        var type = project.Descriptor.ProjectType;
        var existing = MapPiecePort.ExistingStems(project, assetMap);
        var digits = shape.Number.Length;
        var max = (int)Math.Pow(10, digits);
        var start = 9 * (max / 10);

        for (var i = 0; i < max; i++)
        {
            var number = ((start + i) % max).ToString().PadLeft(digits, '0');

            if (!existing.Contains(GetStem(type, shape, assetMap, number)))
                return number;
        }

        return null;
    }

    /// <summary>Why a number can't be used, or null if it can.</summary>
    public static string ValidateNumber(ProjectEntry project, MapPieceName shape, string assetMap, string number)
    {
        var digits = shape.Number.Length;

        if (string.IsNullOrEmpty(number) || number.Length != digits || !number.All(char.IsAsciiDigit))
            return LOC.Get("MAP_LightShell_Invalid_Number", digits);

        var stem = GetStem(project.Descriptor.ProjectType, shape, assetMap, number);

        if (MapPiecePort.ExistingStems(project, assetMap).Contains(stem))
            return LOC.Get("MAP_LightShell_Number_Used", stem);

        return null;
    }

    #endregion

    #region Templates

    /// <summary>
    /// The files to build on, in order: the game's own shell (wherever it is, read from the project or the game), then
    /// up to <see cref="MaxMapTemplates"/> of the target map's own pieces.
    /// </summary>
    public static List<LightShellTemplate> GetTemplates(ProjectEntry project, string assetMap)
    {
        var templates = new List<LightShellTemplate>();
        var type = project.Descriptor.ProjectType;

        if (VanillaShells.TryGetValue(type, out var shell))
        {
            var path = MapPiecePort.FindSourcePath(project, shell.AssetMap, shell.Stem);

            if (!string.IsNullOrEmpty(path) && project.VFS.FS.FileExists(path))
                templates.Add(new LightShellTemplate(path, shell.Stem, shell.AssetMap, true));
        }

        var own = project.Locator.MapPieceFiles.Entries
            .Where(e => e.Folder.TrimEnd('/').EndsWith("/" + assetMap, StringComparison.OrdinalIgnoreCase))
            .GroupBy(e => e.Filename, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Take(MaxMapTemplates);

        foreach (var group in own)
        {
            var path = MapPiecePort.FindSourcePath(project, assetMap, group.Key);

            if (!string.IsNullOrEmpty(path))
                templates.Add(new LightShellTemplate(path, group.Key, assetMap, false));
        }

        return templates;
    }

    #endregion

    #region Build

    /// <summary>Builds the shell and writes its files (can run in the background).</summary>
    public static LightShellResult Build(LightShellRequest request)
    {
        var result = new LightShellResult();

        try
        {
            BuildInner(request, result);
        }
        catch (Exception e)
        {
            result.Error = LOC.Get("MAP_LightShell_Error_Exception", e.Message);
            Smithbox.LogError(typeof(LightShellBuilder), result.Error, e);
        }

        return result;
    }

    private static void BuildInner(LightShellRequest request, LightShellResult result)
    {
        if (request.Triangles.Count < 3)
        {
            result.Error = LOC.Get("MAP_LightShell_Error_No_Shape");
            return;
        }

        var (template, model) = OpenTemplate(request);

        if (model == null)
        {
            result.Error = LOC.Get("MAP_LightShell_Error_No_Template", request.AssetMap);
            return;
        }

        result.Template = template;

        var templateFile = template.Path[(template.Path.LastIndexOf('/') + 1)..];
        var extensions = templateFile.Contains('.') ? templateFile[templateFile.IndexOf('.')..] : "";
        result.TargetPath = request.TargetFolder + request.Stem + extensions;

        if (request.Project.VFS.FS.FileExists(result.TargetPath))
        {
            result.Error = LOC.Get("MAP_LightShell_Error_Exists", result.TargetPath);
            return;
        }

        // The black texture, in the games that keep map textures in area binders
        string albedoName = null;

        if (MakesTexture(request.Type) && request.Bank != null)
        {
            result.TextureName = TextureName(request.AssetMap);

            if (EnsureTexture(request, result))
                albedoName = result.TextureName;
        }

        var bytes = LightShellFiles.Build(model, request.Triangles, template.Stem, request.Stem, template.AssetMap, request.AssetMap, albedoName);

        if (bytes == null)
        {
            result.Error = LOC.Get("MAP_LightShell_Error_No_Template", request.AssetMap);
            return;
        }

        request.Project.VFS.ProjectFS.WriteFile(result.TargetPath, bytes);

        Smithbox.Log(typeof(LightShellBuilder), LOC.Get("MAP_LightShell_Log_Written", result.TargetPath, template.Path,
            request.Triangles.Count / 3));
    }

    /// <summary>
    /// The template to build on, opened: the game's own shell if it reads, else the first of the map's pieces with a
    /// static mesh of a plain opaque material, else the first with any static mesh.
    /// </summary>
    private static (LightShellTemplate Template, LightShellModel Model) OpenTemplate(LightShellRequest request)
    {
        (LightShellTemplate, LightShellModel) fallback = (null, null);

        foreach (var template in request.Templates)
        {
            try
            {
                var data = request.Project.VFS.FS.ReadFile(template.Path);

                if (data == null || LightShellFiles.Open(data.Value) is not { } model)
                    continue;

                if (template.IsVanillaShell || LightShellFiles.HasPlainMaterial(model))
                    return (template, model);

                if (fallback.Item2 == null)
                    fallback = (template, model);
            }
            catch (Exception e)
            {
                Smithbox.LogError(typeof(LightShellBuilder), LOC.Get("MAP_LightShell_Log_Template_Skipped", template.Path, e.Message));
            }
        }

        return fallback;
    }

    #endregion

    #region Texture

    /// <summary>
    /// The area's black texture: kept if one of the area's binders already has it, else made
    /// (<see cref="LightShellFiles.MakeBlackTpf"/>) and added to the smallest binder in the binder's own naming style,
    /// through the Texture Editor's bank, as Texture Transfer adds textures. Returns whether the shell can use it.
    /// </summary>
    private static bool EnsureTexture(LightShellRequest request, LightShellResult result)
    {
        var project = request.Project;
        var bank = request.Bank;
        var key = MapTextureTransferProfile.KeyOfMap(request.Type, request.AssetMap);
        var name = result.TextureName;

        var entries = (project.Locator.TexturePackedFiles?.Entries ?? new())
            .Where(e => MapTextureTransferProfile.KeyOfBinder(request.Type, e.Path) == key)
            .ToList();

        var targets = new List<(FileDictionaryEntry Entry, BinderContents Contents)>();

        foreach (var entry in entries)
        {
            if (!bank.PackedEntries.TryGetValue(entry, out var contents) || contents == null)
            {
                bank.LoadPackedTextureBinder(entry).Wait();
                bank.PackedEntries.TryGetValue(entry, out contents);
            }

            if (contents?.Binder != null)
                targets.Add((entry, contents));
        }

        if (targets.Count == 0)
        {
            result.TextureNote = LOC.Get("MAP_LightShell_Texture_No_Binders", key);
            return false;
        }

        if (targets.Any(t => t.Contents.Binder.Files.Any(f => MapTextureTransferProfile.Stem(f.Name) == name)))
        {
            result.TextureNote = LOC.Get("MAP_LightShell_Texture_Existing", name);
            return true;
        }

        var tpfBytes = LightShellFiles.MakeBlackTpf(targets.SelectMany(t => t.Contents.Binder.Files), name, out var pattern);

        if (tpfBytes == null)
        {
            result.TextureNote = LOC.Get("MAP_LightShell_Texture_No_Pattern", key);
            return false;
        }

        // Into the smallest binder, named as its files are (DS1R "\name.tpf.dcx")
        var target = targets.OrderBy(t => t.Contents.Binder.Files.Sum(f => (long)f.Bytes.Length)).First();
        var sample = target.Contents.Binder.Files.FirstOrDefault() ?? pattern;
        var (folder, _, extensions) = TpfCommands.SplitName(sample.Name);
        var id = target.Contents.Binder.Files.Count > 0 ? target.Contents.Binder.Files.Max(f => f.ID) + 1 : 0;

        var file = new BinderFile(sample.Flags, id, $"{folder}{name}{extensions}", tpfBytes)
        {
            CompressionType = pattern.CompressionType,
        };

        // Not marked modified: the bank writes the file's bytes as they are
        target.Contents.Binder.Files.Add(file);
        target.Contents.Files[file] = TPF.Read(tpfBytes);
        target.Contents.StructureModified = true;

        if (!target.Contents.Save(project, target.Entry))
        {
            result.TextureNote = LOC.Get("MAP_LightShell_Texture_Save_Failed", target.Entry.Path);
            return false;
        }

        result.SavedTextures.Add(new(target.Entry, target.Contents));
        result.TextureAdded = true;
        result.TextureNote = LOC.Get("MAP_LightShell_Texture_Added", name, target.Entry.Path);
        return true;
    }

    #endregion
}
