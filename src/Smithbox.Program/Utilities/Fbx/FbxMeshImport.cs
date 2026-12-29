#nullable enable
using StudioCore.Utilities.Interchange;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

namespace StudioCore.Utilities.Fbx;

/// <summary>Which way is up in the file: as its GlobalSettings say, or forced</summary>
public enum FbxImportUpAxis
{
    FromFile,
    YUp,

    /// <summary>Z up, -Y forward (Blender's own space)</summary>
    ZUp,
}

/// <summary>Where the imported meshes' origin goes</summary>
public enum FbxImportOrigin
{
    Keep,

    /// <summary>The centre of all meshes' bounds</summary>
    Centre,

    /// <summary>Centred across and front to back, standing on the ground (lowest point at height 0)</summary>
    Ground,
}

/// <summary>How a file's space becomes game space (Model Creation Plan §3.3)</summary>
public sealed class FbxMeshImportSettings
{
    /// <summary>The mirror into game space: the same one the FBX export uses, so export → edit → import round-trips</summary>
    public InterchangeHandedness Handedness = InterchangeHandedness.FlipZ;

    public FbxImportUpAxis UpAxis = FbxImportUpAxis.FromFile;

    /// <summary>Read the file's unit (UnitScaleFactor, cm per unit); off: one file unit is one metre</summary>
    public bool UseFileUnits = true;

    /// <summary>A further scale on top of the units</summary>
    public float Scale = 1;

    /// <summary>Only for meshes without a skin: moving a skinned mesh would part it from its bones</summary>
    public FbxImportOrigin Origin = FbxImportOrigin.Keep;

    public FbxMeshImportSettings Clone() => (FbxMeshImportSettings)MemberwiseClone();
}

/// <summary>A texture a material names, with where it was found on disk</summary>
public sealed class ImportedTexture
{
    /// <summary>The file found (absolute), or the path as the file wrote it when none was found</summary>
    public string Path = "";

    public bool Found;
}

public sealed class ImportedMaterial
{
    public string Name = "";

    /// <summary>By the FBX property the texture is connected to (DiffuseColor, NormalMap, Bump, SpecularColor...)</summary>
    public readonly Dictionary<string, ImportedTexture> Textures = new(StringComparer.Ordinal);

    /// <summary>The diffuse colour (linear, times DiffuseFactor), or null when the file gives none</summary>
    public Vector3? DiffuseColor;
}

/// <summary>One mesh in game space: one material, triangles, and per vertex what the file gave</summary>
public sealed class ImportedMesh
{
    public InterchangeMesh Mesh = new();

    /// <summary>Into <see cref="FbxMeshImportResult.Materials" /></summary>
    public int MaterialIndex;

    /// <summary>The FBX model the mesh comes from (a model with several materials gives a mesh per material)</summary>
    public string NodeName = "";

    /// <summary>Vertex colours (RGBA, 0–1), or null when the file has none</summary>
    public Vector4[]? Colors;

    /// <summary>A second UV set, or null</summary>
    public Vector2[]? UVs2;

    public bool Skinned => Mesh.Weights.Length > 0;
}

/// <summary>What an import read, and what it had to change or leave out</summary>
public sealed class FbxMeshImportResult
{
    public int Version;
    public string Creator = "";
    public string AxisSummary = "";

    public readonly List<ImportedMesh> Meshes = new();
    public readonly List<ImportedMaterial> Materials = new();

    /// <summary>The bones the skins use, in game space; empty without skins</summary>
    public InterchangeSkeleton Skeleton = new();

    /// <summary>Over all meshes, in game space</summary>
    public Vector3 BoundsMin, BoundsMax;

    public int Polygons, Triangles, ControlPoints;

    /// <summary>Polygons with fewer than three corners, skipped</summary>
    public int DegeneratePolygons;

    /// <summary>Layer elements with a mapping the reader doesn't take (ByEdge), left out</summary>
    public int UnsupportedLayers;

    /// <summary>Geometries that are not meshes (curves, blend shapes), or have no model</summary>
    public int SkippedGeometries;

