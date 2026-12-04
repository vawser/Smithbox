// The collision editors' convex shapes (hull polytopes and boxes, with mass properties) in a class set's own
// classes. The geometry is class-set free in Havok.Shared/Builders (ConvexHullBuilder, PolytopeConnectivity,
// MassPropertiesBuilder). Moved from the ER port (PortPhysicsHkp), where they were checked against ER's own shapes
// (PortHarness polycheck, masscheck). hk2016 (SDT) and hk2018 (ER, NR, DB_NT) share it: their convex classes have the
// same fields, and ModelCollisionSurvey rebuild matched every game (Collision Shape Types Plan.md §9).
#if HK2016
namespace Havok.hk2016.Builders;
#elif HK2018
namespace Havok.hk2018.Builders;
#endif

using System.Numerics;
using Havok.Builders;

public static class ConvexShapeBuilder
{
    /// <summary>
    /// ER's plain polytope flags: 3529 of 3770 ER asset polytopes (the rest leave out IS_SDF_EDGE_COLLISION_ENABLED;
    /// ModelCollisionSurvey census). Never USE_NORMAL_TO_FIND_SUPPORT_PLANE on a polytope: that is a box's flag and
    /// needs the box's m_obb (a polytope with it crashed ER, 2026-11-29).
    /// </summary>
    public const hknpShape.FlagsEnum PolytopeFlags = hknpShape.FlagsEnum.IS_CONVEX_SHAPE | hknpShape.FlagsEnum.IS_CONVEX_POLYTOPE_SHAPE
        | hknpShape.FlagsEnum.SUPPORTS_COLLISIONS_WITH_INTERIOR_TRIANGLES | hknpShape.FlagsEnum.USE_SMALL_FACE_INDICES
        | hknpShape.FlagsEnum.IS_SDF_EDGE_COLLISION_ENABLED;

    /// <summary>ER's box flags (22,414 of 24,756 dynamic ER asset boxes; the rest without IS_SDF_EDGE_COLLISION_ENABLED).</summary>
    public const hknpShape.FlagsEnum BoxFlags = PolytopeFlags | hknpShape.FlagsEnum.USE_NORMAL_TO_FIND_SUPPORT_PLANE;

    /// <summary>
    /// A hull as a convex polytope: vertices padded to a multiple of four by repeating the last (W 0x3F000000 | index,
    /// the padding keeping the last vertex's index), a plane and face per
    /// hull face, connectivity, the penetration margin, a convex radius of 0 (the hull is the shape), and mass
    /// properties for this mass. Flags: PolytopeFlags unless given (USE_NORMAL_TO_FIND_SUPPORT_PLANE is always left out).
    /// </summary>
    public static hknpConvexPolytopeShape BuildPolytope(ConvexHullBuilder.Hull hull, float mass, hknpShape.FlagsEnum? flags = null)
    {
        var vertices = hull.Vertices.ToList();
        while (vertices.Count % 4 != 0) vertices.Add(vertices[^1]);

        var shape = new hknpConvexPolytopeShape
        {
            m_flags = (flags ?? PolytopeFlags) & ~hknpShape.FlagsEnum.USE_NORMAL_TO_FIND_SUPPORT_PLANE,
            m_type = hknpShapeType.Enum.CONVEX_POLYTOPE,
            m_numShapeKeyBits = 0,
            m_dispatchType = hknpCollisionDispatchType.Enum.CONVEX,
            m_convexRadius = 0,
            m_userData = 0,
            // The padding repeats the last vertex with its W (ER 71 of 71 padded polytopes, DS3 the same)
            m_vertices = vertices.Select((v, i) => new Vector4(v, BitConverter.Int32BitsToSingle(0x3F000000 | Math.Min(i, hull.Vertices.Count - 1)))).ToList(),
            m_planes = hull.Faces.Select(f => new Vector4(f.Normal, f.D)).ToList()
        };

        foreach (var (normal, _, face) in hull.Faces)
        {
            shape.m_faces.Add(new hknpConvexPolytopeShape.Face { m_firstIndex = (ushort)shape.m_indices.Count, m_numIndices = (byte)face.Count, m_minHalfAngle = ConvexHullBuilder.MinHalfAngle(hull, normal, face) });
            shape.m_indices.AddRange(face.Select(i => (byte)i));
        }

        SetConnectivity(shape, vertices);
        shape.m_maxAllowedPenetration = ConvexHullBuilder.MaxAllowedPenetration(shape.m_vertices, shape.m_planes, 0);
        SetMassProperties(shape, mass, hull);
        return shape;
    }

    /// <summary>ER's box faces (aeg099_200): +A, -A, +B, -B, +C, -C; vertex bit 0/1/2 set is the minus side of A/B/C.</summary>
    private static readonly int[][] BoxFaces = [[2, 6, 4, 0], [1, 5, 7, 3], [1, 0, 4, 5], [7, 6, 2, 3], [3, 2, 0, 1], [7, 5, 4, 6]];

