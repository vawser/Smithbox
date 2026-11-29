using Havok.Shared;
using StudioCore.Editors.MapEditor;
using StudioCore.Utilities;
using System.Numerics;
using H15 = Havok.hk2015;
using H18 = Havok.hk2018;

namespace StudioCore.Port;

/// <summary>
/// DS1R object physics (hk2015 hkp rigid bodies) as ER asset physics (hk2018 hknp), Game Port.md §5.3. hkp and hknp
/// share no shape classes, so each body's shape is taken apart into points (box corners, convex vertices, cylinders,
/// capsules and spheres sampled, through the translate and transform wrappers) and rebuilt as the convex hull of them,
/// an hknp convex polytope in the layout ER's own have (aeg099_200: vertex W 0x3F000000 | index, faces counter-
/// clockwise, connectivity, mass properties); a body of several convex children gets one hull round all of them. A
/// single static mesh body goes through the Collision Editor's builder, as DS3's do. Bodies keep their name, transform,
/// motion type (fixed, keyframed, dynamic), mass, friction, restitution and damping; the rest is ER's pot template.
/// </summary>
public sealed partial class PortPhysics
{
    /// <summary>hknp polytope faces index their vertices with bytes.</summary>
    private const int MaxPolytopeVertices = 252;

    /// <summary>ER's polytopes use small (byte) face indices (USE_SMALL_FACE_INDICES).</summary>
    private const int MaxPolytopeFaces = 255;

    /// <summary>Points of a flat set, copied a distance either side of its plane.</summary>
    private static List<Vector3> Thicken(List<Vector3> points, float offset)
    {
        var a = points[0];
        var b = points.OrderByDescending(p => (p - a).LengthSquared()).First();
        var normal = points.Select(p => Vector3.Cross(b - a, p - a)).OrderByDescending(n => n.LengthSquared()).First();
        normal = normal.LengthSquared() > 1e-12f ? Vector3.Normalize(normal)
            : Vector3.Normalize(Vector3.Cross(b - a == Vector3.Zero ? Vector3.UnitX : b - a, Vector3.UnitY) + new Vector3(0, 0, 1e-3f));
        return points.SelectMany(p => new[] { p + normal * offset, p - normal * offset }).ToList();
    }


