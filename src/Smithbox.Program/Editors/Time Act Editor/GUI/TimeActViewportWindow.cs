using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Editors.ModelEditor;
using StudioCore.Editors.Viewport;
using System;
using System.Collections.Generic;
using System.Text;
using SoulsFormats;
using StudioCore.Keybinds;
using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;
using Veldrid.Utilities;

namespace StudioCore.Editors.TimeActEditor;
public class TimeActViewportWindow
{
    public TimeActEditorView View;
    public ProjectEntry Project;

    public IViewport Viewport;
    public Rectangle Rect;

    public bool AltHeld;
    public bool CtrlHeld;
    public bool ShiftHeld;
    public bool ViewportUsingKeyboard;

    // The model to frame once its meshes have loaded
    public TimeActContainer PendingFrameContainer;

    public TimeActViewportWindow(TimeActEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;

        Rect = view.Window.Bounds;

        // Without a renderer the viewport is still shown, as a disabled placeholder
        if (Smithbox.Instance.HasRenderer)
        {
            Viewport = new VulkanViewport(View.Universe, $"TimeActViewport_{View.ViewIndex}", Rect.Width, Rect.Height, view.RenderScene);
        }
        else
        {
            Viewport = new NullViewport(View.Universe, $"TimeActViewport_{View.ViewIndex}", Rect.Width, Rect.Height, view.RenderScene);
        }
    }

    public void Display(uint dockspaceId)
    {
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_TimeActEditorView);

        if (Viewport is VulkanViewport vulkanViewport)
        {
            vulkanViewport.Display();

            UpdatePendingFrame();

            DisplayEventHover();
            DisplayEventMenu();
        }

