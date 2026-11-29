using SoulsFormats;
using StudioCore.Editors.MaterialEditor;
using System.Text.RegularExpressions;

namespace StudioCore.Port;

/// <summary>
/// Materials and their textures of one of ER and NR for a project of the other (ER to NR Map Port Plan.md P3/P4, NR ->
/// ER §5; decided 2026-11-29: every source texture is copied under a new AET name, so the port looks as it does in the
/// source game, and every material is a ported MATBIN that names them).
/// <list type="bullet">
/// <item>MATBIN: built on the target's MATBIN of the same name (every ER material the surveyed maps use has one in NR,
/// with the same shader and samplers), else on a target MATBIN of the same shader, else of the nearest target shader
/// (<see cref="TargetShaderFor"/>). It keeps that base's params (NR dropped g_GX_PrimCullNone and added shader
/// defaults), with the source's values where the name and type match, and the source's samplers with the texture paths
/// renamed. Paths are written as the target writes them, taken from the base: NR bare file names (ShaderPath
/// "M[AMSN_V].spx", SourcePath "x.matxml", sampler "AET250_805_a.tif"), ER full source paths
/// (N:\GR\data\Material\mtd\{folder}\matxml\x.matxml...). Key = the MaterialKeys hash of SourcePath, as in both games.
/// Named "{source name}_er" (from ER) or "_nr" (from NR), so it never replaces one of the target's own.</item>
/// <item>Textures: each source AET container (and its _l twin, whose textures are the same names + "_l") is copied byte
/// for byte, renamed into an AET group neither the game nor the project uses (<see cref="AetGroupFrom"/> up), one new
/// container per source container, kept across runs by the manifest. Both games use the same TPF header and formats.</item>
/// </list>
/// Depends only on SoulsFormats and MaterialKeys, so the offline test (Claude/Tools/ErNrPortSurvey) links this file.
/// </summary>
public sealed class ErNrMaterials
{
    /// <summary>The first AET group tried for new containers. NR's highest groups in use are 830 and 990.</summary>
    public const int AetGroupFrom = 900;

    /// <summary>Every MATBIN binder of ER and NR, in lookup order (ER also has _dlc02; speedtree holds tree materials).</summary>
    public static readonly string[] MatbinBinders = ["/material/allmaterial.matbinbnd.dcx", "/material/allmaterial_dlc01.matbinbnd.dcx",
        "/material/allmaterial_dlc02.matbinbnd.dcx", "/material/speedtree.matbinbnd.dcx"];

    public sealed record PortedMatbin(string Name, string BinderName, MATBIN Matbin, string Shader);

    /// <summary>A source AET container and the target one it is copied to (base names, e.g. aet210_013 -> aet900_000).</summary>
    public sealed record ContainerJob(string Source, string Target);

    private readonly ErNrGame SourceGame;
    private readonly ErNrGame TargetGame;
    private readonly IReadOnlyDictionary<string, MATBIN> Src;
    private readonly IReadOnlyDictionary<string, MATBIN> Dst;
    private readonly IReadOnlyDictionary<string, string> SrcFolders;
    private readonly Dictionary<string, List<MATBIN>> DstByShader = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<int> UsedAetGroups;

    /// <summary>
    /// The manifest's AET containers ("{pair key}|{source base name}" -> group * 1000 + id; <see cref="PortManifest.AetIds"/>),
    /// updated as containers are allocated.
    /// </summary>
    private readonly Dictionary<string, int> AetIds;

    /// <summary>The group being filled; the caller stores it back in <see cref="PortManifest.AetGroup"/>.</summary>
    public int AetGroup { get; private set; }