    private byte[] ConvertHkp(Havok.HavokDocument doc, Func<string, string> rename, string singleName, string label, PortObjectStats stats)
    {
        var bodies = doc.Objects.OfType<H15.hkpRigidBody>().ToList();
        string NameOf(H15.hkpRigidBody b) => bodies.Count == 1 && singleName != null ? singleName : rename(b.m_name ?? "");

        // hkpMotion types: 4 keyframed, 5 fixed, the others (1-3, 6, 7) dynamic. hknp: 0 static, 1 keyframed, 2 dynamic
        static byte MotionType(H15.hkpRigidBody b) => b.m_motion.m_type switch { 5 or 0 => 0, 4 => 1, _ => 2 };

        // One fixed mesh body: the Collision Editor's builder on the static asset template
        if (bodies.Count == 1 && MotionType(bodies[0]) == 0 && Havok.Builders.HkpMeshShapeRebuild.Read(bodies[0].m_collidable.m_shape) is { } mesh)
            return HkpStaticMesh(bodies[0], mesh, NameOf(bodies[0]), label, stats);

        // The intact state with no dynamic body: one static compressed mesh, as ER builds 400 of its 412 intact asset
        // bodies; mesh storages keep their surfaces, primitives become their hull's triangles (see Convert)
        if (singleName != null && bodies.All(b => MotionType(b) != 2))
        {
            var vertices = new List<Vector3>();
            var materials = new List<uint>();
            var kinds = new HashSet<string>();
            foreach (var b in bodies)
            {
                var transform = CollisionGeometry.BodyTransform(b);
                if (Havok.Builders.HkpMeshShapeRebuild.Read(b.m_collidable.m_shape) is { } storages)
                {
                    kinds.Add("mesh");
                    for (int s = 0; s < storages.StorageTriangles.Count; s++)
                    {
                        var m = HitConfig.Map(storages.StorageMaterials[s], out _);
                        foreach (var (a, c1, c2) in storages.StorageTriangles[s])
                        {
                            vertices.Add(Vector3.Transform(storages.StorageVertices[s][a], transform));
                            vertices.Add(Vector3.Transform(storages.StorageVertices[s][c1], transform));
                            vertices.Add(Vector3.Transform(storages.StorageVertices[s][c2], transform));
                            materials.Add(m);
                        }
                    }
                    continue;
                }
                var points = new List<Vector3>();
                var pieces = 0;
                CollectPoints(b.m_collidable.m_shape, Matrix4x4.Identity, points, ref pieces, kinds);
                var hull = PortHull.Build(points) ?? (points.Count >= 3 ? PortHull.Build(Thicken(points, 0.005f)) : null);
                if (hull == null) { Log.Warn($"{label}: body '{b.m_name}' gives no volume; left out of the intact mesh"); continue; }
                var surface = HitConfig.Map(0, out _);
                foreach (var (_, _, face) in hull.Faces)
                    for (int k = 1; k + 1 < face.Count; k++)
                    {
                        vertices.Add(Vector3.Transform(hull.Vertices[face[0]], transform));
                        vertices.Add(Vector3.Transform(hull.Vertices[face[k]], transform));
                        vertices.Add(Vector3.Transform(hull.Vertices[face[k + 1]], transform));
                        materials.Add(surface);
                    }
            }
            return BuildStaticMesh(vertices, materials, singleName, label, stats, $"intact state as one static mesh (from {string.Join(" + ", kinds.OrderBy(x => x))})");
        }

        var target = Havok.Files.HavokFile.Read(DynamicTemplate, Havok.HavokProfile.ER);
        var targetSystem = target.Objects.OfType<H18.hknpPhysicsSystemData>().First();
        var bodyTemplate = targetSystem.m_bodyCinfos[0];
        var materialTemplate = targetSystem.m_materials[0];
        var motionTemplate = targetSystem.m_motionProperties[0];
        var shapeTemplate = (H18.hknpConvexPolytopeShape)bodyTemplate.m_shape;
        var massKey = shapeTemplate.m_properties?.m_entries.FirstOrDefault(e => e.m_object is H18.hknpShapeMassProperties);
        targetSystem.m_bodyCinfos.Clear();
        targetSystem.m_materials.Clear();
        targetSystem.m_motionProperties.Clear();
        targetSystem.m_constraintCinfos.Clear();

        foreach (var b in bodies)
        {
            var body = (IHavokBody)b;
            var points = new List<Vector3>();
            var pieces = 0;
            var what = new HashSet<string>();
            CollectPoints(b.m_collidable.m_shape, Matrix4x4.Identity, points, ref pieces, what);
            var hull = PortHull.Build(points);
            // Over 96 points the hull is built from the most spread ones, so it needn't hold the others exactly
            var simplified = points.Count > 96;

            // A flat shape (a DS1R fragment box with a zero half extent): given a thickness of 1 cm
            if (hull == null && points.Count >= 3)
            {
                hull = PortHull.Build(Thicken(points, 0.005f));
                if (hull != null) stats.Note("physics body: flat shape given 1 cm thickness");
            }

            // A detailed hull (convex vertices with many small faces): rebuilt from 48 of its corners, spread out,
            // so its faces fit the polytope's small face indices
            if (hull != null && (hull.Vertices.Count > MaxPolytopeVertices || hull.Faces.Count > MaxPolytopeFaces))
            {
                var simpler = PortHull.Build(PortHull.Spread(hull.Vertices, 48));
                if (simpler != null && simpler.Faces.Count <= MaxPolytopeFaces)
                {
                    stats.Note($"physics body: hull simplified to 48 corners");
                    hull = simpler;
                    simplified = true;
                }
            }

            // A fixed or keyframed body of a several-body file (a breakable's base): a static mesh, as ER's are
            H18.hknpShape meshShape = null;
            if (MotionType(b) != 2)
            {
                var triangles = new List<Vector3>();
                var surfaces = new List<uint>();
                if (Havok.Builders.HkpMeshShapeRebuild.Read(b.m_collidable.m_shape) is { } storages)
                {
                    for (int s = 0; s < storages.StorageTriangles.Count; s++)
                        foreach (var (ta, tb, tc) in storages.StorageTriangles[s])
                        {
                            triangles.AddRange([storages.StorageVertices[s][ta], storages.StorageVertices[s][tb], storages.StorageVertices[s][tc]]);
                            surfaces.Add(HitConfig.Map(storages.StorageMaterials[s], out _));
                        }
                }
                else if (hull != null)
                    foreach (var (_, _, face) in hull.Faces)
                        for (int k = 1; k + 1 < face.Count; k++)
                        {
                            triangles.AddRange([hull.Vertices[face[0]], hull.Vertices[face[k]], hull.Vertices[face[k + 1]]]);
                            surfaces.Add(HitConfig.Map(0, out _));
                        }
                meshShape = MeshShape(triangles, surfaces);
            }

            if (meshShape == null && (hull == null || hull.Vertices.Count > MaxPolytopeVertices || hull.Faces.Count > MaxPolytopeFaces))
            {
                var why = hull == null ? $"no volume from {points.Count} points" : $"a hull of {hull.Vertices.Count} vertices and {hull.Faces.Count} faces (at most {MaxPolytopeVertices} and {MaxPolytopeFaces})";
                Log.Warn($"{label}: body '{b.m_name}' ({string.Join(", ", what)}) left out: {why}");
                stats.Note($"physics body left out: {why.Split(' ').Last()}");
                continue;
            }

            // The hull holds every point it was made from, and is closed (each face edge has a twin the other way)
            var reach = hull == null ? 1 : hull.Vertices.Max(p => p.Length()) + 1e-3f;
            // (within the hull's coarsest snapping tolerance, 1/60 of its size)
            var outside = simplified || hull == null ? 0 : points.Count(p => hull.Faces.Any(f => Vector3.Dot(f.Normal, p) + f.D > reach * 0.02f));
            Log.Check(hull == null || outside == 0 && PortHull.IsClosed(hull),
                $"{label}: body '{b.m_name}' hull holds its {points.Count} points ({outside} outside) and is closed");

            var motionType = MotionType(b);
            var inverseMass = b.m_motion.m_inertiaAndMassInv.W;
            var mass = motionType == 2 && inverseMass > 0 ? 1 / inverseMass : 0;
            var index = targetSystem.m_bodyCinfos.Count;

            var cinfo = Clone(bodyTemplate);
            cinfo.m_dragProperties = CopyDrag(bodyTemplate.m_dragProperties);
            // A box (most DS1R fragments): ER's box shape, as ER builds its fragments; else the hull as a polytope
            cinfo.m_shape = meshShape ?? (!simplified && TryBox(hull, out var boxCentre, out var boxAxes, out var boxHalf)
                ? BoxShape(boxCentre, boxAxes, boxHalf, mass > 0 ? mass : 1)
                : HullPolytope(hull, shapeTemplate, massKey, mass > 0 ? mass : 1));
            cinfo.m_name = NameOf(b);
            cinfo.m_motionType = motionType;
            cinfo.m_mass = mass;
            cinfo.m_position = new Vector4(body.Position, 1);
            var orientation = body.Orientation;
            cinfo.m_orientation = orientation.LengthSquared() < 1e-6f ? Quaternion.Identity : Quaternion.Normalize(orientation);
            cinfo.m_materialId = (ushort)index;
            cinfo.m_motionPropertiesId = (ushort)index;
            targetSystem.m_bodyCinfos.Add(cinfo);
            stats.Note(meshShape != null ? "physics body: fixed body of a several-body file as a static mesh" : $"physics body: {(motionType == 0 ? "static" : motionType == 1 ? "keyframed" : "dynamic")} hull of {string.Join(" + ", what.OrderBy(w => w))}{(pieces > 1 ? " (several convex pieces in one hull)" : "")}");

            var material = Clone(materialTemplate);
            material.m_dynamicFriction = b.m_material.m_friction;
            material.m_staticFriction = b.m_material.m_friction;
            material.m_restitution = b.m_material.m_restitution;
            targetSystem.m_materials.Add(material);

            var props = Clone(motionTemplate);
            if (motionType == 2)
            {
                if (b.m_motion.m_gravityFactor > 0) props.m_gravityFactor = b.m_motion.m_gravityFactor;
                props.m_linearDamping = b.m_motion.m_motionState.m_linearDamping;
                props.m_angularDamping = b.m_motion.m_motionState.m_angularDamping;
            }
            targetSystem.m_motionProperties.Add(props);
        }

        var constraints = doc.Objects.OfType<H15.hkpPhysicsSystem>().Sum(s => s.m_constraints.Count);
        if (constraints > 0)
        {
            Log.Warn($"{label}: {constraints} constraints left out");
            stats.Note("physics constraints left out");
        }
        if (targetSystem.m_bodyCinfos.Count == 0) return null;

        var written = Havok.Files.HavokFile.Write(target);
        Check(written, targetSystem.m_bodyCinfos.Select(x => x.m_name).ToList(), label);
        return written;
    }

