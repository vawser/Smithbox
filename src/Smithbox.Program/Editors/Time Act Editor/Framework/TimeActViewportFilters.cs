using Hexa.NET.ImGui;
using StudioCore.Editors.AnimationEditor;
using StudioCore.Editors.ModelEditor;
using StudioCore.Renderer;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudioCore.Editors.TimeActEditor;

/// <summary>
/// The Time Act Editor's part of the shared viewport menubar: the quick action bar (on/off icons for the model's
/// meshes, dummies and nodes, then the event overlays and playback) and the cog menu's Filters and Display menus.
/// They change the same settings as the Filters tool, which keeps them all too.
/// </summary>
public class TimeActViewportFilters
{
    public TimeActEditorView View;
    public ProjectEntry Project;

    public TimeActViewportFilters(TimeActEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    /// <summary>
    /// Keeps the scene in line with the saved toggles, which all the views of the editor share
    /// </summary>
    public void Update()
    {
        View.RenderScene.SetDrawFilter(RenderFilter.Dummies, CFG.Current.TimeActEditor.TimeActEditor_DisplayDummies);
        View.RenderScene.SetDrawFilter(RenderFilter.Nodes, CFG.Current.TimeActEditor.TimeActEditor_DisplayNodes);
    }

    // ---- quick action bar

    public void QuickActionBar()
    {
        var cfg = CFG.Current.TimeActEditor;

        // Meshes: a draw filter of the scene rather than a setting
        var meshes = View.RenderScene.DrawFilter.HasFlag(RenderFilter.Meshes);
        if (AnimationQuickBar.Toggle(Icons.Cube, "timeActViewportMeshes", ref meshes, LOC.Get("MODEL_Framework_Filter_Mesh_TT")))
            View.RenderScene.ToggleDrawFilter(RenderFilter.Meshes);

        AnimationQuickBar.Toggle(Icons.Star, "timeActViewportDummies",
            ref cfg.TimeActEditor_DisplayDummies, LOC.Get("MODEL_Framework_Filter_DummyPoly_TT"));

        AnimationQuickBar.Toggle(Icons.Sun, "timeActViewportNodes",
            ref cfg.TimeActEditor_DisplayNodes, LOC.Get("MODEL_Framework_Filter_Bone_TT"));

        ImGui.Separator();

        AnimationQuickBar.Toggle(Icons.MapMarker, "timeActViewportEventMarkers",
            ref cfg.TimeActEditor_Display_Event_Markers, LOC.Get("TAE_Editor_Options_Event_Markers_TT"));

        AnimationQuickBar.Toggle(Icons.Bolt, "timeActViewportAttackCapsules",
            ref cfg.TimeActEditor_Display_Attack_Capsules, LOC.Get("TAE_Editor_Options_Attack_Capsules_TT"));

        AnimationQuickBar.Toggle(Icons.Road, "timeActViewportRootPath",
            ref cfg.TimeActEditor_Display_Root_Motion, LOC.Get("TAE_Editor_Options_Root_Motion_Path_TT"));

        AnimationQuickBar.Toggle(Icons.LocationArrow, "timeActViewportApplyRootMotion",
            ref cfg.TimeActEditor_Apply_Root_Motion, LOC.Get("TAE_Editor_Options_Apply_Root_Motion_TT"));

        if (AnimationQuickBar.Toggle(Icons.Fire, "timeActViewportEffects",
                ref cfg.TimeActEditor_Display_Effects, LOC.Get("TAE_Editor_Options_Display_Effects_TT")))
            OnEffectsToggled();

        AnimationQuickBar.Toggle(Icons.VolumeUp, "timeActViewportEventSounds",
            ref cfg.TimeActEditor_Play_Event_Sounds, LOC.Get("TAE_Editor_Options_Play_Event_Sounds_TT"));
    }

    /// <summary>Effects already running are taken away when they are turned off, as the Filters tool does</summary>
    private void OnEffectsToggled()
    {
        if (!CFG.Current.TimeActEditor.TimeActEditor_Display_Effects)
            View.Playback.Effects.Clear();
    }

    // ---- cog menu

    /// <summary>The viewport cog menu's Filters and Display menus</summary>
    public void Display()
    {
        bool ticked;

        if (ImGui.BeginMenu($"{LOC.Get("MODEL_Framework_Filters_Header")}##filtersMenuHeader"))
        {
            // Meshes
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_Mesh")}##meshToggle"))
            {
                View.RenderScene.ToggleDrawFilter(RenderFilter.Meshes);
            }
            ticked = View.RenderScene.DrawFilter.HasFlag(RenderFilter.Meshes);
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Mesh_TT"));
            GUI.ShowActiveStatus(ticked);

            // Dummies
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_DummyPoly")}##dummyPolyToggle"))
            {
                CFG.Current.TimeActEditor.TimeActEditor_DisplayDummies = !CFG.Current.TimeActEditor.TimeActEditor_DisplayDummies;
            }
            ticked = CFG.Current.TimeActEditor.TimeActEditor_DisplayDummies;
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_DummyPoly_TT"));
            GUI.ShowActiveStatus(ticked);

            // Dummy Labels
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_DummyPoly_Labels")}##dummyPolyLabelsToggle"))
            {
                CFG.Current.TimeActEditor.TimeActEditor_DisplayDummyLabels = !CFG.Current.TimeActEditor.TimeActEditor_DisplayDummyLabels;
            }
            ticked = CFG.Current.TimeActEditor.TimeActEditor_DisplayDummyLabels;
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_DummyPoly_Labels_TT"));
            GUI.ShowActiveStatus(ticked);

            // Nodes
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_Bone")}##boneToggle"))
            {
                CFG.Current.TimeActEditor.TimeActEditor_DisplayNodes = !CFG.Current.TimeActEditor.TimeActEditor_DisplayNodes;
            }
            ticked = CFG.Current.TimeActEditor.TimeActEditor_DisplayNodes;
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Bone_TT"));
            GUI.ShowActiveStatus(ticked);

            // Bone Labels
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_Bone_Labels")}##boneLabelsToggle"))
            {
                CFG.Current.TimeActEditor.TimeActEditor_DisplayNodeLabels = !CFG.Current.TimeActEditor.TimeActEditor_DisplayNodeLabels;
            }
            ticked = CFG.Current.TimeActEditor.TimeActEditor_DisplayNodeLabels;
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Bone_Labels_TT"));
            GUI.ShowActiveStatus(ticked);

            ImGui.EndMenu();
        }

        DisplayMenu();
    }

    /// <summary>The event overlays and playback, as the Filters tool's Viewport and Playback sections have them</summary>
    private void DisplayMenu()
    {
        if (!ImGui.BeginMenu($"{LOC.Get("TAE_Viewport_Display_Menu")}##timeActViewportDisplayMenu"))
            return;

        var cfg = CFG.Current.TimeActEditor;

        AnimationQuickBar.Checkbox("TAE_Editor_Options_Event_Markers", "timeActViewportEventMarkersMenu",
            ref cfg.TimeActEditor_Display_Event_Markers, "TAE_Editor_Options_Event_Markers_TT");

        AnimationQuickBar.Checkbox("TAE_Editor_Options_Attack_Capsules", "timeActViewportAttackCapsulesMenu",
            ref cfg.TimeActEditor_Display_Attack_Capsules, "TAE_Editor_Options_Attack_Capsules_TT");

        AnimationQuickBar.Checkbox("TAE_Editor_Options_Root_Motion_Path", "timeActViewportRootPathMenu",
            ref cfg.TimeActEditor_Display_Root_Motion, "TAE_Editor_Options_Root_Motion_Path_TT");

        if (ImGui.Checkbox($"{LOC.Get("TAE_Editor_Options_Display_Effects")}##timeActViewportEffectsMenu", ref cfg.TimeActEditor_Display_Effects))
            OnEffectsToggled();
        GUI.Tooltip(LOC.Get("TAE_Editor_Options_Display_Effects_TT"));

        View.FiltersTool.DisplayEffectStatus();

        ImGui.Separator();

        AnimationQuickBar.Checkbox("TAE_Editor_Options_Apply_Root_Motion", "timeActViewportApplyRootMotionMenu",
            ref cfg.TimeActEditor_Apply_Root_Motion, "TAE_Editor_Options_Apply_Root_Motion_TT");

        AnimationQuickBar.Checkbox("TAE_Editor_Options_Play_Event_Sounds", "timeActViewportEventSoundsMenu",
            ref cfg.TimeActEditor_Play_Event_Sounds, "TAE_Editor_Options_Play_Event_Sounds_TT");

        ImGui.EndMenu();
    }
}
