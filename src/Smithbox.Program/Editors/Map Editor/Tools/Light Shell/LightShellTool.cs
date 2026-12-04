using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.Viewport;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Veldrid.Utilities;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// The Light Shell tool's point options, kept in the settings file. The shape is always a box: an outline of points
/// extruded from the lowest point to the height above the highest, as the Collision Editor's User-Defined Box.
/// </summary>
public sealed class LightShellSettings : IUserDefinedShapeSettings
{
    private static CollisionUserDefinedMode BoxMode = CollisionUserDefinedMode.Box;
    private static bool Unused;

    public ref CollisionUserDefinedMode Mode => ref BoxMode;
    public CollisionUserDefinedMode? FixedMode => CollisionUserDefinedMode.Box;
    public ref CollisionUserDefinedPlacement Placement => ref CFG.Current.MapEditor.MapEditor_LightShell_Placement;
    public ref float SpawnSpacing => ref CFG.Current.MapEditor.MapEditor_LightShell_Spawn_Spacing;
    public ref float Height => ref CFG.Current.MapEditor.MapEditor_LightShell_Height;
    public ref bool Closed => ref Unused;
    public ref bool Flip => ref Unused;
    public ref float PointSize => ref CFG.Current.MapEditor.MapEditor_LightShell_Point_Size;
    public ref bool ShowPoints => ref CFG.Current.MapEditor.MapEditor_LightShell_Show_Points;
    public ref bool ShowPreview => ref CFG.Current.MapEditor.MapEditor_LightShell_Show_Preview;
    public RenderFilter PreviewFilter => RenderFilter.MapPiece;
    public Vector3 PreviewColor => new(255, 150, 40);
    public string ShowPreviewTooltipKey => "MAP_LightShell_Show_Preview_TT";
    public string BoxHeightTooltipKey => "MAP_LightShell_Height_TT";
}

/// <summary>
/// Map Editor tool: makes a light shell, a closed map piece placed shadow-only so it keeps the sun out of what it
/// encloses, as ER's catacombs (and some DS1, DS3 and SDT maps) do. The shape is placed as the Collision Editor's
/// User-Defined Box (corner points, then a height); the model is written to the map's own map piece container
/// (<see cref="LightShellBuilder"/>), with a black texture in the area's texture binders where the game keeps map
/// textures there, and a map piece part for it is added at the first point (undoable; the files stay).
/// </summary>
public class LightShellTool
{
    private readonly MapEditorView View;
    private readonly ProjectEntry Project;

    public readonly CollisionEditorUserDefined Shape;

    private int Frame;

    // The model number typed, and the map it was suggested for
    private string Number = "";
    private string NumberMap;

    // The templates of the map shown, found again when the map changes or a shell is made
    private string TemplatesMap;
    private List<LightShellTemplate> Templates = new();

    private bool Running;

    // The background build's result, applied on the main thread when the tool is next drawn
    private readonly ConcurrentQueue<Action> MainThreadQueue = new();
    private string Status = "";
    private bool StatusFailed;

    // The model made last, so its part can be selected
    private (string MapId, string Model)? Created;

    public LightShellTool(MapEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
        Shape = new CollisionEditorUserDefined(view, () => Frame, new LightShellSettings());
    }

    public bool CanUse() => LightShellBuilder.IsSupported(Project.Descriptor.ProjectType);

    /// <summary>The gizmo target of the picked point.</summary>
    public CollisionPointGizmoTarget GizmoTarget => Shape.GizmoTarget;

    /// <summary>
    /// Places and picks the shape's points while the tool is shown, and draws the shape. Called each frame by the
    /// viewport. Returns true while the viewport's clicks are taken.
    /// </summary>
    public bool HandleViewportInput(VulkanViewport viewport, Ray ray, bool canPick)
    {
        Frame++;
        ApplyResults();

        return Shape.HandleViewportInput(viewport, ray, canPick,
            () => Shape.GetKey(true),
            () => Shape.BuildGeometry(true, out var vertices, out var indices) == null ? (vertices, indices) : null);
    }

    #region Tool Window

    public void OnToolWindow()
    {
        ApplyResults();

        Shape.MarkShown();

        var type = Project.Descriptor.ProjectType;

        GUI.WrappedText(LOC.Get("MAP_LightShell_Description"));

        GUI.Spacer();
        GUI.ConditionalHeader(LOC.Get("MAP_LightShell_Help_Header"), LOC.Get("MAP_LightShell_Help_Header_TT"),
            ref CFG.Current.MapEditor.MapEditor_LightShell_Help_Seen);

        if (CFG.Current.MapEditor.MapEditor_LightShell_Help_Seen)
            GUI.WrappedText(LOC.Get("MAP_LightShell_Help"));

        var map = View.Selection.ResolveTargetMap(MapTargetPicker.ActiveMap);

        // Map
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("MAP_LightShell_Map_Header"), LOC.Get("MAP_LightShell_Map_Header_TT"));