    /// <summary>A fixed hkp mesh body, rebuilt in ER's class set with its surfaces remapped.</summary>
    private byte[] HkpStaticMesh(H15.hkpRigidBody body, Havok.Builders.HkpMeshShapeRebuild.Mesh mesh, string name, string label, PortObjectStats stats)
    {
        var transform = CollisionGeometry.BodyTransform(body);
        var vertices = new List<Vector3>();
        var materials = new List<uint>();
        for (int s = 0; s < mesh.StorageTriangles.Count; s++)
        {
            var m = HitConfig.Map(mesh.StorageMaterials[s], out _);
            foreach (var (a, b, c) in mesh.StorageTriangles[s])
            {
                vertices.Add(Vector3.Transform(mesh.StorageVertices[s][a], transform));
                vertices.Add(Vector3.Transform(mesh.StorageVertices[s][b], transform));
                vertices.Add(Vector3.Transform(mesh.StorageVertices[s][c], transform));
                materials.Add(m);
            }
        }
        if (materials.Count == 0) { Log.Warn($"{label}: static mesh with no triangles"); return null; }

        var template = Havok.Files.HavokFile.Read(StaticTemplate, Havok.HavokProfile.ER);
        if (!CollisionEditorShapes.MakeNewCollision(template, "000", vertices, Enumerable.Range(0, vertices.Count).ToList(), materials))
        {
            Log.Warn($"{label}: the Collision Editor's builder refused the mesh ({materials.Count} triangles)");
            return null;
        }
        foreach (var b in template.Objects.OfType<H18.hknpBodyCinfo>()) b.m_name = name;
        stats.Note("physics body: static mesh (rebuilt)");
        var written = Havok.Files.HavokFile.Write(template);
        Check(written, [name], label);
        return written;
    }

