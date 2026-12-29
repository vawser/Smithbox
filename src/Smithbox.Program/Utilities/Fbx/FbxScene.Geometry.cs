#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace StudioCore.Utilities.Fbx;

/// <summary>
///     One layer element of a Geometry (normals, UVs, colours, material indices): its values and how they map onto the
///     mesh. <see cref="Index" /> picks the value for a polygon vertex, control point or polygon.
/// </summary>
public sealed class FbxLayerElement
{
    public string Name = "";

    /// <summary>ByPolygonVertex, ByControlPoint (ByVertice), ByPolygon, AllSame, or another (unsupported) mapping</summary>
    public string Mapping = "";

    /// <summary>Direct, or IndexToDirect (Index in old files)</summary>
    public string Reference = "";

    public double[] Data = Array.Empty<double>();
    public int[] Indices = Array.Empty<int>();

    /// <summary>Values per entry: 3 for normals, 2 for UVs, 4 for colours, 1 for material indices</summary>
    public int Stride = 1;

    public bool IsSupported => Mapping is "ByPolygonVertex" or "ByControlPoint" or "ByVertice" or "ByVertex" or
        "ByPolygon" or "AllSame";

    /// <summary>The entry for a polygon vertex (its control point and polygon given too), or -1 when out of range</summary>
    public int Index(int polygonVertex, int controlPoint, int polygon)
    {
        var i = Mapping switch
        {
            "ByPolygonVertex" => polygonVertex,
            "ByControlPoint" or "ByVertice" or "ByVertex" => controlPoint,
            "ByPolygon" => polygon,
            "AllSame" => 0,
            _ => -1,
        };
        if (i < 0)
            return -1;

        if (Reference is "IndexToDirect" or "Index" && Indices.Length > 0)
            i = i < Indices.Length ? Indices[i] : -1;

        return i >= 0 && (i + 1) * Stride <= Data.Length ? i : -1;
    }

    public double Value(int entry, int component) => Data[entry * Stride + component];
}

/// <summary>A Geometry of type Mesh: control points, polygons (negative index ends a polygon) and layer elements</summary>
public sealed class FbxGeometry
{
    public long Id;
    public string Name = "";
    public double[] Vertices = Array.Empty<double>();
    public int[] PolygonVertexIndex = Array.Empty<int>();
    public readonly List<FbxLayerElement> Normals = new();
    public readonly List<FbxLayerElement> UVs = new();
    public readonly List<FbxLayerElement> Colors = new();
    public FbxLayerElement? Materials;

    /// <summary>The Model it is the attribute of</summary>
    public FbxModel? Model;

    public FbxSkin? Skin;

    public int ControlPointCount => Vertices.Length / 3;

    public Vector3 ControlPoint(int i) =>
        new((float)Vertices[i * 3], (float)Vertices[i * 3 + 1], (float)Vertices[i * 3 + 2]);
}

/// <summary>A Texture object: the file it names (absolute as written, and relative to the FBX file)</summary>
public sealed class FbxTexture
{
    public long Id;
    public string Name = "";
    public string FileName = "";
    public string RelativeFileName = "";
}

/// <summary>A Material, with the textures connected to its properties (DiffuseColor, NormalMap, Bump...)</summary>
public sealed class FbxMaterial
{
    public long Id;
    public string Name = "";
    public string ShadingModel = "";
    public Dictionary<string, FbxPropertyValue> Properties = new();
    public readonly Dictionary<string, FbxTexture> Textures = new(StringComparer.Ordinal);
}

/// <summary>A Skin deformer: its clusters, one per influencing bone</summary>
public sealed class FbxSkin
{
    public long Id;
    public readonly List<FbxCluster> Clusters = new();
}

/// <summary>A skin Cluster: the bone, the control points it moves and their weights, and its bind matrices</summary>
public sealed class FbxCluster
{
    public long Id;
    public FbxModel? Bone;
    public int[] Indexes = Array.Empty<int>();
    public double[] Weights = Array.Empty<double>();

    /// <summary>The mesh's world matrix at bind time (inverse, as stored: Transform)</summary>
    public Matrix4x4 Transform = Matrix4x4.Identity;

    /// <summary>The bone's world matrix at bind time</summary>
    public Matrix4x4 TransformLink = Matrix4x4.Identity;
}

public sealed partial class FbxScene
{
    public readonly List<FbxGeometry> Geometries = new();
    public readonly Dictionary<long, FbxMaterial> Materials = new();
    public readonly Dictionary<long, FbxTexture> Textures = new();

    /// <summary>Per Model id: its materials in connection order, which a geometry's material indices refer to</summary>
    public readonly Dictionary<long, List<FbxMaterial>> ModelMaterials = new();

    /// <summary>Geometries of a type other than Mesh (NurbsCurve, Shape...), which are not read</summary>
    public int OtherGeometries;

