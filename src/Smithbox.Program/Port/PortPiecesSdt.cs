using SoulsFormats;
using StudioCore.Editors.MaterialEditor;
using System.Numerics;
using System.Text.RegularExpressions;

namespace StudioCore.Port;

/// <summary>
/// Sekiro map pieces into ER map pieces (SDT to ER Map Port Plan.md §1-2). Sekiro's FLVERs are already ER's version
/// (0x2001A, skeleton set, ER-style mesh boxes, COLOR1 = (1, 0, 0, a) as ER keeps it), so only the materials change:
/// each SDT material (an MTD of a SAT graph shader) becomes a MATBIN from an ER shader's template, chosen by the rules
/// of Assets/Game Port/SDT_ER/Materials.json on the SDT shader name; its textures are taken by sampler role (albedo,
/// normal, metallic, emissive, blend mask) or by the rule's Texture2D slots, and copied byte for byte into AET
/// containers. The FLVER takes the donors' GX lists, texture slots and layouts, its vertices rebuilt for them. Graph
/// parameters (M_Multiple__snp_0_float_19...) have no ER counterpart and are left out. The texture binders, AET names,
/// MATBINs and texture jobs are <see cref="PortPieces"/>'s, which reads the same /mtd and /map/mAA folders in both games.
/// </summary>
public sealed class PortPiecesSdt
{
    private readonly PortConfig Config;
    private readonly PortPieces Shared;
    private readonly PortManifest Manifest;
    private readonly PortLog Log;
    private readonly string TargetShort;

    public Dictionary<string, int> RuleCounts { get; } = new();
    public Dictionary<string, int> Notes { get; } = new();

    /// <summary>A ported material: its MATBIN, ER shader, and whether its meshes are left out.</summary>
    public sealed class PortedMaterial
    {
        public string Mtd;
        public string Shader;
        public MATBIN Matbin;
        public bool Drop;
        /// <summary>The graph's color_6 (rgb times its intensity) when the painted tint goes into COLOR0, else null.</summary>
        public Vector3? Tint;
        /// <summary>A linear tint's strength (M[MultipleGround]), else null (M[Multiple]'s form, with <see cref="Tint"/>).</summary>
        public float? TintStrength;
        /// <summary>The up-facing layer's direction when its weight is baked into TEXCOORD1.x, else null.</summary>
        public Vector3? Up;
        /// <summary>The weights go into ER's [Mb3] hard blend (<see cref="PortRule.HardBlend"/>).</summary>
        public bool Hard;
    }

    /// <summary>ER [Mb3]'s t for a Sekiro weight v: its layer starts at t = 0.3214 + 0.5 mask (PortRule.HardBlend).</summary>
    private static float HardT(float v) => 0.3214f + 0.5f * Math.Clamp(v, 0, 1);

    /// <summary>
    /// An SDT sampler: its type, the graph's Texture2D number (-1 for the legacy GX shaders' g_DiffuseTexture...), its
    /// role (A albedo, N normal, M metallic, E emissive, B blend mask, X other: masks, ripples), layer, texture and tiling.
    /// </summary>
    private sealed record Sampler(string Type, int Number, string Role, int Layer, string Texture, Vector2 Scale);

    public PortPiecesSdt(PortConfig config, PortPieces shared, PortManifest manifest, PortLog log, string targetMap)
    {
        Config = config;
        Shared = shared;
        Manifest = manifest;
        Log = log;
        TargetShort = targetMap[..6];
    }

    private void Note(string text) => Notes[text] = Notes.GetValueOrDefault(text) + 1;