    /// <summary>
    /// The points of an hkp shape in its body's space: through the translate, transform and MOPP wrappers; boxes by
    /// their corners, convex shapes by their vertices, round shapes sampled; anything else by its triangles.
    /// </summary>
    private static void CollectPoints(object shape, Matrix4x4 transform, List<Vector3> points, ref int pieces, HashSet<string> what)
    {
        switch (shape)
        {
            case null:
                return;
            case IHavokCompoundShape compound:
                foreach (var (child, local) in compound.Instances)
                    CollectPoints(child, local * transform, points, ref pieces, what);
                return;
            case IHavokBox box:
            {
                pieces++;
                what.Add("box");
                var h = box.HalfExtents;
                for (int c = 0; c < 8; c++)
                    points.Add(Vector3.Transform(new Vector3((c & 1) == 0 ? h.X : -h.X, (c & 2) == 0 ? h.Y : -h.Y, (c & 4) == 0 ? h.Z : -h.Z), transform));
                return;
            }
            case IHavokConvexPoints convex:
                pieces++;
                what.Add("convex vertices");
                points.AddRange(convex.Points.Select(p => Vector3.Transform(p, transform)));
                return;
            case IHavokCylinder cylinder:
                pieces++;
                what.Add("cylinder");
                Ring(cylinder.A, cylinder.B, cylinder.Radius, transform, points);
                return;
            case IHavokCapsule capsule:
            {
                pieces++;
                what.Add("capsule");
                var axis = capsule.B - capsule.A;
                var dir = axis.LengthSquared() > 1e-12f ? Vector3.Normalize(axis) : Vector3.UnitY;
                // Rings at the ends and two latitudes of each cap, and the cap tips
                Ring(capsule.A, capsule.B, capsule.Radius, transform, points);
                foreach (var lat in new[] { 0.5f, 0.85f })
                {
                    var r = capsule.Radius * MathF.Sqrt(1 - lat * lat);
                    Ring(capsule.A - dir * capsule.Radius * lat, capsule.B + dir * capsule.Radius * lat, r, transform, points);
                }
                points.Add(Vector3.Transform(capsule.A - dir * capsule.Radius, transform));
                points.Add(Vector3.Transform(capsule.B + dir * capsule.Radius, transform));
                return;
            }
            case IHavokSphere sphere:
                pieces++;
                what.Add("sphere");
                foreach (var d in SphereDirections)
                    points.Add(Vector3.Transform(d * sphere.Radius, transform));
                return;
            default:
            {
                var triangles = new List<Vector3>();
                try { CollisionGeometry.AppendTriangles(shape, transform, triangles); } catch { }
                if (triangles.Count == 0) { what.Add($"{shape.GetType().Name} (no points)"); return; }
                pieces++;
                what.Add($"{shape.GetType().Name} triangles");
                points.AddRange(triangles);
                return;
            }
        }
    }