    /// <summary>Vertices with more than four bones, cut to the four heaviest</summary>
    public int WeightsTrimmed;

    /// <summary>Vertices of skinned meshes no bone moves</summary>
    public int UnweightedVertices;

    /// <summary>Meshes whose normals were worked out from the faces, as the file had none</summary>
    public int GeneratedNormals;

    /// <summary>The origin setting was not applied, as the file has skinned meshes</summary>
    public bool OriginIgnored;
}

/// <summary>
///     Meshes, materials and skins of an FBX 7.x file as game-space <see cref="InterchangeMesh" />es (Model Creation
///     Plan §3.2): polygons triangulated as fans, vertices welded by control point, normal, UVs and colour, one mesh per
///     model and material. Undoes the FBX export's conventions: the handedness mirror, Y up, metres; triangles keep
///     the file's order (the mirror turns FBX's counter-clockwise front faces into the game's clockwise ones). UVs stay
///     as the file has them (V from the bottom), as in <see cref="InterchangeMesh" />.
/// </summary>
public static class FbxMeshImport
{
    public static FbxMeshImportResult Load(string path, FbxMeshImportSettings settings) =>
        Import(FbxScene.Read(FbxDocument.Load(path)), Path.GetDirectoryName(path), settings);

    /// <summary>File space (after the model's own transforms) to game space, as a row-vector matrix</summary>
    public static Matrix4x4 ToGame(FbxScene scene, FbxMeshImportSettings settings)
    {
        var axes = settings.UpAxis switch
        {
            FbxImportUpAxis.YUp => Axes(1, 1, 2, 1, 0, 1),
            FbxImportUpAxis.ZUp => Axes(2, 1, 1, -1, 0, 1),
            _ => Axes(scene.UpAxis, scene.UpAxisSign, scene.FrontAxis, scene.FrontAxisSign, scene.CoordAxis,
                scene.CoordAxisSign),
        };

        var units = settings.UseFileUnits ? (float)(scene.UnitScaleFactor / 100.0) : 1f;
        var mirror = settings.Handedness == InterchangeHandedness.FlipX
            ? Matrix4x4.CreateScale(-1, 1, 1)
            : Matrix4x4.CreateScale(1, 1, -1);

        return axes * Matrix4x4.CreateScale(units * settings.Scale) * mirror;
    }

    /// <summary>Each file axis sent to where its role is (up → Y, front → Z, across → X); identity when they clash</summary>
    private static Matrix4x4 Axes(int up, int upSign, int front, int frontSign, int coord, int coordSign)
    {
        if (up == front || up == coord || front == coord || new[] { up, front, coord }.Any(a => a is < 0 or > 2))
            return Matrix4x4.Identity;

        var m = Matrix4x4.Identity;
        void Row(int axis, int sign, Vector3 to)
        {
            var v = to * (sign < 0 ? -1 : 1);
            switch (axis)
            {
                case 0: m.M11 = v.X; m.M12 = v.Y; m.M13 = v.Z; break;
                case 1: m.M21 = v.X; m.M22 = v.Y; m.M23 = v.Z; break;
                default: m.M31 = v.X; m.M32 = v.Y; m.M33 = v.Z; break;
            }
        }

        Row(up, upSign, Vector3.UnitY);
        Row(front, frontSign, Vector3.UnitZ);
        Row(coord, coordSign, Vector3.UnitX);
        return m;
    }

    /// <summary>A model's geometric transform (moves its geometry only, not its children): S, then R (XYZ), then T</summary>
    private static Matrix4x4 Geometric(FbxModel m) =>
        Matrix4x4.CreateScale(m.Vector("GeometricScaling", Vector3.One)) *
        Matrix4x4.CreateFromQuaternion(FbxEuler.FromDegrees(m.Vector("GeometricRotation", Vector3.Zero), 0)) *
        Matrix4x4.CreateTranslation(m.Vector("GeometricTranslation", Vector3.Zero));