    /// <summary>
    /// Converts one SDT map piece FLVER in place into an ER one named newStem: materials, GX lists, layouts. Meshes of
    /// a dropped material are removed. Returns the materials, by the FLVER's material index.
    /// </summary>
    public List<PortedMaterial> Convert(FLVER2 flver, string stem, string newStem)
    {
        var ported = flver.Materials.Select(ConvertMaterial).ToList();

        var dropped = flver.Meshes.RemoveAll(m => ported[m.MaterialIndex].Drop);
        if (dropped > 0) Note("mesh left out (fog, cloud or sky material)");

        // ER header and skeleton, the donors' GX lists, materials pointing at the new MATBINs
        Config.Model.Apply(flver);
        if (flver.Nodes.Count > 0)
            flver.Nodes[0].Name = flver.Nodes[0].Name.Replace(stem, newStem, StringComparison.OrdinalIgnoreCase);

        flver.GXLists = new List<FLVER2.GXList>();
        var gxIndex = new Dictionary<string, int>();
        for (int i = 0; i < flver.Materials.Count; i++)
        {
            var pm = ported[i];
            var donor = Donor(pm.Shader);
            if (!gxIndex.TryGetValue(pm.Shader, out var gx))
            {
                gxIndex[pm.Shader] = gx = flver.GXLists.Count;
                flver.GXLists.Add(donor.Gx.ToList());
            }
            flver.Materials[i] = new FLVER2.Material
            {
                Name = flver.Materials[i].Name,
                MTD = pm.Matbin?.SourcePath ?? flver.Materials[i].MTD,
                GXIndex = gx,
                Index = i,
                Textures = donor.Textures.Select(t => t.ToTexture()).ToList()
            };
        }

        // The donors' layouts, the vertices rebuilt for them
        var layouts = new List<FLVER2.BufferLayout>();
        var layoutIndex = new Dictionary<string, int>();
        foreach (var mesh in flver.Meshes)
        {
            var donor = Donor(ported[mesh.MaterialIndex].Shader);
            var key = string.Join(" ", donor.Layout.Select(m => $"{m.Semantic}{m.Index}:{m.Type}"));
            if (!layoutIndex.TryGetValue(key, out var li))
            {
                layoutIndex[key] = li = layouts.Count;
                var layout = new FLVER2.BufferLayout();
                layout.AddRange(donor.Layout.Select(m => m.ToMember()));
                layouts.Add(layout);
            }

            var src = mesh.VertexBuffers.SelectMany(vb => flver.BufferLayouts[vb.LayoutIndex]).ToList();
            var tint = ported[mesh.MaterialIndex].Tint;
            var strength = ported[mesh.MaterialIndex].TintStrength;
            if (tint != null && !layouts[li].Any(m => m.Semantic == FLVER.LayoutSemantic.VertexColor && m.Index == 0)) tint = null;
            var up = ported[mesh.MaterialIndex].Up;
            var hard = ported[mesh.MaterialIndex].Hard;
            foreach (var v in mesh.Vertices) Remap(v, src, layouts[li], tint, strength, up, hard);
            mesh.VertexBuffers = [new FLVER2.VertexBuffer(li)];
        }
        flver.BufferLayouts = layouts;

        return ported;
    }

    private DonorTemplate Donor(string shader) =>
        (Config.Shaders.TryGetValue(shader, out var t) ? t.Donor : null) ?? Config.Shaders[Config.DefaultShader].Donor;

    // ---- materials ----------------------------------------------------------------------------------------------

