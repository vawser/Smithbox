// The collision editors' convex shapes in the hk2014 classes (DS3, BB): hknp before the box class, the penetration
// margin and connectivity. A box is a polytope with the box flag; plane lists are padded to a multiple of four.
// Conventions from ModelCollisionSurvey dump14 over every DS3 and BB object polytope (Collision Shape Types Plan.md §9).
#if HK2014
namespace Havok.hk2014.Builders;

using System.Numerics;
using Havok.Builders;

public static class ConvexShapeBuilder2014
{
    /// <summary>
    /// A plain polytope's flags: the commonest on radius-0 DS3 and BB polytopes that aren't boxes (DS3 298, BB 267).
    /// hk2014 has no IS_SDF_EDGE_COLLISION_ENABLED.
    /// </summary>
    public const hknpShape.FlagsEnum PolytopeFlags = hknpShape.FlagsEnum.IS_CONVEX_SHAPE | hknpShape.FlagsEnum.IS_CONVEX_POLYTOPE_SHAPE
        | hknpShape.FlagsEnum.SUPPORTS_COLLISIONS_WITH_INTERIOR_TRIANGLES | hknpShape.FlagsEnum.USE_SMALL_FACE_INDICES;

    /// <summary>A box's flags: with USE_NORMAL_TO_FIND_SUPPORT_PLANE (radius-0 box polytopes: DS3 1698, BB 5909).</summary>
    public const hknpShape.FlagsEnum BoxFlags = PolytopeFlags | hknpShape.FlagsEnum.USE_NORMAL_TO_FIND_SUPPORT_PLANE;

    /// <summary>
    /// The padding row of a plane list (every BB padding row, and DS3's when not left as garbage): a plane no point
    /// is outside of.
    /// </summary>
    public static readonly Vector4 PaddingPlane = new(0, 0, 0, BitConverter.Int32BitsToSingle(unchecked((int)0xFF7FFFEE)));

    /// <summary>The convex dispatch type (hknpCollisionDispatchType CONVEX; hk2014 stores it as a byte).</summary>
    public const byte ConvexDispatch = 1;

    /// <summary>
    /// A hull as a polytope: vertices padded to a multiple of four by repeating the last (W 0x3F000000 | index, the
    /// padding keeping the last vertex's index), a plane and face per hull face padded with PaddingPlane, a convex
    /// radius of 0 and mass properties for this mass.
    /// </summary>
    public static hknpConvexPolytopeShape BuildPolytope(ConvexHullBuilder.Hull hull, float mass, hknpShape.FlagsEnum flags = PolytopeFlags)
    {
        var faces = hull.Faces.Select(f => (f.Normal, f.D, f.Face)).ToList();
        var shape = Polytope(hull.Vertices.ToList(), faces, flags, (normal, face) => ConvexHullBuilder.MinHalfAngle(hull, normal, face));
        SetMassProperties(shape, mass, hull);
        return shape;
    }

    /// <summary>ER's box face order (as ConvexShapeBuilder.BuildBox): +A, -A, +B, -B, +C, -C; vertex bit 0/1/2 set is the minus side of A/B/C.</summary>
    private static readonly int[][] BoxFaces = [[2, 6, 4, 0], [1, 5, 7, 3], [1, 0, 4, 5], [7, 6, 2, 3], [3, 2, 0, 1], [7, 5, 4, 6]];

    /// <summary>
    /// A box as a polytope with the box flag: vertices centre ± hA·A ± hB·B ± hC·C, six faces (half angle 127),
    /// planes padded to eight, convex radius 0, mass properties for this mass.
    /// </summary>
    public static hknpConvexPolytopeShape BuildBox(Vector3 centre, Vector3[] axes, float[] half, float mass)
    {
        var vertices = Enumerable.Range(0, 8).Select(i => centre
            + axes[0] * half[0] * ((i & 1) == 0 ? 1 : -1)
            + axes[1] * half[1] * ((i & 2) == 0 ? 1 : -1)
            + axes[2] * half[2] * ((i & 4) == 0 ? 1 : -1)).ToList();
        var normals = new[] { axes[0], -axes[0], axes[1], -axes[1], axes[2], -axes[2] };
        var faces = normals.Select((n, k) => (n, -(Vector3.Dot(n, centre) + half[k / 2]), BoxFaces[k].ToList())).ToList();
        var shape = Polytope(vertices, faces, BoxFlags, (_, _) => 127);
        SetMassProperties(shape, mass);
        return shape;
    }

    private static hknpConvexPolytopeShape Polytope(List<Vector3> corners, List<(Vector3 Normal, float D, List<int> Face)> faces,
        hknpShape.FlagsEnum flags, Func<Vector3, List<int>, byte> halfAngle)
    {
        var shape = new hknpConvexPolytopeShape
        {
            m_flags = flags,
            m_numShapeKeyBits = 0,
            m_dispatchType = ConvexDispatch,
            m_convexRadius = 0,
            m_userData = 0
        };
        for (int i = 0; i < (corners.Count + 3) / 4 * 4; i++)
        {
            var k = Math.Min(i, corners.Count - 1);
            shape.m_vertices.Add(new Vector4(corners[k], BitConverter.Int32BitsToSingle(0x3F000000 | k)));
        }
        foreach (var (normal, d, face) in faces)
        {
            shape.m_planes.Add(new Vector4(normal, d));
            shape.m_faces.Add(new hknpConvexPolytopeShape.Face { m_firstIndex = (ushort)shape.m_indices.Count, m_numIndices = (byte)face.Count, m_minHalfAngle = halfAngle(normal, face) });
            shape.m_indices.AddRange(face.Select(i => (byte)i));
        }
        while (shape.m_planes.Count % 4 != 0) shape.m_planes.Add(PaddingPlane);
        return shape;
    }

    /// <summary>A polytope's mass properties for this mass, from the given hull or its own faces (key 0xF100, as hk2018).</summary>
    public static void SetMassProperties(hknpConvexPolytopeShape shape, float mass, ConvexHullBuilder.Hull hull = null)
    {
        var planes = shape.m_planes.Take(shape.m_faces.Count).ToList();
        hull ??= ConvexHullBuilder.FromPolytope(shape.m_vertices, planes, shape.m_faces.Select(f => (f.m_firstIndex, f.m_numIndices)).ToList(), shape.m_indices);
        var packed = MassPropertiesBuilder.FromHull(hull, mass);
        if (packed == null) return;

        var properties = new hknpShapeMassProperties();
        var c = properties.m_compressedMassProperties;
        Array.Copy(packed.CenterOfMass, c.m_centerOfMass, 4);
        Array.Copy(packed.Inertia, c.m_inertia, 4);
        Array.Copy(packed.MajorAxisSpace, c.m_majorAxisSpace, 4);
        c.m_mass = packed.Mass;
        c.m_volume = packed.Volume;
        shape.m_properties = new hkRefCountedProperties();
        shape.m_properties.m_entries.Add(new hkRefCountedProperties.Entry { m_object = properties, m_key = MassPropertiesBuilder.MassPropertiesKey, m_flags = 0 });
    }
}
#endif
