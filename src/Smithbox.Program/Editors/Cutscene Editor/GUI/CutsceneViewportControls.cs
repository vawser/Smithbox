#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Editors.AnimationEditor;
using System;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// The Cutscene Editor's part of the shared viewport menubar: the quick action bar (on/off icons for what the scene
/// loads, the overlays, what plays, and looking through the cut's camera) and the cog menu's Scene, Overlays, Playback
/// and Camera menus. They change the same settings as the Cutscene Filters tool, through the view's Set* methods for
/// the ones that load or play something.
/// </summary>
public class CutsceneViewportControls
{
    private readonly CutsceneEditorView Editor;

    public CutsceneViewportControls(CutsceneEditorView editor)
    {
        Editor = editor;
    }

    // ---- quick action bar

    public void QuickActionBar()
    {
        var cfg = CFG.Current.CutsceneEditor;

        // Scene
        var loadMap = cfg.CutsceneEditor_Load_Map;
        if (AnimationQuickBar.Toggle(Icons.Map, "cutsceneViewportMap", ref loadMap, LOC.Get("CUTSCENE_FiltersTool_Map_TT")))
            Editor.SetLoadMap(loadMap);

        var mapAssets = cfg.CutsceneEditor_Map_Load_Assets;
        if (AnimationQuickBar.Toggle(Icons.Cubes, "cutsceneViewportMapAssets", ref mapAssets, LOC.Get("CUTSCENE_FiltersTool_Map_Assets_TT"), cfg.CutsceneEditor_Load_Map))
            Editor.SetMapAssets(mapAssets);

        var mapCharacters = cfg.CutsceneEditor_Map_Load_Characters;
        if (AnimationQuickBar.Toggle(Icons.Users, "cutsceneViewportMapCharacters", ref mapCharacters, LOC.Get("CUTSCENE_FiltersTool_Map_Characters_TT"), cfg.CutsceneEditor_Load_Map))
            Editor.SetMapCharacters(mapCharacters);

        var models = cfg.CutsceneEditor_Load_Models;
        if (AnimationQuickBar.Toggle(Icons.Male, "cutsceneViewportModels", ref models, LOC.Get("CUTSCENE_FiltersTool_Models_TT")))
            Editor.SetLoadModels(models);

        ImGui.Separator();

        // Overlays
        AnimationQuickBar.Toggle(Icons.Road, "cutsceneViewportCameraPath",
            ref cfg.CutsceneEditor_Display_Camera_Path, LOC.Get("CUTSCENE_FiltersTool_Camera_Path_TT"));

        AnimationQuickBar.Toggle(Icons.Camera, "cutsceneViewportCamera",
            ref cfg.CutsceneEditor_Display_Camera, LOC.Get("CUTSCENE_FiltersTool_Camera_TT"));

        AnimationQuickBar.Toggle(Icons.MapMarker, "cutsceneViewportMarkers",
            ref cfg.CutsceneEditor_Display_Markers, LOC.Get("CUTSCENE_Menu_Display_Markers_TT"));

        AnimationQuickBar.Toggle(Icons.Commenting, "cutsceneViewportSubtitles",
            ref cfg.CutsceneEditor_Display_Subtitles, LOC.Get("CUTSCENE_Menu_Display_Subtitles_TT"));

        AnimationQuickBar.Toggle(Icons.Adjust, "cutsceneViewportFades",
            ref cfg.CutsceneEditor_Display_Fades, LOC.Get("CUTSCENE_FiltersTool_Fades_TT"));

        var effects = cfg.CutsceneEditor_Display_Effects;
        if (AnimationQuickBar.Toggle(Icons.Fire, "cutsceneViewportEffects", ref effects, LOC.Get("CUTSCENE_FiltersTool_Effects_TT")))
            Editor.SetDisplayEffects(effects);

        ImGui.Separator();

        // Playback
        var voices = cfg.CutsceneEditor_Play_Voices;
        if (AnimationQuickBar.Toggle(Icons.Microphone, "cutsceneViewportVoices", ref voices, LOC.Get("CUTSCENE_Menu_Play_Voices_TT")))
            Editor.SetPlayVoices(voices);

        var sounds = cfg.CutsceneEditor_Play_Sounds;
        if (AnimationQuickBar.Toggle(Icons.VolumeUp, "cutsceneViewportSounds", ref sounds, LOC.Get("CUTSCENE_Menu_Play_Sounds_TT")))
            Editor.SetPlaySounds(sounds);

        ImGui.Separator();

        // View
        AnimationQuickBar.Toggle(Icons.Eye, "cutsceneViewportLookThrough",
            ref cfg.CutsceneEditor_Look_Through_Camera, LOC.Get("CUTSCENE_Menu_Look_Through_TT"));
    }