    private PortedMaterial ConvertMaterial(FLVER2.Material mat)
    {
        var mtdName = PortPieces.Leaf(mat.MTD);
        Shared.SourceMtds.TryGetValue(mtdName, out var mtd);
        var sdtShader = mtd == null ? "" : PortPieces.Leaf(mtd.ShaderPath);
        if (mtd == null) Note($"MTD not found in the SDT allmaterial: {mtdName} (default shader)");

        var samplers = Samplers(mat, mtd);
        var hasMetal = samplers.Any(s => s.Role == "M" && s.Texture.Length > 0);

        // The rule: on the SDT shader name, with the MTD name's tokens and what the material has
        var tail = mtdName[(mtdName.LastIndexOf(']') + 1)..];
        var tokens = tail.Split('_', StringSplitOptions.RemoveEmptyEntries).Select(t => t.ToLowerInvariant()).ToHashSet();
        if (mtd?.Params.FirstOrDefault(p => p.Name == "g_AlphaRef")?.Value is int[] alphaRef && alphaRef.Length > 0 && alphaRef[0] > 0)
            tokens.Add("alpharef");
        if (hasMetal) tokens.Add("metallicmap");
        // The SAT graph's static switch (which of its layers the shader permutation has) and the filled Texture2Ds
        if (mtd?.Params.FirstOrDefault(p => p.Name == "GXFT_SATStaticSwitch")?.Value is int sw) tokens.Add($"sw{sw}");
        foreach (var s in samplers.Where(s => s.Number >= 0 && s.Texture.Length > 0)) tokens.Add($"t{s.Number}");
        var name = new MtdName(mtdName, sdtShader, 0, tokens);

        // Graph params are named {graph}snp_0_{name}: "M_Multiple__snp_0_float3_0"
        var graphType = samplers.Select(s => s.Type).FirstOrDefault(t => t?.Contains("snp_Texture2D") == true);
        var graph = graphType == null ? "" : graphType[..graphType.IndexOf("snp_Texture2D", StringComparison.Ordinal)];
        object GraphParam(string n) => mtd?.Params.FirstOrDefault(p => p.Name == $"{graph}snp_0_{n}")?.Value;

        var rule = Config.Rules.FirstOrDefault(r => r.Matches(name, hasMetal));
        var ruleId = rule?.Id ?? "(default)";
        RuleCounts[ruleId] = RuleCounts.GetValueOrDefault(ruleId) + 1;
        if (rule?.Status is "open" or "handcheck") Note($"{rule.Status}: {rule.Id} ({rule.Note})");

        var shader = rule?.Shader ?? Config.DefaultShader;
        if (!Config.Shaders.TryGetValue(shader, out var tpl)) { shader = Config.DefaultShader; tpl = Config.Shaders[shader]; }
        var pm = new PortedMaterial { Mtd = mtdName, Shader = shader };
        if (rule?.Drop == true)
        {
            pm.Drop = true;
            return pm;
        }
        pm.Hard = rule?.HardBlend == true;
        if (rule?.UpVector != null)
        {
            if (GraphParam(rule.UpVector) is float[] up && up.Length >= 3) pm.Up = new Vector3(up[0], up[1], up[2]);
            else Note($"up-facing layer without its direction {rule.UpVector}: weight left as it is");
        }
        if (rule?.Tint == true && rule.TintStrength != null)
        {
            pm.Tint = Vector3.One;
            pm.TintStrength = GraphParam(rule.TintStrength) is float s ? s : 1;
        }
        else if (rule?.Tint == true && GraphParam("color_6") is float[] c6 && c6.Length >= 3)
        {
            var intensity = mtd?.Params.FirstOrDefault(p => p.Name == $"{graph}snp_0_color_6-Intensity")?.Value is float f ? f : 1;
            pm.Tint = new Vector3(c6[0], c6[1], c6[2]) * intensity;
        }

        var mb = new MATBIN { ShaderPath = tpl.ShaderPath };
        foreach (var p in tpl.Params) mb.Params.Add(p.ToParam());
        foreach (var c in rule?.KeepTemplateParams == true ? Enumerable.Empty<string>() : Config.CopiedParams)
        {
            var dst = mb.Params.FirstOrDefault(p => p.Name == c);
            var src = mtd?.Params.FirstOrDefault(p => p.Name == c);
            if (dst != null && src != null) dst.Value = CopyInto(dst.Value, src.Value);
        }

        // Samplers: the rule's slot, else the role's filled samplers by layer and in order
        var used = new HashSet<Sampler>();
        foreach (var s in tpl.Samplers)
        {
            var sampler = new MATBIN.Sampler { Type = s.Type, Unk14 = new Vector2(s.Unk14[0], s.Unk14[1]) };

            // The blend mask: one channel mix of the rule's Texture2D, as the graph's selector picks it
            if (s.Role == "B" && s.Rank == 0 && rule?.MaskSlot is int maskSlot)
            {
                var mask = samplers.FirstOrDefault(x => x.Number == maskSlot && x.Texture.Length > 0);
                var weights = GraphParam(rule.MaskWeights ?? "") as float[];
                if (mask != null && weights is { Length: >= 3 } && Config.Suffixes.TryGetValue("B", out var maskSuffix))
                {
                    used.Add(mask);
                    var w = weights.Take(3).ToArray();
                    // A hard blend's mask holds where Sekiro's blend starts, for its k = the product of the params
                    var curve = 0f;
                    if (rule.HardBlend && rule.MaskSharpness is { Count: > 0 })
                    {
                        curve = 1;
                        foreach (var p in rule.MaskSharpness) curve *= GraphParam(p) is float f ? f : 1;
                        if (curve <= 0) curve = 1e-3f;
                    }
                    static string F(float x) => x.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
                    var aet = Shared.Aet($"{PortPieces.TextureBase(mask.Texture)}|{string.Join(",", w.Select(F))}" + (curve > 0 ? $"|k{F(curve)}" : ""), maskSuffix);
                    Shared.Jobs.TryAdd(aet, new TextureJob { Aet = aet, Kind = TextureJobKind.Channel, Source = mask.Texture, Weights = w, Curve = curve });
                    sampler.Path = $@"N:\GR\data\Asset\Environment\texture\{aet[..6]}\{aet}.tif";
                    if (mask.Scale != Vector2.One && mask.Scale != Vector2.Zero) sampler.Unk14 = mask.Scale;
                    if (w.All(x => x == 0)) Note("blend mask selector is 0, 0, 0: the mask is black");
                }
                else
                {
                    sampler.Path = s.FallbackPath;
                    Note($"blend mask (Texture2D {maskSlot}) empty or without its selector {rule.MaskWeights}: {shader} default mask");
                }
                mb.Samplers.Add(sampler);
                continue;
            }

            Sampler hit = null;
            if (rule?.Slots != null && rule.Slots.TryGetValue($"{s.Role}{s.Rank}", out var slot))
                // A slot may name a sampler another ER sampler took (Sekiro's up-facing layer has no normal of its
                // own: its ER layer normal is the base's)
                hit = samplers.FirstOrDefault(x => x.Number == slot && x.Texture.Length > 0);
            hit ??= samplers.Where(x => x.Role == s.Role && x.Texture.Length > 0 && !used.Contains(x))
                .OrderBy(x => x.Layer).Skip(s.Role == "B" ? s.Rank : 0).FirstOrDefault();

            if (hit != null && Config.Suffixes.TryGetValue(s.Role, out var suffix))
            {
                used.Add(hit);
                var aet = Shared.Aet(PortPieces.TextureBase(hit.Texture), suffix);
                if (Shared.Jobs.TryGetValue(aet, out var prior) && !string.Equals(prior.Source, hit.Texture, StringComparison.OrdinalIgnoreCase))
                    Log.Warn($"{aet}: wanted for {hit.Texture}, already {prior.Source}");
                Shared.Jobs.TryAdd(aet, new TextureJob { Aet = aet, Kind = TextureJobKind.Copy, Source = hit.Texture });
                sampler.Path = $@"N:\GR\data\Asset\Environment\texture\{aet[..6]}\{aet}.tif";
                if (hit.Scale != Vector2.One && hit.Scale != Vector2.Zero) sampler.Unk14 = hit.Scale;
            }
            else
            {
                sampler.Path = s.FallbackPath;
                Note($"ER sampler with no SDT texture ({shader}): {s.Role}{s.Rank}");
            }
            mb.Samplers.Add(sampler);
        }
        foreach (var s in samplers.Where(s => s.Texture.Length > 0 && !used.Contains(s)))
            Note($"SDT texture with no ER sampler dropped ({sdtShader}): {(s.Role == "X" ? Regex.Replace(s.Type, @"^.*_Texture2D_\d+_", "") : s.Role)}");

        // One MATBIN per distinct result, its name kept across runs; "_sdt_" keeps them apart from the DS3 port's
        // "_port_" MATBINs, which share the target's allmaterial
        var identity = TargetShort + "|" + mb.ShaderPath + "|" + string.Join("|", mb.Params.Select(p => ParamTemplate.Format(p.Value)))
            + "|" + string.Join("|", mb.Samplers.Select(s => $"{s.Path}@{s.Unk14.X},{s.Unk14.Y}"));
        if (!Manifest.Matbins.TryGetValue(identity, out var matbinName))
        {
            var taken = Manifest.Matbins.Values.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var n = 1;
            while (taken.Contains($"{TargetShort}_sdt_{n:000}")) n++;
            matbinName = $"{TargetShort}_sdt_{n:000}";
            Manifest.Matbins[identity] = matbinName;
        }

        if (Shared.Matbins.TryGetValue(matbinName, out var existing))
            pm.Matbin = existing.Matbin;
        else
        {
            mb.SourcePath = $@"N:\GR\data\Material\mtd\Map_{TargetShort}\matxml\{matbinName}.matxml";
            MaterialKeys.Apply(mb);
            foreach (var p in mb.Params) MaterialKeys.Apply(p);
            foreach (var s in mb.Samplers) MaterialKeys.Apply(s);
            pm.Matbin = mb;

            var binderName = Regex.Replace(tpl.BinderName, @"Map_m\d\d_\d\d", $"Map_{TargetShort}");
            binderName = Regex.Replace(binderName, @"\\matbin_DLC\d\d\\", @"\matbin\", RegexOptions.IgnoreCase);
            binderName = binderName[..(binderName.LastIndexOf('\\') + 1)] + matbinName + ".matbin";
            Shared.Matbins[matbinName] = new PortPieces.PortedMatbin(matbinName, binderName, mb, shader);
        }
        return pm;
    }

    /// <summary>
    /// A material's samplers: the FLVER's, each with its texture (the FLVER's path, else the MTD's: Sekiro's per-map
    /// MTDs carry the textures of their own materials) and tiling, then any the MTD has and the FLVER doesn't.
    /// </summary>
    private static List<Sampler> Samplers(FLVER2.Material mat, MTD mtd)
    {
        var result = new List<Sampler>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var t in mat.Textures)
        {
            var fromMtd = mtd?.Textures.FirstOrDefault(x => x.Type == t.ParamName);
            var path = !string.IsNullOrEmpty(t.Path) ? t.Path : fromMtd?.Path ?? "";
            result.Add(Parse(t.ParamName, path, t.TilingScale));
            seen.Add(t.ParamName);
        }
        foreach (var t in mtd?.Textures.Where(x => !seen.Contains(x.Type)) ?? [])
        {
            var scale = t.UnkFloats is { Count: >= 2 } f ? new Vector2(f[0], f[1]) : Vector2.One;
            result.Add(Parse(t.Type, t.Path ?? "", scale));
        }
        return result;
    }