    private void ReadGeometry(FbxNode objects, FbxNode? connections,
        Dictionary<(string Type, string Template), Dictionary<string, FbxPropertyValue>> templates)
    {
        var geometries = new Dictionary<long, FbxGeometry>();
        var skins = new Dictionary<long, FbxSkin>();
        var clusters = new Dictionary<long, FbxCluster>();
        var videos = new Dictionary<long, FbxTexture>();

        foreach (var o in objects.Children)
        {
            if (o.Prop(0) is not { IsNumber: true } idProp)
                continue;
            var id = idProp.AsLong();
            var name = o.Prop(1)?.AsObjectName().Name ?? "";

            switch (o.Name)
            {
                case "Geometry":
                {
                    if (o.Prop(2)?.AsString() != "Mesh")
                    {
                        OtherGeometries++;
                        break;
                    }

                    var g = new FbxGeometry
                    {
                        Id = id,
                        Name = name,
                        Vertices = o.Child("Vertices")?.Doubles() ?? Array.Empty<double>(),
                        PolygonVertexIndex = o.Child("PolygonVertexIndex")?.Longs().Select(v => (int)v).ToArray() ??
                                             Array.Empty<int>(),
                    };
                    foreach (var e in o.ChildrenNamed("LayerElementNormal"))
                        g.Normals.Add(ReadLayerElement(e, "Normals", "NormalsIndex", 3));
                    foreach (var e in o.ChildrenNamed("LayerElementUV"))
                        g.UVs.Add(ReadLayerElement(e, "UV", "UVIndex", 2));
                    foreach (var e in o.ChildrenNamed("LayerElementColor"))
                        g.Colors.Add(ReadLayerElement(e, "Colors", "ColorIndex", 4));
                    if (o.Child("LayerElementMaterial") is { } materials)
                        g.Materials = ReadLayerElement(materials, "Materials", "", 1);

                    geometries[id] = g;
                    Geometries.Add(g);
                    break;
                }
                case "Material":
                {
                    var m = new FbxMaterial
                    {
                        Id = id,
                        Name = name,
                        ShadingModel = o.Child("ShadingModel")?.Prop(0)?.AsString() ?? "",
                    };
                    var template = templates.FirstOrDefault(t => t.Key.Type == "Material").Value;
                    if (template != null)
                    {
                        foreach (var (k, v) in template)
                            m.Properties[k] = v;
                    }

                    foreach (var (k, v) in ReadProperties(o))
                        m.Properties[k] = v;
                    Materials[id] = m;
                    break;
                }
                case "Texture":
                    Textures[id] = new FbxTexture
                    {
                        Id = id,
                        Name = name,
                        FileName = o.Child("FileName")?.Prop(0)?.AsString() ?? "",
                        RelativeFileName = o.Child("RelativeFilename")?.Prop(0)?.AsString() ?? "",
                    };
                    break;
                case "Video":
                    videos[id] = new FbxTexture
                    {
                        Id = id,
                        Name = name,
                        FileName = o.Child("Filename")?.Prop(0)?.AsString() ?? o.Child("FileName")?.Prop(0)?.AsString() ?? "",
                        RelativeFileName = o.Child("RelativeFilename")?.Prop(0)?.AsString() ?? "",
                    };
                    break;
                case "Deformer" when o.Prop(2)?.AsString() == "Skin":
                    skins[id] = new FbxSkin { Id = id };
                    break;
                case "Deformer" when o.Prop(2)?.AsString() == "Cluster":
                    clusters[id] = new FbxCluster
                    {
                        Id = id,
                        Indexes = o.Child("Indexes")?.Longs().Select(v => (int)v).ToArray() ?? Array.Empty<int>(),
                        Weights = o.Child("Weights")?.Doubles() ?? Array.Empty<double>(),
                        Transform = o.Child("Transform") is { } t ? ToMatrix(t.Doubles()) : Matrix4x4.Identity,
                        TransformLink = o.Child("TransformLink") is { } l ? ToMatrix(l.Doubles()) : Matrix4x4.Identity,
                    };
                    break;
            }
        }

        foreach (var c in connections?.ChildrenNamed("C") ?? Enumerable.Empty<FbxNode>())
        {
            if (c.Prop(1) is not { IsNumber: true } childProp || c.Prop(2) is not { IsNumber: true } parentProp)
                continue;
            var child = childProp.AsLong();
            var parent = parentProp.AsLong();
            var property = c.Prop(3)?.AsString() ?? "";

            if (geometries.TryGetValue(child, out var geometry) && Models.TryGetValue(parent, out var owner))
            {
                geometry.Model ??= owner;
            }
            else if (Materials.TryGetValue(child, out var material) && Models.TryGetValue(parent, out var user))
            {
                if (!ModelMaterials.TryGetValue(user.Id, out var list))
                    ModelMaterials[user.Id] = list = new List<FbxMaterial>();
                list.Add(material);
            }
            else if (Textures.TryGetValue(child, out var texture) && Materials.TryGetValue(parent, out var target))
            {
                target.Textures.TryAdd(property.Length > 0 ? property : "DiffuseColor", texture);
            }
            else if (videos.TryGetValue(child, out var video) && Textures.TryGetValue(parent, out var shown))
            {
                // The texture's own file names are kept; the video's fill them in when they are empty
                if (shown.FileName.Length == 0)
                    shown.FileName = video.FileName;
                if (shown.RelativeFileName.Length == 0)
                    shown.RelativeFileName = video.RelativeFileName;
            }
            else if (skins.TryGetValue(child, out var skin) && geometries.TryGetValue(parent, out var skinned))
            {
                skinned.Skin ??= skin;
            }
            else if (clusters.TryGetValue(child, out var cluster) && skins.TryGetValue(parent, out var holder))
            {
                holder.Clusters.Add(cluster);
            }
            else if (Models.TryGetValue(child, out var bone) && clusters.TryGetValue(parent, out var linked))
            {
                linked.Bone ??= bone;
            }
        }
    }

    private static FbxLayerElement ReadLayerElement(FbxNode e, string dataName, string indexName, int stride) => new()
    {
        Name = e.Child("Name")?.Prop(0)?.AsString() ?? "",
        Mapping = e.Child("MappingInformationType")?.Prop(0)?.AsString() ?? "",
        Reference = e.Child("ReferenceInformationType")?.Prop(0)?.AsString() ?? "",
        Data = e.Child(dataName)?.Doubles() ?? Array.Empty<double>(),
        Indices = indexName.Length > 0
            ? e.Child(indexName)?.Longs().Select(v => (int)v).ToArray() ?? Array.Empty<int>()
            : Array.Empty<int>(),
        Stride = stride,
    };
}
