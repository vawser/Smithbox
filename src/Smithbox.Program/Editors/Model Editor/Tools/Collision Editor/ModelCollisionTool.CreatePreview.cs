using Havok.Builders;
using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Utilities;
using StudioCore.Application;
using StudioCore.Editors.MapEditor;
using StudioCore.Renderer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.ModelEditor;

/// <summary>
/// The Create tab's preview: the box or convex hull a layer would get, drawn over the model while the tab is open, as
/// CollisionEditorShapes.BuildShape makes it (the hull of the used vertices; a box when the hull is one, else the box
/// along its principal axes). Made in the model's space: a hull or box is the same wherever its body places it.
/// </summary>
public partial class ModelCollisionTool
{
    // What the preview was made from, so it is made again only when that changes
    private string CreatePreviewKey;

    // The drawn shapes (one per kind the target layers get) and what Create would make, for the tab
    private readonly List<(DebugPrimitiveRenderableProxy Proxy, DbgPrimWallCells Primitive)> CreatePreviewMeshes = new();
    private readonly Dictionary<CollisionEditorShapes.ShapeKind, string> CreatePreviewResult = new();

    /// <summary>The kinds other than Mesh the chosen layers get.</summary>
    private List<CollisionEditorShapes.ShapeKind> GetPreviewKinds(ModelCollisionFiles files)
    {
        var kinds = new List<CollisionEditorShapes.ShapeKind>();

        foreach (var type in GetCreateTargets(files))
        {
            var body = GetCreateShapeBody(files, type, out var objects);

            if (body == null)
                continue;

            var kind = GetCreateKind(type, body, objects);

            if (kind != CollisionEditorShapes.ShapeKind.CompressedMesh && !kinds.Contains(kind))
                kinds.Add(kind);
        }

        return kinds;
    }

    /// <summary>Makes, keeps or drops the preview, each frame the tool handles the viewport.</summary>
    private void UpdateCreatePreview(RenderScene scene)
    {
        var files = Wrapper?.CollisionFiles;
        var kinds = files == null || OpenTab != ModelCollisionTab.Create || CreateModel == null
            ? [] : GetPreviewKinds(files);

        if (kinds.Count == 0)
        {
            DisposeCreatePreview();
            CreatePreviewResult.Clear();
            return;
        }

        var shown = CFG.Current.ModelEditor.ModelEditor_CollisionTool_Create_Preview;
        var key = string.Join(",", kinds) + "|" + string.Concat(CreateMeshes.Select(m => m ? '1' : '0')) + "|" + CreateModel.GetHashCode()
            + "|" + CFG.Current.MapEditor.MapEditor_CollisionEditor_Flver_Simplify
            + "|" + CFG.Current.MapEditor.MapEditor_CollisionEditor_Flver_Simplify_Target
            + "|" + CFG.Current.MapEditor.MapEditor_CollisionEditor_Flver_Simplify_Max_Error
            + "|" + CFG.Current.MapEditor.MapEditor_CollisionEditor_Flver_Simplify_Lock_Borders
            + "|" + shown;

        if (key != CreatePreviewKey)
        {
            DisposeCreatePreview();
            CreatePreviewKey = key;
            CreatePreviewResult.Clear();

            if (!TryBuildFlverGeometry(out var vertices, out var indices, out _))
                return;

            foreach (var kind in kinds)
            {
                var triangles = GetPreviewTriangles(kind, vertices, indices, out var result);
                CreatePreviewResult[kind] = result;

                if (triangles == null || !shown)
                    continue;

                var fill = ColorHelper.GetTransparencyColor(kind == CollisionEditorShapes.ShapeKind.Box
                    ? System.Drawing.Color.Orange : System.Drawing.Color.DeepSkyBlue, 45f);
                var primitive = new DbgPrimWallCells(triangles);
                var proxy = new DebugPrimitiveRenderableProxy(scene.OpaqueRenderables, primitive)
                {
                    Pickable = false,
                    RenderTranslucent = true,
                    BaseColor = fill,
                    HighlightedColor = fill,
                    DrawFilter = RenderFilter.Collision,
                };

                CreatePreviewMeshes.Add((proxy, primitive));
            }
        }

        var world = GetWorld();

        foreach (var (proxy, _) in CreatePreviewMeshes)
        {
            if (proxy.World != world)
                proxy.World = world;
        }
    }