    /// <summary>
    /// "M_Multiple__snp_Texture2D_8_AlbedoMap_0": Texture2D 8, albedo, layer 0. "WallTest_dobei_ver1_snp_Texture2D_11_AlbedoMap_1":
    /// layer 1. The legacy GX shaders' g_DiffuseTexture / g_BumpmapTexture go by <see cref="PortRoles"/> (their specular
    /// colour has no ER counterpart without a conversion, so it is dropped).
    /// </summary>
    private static Sampler Parse(string type, string path, Vector2 scale)
    {
        var texture = PortPieces.Leaf(path);
        // An exporter placeholder, not a texture (Sekiro has no "3dsMax"): an empty slot
        if (texture.Equals("3dsMax", StringComparison.OrdinalIgnoreCase)) texture = "";
        // The role name may hold digits (Mask3Map, Emissive1): matched lazily, its trailing digits dropped for the role
        var m = Regex.Match(type ?? "", @"_Texture2D_(\d+)_([A-Za-z0-9]+?)(?:_(\d+))?$");
        if (!m.Success)
        {
            var legacy = PortRoles.Role(type ?? "");
            return new Sampler(type, -1, legacy is "A" or "N" or "M" or "E" ? legacy : "X", PortRoles.Layer(type ?? ""), texture, scale);
        }
        var role = Regex.Replace(m.Groups[2].Value, @"\d+$", "").ToLowerInvariant() switch
        {
            "albedomap" => "A",
            "normalmap" => "N",
            "metallicmap" => "M",
            "emissive" or "emissivemap" => "E",
            "blendmask" => "B",
            _ => "X"
        };
        var layer = m.Groups[3].Success ? int.Parse(m.Groups[3].Value) : 0;
        return new Sampler(type, int.Parse(m.Groups[1].Value), role, layer, texture, scale);
    }

