#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;

namespace StudioCore.Editors.ProjectileEditor;

/// <summary>
/// The Projectile Editor's part of the viewport's menu bar: a quick action bar of the playback actions, and the top of
/// the cog menu (the same actions, then the playback toggles, then the Effects and Overlays submenus). The Playback
/// tool and the Simulation Filters tool keep the full set, with the sliders.
/// </summary>
public class ProjectileViewportControls
{
    private readonly ProjectileEditorView View;

    public ProjectileViewportControls(ProjectileEditorView view)
    {
        View = view;
    }

    private ProjectileSimulator Simulator => View.Simulator;

    private bool HasResult => Simulator.Result != null;

    private bool HasRow => Simulator.Row != null;

    private static string PlayPauseTooltip =>
        LOC.Get("PROJECTILE_Play_Pause_TT", InputManager.GetHint(KeybindID.ProjectileEditor_Toggle_Playback));

    public void QuickActionBar()
    {
        // Shows what a click does: Play while paused, Pause while playing
        if (EditorQuickBar.Button(Simulator.Playing ? Icons.Pause : Icons.Play, "projectileViewportPlayPause",
                PlayPauseTooltip, HasResult))
            Simulator.TogglePlay();

        if (EditorQuickBar.Button(Icons.Stop, "projectileViewportStop", LOC.Get("PROJECTILE_Stop_TT"), HasResult))
            Simulator.Stop();

        if (EditorQuickBar.Button(Icons.Crosshairs, "projectileViewportFrame", LOC.Get("PROJECTILE_Frame_TT")))
            View.ViewportWindow.FrameSimulation();

        if (EditorQuickBar.Button(Icons.Random, "projectileViewportReroll", LOC.Get("PROJECTILE_Reroll_TT"), HasRow))
            Reroll();
    }

    /// <summary>
    /// The top of the viewport's cog menu: actions, then the playback toggles, then the display submenus (the shared
    /// Overlay, Gizmos, Rendering and Settings submenus follow)
    /// </summary>
    public void DisplayMenu()
    {
        var cfg = CFG.Current.ProjectileEditor;

        // Actions
        if (ImGui.MenuItem($"{LOC.Get(Simulator.Playing ? "PROJECTILE_Pause" : "PROJECTILE_Play")}##projectileViewportPlayPauseMenu",
                InputManager.GetHint(KeybindID.ProjectileEditor_Toggle_Playback), false, HasResult))
            Simulator.TogglePlay();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(PlayPauseTooltip);

        if (EditorQuickBar.MenuItem("PROJECTILE_Stop", "projectileViewportStopMenu", LOC.Get("PROJECTILE_Stop_TT"), HasResult))
            Simulator.Stop();

        if (EditorQuickBar.MenuItem("PROJECTILE_Frame_Simulation", "projectileViewportFrameMenu", LOC.Get("PROJECTILE_Frame_TT")))
            View.ViewportWindow.FrameSimulation();

        if (EditorQuickBar.MenuItem("PROJECTILE_Reroll", "projectileViewportRerollMenu", LOC.Get("PROJECTILE_Reroll_TT"), HasRow))
            Reroll();

        ImGui.Separator();

        // Direct toggles
        EditorQuickBar.Checkbox("PROJECTILE_Auto_Play_On_Select", "projectileViewportAutoPlay",
            ref cfg.ProjectileEditor_Auto_Play_On_Select, "PROJECTILE_Auto_Play_On_Select_TT");

        EditorQuickBar.Checkbox("PROJECTILE_Frame_On_Select", "projectileViewportFrameOnSelect",
            ref cfg.ProjectileEditor_Frame_On_Select, "PROJECTILE_Frame_On_Select_TT");

        EditorQuickBar.Checkbox("PROJECTILE_Loop", "projectileViewportLoop",
            ref cfg.ProjectileEditor_Loop, "PROJECTILE_Loop_TT");

        ImGui.Separator();

        // Submenus
        if (ImGui.BeginMenu($"{LOC.Get("PROJECTILE_SimulationFilters_Effects_Header")}##projectileViewportEffectsMenu"))
        {
            // FX turns every effect on or off; the two below pick which kinds play while it is on
            Toggle("PROJECTILE_Display_Fx", ref cfg.ProjectileEditor_Display_Fx);

            ImGui.BeginDisabled(!cfg.ProjectileEditor_Display_Fx);
            Toggle("PROJECTILE_Display_Effects", ref cfg.ProjectileEditor_Display_Effects);
            Toggle("PROJECTILE_Display_Hit_Effects", ref cfg.ProjectileEditor_Display_Hit_Effects);
            ImGui.EndDisabled();

            ImGui.EndMenu();
        }

        if (ImGui.BeginMenu($"{LOC.Get("PROJECTILE_SimulationFilters_Overlays_Header")}##projectileViewportOverlaysMenu"))
        {
            Toggle("PROJECTILE_Display_Bullets", ref cfg.ProjectileEditor_Display_Bullets);
            Toggle("PROJECTILE_Display_Impacts", ref cfg.ProjectileEditor_Display_Impacts);
            Toggle("PROJECTILE_Display_Trails", ref cfg.ProjectileEditor_Display_Trails);
            Toggle("PROJECTILE_Display_Reach", ref cfg.ProjectileEditor_Display_Reach);
            Toggle("PROJECTILE_Display_Damage", ref cfg.ProjectileEditor_Display_Damage);
            Toggle("PROJECTILE_Display_Target", ref cfg.ProjectileEditor_Display_Target);
            Toggle("PROJECTILE_Display_Target_Path", ref cfg.ProjectileEditor_Display_Target_Path);
            Toggle("PROJECTILE_Display_Wall", ref cfg.ProjectileEditor_Display_Wall);
            Toggle("PROJECTILE_Display_Ground_Grid", ref cfg.ProjectileEditor_Display_Ground_Grid);

            ImGui.EndMenu();
        }
    }

    /// <summary>Another set of random values for the bullets' aim, life and timing, as the Playback tool's button</summary>
    private void Reroll()
    {
        CFG.Current.ProjectileEditor.ProjectileEditor_Seed++;
        Simulator.Invalidate();
    }

    private static void Toggle(string locKey, ref bool value) =>
        EditorQuickBar.Checkbox(locKey, $"projectileViewport_{locKey}", ref value, $"{locKey}_TT");
}
