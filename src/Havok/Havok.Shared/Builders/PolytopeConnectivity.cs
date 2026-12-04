#nullable disable
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Havok.Builders;

/// <summary>
/// An hknp polytope's connectivity from its faces (hk2018 stores it; moved from the port, Collision Shape Types Plan.md
/// P1): for each face edge (face f, edge e: index e to e+1), the face and edge on the other side; for each vertex, a
/// face edge that starts at it. Vertices no face uses (the padding to a multiple of 4) take the edge of the vertex at
/// the same position, as ER's own files do. Checked against ER's stored
/// connectivity (Ds3ErPortSurvey erpolytopes: face links equal in every file).
/// </summary>
public static class PolytopeConnectivity
{
    public static (List<(ushort Face, byte Edge)> VertexEdges, List<(ushort Face, byte Edge)> FaceLinks) Build(
        List<(ushort First, byte Count)> faces, IList<byte> indices, List<Vector3> vertices)
    {
        var byEdge = new Dictionary<(int, int), (ushort, byte)>();
        for (int f = 0; f < faces.Count; f++)
            for (int e = 0; e < faces[f].Count; e++)
                byEdge[(indices[faces[f].First + e], indices[faces[f].First + (e + 1) % faces[f].Count])] = ((ushort)f, (byte)e);

        var links = new List<(ushort, byte)>();
        for (int f = 0; f < faces.Count; f++)
            for (int e = 0; e < faces[f].Count; e++)
            {
                int a = indices[faces[f].First + e], b = indices[faces[f].First + (e + 1) % faces[f].Count];
                links.Add(byEdge.TryGetValue((b, a), out var other) ? other : ((ushort)f, (byte)e));
            }

        var vertexEdges = new (ushort, byte)?[vertices.Count];
        for (int f = 0; f < faces.Count; f++)
            for (int e = 0; e < faces[f].Count; e++)
            {
                int a = indices[faces[f].First + e];
                if (a < vertices.Count && vertexEdges[a] == null) vertexEdges[a] = ((ushort)f, (byte)e);
            }
        for (int i = 0; i < vertices.Count; i++)
            if (vertexEdges[i] == null)
            {
                var twin = Enumerable.Range(0, vertices.Count).FirstOrDefault(j => vertexEdges[j] != null && vertices[j] == vertices[i], -1);
                vertexEdges[i] = twin >= 0 ? vertexEdges[twin] : ((ushort)0, (byte)0);
            }
        return (vertexEdges.Select(v => v.Value).ToList(), links);
    }
}