    /// <summary>An SDT MTD value written into an ER param: the SDT values fill the first elements, the rest keep the template's.</summary>
    private static object CopyInto(object current, object sdt)
    {
        var src = sdt switch
        {
            bool b => [b ? 1f : 0f],
            int i => [i],
            float f => [f],
            int[] a => a.Select(x => (float)x).ToArray(),
            float[] a => a,
            _ => Array.Empty<float>()
        };
        if (src.Length == 0) return current;
        return current switch
        {
            bool => src[0] != 0,
            int => (int)src[0],
            float => src[0],
            int[] a => a.Select((x, i) => i < src.Length ? (int)src[i] : x).ToArray(),
            float[] a => a.Select((x, i) => i < src.Length ? src[i] : x).ToArray(),
            _ => current
        };
    }

    // ---- vertices -----------------------------------------------------------------------------------------------

    private static int Entries(FLVER.LayoutType t) => t is FLVER.LayoutType.Float4 or FLVER.LayoutType.UByte4Norm or FLVER.LayoutType.Short4 or FLVER.LayoutType.Half4 ? 2 : 1;

    /// <summary>
    /// Rebuilds a vertex's UV, colour and tangent lists for the ER layout. Sekiro's UVs are in ER's encodings already
    /// (Short2 / Short4 real UVs, UByte4Norm byte UVs): byte-normalised ER members take the SDT byte UVs in order, the
    /// others the SDT real UVs in order (so M[Multiple]'s Short4 UV0 gives its first pair, and the trees' Half4 pivot
    /// data is dropped when the donor has no member for it). Colours keep their index (COLOR1 is (1, 0, 0, a) in both
    /// games); a colour the donor has and SDT doesn't is white, or ER's no-occlusion COLOR1. Tangents in order.
    /// </summary>
    private static void Remap(FLVER.Vertex v, List<FLVER.LayoutMember> src, FLVER2.BufferLayout dst, Vector3? tint, float? tintStrength, Vector3? up, bool hard)
    {
        var real = new List<Vector3>();
        var bytes = new List<Vector3>();
        var byIndex = new Dictionary<(int Index, int Half), Vector3>();
        var colors = new Dictionary<int, FLVER.VertexColor>();
        int uv = 0, color = 0;
        foreach (var m in src)
        {
            if (m.Semantic == FLVER.LayoutSemantic.UV)
                for (int k = 0; k < Entries(m.Type); k++)
                {
                    var e = v.UVs[uv++];
                    byIndex[(m.Index, k)] = e;
                    if (m.Type == FLVER.LayoutType.UByte4Norm) bytes.Add(e);
                    else real.Add(e);
                }
            else if (m.Semantic == FLVER.LayoutSemantic.VertexColor)
                colors[m.Index] = v.Colors[color++];
        }

        var uvs = new List<Vector3>();
        var cols = new List<FLVER.VertexColor>();
        var tans = new List<Vector4>();
        int ri = 0, bi = 0, ti = 0;
        foreach (var m in dst)
        {
            if (m.Semantic == FLVER.LayoutSemantic.UV)
                for (int k = 0; k < Entries(m.Type); k++)
                {
                    var isByte = m.Type == FLVER.LayoutType.UByte4Norm;
                    var from = isByte ? bytes : real;
                    ref var i = ref (isByte ? ref bi : ref ri);
                    var e = i < from.Count ? from[i++] : Vector3.Zero;
                    // ER's blend weights. The up-facing layer's: sat(dot(up, normal)) × TEXCOORD5.y. Mb2: it is
                    // TEXCOORD1.x. Mb3 (hard): TEXCOORD1.x the paint layer's, .y the up-facing one's (0: none), as t
                    if (isByte && m.Index == 1 && k == 0)
                    {
                        float? upWeight = up is { } u && byIndex.TryGetValue((5, 0), out var t5) ? Math.Clamp(Vector3.Dot(u, v.Normal), 0, 1) * t5.Y : null;
                        if (hard)
                            e = new Vector3(HardT(byIndex.TryGetValue((1, 0), out var t1x) ? t1x.X : 0), upWeight is float uw ? HardT(uw) : 0, e.Z);
                        else if (upWeight is float uw2)
                            e = new Vector3(uw2, e.Y, e.Z);
                    }
                    uvs.Add(e);
                }
            else if (m.Semantic == FLVER.LayoutSemantic.VertexColor)
            {
                if (colors.TryGetValue(m.Index, out var c)) cols.Add(c);
                else if (m.Index == 0 && tint is { } t6 && byIndex.TryGetValue((3, 0), out var t0) && byIndex.TryGetValue((3, 1), out var t1))
                    cols.Add(tintStrength is float s
                        ? LinearTintColour(new Vector3(t0.X, t0.Y, t1.X), s)
                        : TintColour(new Vector3(t0.X, t0.Y, t1.X), t6));
                // VertexColor(a, r, g, b): ER's COLOR1 without occlusion is R 1, G B 0
                else if (m.Index == 1) cols.Add(new FLVER.VertexColor(1f, 1f, 0f, 0f));
                else cols.Add(new FLVER.VertexColor(1f, 1f, 1f, 1f));
            }
            else if (m.Semantic == FLVER.LayoutSemantic.Tangent)
            {
                if (ti < v.Tangents.Count) tans.Add(v.Tangents[ti++]);
                else tans.Add(v.Tangents.Count > 0 ? v.Tangents[0] : new Vector4(1, 0, 0, 1));
            }
        }

        v.UVs = uvs;
        v.Colors = cols;
        v.Tangents = tans;
    }

