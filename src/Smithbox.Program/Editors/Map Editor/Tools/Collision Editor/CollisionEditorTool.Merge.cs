using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.Viewport;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// The Merge tab: the selected collision parts are merged into the one selected first. For each layer (high and low),
/// the other parts' triangles are moved into the space of the first part's body and rebuilt with its own triangles as
/// one mesh. The other parts are deleted, in the same undoable action, so the geometry isn't there twice. The rebuilt
/// binders (and Sekiro's walls that follow the low collision) are written into the project, as Subtract writes them;
/// the deleted parts are saved with the map.
/// </summary>
public partial class CollisionEditorTool
{
    // The selected collision parts, in the order they were selected (the selection itself is unordered). Kept up to
    // date every frame by the viewport, so the order is known whichever tab was open while selecting.
    private readonly List<MsbEntity> MergeOrder = new();

    /// <summary>A layer of the merge: the host's file and the files of the other parts merged into it.</summary>
    private sealed record MergeLayer(HavokCollisionType Type, CollisionEditorFile Host, List<(MsbEntity Part, CollisionEditorFile File)> Sources)
    {
        public int AddedTriangles => Sources.Sum(s => s.File.Bodies.Sum(b => b.TriangleCount));
    }

    /// <summary>What Merge would do, and why it can't if it can't.</summary>
    private sealed record MergePlan(MsbEntity Host, List<MsbEntity> Sources, List<MergeLayer> Layers, List<string> Problems, int SharedParts);

    private MergePlan MergePreview;
    private (string Order, int Files, int Version) MergePreviewKey;
    private int MergeVersion;

    #region Selection Order

    /// <summary>Follows the selection: parts no longer selected leave the order, newly selected ones join its end.</summary>
    private void UpdateMergeOrder()
    {
        var selected = View.ViewportSelection.GetFilteredSelection<MsbEntity>(e => EntityHelper.IsPartCollision(e));

        if (selected.Count == 0)
        {
            MergeOrder.Clear();
            return;
        }

        MergeOrder.RemoveAll(e => !selected.Contains(e));

        foreach (var entity in selected)
        {
            if (!MergeOrder.Contains(entity))
                MergeOrder.Add(entity);
        }
    }

    #endregion

    #region Tab

    private void DisplayMergeTab()
    {
        UpdateMergePreview();

        DisplayMergeSelection();
        DisplayMergeLayers();
        DisplayMergeActions();
    }

    private void DisplayMergeSelection()
    {
        // Selection
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("MAP_CollisionEditor_Merge_Selection_Header"), LOC.Get("MAP_CollisionEditor_Merge_Selection_Header_TT"));

        if (MergeOrder.Count < 2)
        {
            GUI.WrappedText(LOC.Get("MAP_CollisionEditor_Merge_Select_More"));
            return;
        }