    /// <summary>Ported MATBINs by name.</summary>
    public Dictionary<string, PortedMatbin> Matbins { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The source AET containers to copy, by source base name.</summary>
    public SortedDictionary<string, ContainerJob> Containers { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, int> Notes { get; } = new();

    /// <param name="sourceMatbins">The source game's MATBINs by name (every binder: <see cref="ReadAll"/>).</param>
    /// <param name="targetMatbins">The target game's MATBINs by name.</param>
    /// <param name="sourceFolders">The allmaterial folder (Map_m10_00, Parts...) of each source MATBIN, by name (<see cref="ReadAll"/>).</param>
    /// <param name="outputPaths">The output project's paths (game and project), for the AET groups already used.</param>
    /// <param name="aetIds">The manifest's container ids (kept across runs); <paramref name="aetGroup"/> its group, -1 for none.</param>
    public ErNrMaterials(ErNrGame source, ErNrGame target, IReadOnlyDictionary<string, MATBIN> sourceMatbins, IReadOnlyDictionary<string, MATBIN> targetMatbins,
        IReadOnlyDictionary<string, string> sourceFolders, IEnumerable<string> outputPaths, Dictionary<string, int> aetIds, int aetGroup)
    {
        SourceGame = source;
        TargetGame = target;
        Src = sourceMatbins;
        Dst = targetMatbins;
        SrcFolders = sourceFolders ?? new Dictionary<string, string>();
        AetIds = aetIds;
        AetGroup = aetGroup;
        foreach (var m in targetMatbins.Values)
        {
            var s = Stem(m.ShaderPath);
            if (!DstByShader.TryGetValue(s, out var list)) DstByShader[s] = list = new();
            list.Add(m);
        }
        UsedAetGroups = outputPaths.Select(p => Regex.Match(p, @"^/asset/aet/aet(\d{3})/", RegexOptions.IgnoreCase))
            .Where(m => m.Success).Select(m => int.Parse(m.Groups[1].Value)).ToHashSet();
        if (AetGroup < 0) AetGroup = NewAetGroup();
    }

    /// <summary>
    /// Every MATBIN of a game's binders by name, the first binder listed winning. <paramref name="folders"/>, if given,
    /// gets each one's allmaterial folder (the entry name's "\matbin\{folder}\"): NR's SourcePath is a bare file name.
    /// </summary>
    public static Dictionary<string, MATBIN> ReadAll(Func<string, byte[]> read, Dictionary<string, string> folders = null)
    {
        var result = new Dictionary<string, MATBIN>(StringComparer.OrdinalIgnoreCase);
        foreach (var path in MatbinBinders)
        {
            var bytes = read(path);
            if (bytes == null) continue;
            foreach (var f in BND4.Read(bytes).Files.Where(f => f.Name.EndsWith(".matbin", StringComparison.OrdinalIgnoreCase)))
            {
                var name = Path.GetFileNameWithoutExtension(f.Name);
                if (result.ContainsKey(name)) continue;
                result[name] = MATBIN.Read(f.Bytes);
                // ER, NR: ...\matbin\{folder}\...; DB_NT's entries are relative, {folder}\{name}.matbin
                if (folders == null) continue;
                var m = Regex.Match(f.Name, @"\\matbin\\([^\\]+)\\", RegexOptions.IgnoreCase);
                if (!m.Success) m = Regex.Match(f.Name, @"^([^\\:]+)\\[^\\]+\.matbin$", RegexOptions.IgnoreCase);
                if (m.Success) folders[name] = m.Groups[1].Value;
            }
        }
        return result;
    }

    private void Note(string text) => Notes[text] = Notes.GetValueOrDefault(text) + 1;

    public static string Stem(string path) => string.IsNullOrEmpty(path) ? "" : Path.GetFileNameWithoutExtension(path.Replace('\\', '/'));

    // ---- MATBINs ------------------------------------------------------------------------------------------------

    /// <summary>
    /// The ported MATBIN for a source FLVER material's MTD path, made on first use. Returns its MTD for the target FLVER
    /// (the MATBIN's SourcePath: NR "{name}.matxml", ER the full path), or null when the source has no MATBIN of that
    /// name (the material is left as it is).
    /// </summary>
    public string Port(string sourceMtd)
    {
        var srcName = Stem(sourceMtd);
        var name = $"{srcName}_{SourceGame.Name.ToLowerInvariant()}";
        if (Matbins.TryGetValue(name, out var done)) return done.Matbin.SourcePath;
        if (!Src.TryGetValue(srcName, out var src)) { Note($"material {srcName}: no {SourceGame.Name} MATBIN of that name; left as it is"); return null; }

        var srcShader = Stem(src.ShaderPath);
        var shader = TargetShaderFor(srcShader);
        // The target's MATBIN of the same name, else the one of the shader whose sampler types match the source's best
        // (a blend shader's MATBINs differ in how many layers they fill)
        var srcTypes = src.Samplers.Select(s => s.Type).ToHashSet(StringComparer.Ordinal);
        var baseMb = Dst.TryGetValue(srcName, out var same) && Stem(same.ShaderPath).Equals(shader, StringComparison.OrdinalIgnoreCase) ? same
            : DstByShader.TryGetValue(shader, out var list)
                ? list.OrderByDescending(m => m.Samplers.Count(s => srcTypes.Contains(s.Type))).ThenBy(m => Math.Abs(m.Samplers.Count - src.Samplers.Count)).First()
                : null;
        if (baseMb == null) { Note($"material {srcName}: no {TargetGame.Name} MATBIN to build on; left as it is"); return null; }
        if (!shader.Equals(srcShader, StringComparison.OrdinalIgnoreCase)) Note($"{SourceGame.Name} shader {srcShader} not in {TargetGame.Name}: {shader} used");
        else if (same == null) Note($"material not in {TargetGame.Name}: built on a {TargetGame.Name} MATBIN of its shader");

        // The entry folder the source files it under (Map_m10_00, Map_Preset, Parts...)
        var folder = SrcFolders.TryGetValue(srcName, out var f) ? f
            : Regex.Match(src.SourcePath ?? "", @"\\mtd\\([^\\]+)\\", RegexOptions.IgnoreCase) is { Success: true } m ? m.Groups[1].Value : "Map_Port";

        var mb = new MATBIN { ShaderPath = baseMb.ShaderPath, SourcePath = SourcePathLike(baseMb.SourcePath, folder, name) };
        var srcParams = src.Params.ToDictionary(p => p.Name, StringComparer.Ordinal);
        foreach (var p in baseMb.Params)
        {
            var copy = new MATBIN.Param { Name = p.Name, Type = p.Type };
            copy.Value = srcParams.TryGetValue(p.Name, out var sp) && sp.Type == p.Type ? Clone(sp.Value) : Clone(p.Value);
            mb.Params.Add(copy);
        }

        var used = new HashSet<MATBIN.Sampler>();
        var layers = Layers(src.Samplers);
        foreach (var s in baseMb.Samplers)
        {
            var from = src.Samplers.FirstOrDefault(x => x.Type == s.Type && !used.Contains(x))
                ?? src.Samplers.FirstOrDefault(x => !used.Contains(x) && Role(x.Type) == Role(s.Type) && Role(s.Type) != null)
                ?? (Kind(s.Type) is { } kind
                    ? src.Samplers.FirstOrDefault(x => !used.Contains(x) && layers.TryGetValue(x, out var l) && l.Kind == kind && l.Layer == TargetLayer(s.Type))
                    : null);
            var sampler = new MATBIN.Sampler { Type = s.Type, Unk14 = s.Unk14, Path = s.Path };
            if (from != null)
            {
                used.Add(from);
                sampler.Path = TexturePath(from.Path);
                sampler.Unk14 = from.Unk14;
            }
            else if (!string.IsNullOrEmpty(s.Path)) Note($"sampler {Role(s.Type) ?? s.Type} with no {SourceGame.Name} texture: {TargetGame.Name}'s {Stem(s.Path)} kept");
            mb.Samplers.Add(sampler);
        }
        foreach (var x in src.Samplers.Where(x => !used.Contains(x) && !string.IsNullOrEmpty(x.Path)))
            Note($"{SourceGame.Name} sampler {Role(x.Type) ?? x.Type} with no {TargetGame.Name} sampler: dropped");

        MaterialKeys.Apply(mb);
        foreach (var p in mb.Params) MaterialKeys.Apply(p);
        foreach (var s in mb.Samplers) MaterialKeys.Apply(s);

        Matbins[name] = new PortedMatbin(name, $@"{TargetGame.MatbinRoot}{folder}\matxml\{name}.matbin", mb, shader);
        return mb.SourcePath;
    }

    /// <summary>
    /// A SourcePath written as the target writes its base's: the base's folder (ER's ...\mtd\{folder}\matxml\, with the
    /// source folder put in; NR's none) and "{name}.matxml".
    /// </summary>
    private static string SourcePathLike(string basePath, string folder, string name)
    {
        var i = (basePath ?? "").LastIndexOf('\\');
        var dir = i >= 0 ? basePath[..(i + 1)] : "";
        dir = Regex.Replace(dir, @"\\mtd\\[^\\]+\\", $@"\mtd\{folder.Replace("$", "$$")}\", RegexOptions.IgnoreCase);
        return $"{dir}{name}.matxml";
    }

    /// <summary>
    /// A FLVER material's textures for the target, from its source MATBIN: each texture takes the path of the source
    /// sampler of its slot (the FLVER texture's ParamName is the source sampler type), renamed by
    /// <see cref="TexturePath"/>; a slot the MATBIN gives no texture keeps the FLVER's own path, renamed. DB_NT's
    /// FLVERs often name the normal map in the albedo slot (an exporter leftover; the game draws the MATBIN's), so
    /// copying the FLVER's paths drew normal maps as albedo. Call with the source MTD, before it is replaced.
    /// </summary>
    public void PortTextures(FLVER2.Material material, string sourceMtd)
    {
        Src.TryGetValue(Stem(sourceMtd), out var src);
        var fixedPaths = 0;
        foreach (var t in material.Textures)
        {
            var sampler = src?.Samplers.FirstOrDefault(s => s.Type == t.ParamName && !string.IsNullOrEmpty(s.Path));
            if (sampler != null)
            {
                if (!Stem(sampler.Path).Equals(Stem(t.Path), StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(t.Path)) fixedPaths++;
                t.Path = TexturePath(sampler.Path);
            }
            else if (!string.IsNullOrEmpty(t.Path)) t.Path = TexturePath(t.Path);
        }
        if (fixedPaths > 0) Note($"FLVER texture path differed from its {SourceGame.Name} MATBIN's: the MATBIN's used");
    }

    /// <summary>The target shader of a ported MTD (for <see cref="ErNrFlver"/>), or null.</summary>
    public string ShaderOf(string mtd) => Matbins.TryGetValue(Stem(mtd), out var m) ? m.Shader : null;

    /// <summary>
    /// A target shader for a source one: the same name if the target has it, else the name with its last [tag] or
    /// _suffix taken off until the target has it (M[AMSN_V][Mb3][Snow_VtxMask] -> M[AMSN_V][Mb3];
    /// M[AMSN_V]_MeshDecalBlend -> M[AMSN_V]), else M[AMSN_V] (map) or C[AMSN] (character).
    /// </summary>
    public string TargetShaderFor(string srcShader)
    {
        // SpeedTree shaders are generated variants (SpeedTree_50f1f_w36369a7) with their own vertex layout: one the target
        // lacks takes its SpeedTree shader with the longest common name prefix, never a map shader
        if (srcShader.StartsWith("SpeedTree", StringComparison.OrdinalIgnoreCase) && !DstByShader.ContainsKey(srcShader))
        {
            var tree = DstByShader.Keys.Where(k => k.StartsWith("SpeedTree", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(k => CommonPrefix(k, srcShader)).ThenBy(k => k, StringComparer.OrdinalIgnoreCase).FirstOrDefault();
            if (tree != null) return tree;
        }

        var s = srcShader;
        while (s.Length > 0 && !DstByShader.ContainsKey(s))
        {
            if (s.EndsWith(']')) { var i = s.LastIndexOf('['); s = i > 0 ? s[..i] : ""; }
            else { var i = s.LastIndexOf('_'); s = i > 0 ? s[..i] : ""; }
        }
        // The target's own shader of that name (SpeedTree and the older GXFlver shaders have no [tags]); a shortened name
        // only while it keeps a [tag], so "M" alone never matches
        if (s.Length > 0 && (s.Equals(srcShader, StringComparison.OrdinalIgnoreCase) || s.Contains('['))) return s;
        return srcShader.StartsWith('C') && DstByShader.ContainsKey("C[AMSN]") ? "C[AMSN]" : "M[AMSN_V]";
    }

    internal static int CommonPrefix(string a, string b)
    {
        var n = 0;
        while (n < a.Length && n < b.Length && char.ToLowerInvariant(a[n]) == char.ToLowerInvariant(b[n])) n++;
        return n;
    }

    /// <summary>A sampler type's role: AlbedoMap_0, NormalMap_1... (the part after "snp_Texture2D_N_"), or null.</summary>
    private static string Role(string type) => Regex.Match(type ?? "", @"Texture2D_\d+_(.+)$") is { Success: true } m ? m.Groups[1].Value : null;

    // ---- sampler layers -----------------------------------------------------------------------------------------
    // The third way a target sampler finds its source texture, when neither the type nor the role names match: DB_NT
    // names a blend's layers otherwise than ER and NR (M[AMSN][Mb2]: AlbedoMap_0 and AlbedoMap where ER has
    // GSBlendMap_AlbedoMap_0 and _1; its Mb3 numbers two different layers _2). Each source albedo, in sampler order, is
    // a layer; a normal, metallic or emissive map joins the layer whose albedo is from the same AET container (a layer's
    // textures share one), else the first layer still without one; masks are numbered in order.

    /// <summary>A sampler's kind: A albedo, N normal, M metallic, E emissive, B blend mask or edge; null for others.</summary>
    private static string Kind(string type)
    {
        var role = Regex.Match(type ?? "", @"Texture2D(?:Array)?_\d+_(.+)$") is { Success: true } m ? m.Groups[1].Value.ToLowerInvariant() : null;
        if (role == null) return null;
        if (role.Contains("albedo")) return "A";
        if (role.Contains("normal")) return "N";
        if (role.Contains("metallic")) return "M";
        if (role.Contains("emissive")) return "E";
        if (role.Contains("mask") || role.Contains("blendedge")) return "B";
        return null;
    }

    /// <summary>The layer a target sampler type names: its trailing number (GSBlendMap_AlbedoMap_1 is layer 1), else 0.</summary>
    private static int TargetLayer(string type) => Regex.Match(type ?? "", @"_(\d+)$") is { Success: true } m ? int.Parse(m.Groups[1].Value) : 0;

    private static int SamplerIndex(string type) => Regex.Match(type ?? "", @"Texture2D(?:Array)?_(\d+)_") is { Success: true } m ? int.Parse(m.Groups[1].Value) : int.MaxValue;

    /// <summary>The source samplers with a texture, by kind and layer (see above).</summary>
    private static Dictionary<MATBIN.Sampler, (string Kind, int Layer)> Layers(IEnumerable<MATBIN.Sampler> samplers)
    {
        var result = new Dictionary<MATBIN.Sampler, (string, int)>();
        var list = samplers.Where(s => !string.IsNullOrEmpty(s.Path) && Kind(s.Type) != null).OrderBy(s => SamplerIndex(s.Type)).ToList();
        static string Container(MATBIN.Sampler s) => Regex.Match(Stem(s.Path), @"^AET\d{3}_\d{3}", RegexOptions.IgnoreCase) is { Success: true } m ? m.Value.ToLowerInvariant() : Stem(s.Path).ToLowerInvariant();

        var albedos = list.Where(s => Kind(s.Type) == "A").ToList();
        for (int i = 0; i < albedos.Count; i++) result[albedos[i]] = ("A", i);
        foreach (var kind in new[] { "N", "M", "E" })
        {
            var left = list.Where(s => Kind(s.Type) == kind).ToList();
            var filled = new bool[albedos.Count];
            for (int i = 0; i < albedos.Count; i++)
            {
                var same = left.FirstOrDefault(s => Container(s) == Container(albedos[i]));
                if (same == null) continue;
                result[same] = (kind, i);
                left.Remove(same);
                filled[i] = true;
            }
            for (int i = 0; i < albedos.Count && left.Count > 0; i++)
            {
                if (filled[i]) continue;
                result[left[0]] = (kind, i);
                left.RemoveAt(0);
            }
            // A material without albedos: in order
            if (albedos.Count == 0)
                for (int i = 0; i < left.Count; i++) result[left[i]] = (kind, i);
        }
        var masks = list.Where(s => Kind(s.Type) == "B").ToList();
        for (int i = 0; i < masks.Count; i++) result[masks[i]] = ("B", i);
        return result;
    }

    private static object Clone(object v) => v is Array a ? a.Clone() : v;

    // ---- textures -----------------------------------------------------------------------------------------------

    /// <summary>
    /// A source texture path as the target writes it (<see cref="ErNrGame.AetTexturePath"/>), an AET texture renamed
    /// into its new container (AET210_013_a -> AET900_000_a). Other textures (SYSTEX, which both games keep in
    /// /other/systex.tpf) keep their name, as a bare file name.
    /// </summary>
    public string TexturePath(string srcPath)
    {
        var stem = Stem(srcPath);
        if (stem.Length == 0) return srcPath ?? "";
        var m = Regex.Match(stem, @"^AET(\d{3})_(\d{3})(.*)$", RegexOptions.IgnoreCase);
        if (!m.Success)
        {
            if (!stem.StartsWith("SYSTEX", StringComparison.OrdinalIgnoreCase)) Note($"texture {Regex.Replace(stem, @"\d", "#")}: not an AET texture; name kept ({TargetGame.Name} may not have it)");
            return $"{stem}.tif";
        }
        var source = $"aet{m.Groups[1].Value}_{m.Groups[2].Value}";
        return TargetGame.AetTexturePath($"{NewContainer(source).ToUpperInvariant()}{m.Groups[3].Value}");
    }

    /// <summary>The new container (aetGGG_NNN) of a source one, allocated on first use and kept by the manifest.</summary>
    private string NewContainer(string source)
    {
        if (Containers.TryGetValue(source, out var job)) return job.Target;
        var key = $"{ErNrGame.Key(SourceGame, TargetGame)}|{source}";
        if (!AetIds.TryGetValue(key, out var id))
        {
            var taken = AetIds.Values.Where(v => v / 1000 == AetGroup).Select(v => v % 1000).ToHashSet();
            if (taken.Count >= 1000)
            {
                AetGroup = NewAetGroup();
                taken.Clear();
                Note("AET group full (1000 containers): continued in the next free group");
            }
            var n = 0;
            while (taken.Contains(n)) n++;
            AetIds[key] = id = AetGroup * 1000 + n;
        }
        var target = $"aet{id / 1000:000}_{id % 1000:000}";
        Containers[source] = new ContainerJob(source, target);
        return target;
    }

    private int NewAetGroup()
    {
        var mine = AetIds.Values.Select(v => v / 1000).ToHashSet();
        return Enumerable.Range(AetGroupFrom, 1000 - AetGroupFrom).Concat(Enumerable.Range(1, AetGroupFrom - 1))
            .First(g => !UsedAetGroups.Contains(g) && !mine.Contains(g) && g != AetGroup);
    }

    /// <summary>
    /// Copies every container job: the source container and its _l twin, textures renamed. Returns the containers
    /// written; a missing source container is noted (its textures then don't exist in the project).
    /// <paramref name="convert"/>, if given, turns each source TPF into the target's platform first (DB_NT's Switch 2
    /// textures); <paramref name="progress"/> gets the share of containers done.
    /// </summary>
    public int WriteTextures(Func<string, byte[]> readSource, Action<string, byte[]> write, CancellationToken cancel,
        Func<TPF, TPF> convert = null, Action<float> progress = null)
    {
        int written = 0, done = 0;
        foreach (var job in Containers.Values)
        {
            cancel.ThrowIfCancellationRequested();
            progress?.Invoke(done++ / (float)Math.Max(1, Containers.Count));
            foreach (var twin in new[] { "", "_l" })
            {
                var bytes = readSource($"/asset/aet/{job.Source[..6]}/{job.Source}{twin}.tpf.dcx");
                if (bytes == null) { if (twin == "") Note($"{SourceGame.Name} AET container missing: its textures are not copied"); continue; }
                var tpf = TPF.Read(bytes);
                if (convert != null) tpf = convert(tpf);
                foreach (var t in tpf.Textures)
                    t.Name = Regex.Replace(t.Name, $"^{Regex.Escape(job.Source)}", job.Target.ToUpperInvariant(), RegexOptions.IgnoreCase);
                write($"/asset/aet/{job.Target[..6]}/{job.Target}{twin}.tpf.dcx", tpf.Write());
                written++;
            }
        }
        return written;
    }

    // ---- allmaterial --------------------------------------------------------------------------------------------

    /// <summary>
    /// The ported MATBINs added to an allmaterial binder (the project's, else the game's); one of the same name (an
    /// earlier run) is replaced. Returns (kept, added, replaced).
    /// </summary>
    public (int Kept, int Added, int Replaced) MergeInto(BND4 allmaterial)
    {
        var before = allmaterial.Files.Count;
        var names = Matbins.Values.Select(m => m.BinderName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var stems = Matbins.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var replaced = allmaterial.Files.RemoveAll(f => names.Contains(f.Name) || stems.Contains(Path.GetFileNameWithoutExtension(f.Name)));
        var flags = allmaterial.Files[0].Flags;
        var compression = allmaterial.Files[0].CompressionType;
        var nextId = allmaterial.Files.Max(f => f.ID) + 1;
        foreach (var m in Matbins.Values.OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase))
            allmaterial.Files.Add(new BinderFile(flags, nextId++, m.BinderName, m.Matbin.Write()) { CompressionType = compression });
        return (before - replaced, Matbins.Count, replaced);
    }
}