    /// <summary>
    /// Sekiro's painted tint as an albedo multiplier: its M[Multiple] shader does albedo + w (albedo tint color_6 -
    /// albedo), w the luma of (1 - tint) (carved by a mask, left out here), so the multiplier is 1 + w (tint color_6 - 1),
    /// clamped to COLOR0's 0-1. Alpha 1.
    /// </summary>
    private static FLVER.VertexColor TintColour(Vector3 tint, Vector3 color6)
    {
        var w = Math.Clamp(0.29891f * (1 - tint.X) + 0.58661f * (1 - tint.Y) + 0.11448f * (1 - tint.Z), 0, 1);
        var m = Vector3.Clamp(Vector3.One + w * (tint * color6 - Vector3.One), Vector3.Zero, Vector3.One);
        return new FLVER.VertexColor(1f, m.X, m.Y, m.Z);
    }

    /// <summary>M[MultipleGround]'s tint: albedo × (1 + strength (tint − 1)), clamped to COLOR0's 0-1. Alpha 1.</summary>
    private static FLVER.VertexColor LinearTintColour(Vector3 tint, float strength)
    {
        var m = Vector3.Clamp(Vector3.One + strength * (tint - Vector3.One), Vector3.Zero, Vector3.One);
        return new FLVER.VertexColor(1f, m.X, m.Y, m.Z);
    }

