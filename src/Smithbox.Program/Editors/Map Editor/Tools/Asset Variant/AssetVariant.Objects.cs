using Andre.IO.VFS;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.MaterialEditor;
using StudioCore.Renderer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// The parts of Make Variant that differ for the older games' objects (Model Variants Plan.md §8). Their FLVERs name
/// their textures themselves, so a texture can be forked without its material; only SDT's MTDs name some of their own.
/// The forked textures go into the variant's own TPF, wherever the source found them.
/// </summary>
public static partial class AssetVariant
{
    /// <summary>
    /// The object's materials and textures, from its model (main thread, when the prompt opens). Textures the object's
    /// own TPF holds come with the copy, so they are always given names of their own.
    /// </summary>
    private static void ReadObject(ProjectEntry project, AssetVariantPlan plan)
    {
        try
        {
            var data = project.VFS.FS.ReadFile(AssetVariantFork.PathOf(plan.Layout, plan.SourceName, ObjectVariantFork.BinderSuffix));
            if (data == null)
                return;

            var binder = ObjectVariantFork.ReadBinder(data.Value);
            var own = ObjectVariantFork.ReadTpf(binder)?.Textures.Select(t => t.Name).ToHashSet(StringComparer.OrdinalIgnoreCase) ?? new();
            var flverMaterials = binder.Files.Where(ObjectVariantFork.IsFlver).SelectMany(f => FLVER2.Read(f.Bytes).Materials).ToList();

            MaterialsAvailable(project, out var editor, out var bank);
            var paths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var inModel = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var group in flverMaterials.GroupBy(m => AssetVariantFork.MaterialShortName(m.MTD), StringComparer.OrdinalIgnoreCase))
            {
                if (group.Key.Length == 0)
                    continue;

                var mtd = (bank?.FindReference(MaterialSourceType.MTD, group.Key)?.File as MTDFileWrapper)?.MTD;
                var modelTextures = NamesOf(group.SelectMany(m => m.Textures).Select(t => t.Path), paths);
                var mtdTextures = NamesOf(mtd?.Textures.Select(t => t.Path) ?? [], paths);
                inModel.UnionWith(modelTextures);

                plan.Materials.Add(new AssetVariantMaterial
                {
                    ShortName = group.Key,
                    Shader = mtd != null ? mtd.ShaderPath ?? "" : null,
                    OtherUsers = OtherUsers(editor, group.Key, plan.SourceName),
                    Containers = modelTextures,
                    MaterialTextures = mtdTextures
                });
            }

            var holders = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (var (name, path) in paths)
            {
                var isOwn = own.Contains(name);
                var sources = isOwn ? new List<string>() : TextureSources(project, name, path, holders);

                // Not in any container (placeholders, the lightmaps of the map tools): stays as the source has it
                if (!isOwn && sources.Count == 0)
                    continue;

                plan.Textures.Add(new AssetVariantTexture
                {
                    Container = name,
                    TextureNames = [name],
                    Sources = sources,
                    Own = isOwn,
                    InModel = inModel.Contains(name),
                    Fork = isOwn && inModel.Contains(name)
                });
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(AssetVariant), LOC.Get("MAP_AssetVariant_Materials_Read_Failed", plan.SourceName, e.Message), e);
        }
    }

    /// <summary>The distinct texture names of some paths, each path kept for finding its container.</summary>
    private static List<string> NamesOf(IEnumerable<string> texturePaths, Dictionary<string, string> paths)
    {
        var names = new List<string>();

        foreach (var path in texturePaths)
        {
            var name = ObjectVariantFork.TextureName(path);

            // System textures (SYSTEX_*) are never forked
            if (name.Length == 0 || name.StartsWith("systex", StringComparison.OrdinalIgnoreCase))
                continue;

            paths.TryAdd(name, path);

            if (!names.Contains(name, StringComparer.OrdinalIgnoreCase))
                names.Add(name);
        }

        return names;
    }

    /// <summary>
    /// The containers that can give a texture the object's own TPF doesn't hold: the object its path names (also one
    /// the project made), then those of the shipped texture name index.
    /// </summary>
    private static List<string> TextureSources(ProjectEntry project, string name, string path, Dictionary<string, HashSet<string>> holders)
    {
        var fs = project.VFS.FS;
        var sources = new List<string>();
        var other = path.Split('\\', '/').SkipLast(1).LastOrDefault(ObjectVariantFork.IsObjectName);

        if (other != null)
        {
            var binderPath = ObjectVariantFork.PathOf(other);

            if (!holders.TryGetValue(binderPath, out var held))
            {
                var data = fs.FileExists(binderPath) ? fs.ReadFile(binderPath) : null;
                held = data == null ? new() : ObjectVariantFork.ReadTpf(ObjectVariantFork.ReadBinder(data.Value))?.Textures
                    .Select(t => t.Name).ToHashSet(StringComparer.OrdinalIgnoreCase) ?? new();
                holders[binderPath] = held;
            }

            if (held.Contains(name))
                sources.Add(binderPath);
        }

        var indexed = TextureNameIndex.Get(project.Descriptor.ProjectType)?.Find(ResourceName.Normalize(name))
            .OrderBy(c => c.Rank).Select(c => c.Path)
            .Where(p => !p.Contains("systex", StringComparison.OrdinalIgnoreCase) && fs.FileExists(p)) ?? [];

        return sources.Concat(indexed).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>The copies' texture names, which contain the variant's name, so no other model has them.</summary>
    private static void UpdateObjectTextureNames(AssetVariantPlan plan, string target)
    {
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var texture in plan.Textures)
        {
            if (target == null || target.Length != plan.SourceName.Length)
            {
                texture.ForkName = null;
                continue;
            }

            var name = ObjectVariantFork.TextureForkName(texture.Container, plan.SourceName, target);
            var candidate = name;

            for (var n = 2; !used.Add(candidate); n++)
                candidate = $"{name}_{n}";

            texture.ForkName = candidate;
        }
    }

    /// <summary>The variant's objbnd: textures from other containers are read first, then the binder is forked and written.</summary>
    private static void WriteObject(ProjectEntry project, AssetVariantPlan plan, AssetVariantResult result)
    {
        var (source, target) = plan.Files[0];

        try
        {
            var data = project.VFS.FS.ReadFile(source);

            if (data == null)
            {
                result.Error = LOC.Get("MAP_AssetVariant_Error_Read", source);
                return;
            }

            var forked = plan.Textures.Where(t => plan.TextureForks.ContainsKey(t.Container)).ToList();
            var outside = ReadTextures(project.VFS.FS, forked.Where(t => !t.Own).ToDictionary(t => t.Container, t => t.Sources, StringComparer.OrdinalIgnoreCase));

            // Nothing is written when a texture is missing, so the model never names one that isn't there
            var missing = forked.Where(t => !t.Own && !outside.ContainsKey(t.Container)).Select(t => t.Container).ToList();

            if (missing.Count > 0)
            {
                result.Error = LOC.Get("MAP_AssetVariant_Error_Textures", string.Join(", ", missing));
                return;
            }

            // An SDT material that stays shared still names its own textures by their old names
            var stillNamed = plan.Materials.Where(m => !(m.Fork && m.CanFork)).SelectMany(m => m.MaterialTextures).ToHashSet(StringComparer.OrdinalIgnoreCase);

            var textures = forked.Select(t => new ObjectVariantFork.TextureFork
            {
                OldName = t.Container,
                NewName = plan.TextureForks[t.Container],
                Data = t.Own ? null : outside[t.Container].Texture,
                KeepOld = t.Own && stillNamed.Contains(t.Container)
            }).ToList();

            foreach (var texture in forked)
                plan.TextureSources[plan.TextureForks[texture.Container]] = texture.Own ? source : outside[texture.Container].Path;

            project.VFS.ProjectFS.WriteFile(target, ObjectVariantFork.Fork(data.Value, plan.SourceName, plan.TargetName, ForkMap(plan), textures));
            result.Written.Add(target);
        }
        catch (Exception e)
        {
            result.Error = LOC.Get("MAP_AssetVariant_Error_Write", target, e.Message);
            Smithbox.LogError(typeof(AssetVariant), result.Error, e);
        }
    }

    /// <summary>
    /// Textures by name, each from the first of its containers that has it. Every container is read once, since a map's
    /// texture binder is large.
    /// </summary>
    public static Dictionary<string, (TPF.Texture Texture, string Path)> ReadTextures(VirtualFileSystem fs, IReadOnlyDictionary<string, List<string>> sources)
    {
        var found = new Dictionary<string, (TPF.Texture, string)>(StringComparer.OrdinalIgnoreCase);
        var read = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (var rank = 0; sources.Values.Any(s => s.Count > rank); rank++)
        {
            foreach (var path in sources.Where(s => !found.ContainsKey(s.Key) && s.Value.Count > rank).Select(s => s.Value[rank]).Distinct().ToList())
            {
                if (!read.Add(path))
                    continue;

                // Everything still wanted that may be in it, whatever its rank there
                var names = sources.Where(s => !found.ContainsKey(s.Key) && s.Value.Contains(path)).Select(s => s.Key).ToList();
                var isMapBinder = path.EndsWith("bhd", StringComparison.OrdinalIgnoreCase);
                var bdtPath = isMapBinder ? path[..^3] + "bdt" : null;

                if (!fs.FileExists(path) || (isMapBinder && !fs.FileExists(bdtPath)))
                    continue;

                var data = fs.ReadFile(path);
                var bdt = isMapBinder ? fs.ReadFile(bdtPath) : null;

                if (data == null || (isMapBinder && bdt == null))
                    continue;

                foreach (var (name, texture) in ObjectVariantFork.FindTextures(data.Value, bdt, names))
                    found.TryAdd(name, (texture, path));
            }
        }

        return found;
    }
}
