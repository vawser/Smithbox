#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// Cut Placement (Tools window, Transform): where the cut's player stands at its first frame, and ways to put the
/// whole cut somewhere else so the player stands there (<see cref="CutscenePlayerPlacement" />): a typed position and
/// facing, or one taken from a point, region or part of the map behind the cut, then Apply; Pick in Viewport, which
/// places at once; Move with Gizmo. A cut without an offset.sib can be given one here. The target fields hold several
/// values, so only Apply applies them.
/// </summary>
public class CutscenePlacementTool
{
    private readonly CutsceneEditorView Editor;

    // The target, filled with where the player stands when the cut or its placement changes
    private Vector3 TargetPosition;
    private float TargetFacing;
    private (CutsceneScene? Scene, Vector3 Position, float Facing) FieldsFor;

    private string PlaceFilter = "";
    private List<CutscenePlayerPlacement.MapPlace>? Places;
    private object? PlacesFor;

    public CutscenePlacementTool(CutsceneEditorView editor)
    {
        Editor = editor;
    }

    public void OnToolWindow()
    {
        if (!ToolSections.Header($"{LOC.Get("CUTSCENE_PlacementTool_Header")}##cutscenePlacementToolHeader"))
            return;

        ImGui.BeginChild("CutscenePlacementToolSection", ImGuiChildFlags.Borders);

        Display();

        ImGui.EndChild();
    }

