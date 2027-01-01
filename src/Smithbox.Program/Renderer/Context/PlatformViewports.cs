using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;

namespace StudioCore.Renderer;

/// <summary>
/// Where ImGui's viewports (OS windows) are drawn to, for code that draws straight into a window rather than through
/// ImGui: the 3D editor viewports composite their final image into the framebuffer of the OS window their ImGui
/// window is on, at the window's position relative to that OS window (UI Flexibility Plan.md §8, split view).
///
/// The main window is viewport <see cref="MainViewportId"/>, drawn to the device's swapchain. Other viewports are the
/// OS windows the multi-viewport backend (VulkanImGuiRenderer) creates for ImGui windows outside the main window.
/// </summary>
public static class PlatformViewports
{
    /// <summary>The backend sets this to the main viewport's ImGui ID once ImGui is set up</summary>
    public static uint MainViewportId { get; set; }

    // Set by the multi-viewport backend: ImGui viewport ID -> that OS window's framebuffer, and its desktop origin
    private static Func<uint, Framebuffer> _framebuffer;
    private static Func<uint, Vector2> _origin;

    /// <summary>Called by the multi-viewport backend to answer for its windows</summary>
    public static void SetBackend(Func<uint, Framebuffer> framebuffer, Func<uint, Vector2> origin)
    {
        _framebuffer = framebuffer;
        _origin = origin;
    }

    /// <summary>
    /// The framebuffer of the OS window showing an ImGui viewport; the device's swapchain for the main window, or
    /// when the viewport has no window of its own (yet, or any more). Never null while a device exists.
    /// </summary>
    public static Framebuffer GetFramebuffer(GraphicsDevice device, uint viewportId)
    {
        if (viewportId != MainViewportId && _framebuffer?.Invoke(viewportId) is { } fb)
            return fb;

        return device.SwapchainFramebuffer;
    }

    /// <summary>
    /// The desktop position of an ImGui viewport's client area (ImGui's viewport Pos). With multi-viewports ImGui
    /// positions are desktop coordinates: subtract this to get a position inside that OS window's framebuffer.
    /// Zero when the backend isn't running (single window: ImGui positions are already window-relative).
    /// </summary>
    public static Vector2 GetOrigin(uint viewportId) => _origin?.Invoke(viewportId) ?? Vector2.Zero;

    /// <summary>True while the multi-viewport backend answers for its windows (it has called SetBackend)</summary>
    public static bool IsBackendRunning => _framebuffer != null;

    // Set by the multi-viewport backend: ImGui viewport ID -> the Sdl2Window of that OS window
    private static Func<uint, Sdl2Window> _window;

    /// <summary>
    /// Called by the multi-viewport backend so code that grabs, hides or warps the mouse (the viewport camera's mouse
    /// look, first person mode) does it in the OS window the viewport is on, and reads that window's mouse motion
    /// </summary>
    public static void SetWindowLookup(Func<uint, Sdl2Window> window)
    {
        _window = window;
    }

    /// <summary>
    /// The OS window showing an ImGui viewport; the given main window for the main viewport, or when the viewport has
    /// no window of its own (the backend isn't running, or the window is still being made).
    /// </summary>
    public static Sdl2Window GetWindow(uint viewportId, Sdl2Window mainWindow)
    {
        if (viewportId != MainViewportId && _window?.Invoke(viewportId) is { } window)
            return window;

        return mainWindow;
    }
}