    public static FbxMeshImportResult Import(FbxScene scene, string? folder, FbxMeshImportSettings settings)
    {
        var result = new FbxMeshImportResult
        {
            Version = scene.Version,
            Creator = scene.Creator,
            AxisSummary = scene.AxisSummary(),
            SkippedGeometries = scene.OtherGeometries,
        };

        var toGame = ToGame(scene, settings);
        Matrix4x4.Invert(toGame, out var fromGame);

        // Materials, shared by the meshes that use them
        var materialIndex = new Dictionary<long, int>();
        int MaterialFor(FbxMaterial? m)
        {
            var key = m?.Id ?? long.MinValue;
            if (materialIndex.TryGetValue(key, out var i))
                return i;

            var imported = new ImportedMaterial { Name = m?.Name is { Length: > 0 } n ? n : "Default" };
            if (m != null)
            {
                foreach (var (property, texture) in m.Textures)
                    imported.Textures[property] = Resolve(texture, folder);

                if ((m.Properties.TryGetValue("DiffuseColor", out var diffuse) || m.Properties.TryGetValue("Diffuse", out diffuse)) && diffuse.Numbers.Length >= 3)
                {
                    var factor = m.Properties.TryGetValue("DiffuseFactor", out var f) ? (float)f.Number(0, 1) : 1f;
                    imported.DiffuseColor = diffuse.Vector(Vector3.One) * factor;
                }
            }

            materialIndex[key] = result.Materials.Count;
            result.Materials.Add(imported);
            return materialIndex[key];
        }

        // Bones, shared by the skins: every model a cluster links to
        var boneIndex = new Dictionary<long, int>();
        var boneWorlds = new List<Matrix4x4>();
        var boneModels = new List<FbxModel>();
        foreach (var cluster in scene.Geometries.Where(g => g.Skin != null).SelectMany(g => g.Skin!.Clusters))
        {
            if (cluster.Bone == null || boneIndex.ContainsKey(cluster.Bone.Id))
                continue;
            boneIndex[cluster.Bone.Id] = boneModels.Count;
            boneModels.Add(cluster.Bone);

            // The bind pose: the cluster's link, as the file stored it, in game space
            boneWorlds.Add(fromGame * cluster.TransformLink * toGame);
        }

        BuildSkeleton(result.Skeleton, boneModels, boneWorlds);

        foreach (var g in scene.Geometries)
        {
            if (g.Model == null || g.ControlPointCount == 0 || g.PolygonVertexIndex.Length == 0)
            {
                result.SkippedGeometries++;
                continue;
            }

            ImportGeometry(scene, g, toGame, MaterialFor, boneIndex, result);
        }

        ApplyOrigin(result, settings);
        return result;
    }

    private static ImportedTexture Resolve(FbxTexture texture, string? folder)
    {
        var candidates = new List<string>();
        if (texture.FileName.Length > 0)
            candidates.Add(texture.FileName);
        if (folder != null && texture.RelativeFileName.Length > 0)
            candidates.Add(Path.Combine(folder, texture.RelativeFileName));
        if (folder != null)
        {
            var name = Path.GetFileName((texture.FileName.Length > 0 ? texture.FileName : texture.RelativeFileName)
                .Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar));
            if (name.Length > 0)
                candidates.Add(Path.Combine(folder, name));
        }

        foreach (var c in candidates)
        {
            try
            {
                if (File.Exists(c))
                    return new ImportedTexture { Path = Path.GetFullPath(c), Found = true };
            }
            catch (ArgumentException)
            {
            }
        }