    /// <summary>Two rings of 16 points round the segment A-B, at A and at B.</summary>
    private static void Ring(Vector3 a, Vector3 b, float radius, Matrix4x4 transform, List<Vector3> points)
    {
        var axis = b - a;
        var dir = axis.LengthSquared() > 1e-12f ? Vector3.Normalize(axis) : Vector3.UnitY;
        var u = Vector3.Normalize(Vector3.Cross(MathF.Abs(dir.X) < 0.9f ? Vector3.UnitX : Vector3.UnitY, dir));
        var v = Vector3.Cross(dir, u);
        for (int i = 0; i < 16; i++)
        {
            var angle = i * MathF.PI * 2 / 16;
            var offset = (u * MathF.Cos(angle) + v * MathF.Sin(angle)) * radius;
            points.Add(Vector3.Transform(a + offset, transform));
            points.Add(Vector3.Transform(b + offset, transform));
        }
    }

    /// <summary>26 directions: the cube's faces, edges and corners, normalised.</summary>
    private static readonly Vector3[] SphereDirections = Enumerable.Range(0, 27).Where(i => i != 13)
        .Select(i => Vector3.Normalize(new Vector3(i % 3 - 1, i / 3 % 3 - 1, i / 9 - 1))).ToArray();

    /// <summary>
    /// A hull as an ER convex polytope: the template's flags, type and dispatch; vertices padded to a multiple of four
    /// (W 0x3F000000 | index), a plane and face per hull face, connectivity, the penetration margin as DS3's are given
    /// it, a convex radius of 0 (the hull is the shape), and mass properties for this mass.
    /// </summary>
    private static H18.hknpConvexPolytopeShape HullPolytope(PortHull.Hull hull, H18.hknpConvexPolytopeShape template, H18.hkRefCountedProperties.Entry massKey, float mass)
    {
        var vertices = hull.Vertices.ToList();
        while (vertices.Count % 4 != 0) vertices.Add(vertices[^1]);

        // A plain polytope, as aeg099_200's intact body is: the template body (the pot's broken state) is an
        // hknpBoxShape, whose BOX type and USE_NORMAL_TO_FIND_SUPPORT_PLANE flag on a polytope without the box's m_obb
        // crashed ER (2026-11-29)
        var shape = new H18.hknpConvexPolytopeShape
        {
            m_flags = template.m_flags & ~H18.hknpShape.FlagsEnum.USE_NORMAL_TO_FIND_SUPPORT_PLANE,
            m_type = H18.hknpShapeType.Enum.CONVEX_POLYTOPE,
            m_numShapeKeyBits = 0,
            m_dispatchType = H18.hknpCollisionDispatchType.Enum.CONVEX,
            m_convexRadius = 0,
            m_userData = 0,
            m_vertices = vertices.Select((v, i) => new Vector4(v, BitConverter.Int32BitsToSingle(0x3F000000 | i))).ToList(),
            m_planes = hull.Faces.Select(f => new Vector4(f.Normal, f.D)).ToList()
        };

        foreach (var (normal, _, face) in hull.Faces)
        {
            shape.m_faces.Add(new H18.hknpConvexPolytopeShape.Face { m_firstIndex = (ushort)shape.m_indices.Count, m_numIndices = (byte)face.Count, m_minHalfAngle = MinHalfAngle(hull, normal, face) });
            shape.m_indices.AddRange(face.Select(i => (byte)i));
        }

        var faces = shape.m_faces.Select(f => (f.m_firstIndex, f.m_numIndices)).ToList();
        var (vertexEdges, faceLinks) = PolytopeConnectivity.Build(faces, shape.m_indices, vertices);
        shape.m_connectivity = new H18.hknpConvexPolytopeShape.Connectivity
        {
            m_vertexEdges = vertexEdges.Select(e => new H18.hknpConvexPolytopeShape.Connectivity.Edge { m_faceIndex = e.Face, m_edgeIndex = e.Edge }).ToList(),
            m_faceLinks = faceLinks.Select(e => new H18.hknpConvexPolytopeShape.Connectivity.Edge { m_faceIndex = e.Face, m_edgeIndex = e.Edge }).ToList()
        };
        shape.m_maxAllowedPenetration = MaxAllowedPenetration(shape.m_vertices, shape.m_planes, 0);
        SetMassProperties(shape, mass, hull);
        return shape;
    }