    /// <summary>
    /// The triangles of the shape a kind makes of these triangles, and a line for the tab: its size, or why it can't
    /// be made. Null triangles if it can't.
    /// </summary>
    private static List<(Vector3 A, Vector3 B, Vector3 C)> GetPreviewTriangles(CollisionEditorShapes.ShapeKind kind,
        List<Vector3> vertices, List<int> indices, out string result)
    {
        var hull = ConvexHullBuilder.Build(indices.Distinct().Select(i => vertices[i]).ToList());

        if (hull == null)
        {
            result = LOC.Get("MODEL_CollisionTool_Create_Preview_Flat", GetKindName(kind));
            return null;
        }

        if (kind == CollisionEditorShapes.ShapeKind.Box)
        {
            var exact = ConvexHullBuilder.TryBox(hull, out var centre, out var axes, out var half);

            if (!exact && !ConvexHullBuilder.FitBox(hull, out centre, out axes, out half))
            {
                result = LOC.Get("MODEL_CollisionTool_Create_Preview_Flat", GetKindName(kind));
                return null;
            }

            result = LOC.Get(exact ? "MODEL_CollisionTool_Create_Preview_Box_Exact" : "MODEL_CollisionTool_Create_Preview_Box",
                $"{half[0] * 2:0.###}", $"{half[1] * 2:0.###}", $"{half[2] * 2:0.###}");

            Vector3 Corner(int i) => centre
                + axes[0] * half[0] * ((i & 1) == 0 ? 1 : -1)
                + axes[1] * half[1] * ((i & 2) == 0 ? 1 : -1)
                + axes[2] * half[2] * ((i & 4) == 0 ? 1 : -1);

            // The box's faces as the builder lays them out: +A, -A, +B, -B, +C, -C
            int[][] faces = [[2, 6, 4, 0], [1, 5, 7, 3], [1, 0, 4, 5], [7, 6, 2, 3], [3, 2, 0, 1], [7, 5, 4, 6]];
            return faces.SelectMany(f => new[] { (Corner(f[0]), Corner(f[1]), Corner(f[2])), (Corner(f[0]), Corner(f[2]), Corner(f[3])) }).ToList();
        }

        if (hull.Vertices.Count > 255)
        {
            result = LOC.Get("MODEL_CollisionTool_Create_Preview_Too_Many", hull.Vertices.Count);
            return null;
        }

        result = LOC.Get("MODEL_CollisionTool_Create_Preview_Hull", hull.Vertices.Count, hull.Faces.Count);

        // Each face is a convex polygon: a fan from its first corner
        var triangles = new List<(Vector3, Vector3, Vector3)>();

        foreach (var (_, _, face) in hull.Faces)
        {
            for (var i = 1; i + 1 < face.Count; i++)
                triangles.Add((hull.Vertices[face[0]], hull.Vertices[face[i]], hull.Vertices[face[i + 1]]));
        }

        return triangles;
    }

    /// <summary>The preview toggle, and what the box or hull would be, under the layers.</summary>
    private void DisplayCreatePreview(ModelCollisionFiles files)
    {
        if (GetPreviewKinds(files).Count == 0)
            return;

        ImGui.Checkbox($"{LOC.Get("MODEL_CollisionTool_Create_Preview")}##modelCollisionCreatePreview",
            ref CFG.Current.ModelEditor.ModelEditor_CollisionTool_Create_Preview);
        GUI.Tooltip(LOC.Get("MODEL_CollisionTool_Create_Preview_TT"));

        foreach (var (kind, result) in CreatePreviewResult)
            GUI.WrappedText($"{GetKindName(kind)}: {result}");
    }

    private void DisposeCreatePreview()
    {
        foreach (var (proxy, primitive) in CreatePreviewMeshes)
        {
            proxy.Dispose();
            primitive.Release();
        }

        CreatePreviewMeshes.Clear();
        CreatePreviewKey = null;
    }
}