        if (map == null)
        {
            GUI.WrappedText(LOC.Get("MAP_LightShell_No_Map"));
            return;
        }

        GUI.WrappedText(map.Name);
        GUI.DisplayAlias(AliasHelper.GetMapNameAlias(Project, map.Name));

        var assetMap = PathBuilder.GetAssetMapID(Project, map.Name);

        if (TemplatesMap != assetMap)
        {
            TemplatesMap = assetMap;
            Templates = LightShellBuilder.GetTemplates(Project, assetMap);
        }

        // Shape
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("MAP_LightShell_Shape_Header"), LOC.Get("MAP_LightShell_Shape_Header_TT"));

        Shape.DisplayShapeOptions();

        var problem = Shape.BuildGeometry(true, out _, out _);
        Shape.DisplayPoints(problem);

        // Model
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("MAP_LightShell_Model_Header"), LOC.Get("MAP_LightShell_Model_Header_TT"));

        var shape = LightShellBuilder.GetNameShape(Project, assetMap);

        if (NumberMap != assetMap)
        {
            NumberMap = assetMap;
            Number = LightShellBuilder.SuggestNumber(Project, shape, assetMap) ?? "";
        }

        GUI.SetInputWidth();
        ImGui.InputText("##lightShellNumber", ref Number, 16);
        GUI.InputCommitted();
        GUI.Tooltip(LOC.Get("MAP_LightShell_Number_TT", shape.Number.Length));

        var numberProblem = LightShellBuilder.ValidateNumber(Project, shape, assetMap, Number);
        var stem = numberProblem == null ? LightShellBuilder.GetStem(type, shape, assetMap, Number) : null;

        if (numberProblem != null)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, numberProblem);
        else
            GUI.WrappedText(LOC.Get("MAP_LightShell_Model_File", stem));

        // What it is built on
        var template = Templates.FirstOrDefault();

        if (template == null)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("MAP_LightShell_Error_No_Template", assetMap));
        else if (template.IsVanillaShell)
            GUI.WrappedText(LOC.Get("MAP_LightShell_Template_Vanilla", template.Stem));
        else
            GUI.WrappedText(LOC.Get("MAP_LightShell_Template_Map", assetMap));

        GUI.WrappedText(LightShellBuilder.MakesTexture(type)
            ? LOC.Get("MAP_LightShell_Texture_Made", LightShellBuilder.TextureName(assetMap))
            : LOC.Get("MAP_LightShell_Texture_Kept"));

        // Action
        GUI.Spacer();

        var canCreate = !Running && problem == null && numberProblem == null && template != null;

        GUI.ConditionalMultiButtonInput("lightShellActions",
            "lightShellCreate", LOC.Get(Running ? "MAP_LightShell_Creating" : "MAP_LightShell_Create"), LOC.Get("MAP_LightShell_Create_TT"),
            () => Create(map, assetMap, stem), canCreate);

        if (!string.IsNullOrEmpty(Status))
        {
            if (StatusFailed)
                GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, Status);
            else
                GUI.WrappedText(Status);
        }

        DisplayHandOff(map);
    }

    /// <summary>Applies a finished build (main thread): from the viewport each frame, and from the tool window.</summary>
    private void ApplyResults()
    {
        while (MainThreadQueue.TryDequeue(out var action))
            action();
    }

    /// <summary>A button selecting the part made last, while it is still there (undo removes it).</summary>
    private void DisplayHandOff(MapContainer map)
    {
        if (Created is not { } created || created.MapId != map.Name || StatusFailed)
            return;

        var part = map.Objects.OfType<MsbEntity>()
            .Where(EntityHelper.IsPartMapPiece)
            .FirstOrDefault(e => string.Equals(e.GetPropertyValue("ModelName") as string, created.Model, StringComparison.OrdinalIgnoreCase));

        if (part == null)
            return;

        GUI.MultiButtonInput("lightShellHandOff",
            "lightShellHandOffSelect", LOC.Get("MAP_LightShell_Select", part.Name), LOC.Get("MAP_LightShell_Select_TT"),
            () =>
            {
                View.ViewportSelection.ClearSelection();
                View.ViewportSelection.AddSelection(part);
                View.FrameAction.ApplyViewportFrame();
            });
    }

    #endregion

    #region Create

    /// <summary>
    /// Gathers what the build needs here (main thread), writes the files in the background, then registers the model,
    /// refreshes the textures and adds the part (main thread).
    /// </summary>
    private void Create(MapContainer map, string assetMap, string stem)
    {
        if (Shape.BuildGeometry(true, out var vertices, out var indices) != null || Shape.Points.Count == 0)
            return;

        var type = Project.Descriptor.ProjectType;
        var rendererPath = MapPiecePort.GetModelPath(Project, assetMap, stem);

        if (rendererPath == null)
        {
            SetStatus(LOC.Get("MAP_LightShell_Error_Path", stem), true);
            return;
        }

        // The triangles in the space of the new part: at the first point, unrotated under the map's root
        var origin = Shape.Points[0];
        var root = GetRootTransform(map.RootObject);
        var toLocal = Matrix4x4.CreateTranslation(-origin) * Matrix4x4.CreateFromQuaternion(Quaternion.Inverse(root.Rotation));

        var request = new LightShellRequest
        {
            Project = Project,
            Type = type,
            AssetMap = assetMap,
            Stem = stem,
            TargetFolder = rendererPath[..(rendererPath.LastIndexOf('/') + 1)],
            Templates = LightShellBuilder.GetTemplates(Project, assetMap),
            Triangles = indices.Select(i => Vector3.Transform(vertices[i], toLocal)).ToList(),
            Bank = LightShellBuilder.MakesTexture(type) ? Project.Handler.TextureData?.PrimaryBank : null,
        };

        var partPosition = ToParentLocal(map.RootObject, origin);
        var mapName = map.Name;

        Running = true;
        SetStatus(LOC.Get("MAP_LightShell_Creating"), false);

        Task.Run(() =>
        {
            var result = LightShellBuilder.Build(request);

            MainThreadQueue.Enqueue(() =>
            {
                Running = false;
                Finish(mapName, assetMap, stem, partPosition, result);
            });
        });
    }

    private void Finish(string mapName, string assetMap, string stem, Vector3 partPosition, LightShellResult result)
    {
        if (result.Error != null)
        {
            SetStatus(result.Error, true);
            Smithbox.LogError(this, result.Error);
            return;
        }

        // The model, so the browser, the renderer and the other editors find it
        MapPiecePort.Register(Project, new MapPiecePortResult
        {
            SourcePath = result.Template.Path,
            TargetPath = result.TargetPath,
            TargetStem = stem,
        });

        if (result.SavedTextures.Count > 0)
            Project.Handler.TextureData?.PrimaryBank?.NotifyContainersSaved(result.SavedTextures);

        // The map may have been unloaded while the files were written
        var map = View.Selection.GetMapContainerFromMapID(mapName);
        var modelName = ModelFileChoices.GetMapPieceModelName(Project, assetMap, stem);
        var partError = map != null ? AddPart(map, modelName, partPosition) : LOC.Get("MAP_LightShell_Error_Map_Unloaded", mapName);

        Created = (mapName, modelName);
        TemplatesMap = null;
        NumberMap = null;

        var status = LOC.Get("MAP_LightShell_Created", result.TargetPath, result.Template.Stem);

        if (!string.IsNullOrEmpty(result.TextureNote))
            status += "\n" + result.TextureNote;

        if (partError != null)
            status += "\n" + partError;

        SetStatus(status, partError != null);
        Smithbox.Log(this, status);
    }

    /// <summary>
    /// A map piece part for the shell, as the game's shells are placed: a copy of one of the map's map pieces (so it
    /// has the map's own settings), on the new model, at the first point with no rotation, shadow-only. Where the part
    /// has alternate groups (ER, NR) its groups are cleared, which draws it everywhere; the older games draw a part by
    /// its draw groups, so all of them are set. Returns why it couldn't be added, or null.
    /// </summary>
    private string AddPart(MapContainer map, string modelName, Vector3 position)
    {
        var type = Project.Descriptor.ProjectType;
        var template = map.Objects.OfType<MsbEntity>().FirstOrDefault(EntityHelper.IsPartMapPiece);
        MsbEntity part;

        if (template != null)
        {
            part = (MsbEntity)template.Clone();
        }
        else
        {
            // A map without map pieces: a new one of its MSB's map piece type
            var pieceType = map.Objects.OfType<MsbEntity>()
                .Select(e => e.WrappedObject?.GetType().DeclaringType?.GetNestedType("MapPiece"))
                .FirstOrDefault(t => t != null);

            if (pieceType == null)
                return LOC.Get("MAP_LightShell_Error_No_Part_Type", map.Name);

            part = new MsbEntity(View.Universe, map, Activator.CreateInstance(pieceType), MsbEntityType.Part);
        }

        var wrapped = part.WrappedObject;
        var naming = CollisionEditorNaming.For(type.ToString());

        SetProperty(wrapped, "ModelName", modelName);
        part.ModelName = modelName;

        MsbEntityIds.Set(wrapped, naming.NoEntityId);

        if (wrapped.GetType().GetProperty("EntityGroupIDs")?.GetValue(wrapped) is Array entityGroups)
            Array.Clear(entityGroups);

        SetProperty(wrapped, "Position", position);
        SetProperty(wrapped, "Rotation", Vector3.Zero);
        SetProperty(wrapped, "Scale", Vector3.One);

        // Shadow-only; in ER and NR the flag only counts with its override set
        SetFlag(wrapped, "IsShadowOnly");
        SetFlag(wrapped, "OverrideShadowOnly");

        SetGroups(wrapped);

        var names = new HashSet<string>(map.Objects.Select(o => o.Name), StringComparer.OrdinalIgnoreCase);
        var partName = naming.PartName(modelName, names, out var instance);

        SetProperty(wrapped, "Name", partName);
        SetProperty(wrapped, "InstanceID", instance);

        View.ViewportActionManager.ExecuteAction(new EntAddAction(View, map, new List<MsbEntity> { part }, map.RootObject));

        return null;
    }

    /// <summary>
    /// Groups that draw the part everywhere: with alternate groups (ER, NR) every group cleared and the alternates off,
    /// as the DS3 port learned in game; otherwise every draw group bit set.
    /// </summary>
    private static void SetGroups(object part)
    {
        var cleared = false;

        foreach (var property in part.GetType().GetProperties())
        {
            if (property.GetIndexParameters().Length > 0 || property.PropertyType.IsValueType || property.PropertyType == typeof(string))
                continue;

            var value = property.GetValue(part);

            if (value == null || value.GetType().GetProperty("UseAltGroups") == null)
                continue;

            foreach (var name in new[] { "DisplayGroups", "AltDisplayGroups", "AltDisplayGroupsMask", "DrawGroups", "AltDrawGroups", "AltDrawGroupsMask" })
            {
                if (value.GetType().GetProperty(name)?.GetValue(value) is Array groups)
                    Array.Clear(groups);
            }

            SetProperty(value, "UseAltGroups", 0);
            SetProperty(value, "NoAltGroupMerge", 0);
            cleared = true;
        }

        if (cleared)
            return;

        if (part.GetType().GetProperty("DrawGroups")?.GetValue(part) is uint[] drawGroups)
            Array.Fill(drawGroups, uint.MaxValue);
    }

    /// <summary>Sets a flag (bool or byte) on the part, or in one of its nested structs, if it has one by that name.</summary>
    private static void SetFlag(object part, string name)
    {
        if (TrySetFlag(part, name))
            return;

        foreach (var property in part.GetType().GetProperties())
        {
            if (property.GetIndexParameters().Length > 0 || property.PropertyType.IsValueType || property.PropertyType == typeof(string)
                || typeof(IEnumerable).IsAssignableFrom(property.PropertyType))
                continue;

            if (property.GetValue(part) is { } nested && TrySetFlag(nested, name))
                return;
        }
    }

    private static bool TrySetFlag(object target, string name)
    {
        var property = target.GetType().GetProperty(name);

        if (property == null || !property.CanWrite)
            return false;

        if (property.PropertyType == typeof(bool))
            property.SetValue(target, true);
        else if (property.PropertyType == typeof(byte))
            property.SetValue(target, (byte)1);
        else if (property.PropertyType == typeof(sbyte))
            property.SetValue(target, (sbyte)1);
        else if (property.PropertyType == typeof(int))
            property.SetValue(target, 1);
        else
            return false;

        return true;
    }

    private static void SetProperty(object target, string name, object value)
    {
        var property = target.GetType().GetProperty(name);

        if (property == null || !property.CanWrite || value == null)
            return;

        if (property.PropertyType.IsInstanceOfType(value))
        {
            property.SetValue(target, value);
            return;
        }

        try
        {
            property.SetValue(target, Convert.ChangeType(value, property.PropertyType));
        }
        catch (Exception)
        {
            // A type the value doesn't fit is left as it is
        }
    }

    /// <summary>A world position made local to the parent chain, as the Create tool places new objects.</summary>
    private static Vector3 ToParentLocal(Entity parent, Vector3 world)
    {
        var root = GetRootTransform(parent);

        return Vector3.Transform(world - root.Position, Quaternion.Inverse(root.Rotation));
    }

    /// <summary>The placement of a parent chain (for tiled maps, the map's offset).</summary>
    private static Transform GetRootTransform(Entity parent)
    {
        var root = Transform.Default;

        for (var p = parent; p != null; p = p.Parent)
        {
            root += p.GetLocalTransform();
        }

        return root;
    }

    private void SetStatus(string text, bool failed)
    {
        Status = text;
        StatusFailed = failed;
    }

    #endregion
}
