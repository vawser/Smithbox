#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Editors.Viewport;
using StudioCore.Keybinds;
using System;
using System.Numerics;
using Veldrid.Utilities;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// Picking a spot on the map behind the cut: after <see cref="Start" />, the next click (not a drag) in the viewport
/// is cast onto the map's collision and the hit given to the caller. Place Player and Add Actor use it. Stops when its
/// owner's panel isn't drawn any more (<see cref="KeepAlive" />), on Esc (Deselect), or when started again.
/// </summary>
public class CutsceneViewportPick
{
    private readonly CutsceneEditorView Editor;

    private const float ClickSlop = 5f;

    private Action<Vector3>? OnHit;
    private object? Owner;
    private Vector2? PressAt;
    private int AliveFrame = -10;

    public CutsceneViewportPick(CutsceneEditorView editor)
    {
        Editor = editor;
    }

    public bool Picking => OnHit != null;

    /// <summary>Whether <paramref name="owner" /> started the pick under way</summary>
    public bool IsPickingFor(object owner) => OnHit != null && Owner == owner;

    public void Start(object owner, Action<Vector3> onHit)
    {
        Owner = owner;
        OnHit = onHit;
        PressAt = null;
        AliveFrame = ImGui.GetFrameCount();
    }

    public void Cancel()
    {
        OnHit = null;
        Owner = null;
        PressAt = null;
    }

    /// <summary>Called each frame by the panel that started the pick while it is drawn</summary>
    public void KeepAlive(object owner)
    {
        if (Owner == owner)
            AliveFrame = ImGui.GetFrameCount();
    }

    /// <summary>A click in the viewport while picking: true when it took the click</summary>
    public bool HandleViewportInput(VulkanViewport viewport, Ray ray, bool canPick)
    {
        if (OnHit != null && ImGui.GetFrameCount() - AliveFrame > 2)
            Cancel();

        if (OnHit is not { } onHit)
            return false;

        var mouse = InputManager.MousePosition;
        if (InputManager.IsMousePressed(MousebindID.Viewport_Picking_Action))
            PressAt = canPick ? mouse : null;

        if (!InputManager.IsMouseReleased(MousebindID.Viewport_Picking_Action))
            return PressAt != null;

        var press = PressAt;
        PressAt = null;
        if (press is not { } start || !canPick || Vector2.Distance(start, mouse) > ClickSlop * DPI.UIScale())
            return false;

        if (Editor.Backdrop.RayCastCollision(ray.Origin, ray.Direction) is not { } hit)
        {
            Smithbox.Log(this, LOC.Get("CUTSCENE_Place_Pick_Missed"), Microsoft.Extensions.Logging.LogLevel.Warning);
            return true;
        }

        Cancel();
        onHit(hit);
        return true;
    }
}