        for (var i = 0; i < MergeOrder.Count; i++)
        {
            var part = MergeOrder[i];
            var model = part.GetPartModelName() ?? "?";

            if (i == 0)
                GUI.WrappedTextColored(UI.Current.ImGui_Benefit_Text_Color, LOC.Get("MAP_CollisionEditor_Merge_Host", part.PrettyName, model));
            else
                GUI.WrappedText(LOC.Get("MAP_CollisionEditor_Merge_Source", part.PrettyName, model));
        }
    }

    /// <summary>The files that would be rebuilt, with the triangles they keep and gain, and any problems.</summary>
    private void DisplayMergeLayers()
    {
        var plan = MergePreview;

        if (plan == null)
            return;

        // Result
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("MAP_CollisionEditor_Merge_Result_Header"), LOC.Get("MAP_CollisionEditor_Merge_Result_Header_TT"));

        foreach (var layer in plan.Layers)
        {
            var hostTriangles = layer.Host.Bodies[0].TriangleCount;

            GUI.WrappedText(LOC.Get("MAP_CollisionEditor_Merge_Layer", layer.Host.FileName, hostTriangles, layer.AddedTriangles,
                hostTriangles + layer.AddedTriangles));
        }

        if (plan.SharedParts > 0)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color,
                LOC.Get("MAP_CollisionEditor_Merge_Shared", plan.SharedParts, plan.Host.GetPartModelName()));
        }

        foreach (var problem in plan.Problems)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, problem);
        }
    }

    private void DisplayMergeActions()
    {
        // Actions
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("MAP_CollisionEditor_Merge_Actions_Header"), LOC.Get("MAP_CollisionEditor_Merge_Actions_Header_TT"));

        var canApply = MergePreview is { Problems.Count: 0, Layers.Count: > 0 };

        GUI.ConditionalMultiButtonInput("collisionEditorMergeActions",
            "collisionEditorMergeApply", LOC.Get("MAP_CollisionEditor_Merge_Apply"), LOC.Get("MAP_CollisionEditor_Merge_Apply_TT"),
            ApplyMerge, canApply);

        DisplayLastResult(CollisionEditorSource.Merge);
    }

    #endregion

    #region Plan

    private void UpdateMergePreview()
    {
        if (MergeOrder.Count < 2)
        {
            MergePreview = null;
            return;
        }

        var key = (string.Join("|", MergeOrder.Select(e => e.GetHashCode())), Files.Count, MergeVersion);

        if (MergePreview != null && key.Equals(MergePreviewKey))
            return;

        MergePreviewKey = key;
        MergePreview = BuildMergePlan(MergeOrder.ToList());
    }

    /// <summary>
    /// The merge of the parts into the first: for each of the first part's layers (high and low; fall protection is
    /// left as it is), the files of the other parts of that layer. Problems stop it: a part with no collision that can
    /// be edited, a part placing the first part's own model (merging it would double the triangles), a layer the
    /// first part doesn't have (its triangles would be lost with the deleted part), and uncommitted edits.
    /// </summary>
    private MergePlan BuildMergePlan(List<MsbEntity> parts)
    {
        var problems = new List<string>();
        var layers = new List<MergeLayer>();
        var host = parts[0];
        var sources = parts.Skip(1).ToList();
        var hostModel = host.GetPartModelName();

        var hostFiles = GetMergeFiles(host);

        if (hostFiles.Count == 0)
            problems.Add(LOC.Get("MAP_CollisionEditor_Merge_No_Collision", host.PrettyName));

        foreach (var (type, file) in hostFiles)
            layers.Add(new MergeLayer(type, file, new List<(MsbEntity, CollisionEditorFile)>()));

        foreach (var part in sources)
        {
            if (string.Equals(part.GetPartModelName(), hostModel, StringComparison.OrdinalIgnoreCase))
            {
                problems.Add(LOC.Get("MAP_CollisionEditor_Merge_Same_Model", part.PrettyName, hostModel));
                continue;
            }

            var files = GetMergeFiles(part);

            if (files.Count == 0)
            {
                problems.Add(LOC.Get("MAP_CollisionEditor_Merge_No_Collision", part.PrettyName));
                continue;
            }

            foreach (var (type, file) in files)
            {
                var layer = layers.FirstOrDefault(l => l.Type == type);

                if (layer == null)
                {
                    problems.Add(LOC.Get("MAP_CollisionEditor_Merge_Missing_Layer", part.PrettyName, LOC.Get(type.GetDisplayName()), host.PrettyName));
                    continue;
                }

                layer.Sources.Add((part, file));
            }
        }

        foreach (var file in layers.Select(l => l.Host).Concat(layers.SelectMany(l => l.Sources.Select(s => s.File))).Distinct())
        {
            if (file.IsEdited)
                problems.Add(LOC.Get("MAP_CollisionEditor_Merge_Pending", file.FileName));
        }

        // A layer nothing is merged into is left as it is
        layers.RemoveAll(l => l.Sources.Count == 0);

        if (problems.Count == 0 && layers.Count == 0)
            problems.Add(LOC.Get("MAP_CollisionEditor_Merge_Nothing"));

        // The other parts placing the host's model show the merged mesh too
        var sharedParts = GetCollisionParts().Count(e => e != host && !sources.Contains(e)
            && e.MapID == host.MapID
            && string.Equals(e.GetPartModelName(), hostModel, StringComparison.OrdinalIgnoreCase));

        return new MergePlan(host, sources, layers, problems, sharedParts);
    }

    /// <summary>
    /// The high and low collision files of a part, decoded: the layers drawn for it, and the other layer by its name
    /// (it may not be drawn). Fall protection isn't merged.
    /// </summary>
    private List<(HavokCollisionType Type, CollisionEditorFile File)> GetMergeFiles(MsbEntity part)
    {
        var names = new List<string>();

        foreach (var proxy in GetCollisionProxies(part))
        {
            var fileName = ResolveFileName(part.MapID, proxy.ResourceHandle?.Name);

            if (fileName != null && !names.Contains(fileName, StringComparer.OrdinalIgnoreCase))
                names.Add(fileName);
        }

        foreach (var name in names.ToList())
        {
            var linked = GetLinkedFileName(name);

            if (linked != null && !names.Contains(linked, StringComparer.OrdinalIgnoreCase))
                names.Add(linked);
        }

        var result = new List<(HavokCollisionType, CollisionEditorFile)>();

        foreach (var name in names)
        {
            var type = GetCollisionType(name);

            if (type is not (HavokCollisionType.High or HavokCollisionType.Low) || Unsupported.Contains(name))
                continue;

            // The file's geometry is the same whichever part it was first found on: each part's own placement is
            // used when merging, not the file's part
            var file = Files.TryGetValue(name, out var decoded) ? decoded : DecodeFile(part, name);

            if (file != null && result.All(r => r.Item1 != type))
                result.Add((type, file));
        }

        return result;
    }

    #endregion

    #region Apply

    /// <summary>
    /// Merges the other parts' collision into the first part's: each layer's first body is rebuilt with its own
    /// triangles followed by theirs, moved into its space. The swaps and the deletion of the other parts are one
    /// undoable action; the binders (and Sekiro's walls) are written into the project straight away.
    /// </summary>
    private void ApplyMerge()
    {
        if (MergeOrder.Count < 2)
            return;

        var plan = BuildMergePlan(MergeOrder.ToList());

        if (plan.Problems.Count > 0)
        {
            ReportFailure(GetType(), CollisionEditorSource.Merge, string.Join(" ", plan.Problems));
            return;
        }

        var swaps = new List<CollisionEditorAction.ShapeSwap>();
        var remaps = new List<CollisionEditorAction.WallRemap>();
        var hostWorldMatrix = plan.Host.GetWorldMatrix();

        foreach (var layer in plan.Layers)
        {
            var file = layer.Host;
            var hostBody = file.Bodies[0];
            var map = file.Entity.Container as MapContainer;

            if (!Matrix4x4.Invert(hostBody.BodyTransform * hostWorldMatrix, out var toHost))
            {
                ReportFailure(GetType(), CollisionEditorSource.Merge, LOC.Get("MAP_CollisionEditor_Merge_Failed_Transform", plan.Host.PrettyName));
                return;
            }

            var remapWalls = HasWallMarks(file);

            if (remapWalls && !View.WallBank.EnsureMapLoaded(file.MapId))
            {
                ReportFailure(GetType(), CollisionEditorSource.Merge, LOC.Get("MAP_CollisionEditor_Commit_Walls_Unread", file.FileName));
                return;
            }

            // The host's triangles first, as they are, so their keys can be followed for the walls
            var vertices = new List<Vector3>(hostBody.Vertices);
            var indices = new List<int>(hostBody.Indices);
            var materials = new List<uint>(hostBody.Materials);

            foreach (var (part, source) in layer.Sources)
            {
                var partWorld = part.GetWorldMatrix();

                foreach (var body in source.Bodies)
                {
                    var toHostSpace = body.BodyTransform * partWorld * toHost;

                    // A mirrored placement turns the triangles inside out, so their winding is flipped back
                    var flip = toHostSpace.GetDeterminant() < 0f;
                    var start = vertices.Count;

                    foreach (var vertex in body.Vertices)
                        vertices.Add(Vector3.Transform(vertex, toHostSpace));

                    for (var i = 0; i < body.Indices.Length; i += 3)
                    {
                        indices.Add(start + body.Indices[i]);
                        indices.Add(start + body.Indices[flip ? i + 2 : i + 1]);
                        indices.Add(start + body.Indices[flip ? i + 1 : i + 2]);
                    }

                    materials.AddRange(body.Materials);
                }
            }

            CollisionEditorShapes.BuiltShape built;

            try
            {
                built = CollisionEditorShapes.BuildShape(hostBody.Body.Shape, vertices, indices, materials);
            }
            catch (Exception e)
            {
                ReportFailure(GetType(), CollisionEditorSource.Merge, LOC.Get("MAP_CollisionEditor_Commit_Build_Failed", file.FileName), e);
                return;
            }

            if (built == null)
            {
                ReportFailure(GetType(), CollisionEditorSource.Merge, LOC.Get("MAP_CollisionEditor_Commit_Build_Failed", file.FileName));
                return;
            }

            swaps.Add(new CollisionEditorAction.ShapeSwap(map, file.FileName, hostBody.Body, hostBody.Body.Shape, built.Shape));

            Smithbox.Log(this, LOC.Get("MAP_CollisionEditor_Merge_Rebuilt", file.FileName, hostBody.TriangleCount,
                layer.AddedTriangles, indices.Count / 3));

            // The host's triangles keep their marks under their new keys; the merged parts' marks go with them
            if (remapWalls)
            {
                var modelName = GetWallModelName(file);
                var before = View.WallBank.GetMarks(file.MapId, modelName);

                if (before != null && (before.Triangles.Count > 0 || before.NoJumpKeys.Count > 0))
                {
                    var newKeys = new Dictionary<uint, uint>();

                    for (var t = 0; t < hostBody.TriangleCount; t++)
                        newKeys.TryAdd(hostBody.Keys[t], built.StoredKeys[t]);

                    remaps.Add(new CollisionEditorAction.WallRemap(map, file.MapId, modelName, before, WallBank.RemapMarks(before, newKeys)));
                }
            }
        }

        var actions = new List<ViewportAction>
        {
            new CollisionEditorAction(swaps, OnShapesChanged, View.WallBank, remaps),
            new EntDeleteAction(View, plan.Sources, false)
        };

        var compound = new ViewportCompoundAction(actions)
        {
            Label = LOC.Get("MAP_CollisionEditor_Merge_History", plan.Sources.Count + 1, plan.Host.PrettyName)
        };

        View.ViewportActionManager.ExecuteAction(compound);
        MergeVersion++;

        // The merged parts are gone: the first part is left selected
        View.ViewportSelection.ClearSelection();
        View.ViewportSelection.AddSelection(plan.Host);

        var success = true;

        foreach (var (mapId, type) in plan.Layers.Select(l => (l.Host.MapId, l.Host.BinderType)).Distinct())
            success &= View.HavokCollisionBank.SaveMapCollision(mapId, type);

        foreach (var mapId in remaps.Select(r => r.MapId).Distinct())
            success &= View.WallBank.SaveWalls(mapId);

        var names = string.Join(", ", plan.Layers.Select(l => l.Host.FileName));

        if (success)
            ReportSuccess(GetType(), CollisionEditorSource.Merge, true, LOC.Get("MAP_CollisionEditor_Merge_Applied", plan.Sources.Count, plan.Host.PrettyName, names));
        else
            ReportFailure(GetType(), CollisionEditorSource.Merge, LOC.Get("MAP_CollisionEditor_Commit_Save_Failed", names));
    }

    #endregion
}
