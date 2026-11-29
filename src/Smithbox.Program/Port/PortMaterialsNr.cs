using SoulsFormats;
using StudioCore.Editors.MaterialEditor;
using System.Text.RegularExpressions;

namespace StudioCore.Port;

/// <summary>
/// ER materials and their textures for an NR project (ER to NR Map Port Plan.md P3/P4; decided 2026-11-29: every ER
/// texture is copied under a new AET name, so the port looks as it does in ER, and every material is a ported MATBIN
/// that names them).
/// <list type="bullet">
/// <item>MATBIN: built on NR's MATBIN of the same name (every ER material the surveyed maps use has one, with the same
/// shader and samplers), else on an NR MATBIN of the same shader, else of the nearest NR shader
/// (<see cref="NrShaderFor"/>). It keeps that base's params (NR dropped g_GX_PrimCullNone and added shader defaults),
/// with ER's values where the name and type match, and ER's samplers with the texture paths renamed. NR writes bare
/// file names (ShaderPath "M[AMSN_V].spx", SourcePath "x.matxml", sampler "AET250_805_a.tif"); Key = the
/// MaterialKeys hash of SourcePath, as in ER. Named "{ER name}_er" so it never replaces one of NR's own.</item>
/// <item>Textures: each ER AET container (and its _l twin, whose textures are the same names + "_l") is copied byte for
/// byte, renamed into an AET group neither the game nor the project uses (<see cref="AetGroupFrom"/> up), one new
/// container per ER container, kept across runs by the manifest. Both games use the same TPF header and formats.</item>
/// </list>
/// Depends only on SoulsFormats and MaterialKeys, so the offline test (Claude/Tools/ErNrPortSurvey) links this file.
/// </summary>
public sealed class ErToNrMaterials
{
    /// <summary>The first AET group tried for new containers. NR's highest groups in use are 830 and 990.</summary>
    public const int AetGroupFrom = 900;

    /// <summary>NR's allmaterial entry root.</summary>
    public const string NrMatbinRoot = @"W:\CL\data\Target\INTERROOT_win64\material\matbin\";

    /// <summary>Every MATBIN binder of ER and NR, in lookup order (ER also has _dlc02; speedtree holds tree materials).</summary>
    public static readonly string[] MatbinBinders = ["/material/allmaterial.matbinbnd.dcx", "/material/allmaterial_dlc01.matbinbnd.dcx",
        "/material/allmaterial_dlc02.matbinbnd.dcx", "/material/speedtree.matbinbnd.dcx"];

    public sealed record PortedMatbin(string Name, string BinderName, MATBIN Matbin, string Shader);

    /// <summary>An ER AET container and the NR one it is copied to (base names, e.g. aet210_013 -> aet900_000).</summary>
    public sealed record ContainerJob(string Source, string Target);

    private readonly IReadOnlyDictionary<string, MATBIN> Er;
    private readonly IReadOnlyDictionary<string, MATBIN> Nr;
    private readonly Dictionary<string, List<MATBIN>> NrByShader = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<int> UsedAetGroups;

    /// <summary>
    /// The manifest's AET containers ("ernr|{ER base name}" -> group * 1000 + id; <see cref="PortManifest.AetIds"/>),
    /// updated as containers are allocated.
    /// </summary>
    private readonly Dictionary<string, int> AetIds;

    /// <summary>The group being filled; the caller stores it back in <see cref="PortManifest.AetGroup"/>.</summary>
    public int AetGroup { get; private set; }

