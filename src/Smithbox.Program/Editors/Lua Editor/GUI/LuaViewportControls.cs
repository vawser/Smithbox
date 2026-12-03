#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;

namespace StudioCore.Editors.LuaEditor;

/// <summary>
/// The Lua Editor's part of the viewport bar: the quick action bar (play or stop the battle simulation, reset the
/// positions, frame the characters, enter or leave First Person Mode) and the top of the cog menu (the same actions,
/// then the direct toggles, then the Effects, Overlays and Animation submenus, which mirror the Viewport Filters tool).
/// The shared Overlay, Gizmos, Rendering and Settings submenus follow.
/// </summary>
public class LuaViewportControls
{
    private readonly LuaEditorScreen Editor;

    public LuaViewportControls(LuaEditorScreen editor)
    {
        Editor = editor;
    }

    private LuaViewer Viewer => Editor.Viewer;
    private LuaBattleView BattleView => Editor.BattleView;
    private LuaFirstPerson FirstPerson => Viewer.FirstPerson;

    private bool Running => Viewer.Simulation.Running;
    private bool CanToggleSimulation => Running || BattleView.CanPlay;

    private static string FirstPersonTooltip =>
        LOC.Get("LUA_FirstPerson_Enter_TT", InputManager.GetHint(KeybindID.MapEditor_FirstPerson_Release));

    public void QuickActionBar()
    {
        // Shows what a click does: Play while stopped, Stop while running
        if (EditorQuickBar.Button(Running ? Icons.Stop : Icons.Play, "luaViewportPlayStop",
                LOC.Get("LUA_Simulation_Toggle_TT"), CanToggleSimulation))
            BattleView.TogglePlay();

        if (EditorQuickBar.Button(Icons.Refresh, "luaViewportResetPositions", LOC.Get("LUA_Battle_Reset_Positions_TT"),
                Viewer.Self != null || Viewer.Target != null))
            Viewer.ResetPositions();

        if (EditorQuickBar.Button(Icons.Crosshairs, "luaViewportFrame", LOC.Get("LUA_Viewport_Frame_TT"), Viewer.CanFrame))
            Viewer.Frame();

        if (FirstPerson.IsWalking)
        {
            if (EditorQuickBar.Button(Icons.SignOut, "luaViewportFirstPersonExit", LOC.Get("LUA_Viewport_First_Person_Exit_TT")))
                FirstPerson.Exit();
        }
        else
        {
            var reason = FirstPerson.CannotEnterReason();
            if (EditorQuickBar.Button(Icons.Male, "luaViewportFirstPersonEnter", reason ?? FirstPersonTooltip, reason == null))
                FirstPerson.Enter();
        }
    }

    /// <summary>The top of the viewport's cog menu: actions, then the direct toggles, then the display submenus</summary>
    public void DisplayMenu()
    {
        var cfg = CFG.Current.LuaEditor;

        // Actions
        if (EditorQuickBar.MenuItem(Running ? "LUA_Simulation_Stop" : "LUA_Simulation_Play", "luaViewportPlayStopMenu",
                LOC.Get("LUA_Simulation_Toggle_TT"), CanToggleSimulation))
            BattleView.TogglePlay();

        if (EditorQuickBar.MenuItem("LUA_Battle_Reset_Positions", "luaViewportResetPositionsMenu",
                LOC.Get("LUA_Battle_Reset_Positions_TT"), Viewer.Self != null || Viewer.Target != null))
            Viewer.ResetPositions();

        if (EditorQuickBar.MenuItem("LUA_Viewport_Frame", "luaViewportFrameMenu", LOC.Get("LUA_Viewport_Frame_TT"), Viewer.CanFrame))
            Viewer.Frame();

        if (FirstPerson.IsWalking)
        {
            if (EditorQuickBar.MenuItem("LUA_FirstPerson_Exit", "luaViewportFirstPersonExitMenu", LOC.Get("LUA_Viewport_First_Person_Exit_TT")))
                FirstPerson.Exit();
        }
        else
        {
            var reason = FirstPerson.CannotEnterReason();
            if (EditorQuickBar.MenuItem("LUA_FirstPerson_Enter", "luaViewportFirstPersonEnterMenu", reason ?? FirstPersonTooltip, reason == null))
                FirstPerson.Enter();
        }

        ImGui.Separator();

        // Direct toggles
        EditorQuickBar.Checkbox("LUA_Filters_Target", "luaViewportTarget", ref cfg.LuaEditor_Display_Target, "LUA_Filters_Target_TT");
        EditorQuickBar.Checkbox("LUA_FirstPerson_Crosshair", "luaViewportCrosshair", ref cfg.LuaEditor_FirstPerson_Crosshair, "LUA_Viewport_Crosshair_TT");

        ImGui.Separator();

        // Submenus
        if (ImGui.BeginMenu($"{LOC.Get("LUA_Filters_Effects_Header")}##luaViewportEffectsMenu"))
        {
            // FX turns every effect on or off; the kinds below pick which play while it is on
            Toggle("LUA_Filters_Fx", ref cfg.LuaEditor_TimeAct_Effects);

            ImGui.BeginDisabled(!cfg.LuaEditor_TimeAct_Effects);
            Toggle("LUA_Filters_Tae_Effects", ref cfg.LuaEditor_Display_Tae_Effects);
            Toggle("LUA_Filters_Bullet_Effects", ref cfg.LuaEditor_Display_Bullet_Effects);
            Toggle("LUA_Filters_Hit_Effects", ref cfg.LuaEditor_Display_Hit_Effects);
            ImGui.EndDisabled();

            ImGui.EndMenu();
        }

        if (ImGui.BeginMenu($"{LOC.Get("LUA_Filters_Overlays_Header")}##luaViewportOverlaysMenu"))
        {
            Toggle("LUA_Filters_Bullets", ref cfg.LuaEditor_Display_Bullets);
            Toggle("LUA_Filters_Reach", ref cfg.LuaEditor_Display_Reach);
            Toggle("LUA_Filters_Trails", ref cfg.LuaEditor_Display_Trails);
            Toggle("LUA_Filters_Impacts", ref cfg.LuaEditor_Display_Impacts);

            ImGui.EndMenu();
        }

        if (ImGui.BeginMenu($"{LOC.Get("LUA_Filters_Animation_Header")}##luaViewportAnimationMenu"))
        {
            Toggle("LUA_Filters_Blend", ref cfg.LuaEditor_Blend_Animations);

            ImGui.BeginDisabled(!cfg.LuaEditor_Blend_Animations);
            ImGui.SetNextItemWidth(160 * DPI.UIScale());
            ImGui.DragFloat($"{LOC.Get("LUA_Filters_Blend_Default")}##luaViewportBlendDefault", ref cfg.LuaEditor_Blend_Default_Time, 0.01f, 0f, 2f, "%.2f s");
            GUI.Tooltip(LOC.Get("LUA_Filters_Blend_Default_TT"));
            ImGui.EndDisabled();

            ImGui.EndMenu();
        }
    }

    private static void Toggle(string locKey, ref bool value)
    {
        EditorQuickBar.Checkbox(locKey, $"luaViewport_{locKey}", ref value, $"{locKey}_TT");
    }
}