        return new ImportedTexture
        {
            Path = texture.FileName.Length > 0 ? texture.FileName : texture.RelativeFileName,
            Found = false,
        };
    }

    /// <summary>The joints' local rest transforms from their bind worlds; a joint's parent is its nearest bone ancestor</summary>
    private static void BuildSkeleton(InterchangeSkeleton skeleton, List<FbxModel> bones, List<Matrix4x4> worlds)
    {
        var index = bones.Select((b, i) => (b.Id, i)).ToDictionary(p => p.Id, p => p.i);
        for (var j = 0; j < bones.Count; j++)
        {
            var parent = -1;
            for (var a = bones[j].Parent; a != null; a = a.Parent)
            {
                if (index.TryGetValue(a.Id, out var p))
                {
                    parent = p;
                    break;
                }
            }

            var local = worlds[j];
            if (parent >= 0 && Matrix4x4.Invert(worlds[parent], out var inv))
                local = worlds[j] * inv;

            Matrix4x4.Decompose(local, out var scale, out var rotation, out var translation);
            skeleton.Joints.Add(new InterchangeJoint
            {
                Name = bones[j].Name,
                Parent = parent,
                Rest = new InterchangeTransform(translation, Quaternion.Normalize(rotation), scale),
            });
        }
    }

    private readonly record struct VertexKey(int ControlPoint, int Nx, int Ny, int Nz, int U, int V, int U2, int V2, int Color);

    private sealed class MeshBuilder
    {
        public readonly Dictionary<VertexKey, int> Lookup = new();
        public readonly List<int> ControlPoints = new();
        public readonly List<Vector3> Positions = new();
        public readonly List<Vector3> Normals = new();
        public readonly List<Vector2> UVs = new();
        public readonly List<Vector2> UVs2 = new();
        public readonly List<Vector4> Colors = new();
        public readonly List<int> Triangles = new();
    }

    private static int Q(double v) => (int)Math.Round(v * 100000.0);

    private static void ImportGeometry(FbxScene scene, FbxGeometry g, Matrix4x4 toGame, Func<FbxMaterial?, int> materialFor,
        Dictionary<long, int> boneIndex, FbxMeshImportResult result)
    {
        var model = g.Model!;
        var world = Geometric(model) * scene.World(model, null, 0) * toGame;

        // Normals: through the inverse transpose, so non-uniform scales keep them perpendicular
        Matrix4x4.Invert(world, out var inverse);
        var normalMatrix = Matrix4x4.Transpose(inverse);
        var keepOrder = world.GetDeterminant() < 0;

        var normals = g.Normals.FirstOrDefault(e => e.IsSupported);
        var uvs = g.UVs.FirstOrDefault(e => e.IsSupported);
        var uvs2 = g.UVs.Where(e => e.IsSupported).Skip(1).FirstOrDefault();
        var colors = g.Colors.FirstOrDefault(e => e.IsSupported);
        var materials = g.Materials is { IsSupported: true } ? g.Materials : null;
        result.UnsupportedLayers += g.Normals.Count(e => !e.IsSupported) + g.UVs.Count(e => !e.IsSupported) +
                                    g.Colors.Count(e => !e.IsSupported) + (g.Materials is { IsSupported: false } ? 1 : 0);
        var modelMaterials = scene.ModelMaterials.GetValueOrDefault(model.Id);

        // No normals in the file: smooth ones per control point, from the faces (file space, area-weighted)
        Vector3[]? cpNormals = null;
        if (normals == null)
        {
            cpNormals = FaceNormals(g);
            result.GeneratedNormals++;
        }

        result.ControlPoints += g.ControlPointCount;
        var builders = new SortedDictionary<int, MeshBuilder>();
        var corners = new List<(int Pv, int Cp)>();
        var polygon = 0;

        for (var pv = 0; pv < g.PolygonVertexIndex.Length; pv++)
        {
            var raw = g.PolygonVertexIndex[pv];
            var end = raw < 0;
            var cp = end ? ~raw : raw;
            corners.Add((pv, cp));
            if (!end)
                continue;

            result.Polygons++;
            if (corners.Count < 3 || corners.Any(c => c.Cp < 0 || c.Cp >= g.ControlPointCount))
            {
                result.DegeneratePolygons++;
                corners.Clear();
                polygon++;
                continue;
            }

            // The material of the polygon: its index into the model's materials
            var local = 0;
            if (materials != null)
            {
                var e = materials.Index(corners[0].Pv, corners[0].Cp, polygon);
                local = e >= 0 ? (int)materials.Value(e, 0) : 0;
            }

            var material = materialFor(modelMaterials != null && local >= 0 && local < modelMaterials.Count
                ? modelMaterials[local]
                : null);
            if (!builders.TryGetValue(material, out var b))
                builders[material] = b = new MeshBuilder();

            var ids = new int[corners.Count];
            for (var c = 0; c < corners.Count; c++)
                ids[c] = Corner(b, g, corners[c].Pv, corners[c].Cp, polygon, normals, uvs, uvs2, colors, cpNormals);

            // A fan from the first corner (convex polygons; FBX writers triangulate concave ones themselves)
            for (var c = 1; c + 1 < ids.Length; c++)
            {
                if (keepOrder)
                    b.Triangles.AddRange(new[] { ids[0], ids[c], ids[c + 1] });
                else
                    b.Triangles.AddRange(new[] { ids[0], ids[c + 1], ids[c] });
                result.Triangles++;
            }

            corners.Clear();
            polygon++;
        }

        // Skin weights per control point
        List<(int Bone, float Weight)>[]? influences = null;
        if (g.Skin != null)
        {
            influences = new List<(int, float)>[g.ControlPointCount];
            foreach (var cluster in g.Skin.Clusters)
            {
                if (cluster.Bone == null || !boneIndex.TryGetValue(cluster.Bone.Id, out var bone))
                    continue;
                for (var i = 0; i < cluster.Indexes.Length && i < cluster.Weights.Length; i++)
                {
                    var cp = cluster.Indexes[i];
                    if (cp < 0 || cp >= influences.Length || cluster.Weights[i] <= 0)
                        continue;
                    (influences[cp] ??= new List<(int, float)>()).Add((bone, (float)cluster.Weights[i]));
                }
            }
        }

        foreach (var (material, b) in builders)
        {
            var mesh = new InterchangeMesh
            {
                Name = builders.Count == 1 ? model.Name : $"{model.Name}_{result.Materials[material].Name}",
                Material = result.Materials[material].Name,
                Positions = b.Positions.Select(p => Vector3.Transform(p, world)).ToArray(),
                Normals = b.Normals.Select(n => SafeNormalize(Vector3.TransformNormal(n, normalMatrix))).ToArray(),
                UVs = uvs != null ? b.UVs.ToArray() : null,
                Triangles = b.Triangles.ToArray(),
            };

            if (influences != null)
            {
                mesh.Joints = new int[mesh.VertexCount * 4];
                mesh.Weights = new float[mesh.VertexCount * 4];
                for (var v = 0; v < mesh.VertexCount; v++)
                {
                    var list = influences[b.ControlPoints[v]];
                    if (list == null || list.Count == 0)
                    {
                        result.UnweightedVertices++;
                        continue;
                    }

                    var top = list.GroupBy(x => x.Bone).Select(x => (Bone: x.Key, Weight: x.Sum(y => y.Weight)))
                        .OrderByDescending(x => x.Weight).ToList();
                    if (top.Count > 4)
                        result.WeightsTrimmed++;
                    top = top.Take(4).ToList();
                    var sum = top.Sum(x => x.Weight);
                    for (var k = 0; k < top.Count; k++)
                    {
                        mesh.Joints[v * 4 + k] = top[k].Bone;
                        mesh.Weights[v * 4 + k] = sum > 0 ? top[k].Weight / sum : 0;
                    }
                }
            }

            result.Meshes.Add(new ImportedMesh
            {
                Mesh = mesh,
                MaterialIndex = material,
                NodeName = model.Name,
                Colors = colors != null ? b.Colors.ToArray() : null,
                UVs2 = uvs2 != null ? b.UVs2.ToArray() : null,
            });
        }
    }

    private static int Corner(MeshBuilder b, FbxGeometry g, int pv, int cp, int polygon, FbxLayerElement? normals,
        FbxLayerElement? uvs, FbxLayerElement? uvs2, FbxLayerElement? colors, Vector3[]? cpNormals)
    {
        var n = cpNormals != null ? cpNormals[cp] : Vector3.Zero;
        if (normals != null)
        {
            var e = normals.Index(pv, cp, polygon);
            if (e >= 0)
                n = new Vector3((float)normals.Value(e, 0), (float)normals.Value(e, 1), (float)normals.Value(e, 2));
        }

        Vector2 Uv(FbxLayerElement? layer)
        {
            if (layer == null)
                return Vector2.Zero;
            var e = layer.Index(pv, cp, polygon);
            return e >= 0 ? new Vector2((float)layer.Value(e, 0), (float)layer.Value(e, 1)) : Vector2.Zero;
        }

        var uv = Uv(uvs);
        var uv2 = Uv(uvs2);

        var color = Vector4.One;
        if (colors != null)
        {
            var e = colors.Index(pv, cp, polygon);
            if (e >= 0)
                color = new Vector4((float)colors.Value(e, 0), (float)colors.Value(e, 1), (float)colors.Value(e, 2),
                    (float)colors.Value(e, 3));
        }

        var key = new VertexKey(cp, Q(n.X), Q(n.Y), Q(n.Z), Q(uv.X), Q(uv.Y), Q(uv2.X), Q(uv2.Y),
            HashCode.Combine(Q(color.X), Q(color.Y), Q(color.Z), Q(color.W)));
        if (b.Lookup.TryGetValue(key, out var index))
            return index;

        index = b.Positions.Count;
        b.Lookup[key] = index;
        b.ControlPoints.Add(cp);
        b.Positions.Add(g.ControlPoint(cp));
        b.Normals.Add(n);
        b.UVs.Add(uv);
        b.UVs2.Add(uv2);
        b.Colors.Add(color);
        return index;
    }

    private static Vector3[] FaceNormals(FbxGeometry g)
    {
        var result = new Vector3[g.ControlPointCount];
        var polygon = new List<int>();
        foreach (var raw in g.PolygonVertexIndex)
        {
            polygon.Add(raw < 0 ? ~raw : raw);
            if (raw >= 0)
                continue;

            if (polygon.Count >= 3 && polygon.All(c => c >= 0 && c < result.Length))
            {
                var p0 = g.ControlPoint(polygon[0]);
                for (var i = 1; i + 1 < polygon.Count; i++)
                {
                    var face = Vector3.Cross(g.ControlPoint(polygon[i]) - p0, g.ControlPoint(polygon[i + 1]) - p0);
                    foreach (var c in new[] { polygon[0], polygon[i], polygon[i + 1] })
                        result[c] += face;
                }
            }

            polygon.Clear();
        }

        for (var i = 0; i < result.Length; i++)
            result[i] = SafeNormalize(result[i]);
        return result;
    }

    private static Vector3 SafeNormalize(Vector3 v) => v.LengthSquared() > 1e-20f ? Vector3.Normalize(v) : Vector3.UnitY;

    private static void ApplyOrigin(FbxMeshImportResult result, FbxMeshImportSettings settings)
    {
        void Bounds()
        {
            var all = result.Meshes.SelectMany(m => m.Mesh.Positions).ToList();
            result.BoundsMin = all.Count > 0 ? all.Aggregate(Vector3.Min) : Vector3.Zero;
            result.BoundsMax = all.Count > 0 ? all.Aggregate(Vector3.Max) : Vector3.Zero;
        }

        Bounds();
        if (settings.Origin == FbxImportOrigin.Keep || result.Meshes.Count == 0)
            return;
        if (result.Meshes.Any(m => m.Skinned))
        {
            result.OriginIgnored = true;
            return;
        }

        var centre = (result.BoundsMin + result.BoundsMax) / 2;
        var offset = settings.Origin == FbxImportOrigin.Ground ? new Vector3(centre.X, result.BoundsMin.Y, centre.Z) : centre;
        foreach (var m in result.Meshes)
        {
            for (var i = 0; i < m.Mesh.Positions.Length; i++)
                m.Mesh.Positions[i] -= offset;
        }

        Bounds();
    }
}
