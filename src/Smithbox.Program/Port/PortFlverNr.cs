using SoulsFormats;
using System.Globalization;
using System.Numerics;

namespace StudioCore.Port;

/// <summary>
/// Assets/Game Port/ER_NR/Layouts.json: how NR lays out the vertices of each shader, taken from NR's own map pieces and
/// assets (ER to NR Map Port Plan.md P2; written by Claude/Tools/ErNrPortSurvey donors).
/// </summary>
public sealed class NrLayoutConfig
{
    public string Generated { get; set; }
    /// <summary>FLVER2.FLVERHeader scalars NR's map pieces share (Version 0x20021, Unk68, Unk74), by name.</summary>
    public Dictionary<string, string> Header { get; set; } = new();
    /// <summary>The GX list for a shader NR has no donor for: NR's most common one (GX00 only).</summary>
    public NrGx DefaultGx { get; set; }
    /// <summary>By MATBIN shader name (file stem of ShaderPath, e.g. "M[AMSN_V]").</summary>
    public Dictionary<string, NrLayoutDonor> Shaders { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

/// <summary>NR's most common mesh layout for one shader: its vertex buffers in order, and its GX list.</summary>
public sealed class NrLayoutDonor
{
    /// <summary>NR meshes that use the shader; of them, those with this layout.</summary>
    public int Meshes { get; set; }
    public int WithLayout { get; set; }
    public string Example { get; set; }
    public List<List<NrMember>> Buffers { get; set; } = new();
    public NrGx Gx { get; set; }
}

public sealed class NrMember
{
    public string Semantic { get; set; }
    public int Index { get; set; }
    public string Type { get; set; }
    public int Stream { get; set; }

    public FLVER.LayoutMember ToMember() => new(Enum.Parse<FLVER.LayoutType>(Type), Enum.Parse<FLVER.LayoutSemantic>(Semantic), Index, Stream);

    public static NrMember From(FLVER.LayoutMember m) => new() { Semantic = m.Semantic.ToString(), Index = m.Index, Type = m.Type.ToString(), Stream = m.Stream };
}

public sealed class NrGx
{
    public int TerminatorID { get; set; }
    public int TerminatorLength { get; set; }
    public List<NrGxItem> Items { get; set; } = new();

    public FLVER2.GXList ToList()
    {
        var list = new FLVER2.GXList { TerminatorID = TerminatorID, TerminatorLength = TerminatorLength };
        list.AddRange(Items.Select(i => new FLVER2.GXItem(i.ID, i.Unk04, Convert.FromBase64String(i.Data))));
        return list;
    }

    public static NrGx From(FLVER2.GXList g) => new()
    {
        TerminatorID = g.TerminatorID,
        TerminatorLength = g.TerminatorLength,
        Items = g.Select(i => new NrGxItem { ID = i.ID, Unk04 = i.Unk04, Data = Convert.ToBase64String(i.Data) }).ToList()
    };

    public string Key => string.Join("|", Items.Select(i => $"{i.ID}/{i.Unk04}/{i.Data}")) + $"|{TerminatorID}/{TerminatorLength}";
}

public sealed class NrGxItem
{
    public string ID { get; set; }
    public int Unk04 { get; set; }
    public string Data { get; set; }
}

/// <summary>
/// An ER FLVER rewritten for NR (ER to NR Map Port Plan.md P2). Both games share the format family, materials and
/// vertex data (shared assets match vertex for vertex); NR changed how the data is laid out:
/// <list type="bullet">
/// <item>Header: version 0x20021, Unk68 1, Unk74 16 (NR's map pieces), from <see cref="NrLayoutConfig.Header"/>.</item>
/// <item>Vertices: most NR shaders read one buffer per attribute, each member carrying an input stream (Position 0,
/// Normal 1, Tangent 2, BoneIndices 4, the rest from 7), where ER interleaves one buffer. Each mesh takes the layout NR
/// uses for its material's shader (<see cref="NrLayoutConfig.Shaders"/>); a shader NR lacks gets
/// <see cref="GenericBuffers"/>.</item>
/// <item>BoneIndices0 UShort2: (0, 0) on map pieces; on assets both halves hold the vertex's bone, which ER keeps in
/// NormalW (NR's NormalW is then 0).</item>
/// <item>VertexColor1 (ER's vertex AO) is dropped where NR's layout has none: 98% of the ER vertices that carry it have
/// no colour in NR's copy of the same asset. VertexColor0 is kept.</item>
/// <item>GX lists: the donor's (NR has no GXMD items). Face sets: Unk06 0 (ER writes 1); LOD face sets kept, as NR's
/// assets keep them.</item>
/// </list>
/// Depends only on SoulsFormats, so the offline test (Claude/Tools/ErNrPortSurvey convert) links this file.
/// </summary>
public sealed class ErToNrFlver
{
    private readonly NrLayoutConfig Config;

    /// <summary>What the conversion did, counted (shaders without a donor, data dropped), for the port's log.</summary>
    public Dictionary<string, int> Notes { get; } = new();

    public ErToNrFlver(NrLayoutConfig config)
    {
        Config = config;
    }

    private void Note(string text) => Notes[text] = Notes.GetValueOrDefault(text) + 1;

    /// <summary>
    /// Converts an ER FLVER in place. <paramref name="shaderOf"/> gives the NR shader name (ShaderPath file stem) of a
    /// material's MTD path, or null if unknown. <paramref name="asset"/>: an asset FLVER, whose vertices carry their bone.
    /// </summary>
    public void Convert(FLVER2 flver, Func<string, string> shaderOf, bool asset)
    {
        // A few ER models are of an older version (0x20014, Sekiro-era assets) and have no skeleton set, which every
        // version from 0x2001A writes: one bone per node with the node links, for both lists (as ER's assets have it)
        if (flver.Header.Version != 0x2001A) Note($"ER FLVER of version 0x{flver.Header.Version:X} (ER's own is 0x2001A)");
        if (flver.Skeletons == null)
        {
            List<FLVER2.SkeletonSet.Bone> Bones() => flver.Nodes.Select((n, i) => new FLVER2.SkeletonSet.Bone(i)
            {
                ParentIndex = n.ParentIndex, FirstChildIndex = n.FirstChildIndex, NextSiblingIndex = n.NextSiblingIndex, PreviousSiblingIndex = n.PreviousSiblingIndex
            }).ToList();
            flver.Skeletons = new FLVER2.SkeletonSet { BaseSkeleton = Bones(), AllSkeletons = Bones() };
            Note("no skeleton set: built from the nodes");
        }

        ApplyHeader(flver.Header);

        // GX lists and each material's donor
        var donors = new NrLayoutDonor[flver.Materials.Count];
        var borrowed = new bool[flver.Materials.Count];
        var gxLists = new List<FLVER2.GXList>();
        var gxIndex = new Dictionary<string, int>();
        for (int i = 0; i < flver.Materials.Count; i++)
        {
            var mat = flver.Materials[i];
            var shader = shaderOf(mat.MTD);
            donors[i] = Donor(shader, out var from);
            if (donors[i] == null) Note($"shader {shader ?? "(unknown)"}: no NR layout, generic split layout and NR's default GX list");
            else if (!from.Equals(shader, StringComparison.OrdinalIgnoreCase))
            {
                borrowed[i] = true;
                Note($"shader {shader}: no NR model uses it; layout of {from}");
            }

            var gx = donors[i]?.Gx ?? Config.DefaultGx;
            if (!gxIndex.TryGetValue(gx.Key, out var gi))
            {
                gxIndex[gx.Key] = gi = gxLists.Count;
                gxLists.Add(gx.ToList());
            }
            mat.GXIndex = gi;
        }
        flver.GXLists = gxLists;

        // Layouts, and each mesh's vertices rebuilt for its buffers
        var layouts = new List<FLVER2.BufferLayout>();
        var layoutIndex = new Dictionary<string, int>();
        foreach (var mesh in flver.Meshes)
        {
            var src = mesh.VertexBuffers.SelectMany(vb => flver.BufferLayouts[vb.LayoutIndex]).ToList();
            var buffers = donors[mesh.MaterialIndex]?.Buffers.Select(b => b.Select(m => m.ToMember()).ToList()).ToList() ?? GenericBuffers(src);

            // A borrowed layout (a related shader's) must not lose UVs the mesh's own shader reads: an overlay shader
            // ([Ov_N2_T]) falling back on plain M[AMSN_V] would drop its overlay UVs. The generic layout keeps them all.
            if (borrowed[mesh.MaterialIndex] && UvCount(buffers.SelectMany(b => b)) < UvCount(src))
            {
                buffers = GenericBuffers(src);
                Note("borrowed layout holds fewer UVs than the mesh: generic split layout instead");
            }

            mesh.VertexBuffers = new List<FLVER2.VertexBuffer>();
            foreach (var members in buffers)
            {
                var key = string.Join(" ", members.Select(m => $"{m.Semantic}{m.Index}:{m.Type}@{m.Stream}"));
                if (!layoutIndex.TryGetValue(key, out var li))
                {
                    layoutIndex[key] = li = layouts.Count;
                    var layout = new FLVER2.BufferLayout();
                    layout.AddRange(members);
                    layouts.Add(layout);
                }
                mesh.VertexBuffers.Add(new FLVER2.VertexBuffer(li));
            }

            var dst = buffers.SelectMany(b => b).ToList();
            NoteDropped(src, dst);
            foreach (var v in mesh.Vertices) Remap(v, src, dst, asset);

            foreach (var fs in mesh.FaceSets) fs.Unk06 = 0;
        }
        flver.BufferLayouts = layouts;
    }

    /// <summary>
    /// The donor of a shader: its own, else (a shader NR's MATBINs name but none of its models use, such as
    /// M[AMSN_V][Ov_N2_T]_Edge) the nearest one with its last [tag] or _suffix taken off, as for the materials
    /// (<see cref="ErToNrMaterials.NrShaderFor"/>). Null when none is found.
    /// </summary>
    private NrLayoutDonor Donor(string shader, out string from)
    {
        from = shader ?? "";
        while (from.Length > 0)
        {
            if (Config.Shaders.TryGetValue(from, out var d)) return d;
            if (from.EndsWith(']')) { var i = from.LastIndexOf('['); from = i > 0 ? from[..i] : ""; }
            else { var i = from.LastIndexOf('_'); from = i > 0 ? from[..i] : ""; }
        }
        return null;
    }

    private void ApplyHeader(FLVER2.FLVERHeader header)
    {
        foreach (var p in typeof(FLVER2.FLVERHeader).GetProperties().Where(p => p.CanWrite && (p.PropertyType.IsPrimitive || p.PropertyType.IsEnum)))
            if (Config.Header.TryGetValue(p.Name, out var v))
                p.SetValue(header, p.PropertyType.IsEnum ? Enum.Parse(p.PropertyType, v) : System.Convert.ChangeType(v, p.PropertyType, CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// NR's split layout for a shader with no donor, by NR's stream rule (ErNrPortSurvey streams): Position 0, Normal 1,
    /// Tangent0 2, Tangent2 or Bitangent 3, BoneIndices UShort2 (4, or 5 after a Tangent2), then from three past the
    /// bones: VertexColor0, UV0, and every other UV together in one buffer. VertexColor1 is dropped.
    /// </summary>
    public static List<List<FLVER.LayoutMember>> GenericBuffers(List<FLVER.LayoutMember> src)
    {
        FLVER.LayoutMember Find(FLVER.LayoutSemantic s, int index = 0) => src.FirstOrDefault(m => m.Semantic == s && m.Index == index);
        var buffers = new List<List<FLVER.LayoutMember>>();
        void Add(FLVER.LayoutMember m, int stream) => buffers.Add([new FLVER.LayoutMember(m.Type, m.Semantic, m.Index, stream)]);

        Add(Find(FLVER.LayoutSemantic.Position) ?? new FLVER.LayoutMember(FLVER.LayoutType.Float3, FLVER.LayoutSemantic.Position), 0);
        Add(Find(FLVER.LayoutSemantic.Normal) ?? new FLVER.LayoutMember(FLVER.LayoutType.UByte4, FLVER.LayoutSemantic.Normal), 1);
        Add(Find(FLVER.LayoutSemantic.Tangent) ?? new FLVER.LayoutMember(FLVER.LayoutType.UByte4, FLVER.LayoutSemantic.Tangent), 2);
        var third = Find(FLVER.LayoutSemantic.Tangent, 2) ?? Find(FLVER.LayoutSemantic.Bitangent);
        if (third != null) Add(third, 3);
        var bones = third?.Semantic == FLVER.LayoutSemantic.Tangent ? 5 : 4;
        Add(new FLVER.LayoutMember(FLVER.LayoutType.UShort2, FLVER.LayoutSemantic.BoneIndices), bones);

        var stream = bones + 3;
        if (Find(FLVER.LayoutSemantic.VertexColor) is { } colour) Add(colour, stream++);
        var uvs = src.Where(m => m.Semantic == FLVER.LayoutSemantic.UV).ToList();
        if (uvs.Count > 0) Add(uvs[0], stream++);
        if (uvs.Count > 1) buffers.Add(uvs.Skip(1).Select(m => new FLVER.LayoutMember(m.Type, m.Semantic, m.Index, stream)).ToList());
        return buffers;
    }

    /// <summary>Notes ER data with no place in the NR layout.</summary>
    private void NoteDropped(List<FLVER.LayoutMember> src, List<FLVER.LayoutMember> dst)
    {
        foreach (var m in src)
        {
            if (m.Semantic == FLVER.LayoutSemantic.BoneIndices || m.Semantic == FLVER.LayoutSemantic.BoneWeights) continue;
            if (!dst.Any(d => d.Semantic == m.Semantic && (d.Index == m.Index || m.Semantic == FLVER.LayoutSemantic.UV)))
                Note($"{m.Semantic}{m.Index} dropped (NR's layout has none)");
        }
        int Entries(IEnumerable<FLVER.LayoutMember> ms) => ms.Where(m => m.Semantic == FLVER.LayoutSemantic.UV).Sum(m => UvEntries(m.Type));
        if (Entries(dst) < Entries(src)) Note("UV entries dropped (NR's layout holds fewer)");
    }

    private static int UvCount(IEnumerable<FLVER.LayoutMember> members) => members.Where(m => m.Semantic == FLVER.LayoutSemantic.UV).Sum(m => UvEntries(m.Type));

    private static int UvEntries(FLVER.LayoutType t) => t is FLVER.LayoutType.Float4 or FLVER.LayoutType.UByte4Norm or FLVER.LayoutType.Short4 or FLVER.LayoutType.Half4 ? 2 : 1;

    private static bool ByteUv(FLVER.LayoutType t) => t is FLVER.LayoutType.UByte4Norm or FLVER.LayoutType.UByte4 or FLVER.LayoutType.Byte4;

    /// <summary>
    /// A vertex's lists rebuilt for the NR members. UVs: byte-normalised members take ER's byte UVs, the others ER's
    /// other UVs, each in order (so a Short4 UV0 that NR stores as Short2 keeps its first pair). Colours and tangents: the
    /// same semantic index, else a default (colour 0 white, colour 1 ER's "no occlusion" R 1, tangent the first).
    /// Bones: see <see cref="ErToNrFlver"/>.
    /// </summary>
    private static void Remap(FLVER.Vertex v, List<FLVER.LayoutMember> src, List<FLVER.LayoutMember> dst, bool asset)
    {
        var real = new List<Vector3>();
        var bytes = new List<Vector3>();
        var colours = new Dictionary<int, FLVER.VertexColor>();
        var tangents = new Dictionary<int, Vector4>();
        int uv = 0, colour = 0, tangent = 0;
        bool hadBones = false, hadWeights = false;
        foreach (var m in src)
        {
            switch (m.Semantic)
            {
                case FLVER.LayoutSemantic.UV:
                    for (int k = 0; k < UvEntries(m.Type) && uv < v.UVs.Count; k++)
                        (ByteUv(m.Type) ? bytes : real).Add(v.UVs[uv++]);
                    break;
                case FLVER.LayoutSemantic.VertexColor:
                    if (colour < v.Colors.Count) colours[m.Index] = v.Colors[colour++];
                    break;
                case FLVER.LayoutSemantic.Tangent:
                    if (tangent < v.Tangents.Count) tangents[m.Index] = v.Tangents[tangent++];
                    break;
                case FLVER.LayoutSemantic.BoneIndices: hadBones = true; break;
                case FLVER.LayoutSemantic.BoneWeights: hadWeights = true; break;
            }
        }

        var uvs = new List<Vector3>();
        var cols = new List<FLVER.VertexColor>();
        var tans = new List<Vector4>();
        int ri = 0, bi = 0;
        foreach (var m in dst)
        {
            switch (m.Semantic)
            {
                case FLVER.LayoutSemantic.UV:
                    for (int k = 0; k < UvEntries(m.Type); k++)
                    {
                        if (ByteUv(m.Type)) uvs.Add(bi < bytes.Count ? bytes[bi++] : Vector3.Zero);
                        else uvs.Add(ri < real.Count ? real[ri++] : Vector3.Zero);
                    }
                    break;
                case FLVER.LayoutSemantic.VertexColor:
                    cols.Add(colours.TryGetValue(m.Index, out var c) ? c
                        : m.Index == 1 ? new FLVER.VertexColor(1f, 1f, 0f, 0f) // A 1, R 1: ER's "no occlusion"
                        : new FLVER.VertexColor(1f, 1f, 1f, 1f));
                    break;
                case FLVER.LayoutSemantic.Tangent:
                    tans.Add(tangents.TryGetValue(m.Index, out var t) ? t
                        : tangents.Count > 0 ? tangents.Values.First() : new Vector4(1, 0, 0, 1));
                    break;
            }
        }

        // An asset's rigid vertex names its bone in NormalW in ER; NR puts it in both BoneIndices halves
        if (dst.Any(m => m.Semantic == FLVER.LayoutSemantic.BoneIndices))
        {
            if (!hadBones)
            {
                var bone = asset ? v.NormalW : 0;
                v.BoneIndices = default;
                v.BoneIndices[0] = bone;
                v.BoneIndices[1] = bone;
            }
            if (asset) v.NormalW = 0;
        }
        if (dst.Any(m => m.Semantic == FLVER.LayoutSemantic.BoneWeights) && !hadWeights)
        {
            v.BoneWeights = default;
            v.BoneWeights[0] = 1;
        }

        v.UVs = uvs;
        v.Colors = cols;
        v.Tangents = tans;
    }
}