    // ---- cog menu

    /// <summary>The viewport cog menu's Scene, Overlays, Playback and Camera menus</summary>
    public void DisplayMenu()
    {
        SceneMenu();
        OverlaysMenu();
        PlaybackMenu();

        if (ImGui.BeginMenu($"{LOC.Get("CUTSCENE_Menu_Camera")}##cutsceneViewportCameraMenu"))
        {
            CameraMenuItems();
            ImGui.EndMenu();
        }
    }

    private void SceneMenu()
    {
        if (!ImGui.BeginMenu($"{LOC.Get("CUTSCENE_FiltersTool_Scene_Header")}##cutsceneViewportSceneMenu"))
            return;

        MapItems();

        var models = CFG.Current.CutsceneEditor.CutsceneEditor_Load_Models;
        if (ImGui.Checkbox($"{LOC.Get("CUTSCENE_FiltersTool_Models")}##cutsceneViewportModelsMenu", ref models))
            Editor.SetLoadModels(models);
        GUI.Tooltip(LOC.Get("CUTSCENE_FiltersTool_Models_TT"));

        ImGui.EndMenu();
    }

    /// <summary>The map behind the cut: on or off, with its assets and characters (also in the list's cog menu)</summary>
    public void MapItems()
    {
        var cfg = CFG.Current.CutsceneEditor;

        var loadMap = cfg.CutsceneEditor_Load_Map;
        if (ImGui.Checkbox($"{LOC.Get("CUTSCENE_FiltersTool_Map")}##cutsceneViewportMapMenu", ref loadMap))
            Editor.SetLoadMap(loadMap);
        GUI.Tooltip(LOC.Get("CUTSCENE_FiltersTool_Map_TT"));

        ImGui.BeginDisabled(!cfg.CutsceneEditor_Load_Map);

        var mapAssets = cfg.CutsceneEditor_Map_Load_Assets;
        if (ImGui.Checkbox($"{LOC.Get("CUTSCENE_FiltersTool_Map_Assets")}##cutsceneViewportMapAssetsMenu", ref mapAssets))
            Editor.SetMapAssets(mapAssets);
        GUI.Tooltip(LOC.Get("CUTSCENE_FiltersTool_Map_Assets_TT"));

        var mapCharacters = cfg.CutsceneEditor_Map_Load_Characters;
        if (ImGui.Checkbox($"{LOC.Get("CUTSCENE_FiltersTool_Map_Characters")}##cutsceneViewportMapCharactersMenu", ref mapCharacters))
            Editor.SetMapCharacters(mapCharacters);
        GUI.Tooltip(LOC.Get("CUTSCENE_FiltersTool_Map_Characters_TT"));

        ImGui.EndDisabled();
    }

    private void OverlaysMenu()
    {
        if (!ImGui.BeginMenu($"{LOC.Get("CUTSCENE_FiltersTool_Overlays_Header")}##cutsceneViewportOverlaysMenu"))
            return;

        var cfg = CFG.Current.CutsceneEditor;

        AnimationQuickBar.Checkbox("CUTSCENE_FiltersTool_Camera_Path", "cutsceneViewportCameraPathMenu",
            ref cfg.CutsceneEditor_Display_Camera_Path, "CUTSCENE_FiltersTool_Camera_Path_TT");

        AnimationQuickBar.Checkbox("CUTSCENE_FiltersTool_Camera", "cutsceneViewportCameraMenuToggle",
            ref cfg.CutsceneEditor_Display_Camera, "CUTSCENE_FiltersTool_Camera_TT");

        AnimationQuickBar.Checkbox("CUTSCENE_FiltersTool_Markers", "cutsceneViewportMarkersMenu",
            ref cfg.CutsceneEditor_Display_Markers, "CUTSCENE_Menu_Display_Markers_TT");

        AnimationQuickBar.Checkbox("CUTSCENE_FiltersTool_Subtitles", "cutsceneViewportSubtitlesMenu",
            ref cfg.CutsceneEditor_Display_Subtitles, "CUTSCENE_Menu_Display_Subtitles_TT");

        AnimationQuickBar.Checkbox("CUTSCENE_FiltersTool_Fades", "cutsceneViewportFadesMenu",
            ref cfg.CutsceneEditor_Display_Fades, "CUTSCENE_FiltersTool_Fades_TT");

        var effects = cfg.CutsceneEditor_Display_Effects;
        if (ImGui.Checkbox($"{LOC.Get("CUTSCENE_FiltersTool_Effects")}##cutsceneViewportEffectsMenu", ref effects))
            Editor.SetDisplayEffects(effects);
        GUI.Tooltip(LOC.Get("CUTSCENE_FiltersTool_Effects_TT"));

        ImGui.EndMenu();
    }

