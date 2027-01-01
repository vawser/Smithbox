using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Keybinds;
using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;

namespace StudioCore.Editors.Common;

/// <summary>
///     Hosts a top-level editor's window in the editor host: the window, the "loading" placeholder until the editor
///     is made, and forwarding of the frame update and viewport calls. One for every editor, driven by its
///     <see cref="EditorEntry"/>, in place of a stub class per editor.
/// </summary>
public static class EditorStub
{
    /// <summary>
    ///     Draws the editor's window. Called for the editor the host shows, and for each popped-out editor, once
    ///     <see cref="EditorEntry.IsAvailable"/> holds.
    /// </summary>
    /// <param name="commands">This frame's editor command, or null. Only passed on (without its endpoint) when it
    /// is for this editor.</param>
    /// <param name="poppedOut">Drawn in its own floating window (<see cref="EditorHost.BeginPopOut"/>) rather than
    /// in the main host.</param>
    /// <param name="ownsKeyboard">Whether this editor gets the keyboard shortcuts. False for the editors drawn beside
    /// the one being worked in, whose shortcuts then read as up (<see cref="InputManager.SuppressShortcuts"/>).</param>
    public static unsafe void Display(EditorEntry entry, ProjectEditorHandler handler, float dt, string[] commands,
        bool poppedOut = false, bool ownsKeyboard = true)
    {
        if (commands is { Length: > 0 } && commands[0] == entry.Id)
        {
            commands = commands[1..];
            ImGui.SetNextWindowFocus();
        }
        else
        {
            // A command for an editor the project doesn't have: not this editor's to handle
            commands = null;
        }

        // Switched to (rail, Ctrl+1..9, a jump) while another window had the focus: it takes the focus, so the
        // keyboard follows. Only asked for while an editor is popped out.
        var orchestrator = Smithbox.Orchestrator;
        if (orchestrator?.TakeFocusRequest(entry.Id) == true)
            ImGui.SetNextWindowFocus();

        var screen = entry.Screen(handler);

        // An editor that hit an error shows the error panel until Retry (EditorFaults)
        var fault = EditorFaults.Get(screen);

        // Everything this editor opens from here on (window, popups, style pushes...) is ended back to this point
        // if it throws, so the rest of the frame can still be drawn
        var recovery = new ImGuiErrorRecoveryState();
        ImGuiP.ErrorRecoveryStoreState(ref recovery);

        var open = true;

        try
        {
            // The editors with a viewport draw it behind their window, so the window is see-through where it is.
            // A stopped editor's viewport isn't drawn, so its panel is opaque.
            if (Smithbox.Instance._context.Device == null || fault != null)
            {
                ImGui.PushStyleColor(ImGuiCol.WindowBg, *ImGui.GetStyleColorVec4(ImGuiCol.WindowBg));
            }
            else
            {
                ImGui.PushStyleColor(ImGuiCol.WindowBg, new Vector4(0.0f, 0.0f, 0.0f, 0.0f));
            }

            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(0.0f, 0.0f));

            var name = $"{LOC.Get(entry.LabelKey)}###{entry.WindowId}";
            // ImGui paints a window that has its own OS window with an opaque background, whatever WindowBg's alpha,
            // which hid a popped-out editor's 3D viewport (black). No background at all keeps it see-through; the OS
            // window's swapchain is cleared to the main window's colour before the viewport composites into it.
            var seeThrough = Smithbox.Instance._context.Device != null && fault == null;
            var popOutFlags = ImGuiWindowFlags.MenuBar | (seeThrough ? ImGuiWindowFlags.NoBackground : 0);

            var shown = poppedOut
                ? EditorHost.BeginPopOut(name, ref open, popOutFlags)
                : EditorHost.Begin(name, ImGuiWindowFlags.MenuBar);

            if (shown)
            {
                ImGui.PopStyleColor(1);
                ImGui.PopStyleVar(1);

                // Read by the orchestrator next frame, to tell which editor the keyboard belongs to
                if (poppedOut && EditorHost.IsHostWindowFocused())
                    orchestrator?.ReportPopOutFocus(entry.Id);

                InputManager.SuppressShortcuts = !ownsKeyboard;

                if (fault != null)
                {
                    EditorFaults.DrawPanel(entry, screen, fault);
                }
                else if (screen != null)
                {
                    screen.OnGUI(commands);
                }
                else
                {
                    GUI.Spacer();
                    ImGui.Text(LOC.Get("EDITOR_Editor_Is_Loading"));
                }

                InputManager.SuppressShortcuts = false;

                ImGui.End();

                if (screen != null)
                {
                    // The editor the user is working in: with one editor drawn, it is always that one
                    if (ownsKeyboard)
                        handler.FocusedEditor = screen;

                    // Time-dependent viewport work: a no-op for the editors without a viewport
                    if (fault == null)
                    {
                        handler.DrawnEditors.Add(screen);

                        InputManager.SuppressShortcuts = !ownsKeyboard;
                        screen.Update(dt);
                        InputManager.SuppressShortcuts = false;
                    }
                }
            }
            else
            {
                if (entry.DefocusWhenHidden)
                {
                    screen?.OnDefocus();
                }

                ImGui.PopStyleColor(1);
                ImGui.PopStyleVar(1);
                ImGui.End();
            }
        }
        // Only an editor's own error is caught: one with no editor yet (or in the error panel itself) still ends
        // the program, through the crash handler, as before
        catch (Exception e) when (screen != null && fault == null)
        {
            EditorFaults.Recover(ref recovery);
            EditorFaults.Record(entry, screen, e);
        }
        finally
        {
            // Never left set for what is drawn next (the next editor, the orchestrator's own shortcuts)
            InputManager.SuppressShortcuts = false;
        }

        // The pop-out window's close button docks the editor back into the main host
        if (poppedOut && !open)
            orchestrator?.DockBack(entry.Id);
    }

    /// <summary>
    ///     Renders the viewports of the editors drawn this frame (the main host's and any popped out), if they have
    ///     one.
    /// </summary>
    public static void Draw(ProjectEditorHandler handler, GraphicsDevice device, CommandList cl)
    {
        // No editor drawn (the shown one still loading): as before, the focused editor's
        if (handler.DrawnEditors.Count == 0)
        {
            // A stopped editor's viewport isn't drawn: its state may be what threw
            if (EditorFaults.IsFaulted(handler.FocusedEditor))
                return;

            handler.FocusedEditor?.Draw(device, cl);
            return;
        }

        foreach (var screen in handler.DrawnEditors)
        {
            if (EditorFaults.IsFaulted(screen))
                continue;

            screen.Draw(device, cl);
        }
    }

    /// <summary>
    ///     Tells the editors drawn this frame (and the focused one) the window was resized, for their viewports'
    ///     render targets
    /// </summary>
    public static void EditorResized(ProjectEditorHandler handler, Sdl2Window window, GraphicsDevice device)
    {
        foreach (var screen in handler.DrawnEditors)
            screen.EditorResized(window, device);

        if (handler.FocusedEditor != null && !handler.DrawnEditors.Contains(handler.FocusedEditor))
            handler.FocusedEditor.EditorResized(window, device);
    }
}
