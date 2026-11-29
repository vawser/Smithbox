using SoulsFormats;
using System.Numerics;

namespace StudioCore.Port;

/// <summary>
/// A DS1R FLVER (0x2000C) made the shape the DS3 -> ER converter (<see cref="PortPieces.Convert"/>) reads (Game Port.md
/// §5.1), before it is converted. Run on both the converted copy and the one it is checked against, so the checks
/// compare like with like.
/// <list type="bullet">
/// <item>Faces: DS1R's triangle strips (1,779 of m10_01's meshes) become triangle lists, as ER's map pieces are.</item>
/// <item>Vertices: a DS1R static mesh keeps its vertices in a node's space, the node picked per vertex through the
/// mesh's bone table where it lists several, else the mesh's node (as the Collision Editor's FLVER reader places them).
/// A map piece is baked into model space and its nodes collapse to one root at the origin, as an ER map piece has;
/// an object keeps its nodes (each physics body drives the bone of its name) and each vertex takes its node in
/// NormalW, ER's rigid binding. DS1R's UByte4Norm normals carry 127 in W, which the converter keeps.</item>
/// <item>Blends: a two-layer material (g_Diffuse_2) gets its blend weight from the vertex colour's alpha, as a
/// byte-normalised UV the converter hands to the ER blend's weight (TEXCOORD1.x); the colour itself goes white.</item>
/// </list>
/// </summary>
public static class PortFlverDs1
{
    /// <summary>DS1 and DS1R FLVER2 versions (0x2000C, 0x2000D): node-space vertices and strips.</summary>
    public static bool IsDs1(FLVER2 flver) => flver.Header.Version is >= 0x20000 and < 0x20010;

    public static void Prepare(FLVER2 flver, bool isObject)
    {
        var worlds = NodeWorlds(flver.Nodes);

        foreach (var mesh in flver.Meshes)
        {
            var members = mesh.VertexBuffers.Where(b => b.LayoutIndex >= 0 && b.LayoutIndex < flver.BufferLayouts.Count)
                .SelectMany(b => flver.BufferLayouts[b.LayoutIndex]).ToList();
            var perVertexBone = mesh.BoneIndices.Count > 1 && members.Any(m => m.Semantic == FLVER.LayoutSemantic.BoneIndices);

            foreach (var v in mesh.Vertices)
            {
                var node = mesh.NodeIndex;
                if (perVertexBone || mesh.Dynamic != 0)
                {
                    var slot = v.BoneIndices[0];
                    if (slot >= 0 && slot < mesh.BoneIndices.Count) node = mesh.BoneIndices[slot];
                }
                if (node < 0 || node >= worlds.Length) node = 0;

                if (isObject)
                {
                    // A skinned (dynamic) mesh's vertices are already in model space: bound rigidly to the node that
                    // weighs most, they'd be moved by its bind pose, so they're taken into its space first
                    if (mesh.Dynamic != 0 && worlds.Length > 0 && Matrix4x4.Invert(worlds[node], out var inverse))
                        Transform(v, inverse);
                    v.NormalW = node;
                }
                else
                {
                    if (mesh.Dynamic == 0 && worlds.Length > 0) Transform(v, worlds[node]);
                    v.NormalW = 0;
                }
            }

            foreach (var fs in mesh.FaceSets.Where(fs => fs.TriangleStrip))
            {
                fs.Indices = fs.Triangulate(mesh.Vertices.Count < ushort.MaxValue);
                fs.TriangleStrip = false;
            }

            // ER: a face set's Unk06 is the number of bones its mesh's vertices bind to (the highest NormalW + 1, in
            // all 1,391 meshes of 300 ER asset models; PortHarness unk06), and a mesh lists no bones. DS1R has neither:
            // its 0 with vertices bound up to node 85 crashed ER on the ported objects (2026-11-29)
            var bones = mesh.Vertices.Count == 0 ? 1 : mesh.Vertices.Max(v => v.NormalW) + 1;
            foreach (var fs in mesh.FaceSets) fs.Unk06 = (short)bones;
            mesh.BoneIndices = [];
            mesh.Dynamic = 0;

            if (!isObject)
                mesh.NodeIndex = 0;
        }

        BlendWeights(flver);

        if (!isObject)
            CollapseNodes(flver, worlds);
    }

    /// <summary>Position, normal, tangents and bitangent through a matrix (W kept).</summary>
    private static void Transform(FLVER.Vertex v, Matrix4x4 m)
    {
        v.Position = Vector3.Transform(v.Position, m);
        v.Normal = SafeNormalize(Vector3.TransformNormal(v.Normal, m), v.Normal);
        for (int i = 0; i < v.Tangents.Count; i++)
        {
            var t = v.Tangents[i];
            var d = SafeNormalize(Vector3.TransformNormal(new Vector3(t.X, t.Y, t.Z), m), new Vector3(t.X, t.Y, t.Z));
            v.Tangents[i] = new Vector4(d, t.W);
        }
        var b = v.Bitangent;
        var bd = SafeNormalize(Vector3.TransformNormal(new Vector3(b.X, b.Y, b.Z), m), new Vector3(b.X, b.Y, b.Z));
        v.Bitangent = new Vector4(bd, b.W);
    }