    /// <summary>
    /// Whether a hull is a box: six four-sided faces whose normals are three opposite pairs at right angles. Gives its
    /// centre, right-handed unit axes and half extents.
    /// </summary>
    private static bool TryBox(PortHull.Hull hull, out Vector3 centre, out Vector3[] axes, out float[] half)
    {
        centre = default;
        axes = null;
        half = null;
        if (hull == null || hull.Vertices.Count != 8 || hull.Faces.Count != 6 || hull.Faces.Any(f => f.Face.Count != 4)) return false;
        var normals = hull.Faces.Select(f => Vector3.Normalize(f.Normal)).ToList();
        var picked = new List<Vector3>();
        foreach (var n in normals)
        {
            if (picked.Any(p => Vector3.Dot(p, n) < -0.9999f)) continue;
            if (!normals.Any(o => Vector3.Dot(o, n) < -0.9999f)) return false;
            picked.Add(n);
        }
        if (picked.Count != 3) return false;
        for (int i = 0; i < 3; i++)
            for (int j = i + 1; j < 3; j++)
                if (MathF.Abs(Vector3.Dot(picked[i], picked[j])) > 1e-3f) return false;
        if (Vector3.Dot(Vector3.Cross(picked[0], picked[1]), picked[2]) < 0) picked[2] = -picked[2];

        var c = hull.Vertices.Aggregate(Vector3.Zero, (s, v) => s + v) / 8;
        centre = c;
        axes = picked.ToArray();
        half = axes.Select(a => hull.Vertices.Max(v => MathF.Abs(Vector3.Dot(v - c, a)))).ToArray();
        return half.All(h => h > 1e-5f);
    }

    /// <summary>ER's box faces (aeg099_200): +A, -A, +B, -B, +C, -C; vertex bit 0/1/2 set is the minus side of A/B/C.</summary>
    private static readonly int[][] BoxFaces = [[2, 6, 4, 0], [1, 5, 7, 3], [1, 0, 4, 5], [7, 6, 2, 3], [3, 2, 0, 1], [7, 5, 4, 6]];