    /// <summary>
    /// A box shape (hknpBoxShape) in the layout read from aeg099_200 (PortHarness obb): m_obb rows 1-3 the unit axes
    /// with their half extent in column 4, row 4 the centre and 0.5; vertices centre ± hA·A ± hB·B ± hC·C (W 0x3F000000
    /// | index), the fixed face and plane order, box flags and type, convex radius 0, every face's half angle 127; mass
    /// properties for this mass.
    /// </summary>
    public static hknpBoxShape BuildBox(Vector3 centre, Vector3[] axes, float[] half, float mass)
    {
        var vertices = Enumerable.Range(0, 8).Select(i => centre
            + axes[0] * half[0] * ((i & 1) == 0 ? 1 : -1)
            + axes[1] * half[1] * ((i & 2) == 0 ? 1 : -1)
            + axes[2] * half[2] * ((i & 4) == 0 ? 1 : -1)).ToList();
        var normals = new[] { axes[0], -axes[0], axes[1], -axes[1], axes[2], -axes[2] };
        var box = new hknpBoxShape
        {
            m_flags = BoxFlags,
            m_type = hknpShapeType.Enum.BOX,
            m_numShapeKeyBits = 0,
            m_dispatchType = hknpCollisionDispatchType.Enum.CONVEX,
            m_convexRadius = 0,
            m_userData = 0,
            m_vertices = vertices.Select((v, i) => new Vector4(v, BitConverter.Int32BitsToSingle(0x3F000000 | i))).ToList(),
            m_planes = normals.Select((n, k) => new Vector4(n, -(Vector3.Dot(n, centre) + half[k / 2]))).ToList(),
            m_obb = new Matrix4x4(
                axes[0].X, axes[0].Y, axes[0].Z, half[0],
                axes[1].X, axes[1].Y, axes[1].Z, half[1],
                axes[2].X, axes[2].Y, axes[2].Z, half[2],
                centre.X, centre.Y, centre.Z, 0.5f)
        };
        foreach (var face in BoxFaces)
        {
            box.m_faces.Add(new hknpConvexPolytopeShape.Face { m_firstIndex = (ushort)box.m_indices.Count, m_numIndices = 4, m_minHalfAngle = 127 });
            box.m_indices.AddRange(face.Select(i => (byte)i));
        }
        SetConnectivity(box, vertices);
        box.m_maxAllowedPenetration = ConvexHullBuilder.MaxAllowedPenetration(box.m_vertices, box.m_planes, 0);
        SetMassProperties(box, mass);
        return box;
    }

    /// <summary>The box a hull is, if it is one (see ConvexHullBuilder.TryBox); else null.</summary>
    public static hknpBoxShape TryBuildBox(ConvexHullBuilder.Hull hull, float mass)
    {
        return ConvexHullBuilder.TryBox(hull, out var centre, out var axes, out var half) ? BuildBox(centre, axes, half, mass) : null;
    }

    /// <summary>A polytope's connectivity rebuilt from its faces.</summary>
    public static void SetConnectivity(hknpConvexPolytopeShape shape, List<Vector3> vertices)
    {
        var faces = shape.m_faces.Select(f => (f.m_firstIndex, f.m_numIndices)).ToList();
        var (vertexEdges, faceLinks) = PolytopeConnectivity.Build(faces, shape.m_indices, vertices);
        shape.m_connectivity = new hknpConvexPolytopeShape.Connectivity
        {
            m_vertexEdges = vertexEdges.Select(e => new hknpConvexPolytopeShape.Connectivity.Edge { m_faceIndex = e.Face, m_edgeIndex = e.Edge }).ToList(),
            m_faceLinks = faceLinks.Select(e => new hknpConvexPolytopeShape.Connectivity.Edge { m_faceIndex = e.Face, m_edgeIndex = e.Edge }).ToList()
        };
    }

    /// <summary>
    /// A shape's mass properties computed from its geometry for this mass, replacing any it has: a polytope's from its
    /// faces (or the given hull), a sphere's from its radius. Other shapes (meshes) are left as they are.
    /// </summary>
    public static void SetMassProperties(hknpShape shape, float mass, ConvexHullBuilder.Hull hull = null)
    {
        MassPropertiesBuilder.Packed packed;
        if (shape is hknpConvexPolytopeShape cp)
        {
            hull ??= ConvexHullBuilder.FromPolytope(cp.m_vertices, cp.m_planes, cp.m_faces.Select(f => (f.m_firstIndex, f.m_numIndices)).ToList(), cp.m_indices);
            packed = MassPropertiesBuilder.FromHull(hull, mass);
        }
        else if (shape is hknpSphereShape sphere && sphere.m_vertices.Count > 0)
        {
            packed = MassPropertiesBuilder.FromSphere(new Vector3(sphere.m_vertices[0].X, sphere.m_vertices[0].Y, sphere.m_vertices[0].Z), sphere.m_convexRadius, mass);
        }
        else return;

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
}