    private void PlaybackMenu()
    {
        if (!ImGui.BeginMenu($"{LOC.Get("CUTSCENE_FiltersTool_Playback_Header")}##cutsceneViewportPlaybackMenu"))
            return;

        var cfg = CFG.Current.CutsceneEditor;

        var voices = cfg.CutsceneEditor_Play_Voices;
        if (ImGui.Checkbox($"{LOC.Get("CUTSCENE_FiltersTool_Voices")}##cutsceneViewportVoicesMenu", ref voices))
            Editor.SetPlayVoices(voices);
        GUI.Tooltip(LOC.Get("CUTSCENE_Menu_Play_Voices_TT"));

        var sounds = cfg.CutsceneEditor_Play_Sounds;
        if (ImGui.Checkbox($"{LOC.Get("CUTSCENE_FiltersTool_Sounds")}##cutsceneViewportSoundsMenu", ref sounds))
            Editor.SetPlaySounds(sounds);
        GUI.Tooltip(LOC.Get("CUTSCENE_Menu_Play_Sounds_TT"));

        ImGui.EndMenu();
    }

    // ---- camera: shared by the viewport cog menu, the timeline cog menu and the editor's Camera menu

    private static readonly string[] AxisNames = ["+X", "-X", "+Y", "-Y", "+Z", "-Z"];

    /// <summary>Look Through, the camera bone axes and how its FOV is read</summary>
    public static void CameraMenuItems()
    {
        var cfg = CFG.Current.CutsceneEditor;

        if (ImGui.MenuItem(LOC.Get("CUTSCENE_Menu_Look_Through"), "", cfg.CutsceneEditor_Look_Through_Camera))
            cfg.CutsceneEditor_Look_Through_Camera = !cfg.CutsceneEditor_Look_Through_Camera;
        GUI.Tooltip(LOC.Get("CUTSCENE_Menu_Look_Through_TT"));

        ImGui.Separator();

        AxisCombo(LOC.Get("CUTSCENE_Menu_Forward_Axis"), "##cutsceneForwardAxis", ref cfg.CutsceneEditor_Camera_Forward_Axis);
        AxisCombo(LOC.Get("CUTSCENE_Menu_Up_Axis"), "##cutsceneUpAxis", ref cfg.CutsceneEditor_Camera_Up_Axis);
        GUI.Tooltip(LOC.Get("CUTSCENE_Menu_Axes_TT"));

        if (ImGui.MenuItem(LOC.Get("CUTSCENE_Menu_Fov_Horizontal"), "", cfg.CutsceneEditor_Camera_Fov_Is_Horizontal))
            cfg.CutsceneEditor_Camera_Fov_Is_Horizontal = !cfg.CutsceneEditor_Camera_Fov_Is_Horizontal;
        GUI.Tooltip(LOC.Get("CUTSCENE_Menu_Fov_Horizontal_TT"));
    }

    private static void AxisCombo(string label, string id, ref int value)
    {
        ImGui.Text(label);
        ImGui.SameLine();
        ImGui.SetNextItemWidth(80 * DPI.UIScale());
        if (ImGui.BeginCombo(id, AxisNames[Math.Clamp(value, 0, 5)]))
        {
            for (var i = 0; i < AxisNames.Length; i++)
            {
                if (ImGui.Selectable(AxisNames[i], i == value))
                    value = i;
            }

            ImGui.EndCombo();
        }
    }
}