    /// <summary>
    /// An ER box shape (hknpBoxShape), as ER builds 608 of its 662 moving fragments (PortHarness physcheck), in the layout
    /// read from aeg099_200 (PortHarness obb): m_obb rows 1-3 the unit axes with their half extent in column 4, row 4
    /// the centre and 0.5; vertices centre ± hA·A ± hB·B ± hC·C (W 0x3F000000 | index), the fixed face and plane order,
    /// box flags and type, convex radius 0, every face's half angle 127; mass properties for this mass.
    /// </summary>
    private static H18.hknpBoxShape BoxShape(Vector3 centre, Vector3[] axes, float[] half, float mass)
    {
        var vertices = Enumerable.Range(0, 8).Select(i => centre
            + axes[0] * half[0] * ((i & 1) == 0 ? 1 : -1)
            + axes[1] * half[1] * ((i & 2) == 0 ? 1 : -1)
            + axes[2] * half[2] * ((i & 4) == 0 ? 1 : -1)).ToList();
        var normals = new[] { axes[0], -axes[0], axes[1], -axes[1], axes[2], -axes[2] };
        var box = new H18.hknpBoxShape
        {
            m_flags = H18.hknpShape.FlagsEnum.IS_CONVEX_SHAPE | H18.hknpShape.FlagsEnum.IS_CONVEX_POLYTOPE_SHAPE | H18.hknpShape.FlagsEnum.SUPPORTS_COLLISIONS_WITH_INTERIOR_TRIANGLES
                | H18.hknpShape.FlagsEnum.USE_NORMAL_TO_FIND_SUPPORT_PLANE | H18.hknpShape.FlagsEnum.USE_SMALL_FACE_INDICES | H18.hknpShape.FlagsEnum.IS_SDF_EDGE_COLLISION_ENABLED,
            m_type = H18.hknpShapeType.Enum.BOX,
            m_numShapeKeyBits = 0,
            m_dispatchType = H18.hknpCollisionDispatchType.Enum.CONVEX,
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
            box.m_faces.Add(new H18.hknpConvexPolytopeShape.Face { m_firstIndex = (ushort)box.m_indices.Count, m_numIndices = 4, m_minHalfAngle = 127 });
            box.m_indices.AddRange(face.Select(i => (byte)i));
        }
        var (vertexEdges, faceLinks) = PolytopeConnectivity.Build(box.m_faces.Select(f => (f.m_firstIndex, f.m_numIndices)).ToList(), box.m_indices, vertices);
        box.m_connectivity = new H18.hknpConvexPolytopeShape.Connectivity
        {
            m_vertexEdges = vertexEdges.Select(e => new H18.hknpConvexPolytopeShape.Connectivity.Edge { m_faceIndex = e.Face, m_edgeIndex = e.Edge }).ToList(),
            m_faceLinks = faceLinks.Select(e => new H18.hknpConvexPolytopeShape.Connectivity.Edge { m_faceIndex = e.Face, m_edgeIndex = e.Edge }).ToList()
        };
        box.m_maxAllowedPenetration = MaxAllowedPenetration(box.m_vertices, box.m_planes, 0);
        SetMassProperties(box, mass);
        return box;
    }

    /// <summary>A plane scaled to a unit normal (a zero one is left as it is).</summary>
    private static Vector4 UnitPlane(Vector4 p)
    {
        var length = new Vector3(p.X, p.Y, p.Z).Length();
        return length > 1e-6f ? p / length : p;
    }

    /// <summary>The ER mass properties key (hkRefCountedProperties entry key of hknpShapeMassProperties, aeg099_200).</summary>
    private const ushort MassPropertiesKey = 0xF100;