    /// <summary>The ported FLVER against the SDT one (less its dropped meshes): version, counts, faces, positions, UV0.</summary>
    public void CheckPiece(string stem, FLVER2 sdt, FLVER2 er, List<PortedMaterial> ported)
    {
        var kept = sdt.Meshes.Where(m => !ported[m.MaterialIndex].Drop).ToList();
        Log.Check(er.Header.Version == 0x2001A && er.Skeletons != null, $"{stem}: ER version and skeleton set");
        if (!Log.Check(er.Meshes.Count == kept.Count && er.Materials.Count == sdt.Materials.Count, $"{stem}: mesh and material counts"))
            return;

        bool vertices = true, faces = true, positions = true, uv0 = true;
        for (int i = 0; i < kept.Count; i++)
        {
            var a = kept[i];
            var b = er.Meshes[i];
            vertices &= a.Vertices.Count == b.Vertices.Count;
            faces &= a.FaceSets.Count == b.FaceSets.Count && a.FaceSets.Zip(b.FaceSets).All(x => x.First.Indices.SequenceEqual(x.Second.Indices));
            for (int k = 0; k < Math.Min(a.Vertices.Count, b.Vertices.Count); k++)
            {
                positions &= a.Vertices[k].Position == b.Vertices[k].Position;
                if (a.Vertices[k].UVs.Count > 0 && b.Vertices[k].UVs.Count > 0)
                    uv0 &= (new Vector2(a.Vertices[k].UVs[0].X, a.Vertices[k].UVs[0].Y) - new Vector2(b.Vertices[k].UVs[0].X, b.Vertices[k].UVs[0].Y)).Length() <= 1.0 / 2048;
            }
        }
        Log.Check(vertices, $"{stem}: vertex counts");
        Log.Check(faces, $"{stem}: face sets");
        Log.Check(positions, $"{stem}: positions unchanged");
        Log.Check(uv0, $"{stem}: UV0 unchanged");
    }
}