        if (Viewport is NullViewport nullViewport)
        {
            nullViewport.Display();
        }
    }

    /// <summary>
    /// Mesh bounds are only known once the resource manager has committed the model,
    /// which happens on the main thread some frames after the load was requested.
    /// </summary>
    private void UpdatePendingFrame()
    {
        if (PendingFrameContainer == null)
            return;

        if (PendingFrameContainer.TryGetMeshBounds(out var bounds))
        {
            Viewport.FitBox(bounds);

            PendingFrameContainer = null;
        }
    }

    // ---- clicking the events' shapes (hitboxes, bullets, effect and sound markers)

    // Where a click began, if it began where it can pick; a click moving further than ClickSlop is a drag (the
    // camera's), not a pick. The right button flies the camera, so only a right click that doesn't move opens the menu.
    private Vector2? LeftPressAt;
    private Vector2? RightPressAt;
    private const float ClickSlop = 5f;

    // The event under the mouse, and since when, for its tooltip
    private TAE.Event HoverEvent;
    private double HoverSince;

    // The event whose menu opens next frame, and the one it is open for
    private TAE.Event PendingMenuEvent;
    private TAE.Event MenuEvent;

    /// <summary>
    /// A click on an event's shape in the viewport: selects the event (so the graph and the properties show it), and
    /// Ctrl+click goes to what it refers to (its BehaviorParam row first). A right click that doesn't move opens a menu
    /// of its references. Called by the viewport before its own picking; true when the click was taken.
    /// </summary>
    public bool HandleViewportInput(VulkanViewport viewport, Ray ray, bool canPick)
    {
        var mouse = InputManager.MousePosition;
        var display = View.Playback?.EventDisplay;

        if (display == null)
            return false;

        // What is under the mouse, when no button is held
        var idle = !InputManager.IsMouseDown(MouseButton.Left) && !InputManager.IsMouseDown(MouseButton.Right);
        var hovered = canPick && idle ? display.PickEvent(ray) : null;
        if (hovered != HoverEvent)
        {
            HoverEvent = hovered;
            HoverSince = ImGui.GetTime();
        }

        if (InputManager.IsMousePressed(MousebindID.Viewport_Picking_Action))
            LeftPressAt = canPick ? mouse : null;

        if (InputManager.IsMousePressed(MouseButton.Right))
            RightPressAt = canPick ? mouse : null;

        if (InputManager.IsMouseReleased(MouseButton.Right))
        {
            var start = RightPressAt;
            RightPressAt = null;

            if (start is { } at && canPick && Vector2.Distance(at, mouse) <= ClickSlop * DPI.UIScale() &&
                display.PickEvent(ray) is { } menuEvent)
            {
                PendingMenuEvent = menuEvent;
                return true;
            }
        }

        if (!InputManager.IsMouseReleased(MousebindID.Viewport_Picking_Action))
            return false;

        var press = LeftPressAt;
        LeftPressAt = null;

        if (press is not { } pressAt || !canPick || Vector2.Distance(pressAt, mouse) > ClickSlop * DPI.UIScale())
            return false;

        if (display.PickEvent(ray) is not { } ev)
            return false;

        View.Selection.SelectedEvent = ev;

        if (InputManager.HasCtrlDown())
        {
            var target = TimeActEventRefs.Primary(View, ev);
            if (!target.IsNone)
                RefActions.RunDefault(Project, target);
        }

        return true;
    }

    private string GetEventName(TAE.Event ev)
    {
        var source = View.Selection.SelectedTimeActContainerWrapper;
        var template = source != null ? Project.Handler.TimeActData?.GetTemplate(source) : null;
        return TimeActQueryMatcher.GetEventName(ev, template);
    }

    private void DisplayEventHover()
    {
        if (HoverEvent == null || ImGui.GetTime() - HoverSince < 0.4 || ImGui.IsPopupOpen("", ImGuiPopupFlags.AnyPopupId))
            return;

        var refs = TimeActEventRefs.ForEvent(View, HoverEvent);
        var hint = refs.Count > 0 && RefUi.Hint(Project, refs[0]) is { } refHint
            ? LOC.Get("REF_WLD_Viewport_Hint", refHint)
            : LOC.Get("REF_WLD_Viewport_Hint_Select");

        TimeActEventRefs.Tooltip(Project, GetEventName(HoverEvent), refs, hint);
    }

    private void DisplayEventMenu()
    {
        if (PendingMenuEvent != null)
        {
            MenuEvent = PendingMenuEvent;
            PendingMenuEvent = null;
            ImGui.OpenPopup("##taeViewportEventMenu");
        }

        if (!ImGui.BeginPopup("##taeViewportEventMenu"))
            return;

        if (MenuEvent != null)
        {
            ImGui.TextDisabled(GetEventName(MenuEvent));

            if (ImGui.MenuItem($"{LOC.Get("REF_WLD_Select_Event")}##taeViewportSelectEvent"))
                View.Selection.SelectedEvent = MenuEvent;

            var refs = TimeActEventRefs.ForEvent(View, MenuEvent);
            if (refs.Count > 0)
            {
                ImGui.Separator();
                RefUi.MenuItems(Project, refs);
            }
        }

        ImGui.EndPopup();
    }

    public void Update(float deltatime)
    {
        if (Viewport != null)
        {
            ViewportUsingKeyboard = Viewport.Update(View.Window, deltatime);
        }
    }

    public void EditorResized(Sdl2Window window, GraphicsDevice device)
    {
        View.Window = window;
        Rect = window.Bounds;
    }

    public void Draw(GraphicsDevice device, CommandList cl)
    {
        Viewport?.Draw(device, cl);
    }

    public bool InputCaptured()
    {
        return Viewport?.IsViewportSelected ?? false;
    }

    public void UpdateDisplayNodes()
    {
        var wrapper = View.Selection.SelectedTimeActModelWrapper;

        if (wrapper == null)
            return;

        var container = wrapper.Container;

        if (container == null)
            return;

        foreach (var obj in container.Dummies)
        {
            obj.RenderSceneMesh = null;
            container.AssignDummyDrawable(obj, wrapper);
        }

        foreach (var obj in container.Nodes)
        {
            obj.RenderSceneMesh = null;
            container.AssignNodeDrawable(obj, wrapper);
        }
    }
}