    /// <summary>
    /// A shape's mass properties computed from its geometry for this mass, replacing any it has: a polytope's from its
    /// faces (or the given hull), a sphere's from its radius. Principal moments, the axes' rotation (hkPackedUnitVector:
    /// 0x8000 + 30000 x component, read from aeg099_200), the centre of mass, volume and mass. Other shapes (meshes)
    /// are left as they are.
    /// </summary>
    private static void SetMassProperties(H18.hknpShape shape, float mass, PortHull.Hull hull = null)
    {
        float volume;
        Vector3 centre, moments;
        Quaternion axes;
        if (shape is H18.hknpConvexPolytopeShape cp)
        {
            hull ??= new PortHull.Hull
            {
                Vertices = cp.m_vertices.Select(v => new Vector3(v.X, v.Y, v.Z)).ToList(),
                Faces = cp.m_faces.Select((f, i) => (Normal: i < cp.m_planes.Count ? new Vector3(cp.m_planes[i].X, cp.m_planes[i].Y, cp.m_planes[i].Z) : Vector3.Zero,
                    D: i < cp.m_planes.Count ? cp.m_planes[i].W : 0f,
                    Face: Enumerable.Range(f.m_firstIndex, f.m_numIndices).Select(k => (int)cp.m_indices[k]).ToList())).ToList()
            };
            (volume, centre, var inertia) = PortHull.Mass(hull, mass);
            if (!(volume > 0)) return;
            (moments, axes) = PortHull.Principal(inertia);
        }
        else if (shape is H18.hknpSphereShape sphere && sphere.m_vertices.Count > 0)
        {
            var r = sphere.m_convexRadius;
            volume = 4f / 3 * MathF.PI * r * r * r;
            centre = new Vector3(sphere.m_vertices[0].X, sphere.m_vertices[0].Y, sphere.m_vertices[0].Z);
            moments = new Vector3(0.4f * mass * r * r);
            axes = Quaternion.Identity;
            if (!(volume > 0)) return;
        }
        else return;

        // ER stores the moments 1.5 times the solid's (Havok's MassConfig inertia factor): PortHarness masscheck, 294
        // ER polytopes and boxes, ratio 1.5 at the median, centres and volumes equal
        moments *= 1.5f;
        var properties = new H18.hknpShapeMassProperties();
        var c = properties.m_compressedMassProperties;
        HavokFieldScale.Pack(c.m_centerOfMass.m_values, centre);
        HavokFieldScale.Pack(c.m_inertia.m_values, moments);
        float[] q = [axes.X, axes.Y, axes.Z, axes.W];
        for (int i = 0; i < 4; i++)
            c.m_majorAxisSpace[i] = unchecked((short)(ushort)Math.Clamp((int)MathF.Round(q[i] * 30000) + 0x8000, 0, 0xFFFF));
        c.m_mass = mass;
        c.m_volume = volume;
        shape.m_properties = new H18.hkRefCountedProperties();
        shape.m_properties.m_entries.Add(new H18.hkRefCountedProperties.Entry { m_object = properties, m_key = MassPropertiesKey, m_flags = 0 });
    }

    /// <summary>
    /// A face's smallest half angle to its neighbours over its edges, as a byte where 45 degrees is 127 (an ER box's
    /// faces all hold 127): 255 x half angle / 90 degrees.
    /// </summary>
    private static byte MinHalfAngle(PortHull.Hull hull, Vector3 normal, List<int> face)
    {
        var min = MathF.PI / 2;
        for (int e = 0; e < face.Count; e++)
        {
            int a = face[e], b = face[(e + 1) % face.Count];
            foreach (var (other, _, of) in hull.Faces)
            {
                if (other == normal) continue;
                var k = of.IndexOf(b);
                if (k < 0 || of[(k + 1) % of.Count] != a) continue;
                var half = MathF.Acos(Math.Clamp(Vector3.Dot(normal, other), -1, 1)) / 2;
                min = MathF.Min(min, half);
            }
        }
        // At most 127, as every ER polytope's (PortHarness polycheck: 121 ER polytopes, max 127; 173 came out here
        // for sharp edges)
        return (byte)Math.Clamp((int)MathF.Floor(min / (MathF.PI / 2) * 255), 0, 127);
    }
}
