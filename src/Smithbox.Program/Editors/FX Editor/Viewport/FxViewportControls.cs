using Hexa.NET.ImGui;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.FxEditor;

/// <summary>
/// The FX Editor's part of the viewport's menu bar: the playback actions in its quick action bar, and the playback
/// actions, preview options and display filters at the top of its cog menu. The Preview tool keeps the full set,
/// with the sliders.
/// </summary>
public class FxViewportControls
{
    private readonly FxEditorView View;

    public FxViewportControls(FxEditorView view)
    {
        View = view;
    }

    private FxPlayback Playback => View.Playback;

    private bool HasEffect => View.Selection.Entry != null;

    /// <summary>Playback actions only: the display options are in the cog menu</summary>
    public void QuickActionBar()
    {
        // Shows what a click does: Play while paused, Pause while playing
        if (EditorQuickBar.Button(Playback.Playing ? Icons.Pause : Icons.Play, "fxViewportPlayPause",
                LOC.Get("FX_PreviewTool_PlayPause_TT")))
            PlayPause();

        if (EditorQuickBar.Button(Icons.FastBackward, "fxViewportRestart", LOC.Get("FX_PreviewTool_Restart_TT"), HasEffect))
            Restart();

        if (EditorQuickBar.Button(Icons.Crosshairs, "fxViewportFrame", LOC.Get("FX_PreviewTool_Frame_TT"), HasEffect))
            View.ViewportWindow.Frame();
    }

    /// <summary>
    /// The top of the viewport's cog menu: actions, then the preview toggles, then the FX submenus (the shared
    /// Overlay, Gizmos, Rendering and Settings submenus follow)
    /// </summary>
    public void DisplayMenu()
    {
        // Actions
        if (ImGui.MenuItem($"{LOC.Get(Playback.Playing ? "FX_PreviewTool_Pause" : "FX_PreviewTool_Play")}##fxViewportPlayPauseMenu"))
            PlayPause();
        GUI.Tooltip(LOC.Get("FX_PreviewTool_PlayPause_TT"));

        if (EditorQuickBar.MenuItem("FX_PreviewTool_Restart", "fxViewportRestartMenu", LOC.Get("FX_PreviewTool_Restart_TT"), HasEffect))
            Restart();

        if (EditorQuickBar.MenuItem("FX_PreviewTool_Frame", "fxViewportFrameMenu", LOC.Get("FX_PreviewTool_Frame_TT"), HasEffect))
            View.ViewportWindow.Frame();

        ImGui.Separator();

        // Direct toggles
        var fx = CFG.Current.FxEditor;

        EditorQuickBar.Checkbox("FX_Cog_Auto_Frame", "fxViewportAutoFrame",
            ref fx.FxEditor_Viewport_Auto_Frame, "FX_PreviewTool_Auto_Frame_TT");

        // Turning live editing off takes back a live change still showing
        if (EditorQuickBar.Checkbox("FX_PreviewTool_Live_Preview", "fxViewportLivePreview",
                ref fx.FxEditor_Live_Preview, "FX_PreviewTool_Live_Preview_TT") && !fx.FxEditor_Live_Preview)
            View.Live.Revert();

        var loop = Playback.Loop;
        if (EditorQuickBar.Checkbox("FX_PreviewTool_Loop", "fxViewportLoop", ref loop, "FX_PreviewTool_Loop_TT"))
            Playback.Loop = loop;

        ImGui.Separator();

        // Submenus
        if (ImGui.BeginMenu($"{LOC.Get("FX_Cog_Effect_Display_Menu")}##fxViewportDisplayMenu"))
        {
            EditorQuickBar.Checkbox("FX_PreviewTool_Display_Billboards", "fxViewportBillboards",
                ref fx.FxEditor_Viewport_Display_Billboards, "FX_PreviewTool_Display_Billboards_TT");
            EditorQuickBar.Checkbox("FX_PreviewTool_Display_Screen_Effects", "fxViewportScreenEffects",
                ref fx.FxEditor_Viewport_Display_Screen_Effects, "FX_PreviewTool_Display_Screen_Effects_TT");
            EditorQuickBar.Checkbox("FX_PreviewTool_Display_Lens_Flares", "fxViewportLensFlares",
                ref fx.FxEditor_Viewport_Display_Lens_Flares, "FX_PreviewTool_Display_Lens_Flares_TT");
            EditorQuickBar.Checkbox("FX_PreviewTool_Display_Gpu_Particles", "fxViewportGpuParticles",
                ref fx.FxEditor_Viewport_Display_Gpu_Particles, "FX_PreviewTool_Display_Gpu_Particles_TT");
            EditorQuickBar.Checkbox("FX_PreviewTool_Display_Models", "fxViewportModels",
                ref fx.FxEditor_Viewport_Display_Models, "FX_PreviewTool_Display_Models_TT");
            EditorQuickBar.Checkbox("FX_PreviewTool_Display_Lights", "fxViewportLights",
                ref fx.FxEditor_Viewport_Display_Lights, "FX_PreviewTool_Display_Lights_TT");

            ImGui.Separator();

            EditorQuickBar.Checkbox("FX_PreviewTool_Display_Light_Markers", "fxViewportLightMarkers",
                ref fx.FxEditor_Viewport_Display_Light_Markers, "FX_PreviewTool_Display_Light_Markers_TT");
            EditorQuickBar.Checkbox("FX_PreviewTool_Display_Particles", "fxViewportParticleMarkers",
                ref fx.FxEditor_Viewport_Display_Particle_Markers, "FX_PreviewTool_Display_Particles_TT");
            EditorQuickBar.Checkbox("FX_PreviewTool_Display_Shapes", "fxViewportShapes",
                ref fx.FxEditor_Viewport_Display_Emitter_Shapes, "FX_PreviewTool_Display_Shapes_TT");
            EditorQuickBar.Checkbox("FX_PreviewTool_Display_Axes", "fxViewportAxes",
                ref fx.FxEditor_Viewport_Display_Node_Axes, "FX_PreviewTool_Display_Axes_TT");

            ImGui.EndMenu();
        }

        if (ImGui.BeginMenu($"{LOC.Get("FX_PreviewTool_Forces_Header")}##fxViewportForcesMenu"))
        {
            EditorQuickBar.Checkbox("FX_PreviewTool_Effect_Forces", "fxViewportEffectForces",
                ref fx.FxEditor_Preview_Effect_Forces, "FX_PreviewTool_Effect_Forces_TT");
            EditorQuickBar.Checkbox("FX_PreviewTool_Wind", "fxViewportWind",
                ref fx.FxEditor_Preview_Wind, "FX_PreviewTool_Wind_TT");

            ImGui.EndMenu();
        }
    }

    private void PlayPause() => Playback.Playing = !Playback.Playing;

    private void Restart()
    {
        Playback.Restart();
        Playback.Playing = true;
    }
}