    private void Display()
    {
        Editor.ViewportPick.KeepAlive(this);

        if (Editor.Scene is not { } scene || Editor.SelectedFile == null)
        {
            CancelOwnPick();
            GUI.WrappedText(LOC.Get("CUTSCENE_Tool_No_Cut"));
            return;
        }

        if (CutscenePlayerPlacement.Player(scene) is not { } player)
        {
            CancelOwnPick();
            GUI.WrappedText(LOC.Get("CUTSCENE_Place_No_Player"));
            return;
        }

        if (CutscenePlayerPlacement.Movable(scene).Count == 0)
        {
            CancelOwnPick();
            GUI.WrappedText(LOC.Get("CUTSCENE_Place_Not_Movable"));
            AddOffsetsButton(scene, "place");
            return;
        }

        var (position, facing) = CutscenePlayerPlacement.Pose(scene, player);
        var frame = CutscenePlayerPlacement.StartFrame(player);

        // A new cut, or the cut moved (by Apply, undo, or the Move gizmo): the fields show where the player is now
        if (FieldsFor.Scene != scene || Vector3.Distance(FieldsFor.Position, position) > 0.001f || MathF.Abs(FieldsFor.Facing - facing) > 0.01f)
        {
            FieldsFor = (scene, position, facing);
            TargetPosition = position;
            TargetFacing = facing;
        }

        // Player
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_Place_Player_Header"), LOC.Get("CUTSCENE_Place_Player_Header_TT"));
        GUI.WrappedText(LOC.Get("CUTSCENE_Place_Now", player.Name, Vec(position), facing.ToString("0.#"), frame));

        if (CutscenePlayerPlacement.HasFixedPlacement(scene))
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("CUTSCENE_Place_Fixed_Warning"));
            AddOffsetsButton(scene, "placeFixed");
        }

        // Position
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_Place_Position"), LOC.Get("CUTSCENE_Place_Position_TT"));
        ImGui.SetNextItemWidth(-1);
        ImGui.InputFloat3("##cutscenePlacePos", ref TargetPosition, "%.3f");
        GUI.Tooltip(LOC.Get("CUTSCENE_Place_Position_TT"));

        // Facing
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_Place_Facing"), LOC.Get("CUTSCENE_Place_Facing_TT"));
        ImGui.SetNextItemWidth(-1);
        ImGui.InputFloat("##cutscenePlaceFacing", ref TargetFacing, 0, 0, "%.1f");
        GUI.Tooltip(LOC.Get("CUTSCENE_Place_Facing_TT"));

        // From the Map
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_Place_From_Map"), LOC.Get("CUTSCENE_Place_From_Map_TT"));
        DisplayMapPlaces();

        // Actions
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_Place_Actions_Header"), LOC.Get("CUTSCENE_Place_Actions_Header_TT"));

        var canPick = Editor.Backdrop.HasCollision;
        if (!canPick)
            CancelOwnPick();
        var picking = Editor.ViewportPick.IsPickingFor(this);

        GUI.MultiButtonInput("cutscenePlaceActions",
            "cutscenePlaceApply", LOC.Get("CUTSCENE_Place_Apply"), LOC.Get("CUTSCENE_Place_Apply_TT"),
            () => Apply(scene, TargetPosition, TargetFacing),
            "cutscenePlaceReset", LOC.Get("CUTSCENE_Place_Reset"), LOC.Get("CUTSCENE_Place_Reset_TT"),
            () =>
            {
                TargetPosition = position;
                TargetFacing = facing;
            });

        GUI.ConditionalMultiButtonInput("cutscenePlaceViewport",
            "cutscenePlacePick", LOC.Get(picking ? "CUTSCENE_Place_Picking" : "CUTSCENE_Place_Pick"),
            LOC.Get(canPick ? "CUTSCENE_Place_Pick_TT" : "CUTSCENE_Place_Pick_No_Collision_TT"),
            () =>
            {
                if (picking)
                    Editor.ViewportPick.Cancel();
                else
                    Editor.ViewportPick.Start(this, hit =>
                    {
                        TargetPosition = hit;
                        if (Editor.Scene is { } shown)
                            Apply(shown, hit, TargetFacing);
                    });
            }, canPick,
            "cutscenePlaceGizmo", LOC.Get("CUTSCENE_Place_Gizmo"), LOC.Get("CUTSCENE_Place_Gizmo_TT"),
            () =>
            {
                // The gizmo on the placement the player hangs from (else the first that can move)
                Editor.SelectedPlacement = scene.Placements.GetValueOrDefault(player.Resource.ParentIndex) is { OffsetEvent: not null, Keys.Count: > 0 } own
                    ? own
                    : CutscenePlayerPlacement.Movable(scene)[0];
            }, true);
    }

    /// <summary>Add offset.sib: gives every HKT of the cut that has none an offset.sib at the origin, so the cut can be moved</summary>
    public void AddOffsetsButton(CutsceneScene scene, string id, bool small = false)
    {
        void Add()
        {
            if (Editor.SelectedFile is { } file && CutsceneMqbOps.AddOffsets(file, scene.Cut) is { } action)
            {
                Editor.SelectedEvent = null;
                Editor.SelectedTimeline = -1;
                Editor.SelectedPlacement = null;
                Editor.Execute(action);
            }
        }

        if (small)
        {
            if (ImGui.SmallButton($"{LOC.Get("CUTSCENE_Offset_Add")}##cutsceneAddOffset_{id}"))
                Add();
            GUI.Tooltip(LOC.Get("CUTSCENE_Offset_Add_TT"));
            return;
        }

        GUI.MultiButtonInput($"cutsceneAddOffsetActions_{id}",
            $"cutsceneAddOffset_{id}", LOC.Get("CUTSCENE_Offset_Add"), LOC.Get("CUTSCENE_Offset_Add_TT"), Add);
    }

    private void DisplayMapPlaces()
    {
        var msb = Editor.Backdrop.LoadedMsb;
        if (msb == null)
        {
            GUI.WrappedText(LOC.Get("CUTSCENE_Place_From_Map_None"));
            return;
        }

        if (PlacesFor != msb)
        {
            PlacesFor = msb;
            Places = CutscenePlayerPlacement.PlacesIn(msb);
        }

        ImGui.SetNextItemWidth(-1);
        if (ImGui.BeginCombo("##cutscenePlaceMap", LOC.Get("CUTSCENE_Place_From_Map_Hint", Editor.Backdrop.LoadedMapId ?? "")))
        {
            ImGui.SetNextItemWidth(-1);
            if (ImGui.IsWindowAppearing())
                ImGui.SetKeyboardFocusHere();
            ImGui.InputTextWithHint("##cutscenePlaceMapFilter", LOC.Get("CUTSCENE_List_Filter_Hint"), ref PlaceFilter, 64);

            var i = 0;
            foreach (var place in Places!)
            {
                i++;
                var label = $"{place.Name}  ({place.Kind})";
                if (PlaceFilter.Length > 0 && !label.Contains(PlaceFilter, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (ImGui.Selectable($"{label}##cutscenePlace{i}"))
                {
                    TargetPosition = place.Position;
                    TargetFacing = place.Facing;
                }

                if (ImGui.IsItemHovered())
                    ImGui.SetTooltip(LOC.Get("CUTSCENE_Place_From_Map_Item_TT", Vec(place.Position), place.Facing.ToString("0.#")));
            }

            ImGui.EndCombo();
        }

        GUI.Tooltip(LOC.Get("CUTSCENE_Place_From_Map_TT"));
    }

    private void Apply(CutsceneScene scene, Vector3 position, float facing)
    {
        if (Editor.SelectedFile is not { } file)
            return;

        var action = CutscenePlayerPlacement.MoveTo(file, scene, position, facing);
        if (action == null)
        {
            Smithbox.Log(this, LOC.Get("CUTSCENE_Place_Failed"), Microsoft.Extensions.Logging.LogLevel.Warning);
            return;
        }

        Editor.Execute(action);
    }

    private void CancelOwnPick()
    {
        if (Editor.ViewportPick.IsPickingFor(this))
            Editor.ViewportPick.Cancel();
    }

    private static string Vec(Vector3 v) => $"({v.X:0.###}, {v.Y:0.###}, {v.Z:0.###})";
}