    /// <summary>Ported MATBINs by name.</summary>
    public Dictionary<string, PortedMatbin> Matbins { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The ER AET containers to copy, by ER base name.</summary>
    public SortedDictionary<string, ContainerJob> Containers { get; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, int> Notes { get; } = new();

    /// <param name="er">ER's MATBINs by name (every binder: <see cref="ReadAll"/>).</param>
    /// <param name="nr">NR's MATBINs by name.</param>
    /// <param name="outputPaths">The output project's paths (game and project), for the AET groups already used.</param>
    /// <param name="aetIds">The manifest's container ids (kept across runs); <paramref name="aetGroup"/> its group, -1 for none.</param>
    public ErToNrMaterials(IReadOnlyDictionary<string, MATBIN> er, IReadOnlyDictionary<string, MATBIN> nr, IEnumerable<string> outputPaths,
        Dictionary<string, int> aetIds, int aetGroup)
    {
        Er = er;
        Nr = nr;
        AetIds = aetIds;
        AetGroup = aetGroup;
        foreach (var m in nr.Values)
        {
            var s = Stem(m.ShaderPath);
            if (!NrByShader.TryGetValue(s, out var list)) NrByShader[s] = list = new();
            list.Add(m);
        }
        UsedAetGroups = outputPaths.Select(p => Regex.Match(p, @"^/asset/aet/aet(\d{3})/", RegexOptions.IgnoreCase))
            .Where(m => m.Success).Select(m => int.Parse(m.Groups[1].Value)).ToHashSet();
        if (AetGroup < 0) AetGroup = NewAetGroup();
    }

    /// <summary>Every MATBIN of a game's binders by name, the first binder listed winning.</summary>
    public static Dictionary<string, MATBIN> ReadAll(Func<string, byte[]> read)
    {
        var result = new Dictionary<string, MATBIN>(StringComparer.OrdinalIgnoreCase);
        foreach (var path in MatbinBinders)
        {
            var bytes = read(path);
            if (bytes == null) continue;
            foreach (var f in BND4.Read(bytes).Files.Where(f => f.Name.EndsWith(".matbin", StringComparison.OrdinalIgnoreCase)))
                if (!result.ContainsKey(Path.GetFileNameWithoutExtension(f.Name)))
                    result[Path.GetFileNameWithoutExtension(f.Name)] = MATBIN.Read(f.Bytes);
        }
        return result;
    }

    private void Note(string text) => Notes[text] = Notes.GetValueOrDefault(text) + 1;

    public static string Stem(string path) => string.IsNullOrEmpty(path) ? "" : Path.GetFileNameWithoutExtension(path.Replace('\\', '/'));

    // ---- MATBINs ------------------------------------------------------------------------------------------------

    /// <summary>
    /// The ported MATBIN for an ER FLVER material's MTD path, made on first use. Returns its MTD for the NR FLVER (bare
    /// "{name}.matxml"), or null when ER has no MATBIN of that name (the material is left as it is).
    /// </summary>
    public string Port(string erMtd)
    {
        var erName = Stem(erMtd);
        var name = $"{erName}_er";
        if (Matbins.ContainsKey(name)) return $"{name}.matxml";
        if (!Er.TryGetValue(erName, out var er)) { Note($"material {erName}: no ER MATBIN of that name; left as it is"); return null; }

        var erShader = Stem(er.ShaderPath);
        var shader = NrShaderFor(erShader);
        // NR's MATBIN of the same name, else the one of the shader whose sampler types match ER's best (a blend
        // shader's MATBINs differ in how many layers they fill)
        var erTypes = er.Samplers.Select(s => s.Type).ToHashSet(StringComparer.Ordinal);
        var baseMb = Nr.TryGetValue(erName, out var same) && Stem(same.ShaderPath).Equals(shader, StringComparison.OrdinalIgnoreCase) ? same
            : NrByShader.TryGetValue(shader, out var list)
                ? list.OrderByDescending(m => m.Samplers.Count(s => erTypes.Contains(s.Type))).ThenBy(m => Math.Abs(m.Samplers.Count - er.Samplers.Count)).First()
                : null;
        if (baseMb == null) { Note($"material {erName}: no NR MATBIN to build on; left as it is"); return null; }
        if (!shader.Equals(erShader, StringComparison.OrdinalIgnoreCase)) Note($"ER shader {erShader} not in NR: {shader} used");
        else if (same == null) Note("material not in NR: built on an NR MATBIN of its shader");

        var mb = new MATBIN { ShaderPath = $"{shader}.spx", SourcePath = $"{name}.matxml" };
        var erParams = er.Params.ToDictionary(p => p.Name, StringComparer.Ordinal);
        foreach (var p in baseMb.Params)
        {
            var copy = new MATBIN.Param { Name = p.Name, Type = p.Type };
            copy.Value = erParams.TryGetValue(p.Name, out var ep) && ep.Type == p.Type ? Clone(ep.Value) : Clone(p.Value);
            mb.Params.Add(copy);
        }

        var used = new HashSet<MATBIN.Sampler>();
        foreach (var s in baseMb.Samplers)
        {
            var from = er.Samplers.FirstOrDefault(x => x.Type == s.Type && !used.Contains(x))
                ?? er.Samplers.FirstOrDefault(x => !used.Contains(x) && Role(x.Type) == Role(s.Type) && Role(s.Type) != null);
            var sampler = new MATBIN.Sampler { Type = s.Type, Unk14 = s.Unk14, Path = s.Path };
            if (from != null)
            {
                used.Add(from);
                sampler.Path = TexturePath(from.Path);
                sampler.Unk14 = from.Unk14;
            }
            else if (!string.IsNullOrEmpty(s.Path)) Note($"sampler {Role(s.Type) ?? s.Type} with no ER texture: NR's {Stem(s.Path)} kept");
            mb.Samplers.Add(sampler);
        }
        foreach (var x in er.Samplers.Where(x => !used.Contains(x) && !string.IsNullOrEmpty(x.Path)))
            Note($"ER sampler {Role(x.Type) ?? x.Type} with no NR sampler: dropped");

        MaterialKeys.Apply(mb);
        foreach (var p in mb.Params) MaterialKeys.Apply(p);
        foreach (var s in mb.Samplers) MaterialKeys.Apply(s);

        // The entry folder ER files it under (Map_m10_00, Map_Preset, Parts...), NR's root
        var folder = Regex.Match(er.SourcePath ?? "", @"\\mtd\\([^\\]+)\\", RegexOptions.IgnoreCase) is { Success: true } f ? f.Groups[1].Value : "Map_Port";
        Matbins[name] = new PortedMatbin(name, $@"{NrMatbinRoot}{folder}\matxml\{name}.matbin", mb, shader);
        return $"{name}.matxml";
    }

    /// <summary>The NR shader of a ported MTD (for <see cref="ErToNrFlver"/>), or null.</summary>
    public string ShaderOf(string mtd) => Matbins.TryGetValue(Stem(mtd), out var m) ? m.Shader : null;

    /// <summary>
    /// An NR shader for an ER one: the same name if NR has it, else the name with its last [tag] or _suffix taken off
    /// until NR has it (M[AMSN_V][Mb3][Snow_VtxMask] -> M[AMSN_V][Mb3]; M[AMSN_V]_MeshDecalBlend -> M[AMSN_V]),
    /// else M[AMSN_V] (map) or C[AMSN] (character).
    /// </summary>
    public string NrShaderFor(string erShader)
    {
        // SpeedTree shaders are generated variants (SpeedTree_50f1f_w36369a7) with their own vertex layout: one NR lacks
        // takes NR's SpeedTree shader with the longest common name prefix, never a map shader
        if (erShader.StartsWith("SpeedTree", StringComparison.OrdinalIgnoreCase) && !NrByShader.ContainsKey(erShader))
        {
            var tree = NrByShader.Keys.Where(k => k.StartsWith("SpeedTree", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(k => CommonPrefix(k, erShader)).ThenBy(k => k, StringComparer.OrdinalIgnoreCase).FirstOrDefault();
            if (tree != null) return tree;
        }

        var s = erShader;
        while (s.Length > 0 && !NrByShader.ContainsKey(s))
        {
            if (s.EndsWith(']')) { var i = s.LastIndexOf('['); s = i > 0 ? s[..i] : ""; }
            else { var i = s.LastIndexOf('_'); s = i > 0 ? s[..i] : ""; }
        }
        // NR's own shader of that name (SpeedTree and the older GXFlver shaders have no [tags]); a shortened name only
        // while it keeps a [tag], so "M" alone never matches
        if (s.Length > 0 && (s.Equals(erShader, StringComparison.OrdinalIgnoreCase) || s.Contains('['))) return s;
        return erShader.StartsWith('C') && NrByShader.ContainsKey("C[AMSN]") ? "C[AMSN]" : "M[AMSN_V]";
    }

    private static int CommonPrefix(string a, string b)
    {
        var n = 0;
        while (n < a.Length && n < b.Length && char.ToLowerInvariant(a[n]) == char.ToLowerInvariant(b[n])) n++;
        return n;
    }

    /// <summary>A sampler type's role: AlbedoMap_0, NormalMap_1... (the part after "snp_Texture2D_N_"), or null.</summary>
    private static string Role(string type) => Regex.Match(type ?? "", @"Texture2D_\d+_(.+)$") is { Success: true } m ? m.Groups[1].Value : null;

    private static object Clone(object v) => v is Array a ? a.Clone() : v;

    // ---- textures -----------------------------------------------------------------------------------------------

    /// <summary>
    /// An ER texture path as NR writes it (bare file name), an AET texture renamed into its new container
    /// (AET210_013_a -> AET900_000_a). Other textures (SYSTEX, which both games keep in /other/systex.tpf) keep their name.
    /// </summary>
    public string TexturePath(string erPath)
    {
        var stem = Stem(erPath);
        if (stem.Length == 0) return erPath ?? "";
        var m = Regex.Match(stem, @"^AET(\d{3})_(\d{3})(.*)$", RegexOptions.IgnoreCase);
        if (!m.Success)
        {
            if (!stem.StartsWith("SYSTEX", StringComparison.OrdinalIgnoreCase)) Note($"texture {Regex.Replace(stem, @"\d", "#")}: not an AET texture; name kept (NR may not have it)");
            return $"{stem}.tif";
        }
        var source = $"aet{m.Groups[1].Value}_{m.Groups[2].Value}";
        return $"{NewContainer(source).ToUpperInvariant()}{m.Groups[3].Value}.tif";
    }

    /// <summary>The new container (aetGGG_NNN) of an ER one, allocated on first use and kept by the manifest.</summary>
    private string NewContainer(string source)
    {
        if (Containers.TryGetValue(source, out var job)) return job.Target;
        var key = $"ernr|{source}";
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
    /// Copies every container job: the ER container and its _l twin, textures renamed. Returns the containers written;
    /// a missing ER container is noted (its textures then don't exist in the project).
    /// </summary>
    public int WriteTextures(Func<string, byte[]> readEr, Action<string, byte[]> write, CancellationToken cancel)
    {
        int written = 0;
        foreach (var job in Containers.Values)
        {
            cancel.ThrowIfCancellationRequested();
            foreach (var twin in new[] { "", "_l" })
            {
                var bytes = readEr($"/asset/aet/{job.Source[..6]}/{job.Source}{twin}.tpf.dcx");
                if (bytes == null) { if (twin == "") Note("ER AET container missing: its textures are not copied"); continue; }
                var tpf = TPF.Read(bytes);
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