    private static Vector3 SafeNormalize(Vector3 v, Vector3 fallback) => v.LengthSquared() > 1e-12f ? Vector3.Normalize(v) : fallback;

    /// <summary>
    /// The mesh of a two-layer material: its vertex colour alpha as a UByte4Norm UV member (x the weight), the colour
    /// white. The mesh gets a layout of its own (its buffers' members, then the new UV).
    /// </summary>
    private static void BlendWeights(FLVER2 flver)
    {
        foreach (var mesh in flver.Meshes)
        {
            if (mesh.MaterialIndex < 0 || mesh.MaterialIndex >= flver.Materials.Count) continue;
            if (!flver.Materials[mesh.MaterialIndex].Textures.Any(t => t.ParamName.Equals("g_Diffuse_2", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(t.Path))) continue;

            var members = mesh.VertexBuffers.SelectMany(b => flver.BufferLayouts[b.LayoutIndex]).ToList();
            if (!members.Any(m => m.Semantic == FLVER.LayoutSemantic.VertexColor)) continue;

            var layout = new FLVER2.BufferLayout();
            layout.AddRange(members.Select(m => new FLVER.LayoutMember(m.Type, m.Semantic, m.Index, 0, m.SpecialModifier)));
            layout.Add(new FLVER.LayoutMember(FLVER.LayoutType.UByte4Norm, FLVER.LayoutSemantic.UV, members.Count(m => m.Semantic == FLVER.LayoutSemantic.UV), 0, 0));
            flver.BufferLayouts.Add(layout);
            mesh.VertexBuffers = [new FLVER2.VertexBuffer(flver.BufferLayouts.Count - 1)];

            foreach (var v in mesh.Vertices)
            {
                var alpha = v.Colors.Count > 0 ? v.Colors[0].A : 0f;
                v.UVs.Add(new Vector3(alpha, 0, 0));
                v.UVs.Add(Vector3.Zero);
                for (int c = 0; c < v.Colors.Count; c++) v.Colors[c] = new FLVER.VertexColor(1f, 1f, 1f, 1f);
            }
        }
    }

    /// <summary>
    /// A map piece's nodes as one root at the origin (the vertices are in model space now): the first node, named as
    /// it was, its box the model's. Dummies are moved into model space and onto it.
    /// </summary>
    private static void CollapseNodes(FLVER2 flver, Matrix4x4[] worlds)
    {
        var min = new Vector3(float.MaxValue);
        var max = new Vector3(float.MinValue);
        foreach (var v in flver.Meshes.SelectMany(m => m.Vertices))
        {
            min = Vector3.Min(min, v.Position);
            max = Vector3.Max(max, v.Position);
        }
        if (min.X > max.X) min = max = Vector3.Zero;

        foreach (var d in flver.Dummies)
        {
            var parent = d.ParentBoneIndex >= 0 && d.ParentBoneIndex < worlds.Length ? worlds[d.ParentBoneIndex] : Matrix4x4.Identity;
            d.Position = Vector3.Transform(d.Position, parent);
            d.Forward = Vector3.TransformNormal(d.Forward, parent);
            d.Upward = Vector3.TransformNormal(d.Upward, parent);
            if (d.ParentBoneIndex >= 0) d.ParentBoneIndex = 0;
            if (d.AttachBoneIndex >= 0) d.AttachBoneIndex = 0;
        }

        var root = flver.Nodes.Count > 0 ? flver.Nodes[0] : new FLVER.Node { Name = "root" };
        root.Translation = Vector3.Zero;
        root.Rotation = Vector3.Zero;
        root.Scale = Vector3.One;
        root.ParentIndex = -1;
        root.FirstChildIndex = -1;
        root.NextSiblingIndex = -1;
        root.PreviousSiblingIndex = -1;
        root.BoundingBoxMin = min;
        root.BoundingBoxMax = max;
        flver.Nodes = [root];
        flver.Header.BoundingBoxMin = min;
        flver.Header.BoundingBoxMax = max;
    }

    /// <summary>Each node's world matrix (local transforms up the parent chain).</summary>
    public static Matrix4x4[] NodeWorlds(List<FLVER.Node> nodes)
    {
        var worlds = new Matrix4x4[nodes.Count];
        for (var i = 0; i < nodes.Count; i++)
        {
            var matrix = nodes[i].ComputeLocalTransform();
            var parent = nodes[i].ParentIndex;
            var guard = 0;
            while (parent >= 0 && parent < nodes.Count && guard++ < nodes.Count)
            {
                matrix *= nodes[parent].ComputeLocalTransform();
                parent = nodes[parent].ParentIndex;
            }
            worlds[i] = matrix;
        }
        return worlds;
    }
}
