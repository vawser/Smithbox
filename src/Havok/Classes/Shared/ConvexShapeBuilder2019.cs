// The collision editors' convex shapes in the hk2019 classes (AC6): a hull is an hknpConvexShape (hk2019 has no
// polytope class), a box an hknpBoxShape; both keep their geometry in an hknpConvexHull (hkFloat3 vertices without W
// or padding, one plane and face per hull face, connectivity inside the hull). Conventions from ModelCollisionSurvey
// dump19 over every AC6 object convex shape (Collision Shape Types Plan.md §9).
#if HK2019
namespace Havok.hk2019.Builders;

using System.Numerics;
using Havok.Builders;

public static class ConvexShapeBuilder2019
{
    /// <summary>A hull's flags: 2314 of 2369 radius-0 AC6 hknpConvexShapes (no IS_SDF_EDGE_COLLISION_ENABLED).</summary>
    public const hknpShape.FlagsEnum ConvexFlags = hknpShape.FlagsEnum.IS_CONVEX_SHAPE | hknpShape.FlagsEnum.IS_CONVEX_POLYTOPE_SHAPE
        | hknpShape.FlagsEnum.SUPPORTS_COLLISIONS_WITH_INTERIOR_TRIANGLES | hknpShape.FlagsEnum.USE_SMALL_FACE_INDICES;

    /// <summary>A box's flags: every radius-0 AC6 box (1789), as ER's.</summary>
    public const hknpShape.FlagsEnum BoxFlags = ConvexFlags | hknpShape.FlagsEnum.USE_NORMAL_TO_FIND_SUPPORT_PLANE
        | hknpShape.FlagsEnum.IS_SDF_EDGE_COLLISION_ENABLED;

    /// <summary>A hull as an hknpConvexShape: convex radius 0, the penetration margin, mass properties for this mass.</summary>
    public static hknpConvexShape BuildConvex(ConvexHullBuilder.Hull hull, float mass)
    {
        var shape = new hknpConvexShape
        {
            m_flags = ConvexFlags,
            m_type = hknpShapeType.Enum.CONVEX,
            m_dispatchType = hknpCollisionDispatchType.Enum.CONVEX,
            m_hull = Hull(hull.Vertices.ToList(), hull.Faces.Select(f => (f.Normal, f.D, f.Face)).ToList(), (n, face) => ConvexHullBuilder.MinHalfAngle(hull, n, face))
        };
        Finish(shape, mass, hull);
        return shape;
    }

    /// <summary>ER's box face order, which AC6's boxes share: +A, -A, +B, -B, +C, -C; vertex bit 0/1/2 set is the minus side of A/B/C.</summary>
    private static readonly int[][] BoxFaces = [[2, 6, 4, 0], [1, 5, 7, 3], [1, 0, 4, 5], [7, 6, 2, 3], [3, 2, 0, 1], [7, 5, 4, 6]];

    /// <summary>
    /// A box (hknpBoxShape): m_obb rows 1-3 the unit axes with their half extent, row 4 the centre and 0.5 (as AC6's and
    /// ER's); its hull the eight corners and six faces (half angle 127); convex radius 0; mass properties for this mass.
    /// </summary>
    public static hknpBoxShape BuildBox(Vector3 centre, Vector3[] axes, float[] half, float mass)
    {
        var vertices = Enumerable.Range(0, 8).Select(i => centre
            + axes[0] * half[0] * ((i & 1) == 0 ? 1 : -1)
            + axes[1] * half[1] * ((i & 2) == 0 ? 1 : -1)
            + axes[2] * half[2] * ((i & 4) == 0 ? 1 : -1)).ToList();
        var normals = new[] { axes[0], -axes[0], axes[1], -axes[1], axes[2], -axes[2] };
        var faces = normals.Select((n, k) => (n, -(Vector3.Dot(n, centre) + half[k / 2]), BoxFaces[k].ToList())).ToList();
        var box = new hknpBoxShape
        {
            m_flags = BoxFlags,
            m_type = hknpShapeType.Enum.BOX,
            m_dispatchType = hknpCollisionDispatchType.Enum.CONVEX,
            m_hull = Hull(vertices, faces, (_, _) => 127),
            m_obb = new Matrix4x4(
                axes[0].X, axes[0].Y, axes[0].Z, half[0],
                axes[1].X, axes[1].Y, axes[1].Z, half[1],
                axes[2].X, axes[2].Y, axes[2].Z, half[2],
                centre.X, centre.Y, centre.Z, 0.5f)
        };
        Finish(box, mass, null);
        return box;
    }

