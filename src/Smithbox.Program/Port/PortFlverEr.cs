using SoulsFormats;

namespace StudioCore.Port;

/// <summary>
/// The ER conventions every model ported into ER is brought to before it is written (Game Port.md §5.1), whichever
/// game it came from: read from 1,391 meshes of 300 ER asset models (PortHarness unk06), with no exception there.
/// <list type="bullet">
/// <item>A rigidly bound mesh's face sets hold in Unk06 the number of bones its vertices bind to (the highest NormalW
/// + 1). DS1R has no such field (0), and NR / DB_NT models came over with 1 while binding vertices to up to 103 nodes;
/// ported objects crashed ER (2026-11-29).</item>
/// <item>Every mesh's bone list is empty (version 0x2001A binds through NormalW or global bone indices).</item>
/// <item>In a model of several nodes, the nodes vertices bind to carry Mesh and Bone (DS1R's had no flags, NR's and
/// DB_NT's some only Bone). Flags are only added, so DummyOwner and Disabled stay.</item>
/// </list>
/// Skinned meshes (a BoneIndices layout member) keep their Unk06.
/// </summary>
public static class PortFlverEr
{
    /// <summary>Applies the conventions; returns how many face sets, meshes and nodes it changed.</summary>
    public static int Normalize(FLVER2 flver)
    {
        int changed = 0;
        var bound = new HashSet<int>();
        foreach (var mesh in flver.Meshes)
        {
            var skinned = mesh.VertexBuffers.Where(b => b.LayoutIndex >= 0 && b.LayoutIndex < flver.BufferLayouts.Count)
                .SelectMany(b => flver.BufferLayouts[b.LayoutIndex]).Any(m => m.Semantic == FLVER.LayoutSemantic.BoneIndices);

            if (skinned)
            {
                foreach (var v in mesh.Vertices)
                    for (int k = 0; k < 4; k++)
                        if (v.BoneWeights[k] > 0) bound.Add(v.BoneIndices[k]);
            }
            else if (mesh.Vertices.Count > 0)
            {
                var bones = (short)(mesh.Vertices.Max(v => v.NormalW) + 1);
                foreach (var fs in mesh.FaceSets.Where(fs => fs.Unk06 != bones))
                {
                    fs.Unk06 = bones;
                    changed++;
                }
                foreach (var v in mesh.Vertices) bound.Add(v.NormalW);
            }
            if (mesh.NodeIndex >= 0) bound.Add(mesh.NodeIndex);

            if (mesh.BoneIndices.Count > 0)
            {
                mesh.BoneIndices = [];
                changed++;
            }
        }

        if (flver.Nodes.Count > 1)
            foreach (var i in bound.Where(i => i >= 0 && i < flver.Nodes.Count))
            {
                const FLVER.Node.NodeFlags meshBone = FLVER.Node.NodeFlags.Mesh | FLVER.Node.NodeFlags.Bone;
                if ((flver.Nodes[i].Flags & meshBone) == meshBone) continue;
                flver.Nodes[i].Flags |= meshBone;
                changed++;
            }
        return changed;
    }
}