    private static hknpConvexHull Hull(List<Vector3> vertices, List<(Vector3 Normal, float D, List<int> Face)> faces, Func<Vector3, List<int>, byte> halfAngle)
    {
        var hull = new hknpConvexHull();
        hull.m_vertices.AddRange(vertices.Select(v => new hkFloat3 { m_x = v.X, m_y = v.Y, m_z = v.Z }));
        foreach (var (normal, d, face) in faces)
        {
            hull.m_planes.Add(new Vector4(normal, d));
            hull.m_faces.Add(new hknpConvexHull.Face { m_firstIndex = (ushort)hull.m_indices.Count, m_numIndices = (byte)face.Count, m_minHalfAngle = halfAngle(normal, face) });
            hull.m_indices.AddRange(face.Select(i => (byte)i));
        }
        var (vertexEdges, faceLinks) = PolytopeConnectivity.Build(hull.m_faces.Select(f => (f.m_firstIndex, f.m_numIndices)).ToList(), hull.m_indices, vertices);
        hull.m_vertexEdges.AddRange(vertexEdges.Select(e => new hknpConvexHull.Edge { m_faceIndex = e.Face, m_edgeIndex = e.Edge }));
        hull.m_faceLinks.AddRange(faceLinks.Select(e => new hknpConvexHull.Edge { m_faceIndex = e.Face, m_edgeIndex = e.Edge }));
        return hull;
    }

    private static void Finish(hknpConvexShape shape, float mass, ConvexHullBuilder.Hull hull)
    {
        var h = shape.m_hull;
        var vertices = h.m_vertices.Select(v => new Vector4(v.m_x, v.m_y, v.m_z, 0)).ToList();
        shape.m_convexRadius = 0;
        // AC6 keeps the margin's top 16 bits only (every AC6 convex shape)
        shape.m_maxAllowedPenetration = RoundToHalf(ConvexHullBuilder.MaxAllowedPenetration(vertices, h.m_planes, 0));

        hull ??= ConvexHullBuilder.FromPolytope(vertices, h.m_planes, h.m_faces.Select(f => (f.m_firstIndex, f.m_numIndices)).ToList(), h.m_indices);
        var packed = MassPropertiesBuilder.FromHull(hull, mass);
        if (packed == null) return;

        var properties = new hknpShapeMassProperties();
        var c = properties.m_compressedMassProperties;
        Array.Copy(packed.CenterOfMass, c.m_centerOfMass.m_values, 4);
        Array.Copy(packed.Inertia, c.m_inertia.m_values, 4);
        Array.Copy(packed.MajorAxisSpace, c.m_majorAxisSpace, 4);
        c.m_mass = packed.Mass;
        c.m_volume = packed.Volume;
        shape.m_properties = new hkRefCountedProperties();
        shape.m_properties.m_entries.Add(new hkRefCountedProperties.Entry { m_object = properties, m_key = MassPropertiesBuilder.MassPropertiesKey, m_flags = 0 });
    }

    /// <summary>A float kept to its top 16 bits, rounded to nearest.</summary>
    public static float RoundToHalf(float value)
    {
        var bits = BitConverter.SingleToInt32Bits(value);
        return BitConverter.Int32BitsToSingle((int)((uint)(bits + 0x8000) & 0xFFFF0000));
    }
}
#endif
