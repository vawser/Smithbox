using Hexa.NET.ImGui;
using Microsoft.Extensions.Logging;
using Silk.NET.SDL;
using StudioCore.Logger;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Veldrid;
using Veldrid.Sdl2;
using Veldrid.StartupUtilities;
using Point = Veldrid.Point;
using LogPriority = StudioCore.Logger.LogPriority;

namespace StudioCore.Renderer;

/// <summary>
/// ImGui's multi-viewport backend for the Vulkan renderer: an ImGui window dragged outside the main window (or one
/// that asks never to merge into it, as a popped-out editor does) becomes an OS window of its own, with its own
/// swapchain, that can be moved to another monitor and resized (UI Flexibility Plan.md §8, split view).
///
/// Platform side: ImGui's Platform_* callbacks create and drive an <see cref="Sdl2Window"/> per viewport, and the
/// monitors list comes from SDL. Input: every window is pumped each frame and its events merged into one snapshot
/// for ImGui and <see cref="Keybinds.InputManager"/>, with the mouse in desktop coordinates. Renderer side: the
/// VulkanImGuiRenderer draws each viewport's draw data into that window's swapchain, in the frame order set out in
/// VulkanGraphicsContext.Draw.
///
/// Nothing here changes the single window path: with no OS window besides the main one, the main snapshot is passed
/// on as it is (its mouse moved into desktop coordinates, which is what ImGui positions are with viewports enabled),
/// and no framebuffer other than the main swapchain is touched.
///
/// OS windows are not parented to each other (a viewport's ParentViewportId, 0 or -1 for the popped-out editors, is
/// ignored): each is a top-level window of its own, so it can be minimized, moved and brought forward on its own.
/// </summary>
internal sealed unsafe class ImGuiViewportBackend : IDisposable
{
    /// <summary>The running backend; null on OpenGL, or before the Vulkan renderer set it up</summary>
    public static ImGuiViewportBackend Current { get; private set; }

    private sealed class PlatformWindow
    {
        public uint ViewportId;
        public Sdl2Window Window;
        public Swapchain Swapchain;
        public DeviceBuffer ProjectionBuffer;
        public ResourceSet ProjectionSet;
        public bool IsMain;

        // The window's own mouse position (client coordinates) from its last pump
        public Vector2 LastMouse;

        // Set when the swapchain was bound in this frame's command list: only those images are presented
        // Sized and able to draw this frame (PrepareFrame), so BeginFrame binds and clears it
        public bool ReadyThisFrame;
        public bool BoundThisFrame;

        // What the backend last set, so the window events that setting raises aren't taken for the user's own moves
        public Point LastSetPos = new(int.MinValue, int.MinValue);
        public Point LastSetSize = new(int.MinValue, int.MinValue);
    }

    private static readonly RgbaFloat ClearColor = new(0.176f, 0.176f, 0.188f, 1.0f);

    private readonly GraphicsDevice _gd;
    private readonly VulkanImGuiRenderer _renderer;
    private readonly Sdl2Window _mainWindow;
    private readonly Sdl _sdl;

    // ImGui viewport ID -> its OS window. The main window is in here too, as ImGui asks its position, focus and
    // minimized state like any other viewport's.
    private readonly Dictionary<uint, PlatformWindow> _windows = new();

    // Windows ImGui has let go of. Their swapchains may be used by the command list being recorded, so they are
    // destroyed at the start of the next frame, once the device is idle.
    private readonly List<PlatformWindow> _pendingDestroy = new();

    private bool _monitorsDirty = true;
    private readonly SDLEventHandler _sdlEventHandler;

    private readonly MergedInputSnapshot _merged = new();
    private readonly DesktopMouseSnapshot _mainOnly = new();

    public ImGuiViewportBackend(GraphicsDevice gd, VulkanImGuiRenderer renderer, Sdl2Window mainWindow)
    {
        _gd = gd;
        _renderer = renderer;
        _mainWindow = mainWindow;
        _sdl = SdlProvider.SDL.Value;
        _sdlEventHandler = OnSdlEvent;
    }

    /// <summary>
    /// Registers the callbacks and backend flags with ImGui's current context. ImGui then creates OS windows once
    /// ViewportsEnable is set in the config flags (Smithbox.SetupImGui).
    /// </summary>
    public void Install()
    {
        var io = ImGui.GetIO();
        var pio = ImGui.GetPlatformIO();

        pio.PlatformCreateWindow = (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, void>)&CreateWindowCb;
        pio.PlatformDestroyWindow = (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, void>)&DestroyWindowCb;
        pio.PlatformShowWindow = (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, void>)&ShowWindowCb;
        pio.PlatformSetWindowPos = (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, Vector2, void>)&SetWindowPosCb;
        pio.PlatformSetWindowSize = (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, Vector2, void>)&SetWindowSizeCb;
        pio.PlatformSetWindowFocus = (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, void>)&SetWindowFocusCb;
        pio.PlatformGetWindowFocus = (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, byte>)&GetWindowFocusCb;
        pio.PlatformGetWindowMinimized = (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, byte>)&GetWindowMinimizedCb;
        pio.PlatformSetWindowTitle = (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, byte*, void>)&SetWindowTitleCb;
        pio.PlatformSetWindowAlpha = (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, float, void>)&SetWindowAlphaCb;

        // These two return an ImVec2, which C++ returns through a hidden pointer that a C# callback can't declare:
        // cimgui's helpers wrap a callback that writes to an out pointer instead. Hexa's binding mistypes the
        // callback parameter, but only passes the pointer on.
        ImGui.PlatformIOSetPlatformGetWindowPos(pio,
            (delegate*<ImGuiPlatformIO*, delegate*<ImGuiViewport*, Vector2*, void>, void>)
            (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, Vector2*, void>)&GetWindowPosCb);
        ImGui.PlatformIOSetPlatformGetWindowSize(pio,
            (delegate*<ImGuiPlatformIO*, delegate*<ImGuiViewport*, Vector2*, void>, void>)
            (void*)(delegate* unmanaged[Cdecl]<ImGuiViewport*, Vector2*, void>)&GetWindowSizeCb);

        // The main viewport is the main window, which the app owns: ImGui never creates or destroys it
        var main = ImGui.GetMainViewport();
        main.PlatformHandle = _mainWindow.SdlWindowHandle;
        main.PlatformHandleRaw = (void*)_mainWindow.Handle;
        _windows[main.ID] = new PlatformWindow { ViewportId = main.ID, Window = _mainWindow, IsMain = true };

        UpdateMonitors();

        io.BackendFlags |= ImGuiBackendFlags.PlatformHasViewports | ImGuiBackendFlags.RendererHasViewports;

        // Display changes (a monitor plugged in, a resolution change) refresh the monitors list
        Sdl2Events.Subscribe(_sdlEventHandler);

        Current = this;

        PlatformViewports.MainViewportId = main.ID;
        PlatformViewports.SetBackend(GetFramebufferFor, GetOriginFor);
        PlatformViewports.SetWindowLookup(GetWindowFor);
    }

    /// <summary>True while ImGui has at least one OS window besides the main one</summary>
    public bool HasSecondaryWindows => _windows.Count > 1;

    // ---------------- PlatformViewports contract ----------------

    // Only a swapchain bound and cleared this frame (BeginFrame) can be drawn to: a minimized window's, or one ImGui
    // has just made, isn't, and the editors' viewports skip it
    private Framebuffer GetFramebufferFor(uint viewportId)
        => _windows.TryGetValue(viewportId, out var w) && !w.IsMain && w.BoundThisFrame
            ? w.Swapchain?.Framebuffer
            : null;

    /// <summary>
    /// True once any secondary swapchain was bound in this frame's command list, so the main swapchain must be
    /// bound again before the main window's ImGui draw data
    /// </summary>
    public bool AnySecondaryBoundThisFrame { get; private set; }

    private Vector2 GetOriginFor(uint viewportId)
    {
        if (viewportId == 0)
            return Vector2.Zero;

        // What ImGui draws with this frame, so the composite and ImGui's own drawing agree. For the main viewport
        // that is the main window's client position, read from SDL at the start of the frame.
        var vp = ImGui.FindViewportByID(viewportId);
        if (vp.IsNull)
            return Vector2.Zero;

        return vp.Pos;
    }

    private Sdl2Window GetWindowFor(uint viewportId)
        => _windows.TryGetValue(viewportId, out var w) && w.Window.Exists ? w.Window : null;

    // ---------------- Monitors ----------------

    private void OnSdlEvent(ref Event ev)
    {
        if ((EventType)ev.Type == EventType.Displayevent)
            _monitorsDirty = true;
    }

    /// <summary>Called by the renderer every frame, before ImGui's new frame</summary>
    public void NewFrame()
    {
        if (_monitorsDirty)
            UpdateMonitors();
    }

    private void UpdateMonitors()
    {
        _monitorsDirty = false;

        var count = Math.Max(0, _sdl.GetNumVideoDisplays());
        var pio = ImGui.GetPlatformIO().Handle;

        // ImVector<ImGuiPlatformMonitor> is { int Size; int Capacity; T* Data }. ImGui frees it with its own
        // allocator, so it is allocated with that allocator too.
        var vec = (int*)&pio->Monitors;
        var old = *(ImGuiPlatformMonitor**)(vec + 2);

        var data = count > 0
            ? (ImGuiPlatformMonitor*)ImGui.MemAlloc((nuint)(count * sizeof(ImGuiPlatformMonitor)))
            : null;

        var written = 0;
        for (var i = 0; i < count; i++)
        {
            Silk.NET.Maths.Rectangle<int> bounds;
            if (_sdl.GetDisplayBounds(i, &bounds) != 0)
                continue;

            Silk.NET.Maths.Rectangle<int> usable;
            if (_sdl.GetDisplayUsableBounds(i, &usable) != 0)
                usable = bounds;

            float ddpi = 0, hdpi = 0, vdpi = 0;
            var dpiScale = _sdl.GetDisplayDPI(i, &ddpi, &hdpi, &vdpi) == 0 && hdpi > 0 ? hdpi / 96.0f : 1.0f;

            data[written++] = new ImGuiPlatformMonitor
            {
                MainPos = new Vector2(bounds.Origin.X, bounds.Origin.Y),
                MainSize = new Vector2(bounds.Size.X, bounds.Size.Y),
                WorkPos = new Vector2(usable.Origin.X, usable.Origin.Y),
                WorkSize = new Vector2(usable.Size.X, usable.Size.Y),
                DpiScale = dpiScale,
                PlatformHandle = (void*)(nint)i
            };
        }

        vec[0] = written;
        vec[1] = count;
        *(ImGuiPlatformMonitor**)(vec + 2) = data;

        if (old != null)
            ImGui.MemFree(old);
    }

    // ---------------- Platform callbacks ----------------

    // A managed exception can't cross into ImGui's native code, so every callback reports and swallows it
    private static void ReportCallbackFailure(string callback, Exception e)
    {
        Smithbox.Log(typeof(ImGuiViewportBackend), LOC.Get("RVP_Callback_Failed", callback), LogLevel.Error,
            LogPriority.Normal, e);
    }

    private static PlatformWindow Find(ImGuiViewport* vp)
        => Current != null && vp != null && Current._windows.TryGetValue(vp->ID, out var w) ? w : null;

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void CreateWindowCb(ImGuiViewport* vp)
    {
        try
        {
            Current?.CreatePlatformWindow(vp);
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(CreateWindowCb), e);
        }
    }

    private void CreatePlatformWindow(ImGuiViewport* vp)
    {
        var flags = vp->Flags;

        // Hidden until ImGui shows it, so it can be placed first. Borderless windows are moved and resized by
        // ImGui's own title bar and grips.
        WindowFlags sdlFlags = WindowFlags.Hidden | WindowFlags.AllowHighdpi;
        if ((flags & ImGuiViewportFlags.NoDecoration) != 0)
            sdlFlags |= WindowFlags.Borderless;
        else
            sdlFlags |= WindowFlags.Resizable;
        if ((flags & ImGuiViewportFlags.NoTaskBarIcon) != 0)
            sdlFlags |= WindowFlags.SkipTaskbar;
        if ((flags & ImGuiViewportFlags.TopMost) != 0)
            sdlFlags |= WindowFlags.AlwaysOnTop;

        var id = vp->ID;
        var x = (int)vp->Pos.X;
        var y = (int)vp->Pos.Y;
        var width = Math.Max(1, (int)vp->Size.X);
        var height = Math.Max(1, (int)vp->Size.Y);

        var window = new Sdl2Window("Smithbox", x, y, width, height, sdlFlags, false);
        var record = new PlatformWindow
        {
            ViewportId = id,
            Window = window,
            LastSetPos = new Point(x, y),
            LastSetSize = new Point(width, height)
        };

        // The OS moving, resizing or closing the window is passed on to ImGui, which reads it at its next frame
        window.Moved += p =>
        {
            if (p.X == record.LastSetPos.X && p.Y == record.LastSetPos.Y)
                return;
            SetRequest(id, move: true);
        };
        window.Resized += () =>
        {
            if (window.Width == record.LastSetSize.X && window.Height == record.LastSetSize.Y)
                return;
            SetRequest(id, resize: true);
        };
        window.CloseRequested = () =>
        {
            SetRequest(id, close: true);
            return false;
        };

        vp->PlatformHandle = window.SdlWindowHandle;
        vp->PlatformHandleRaw = (void*)window.Handle;

        // The swapchain has the main one's formats (the same colour format is picked for the same surface type, and
        // the depth format is copied), so the ImGui pipeline and the editors' overlay pipelines, all built from the
        // main swapchain's output description, draw into it too
        try
        {
            var mainDepth = _gd.MainSwapchain.Framebuffer.DepthTarget?.Target.Format;
            var desc = new SwapchainDescription(
                VeldridStartup.GetSwapchainSource(window),
                (uint)width, (uint)height,
                mainDepth,
                _gd.SyncToVerticalBlank,
                false);
            record.Swapchain = _gd.ResourceFactory.CreateSwapchain(ref desc);
            record.Swapchain.Name = $"ImGuiViewport_{id:X8}";
            (record.ProjectionBuffer, record.ProjectionSet) = _renderer.CreateProjectionResources();
        }
        catch (Exception e)
        {
            // The window stays up without drawing until ImGui lets go of it
            Smithbox.Log(typeof(ImGuiViewportBackend), LOC.Get("RVP_Swapchain_Failed", id.ToString("X8")),
                LogLevel.Warning, LogPriority.Normal, e);
            record.Swapchain?.Dispose();
            record.Swapchain = null;
        }

        _windows[id] = record;

        Smithbox.Log(typeof(ImGuiViewportBackend),
            LOC.Get("RVP_Window_Created", id.ToString("X8"), x, y, width, height, flags.ToString()),
            LogLevel.Information, LogPriority.Low);
    }

    private static void SetRequest(uint viewportId, bool move = false, bool resize = false, bool close = false)
    {
        var vp = ImGui.FindViewportByID(viewportId);
        if (vp.IsNull)
            return;

        if (move)
            vp.PlatformRequestMove = true;
        if (resize)
            vp.PlatformRequestResize = true;
        if (close)
            vp.PlatformRequestClose = true;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void DestroyWindowCb(ImGuiViewport* vp)
    {
        try
        {
            var w = Find(vp);
            if (w == null || w.IsMain)
                return;

            Current._windows.Remove(w.ViewportId);

            // Hidden now, destroyed once the frame that may still draw to it is done
            if (w.Window.Exists)
                w.Window.Visible = false;
            Current._pendingDestroy.Add(w);

            vp->PlatformHandle = null;
            vp->PlatformHandleRaw = null;
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(DestroyWindowCb), e);
        }
    }

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(nint hwnd, int nCmdShow);

    private const int SW_SHOWNA = 8;

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void ShowWindowCb(ImGuiViewport* vp)
    {
        try
        {
            var w = Find(vp);
            if (w == null || w.IsMain)
                return;

            // Tooltips, menus and the drag preview must not take the focus from the window being worked in
            if ((vp->Flags & ImGuiViewportFlags.NoFocusOnAppearing) != 0 && OperatingSystem.IsWindows())
                ShowWindow(w.Window.Handle, SW_SHOWNA);
            else
                Current._sdl.ShowWindow(w.Window.SdlWindowHandle);
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(ShowWindowCb), e);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SetWindowPosCb(ImGuiViewport* vp, Vector2 pos)
    {
        try
        {
            var w = Find(vp);
            if (w == null || w.IsMain)
                return;

            w.LastSetPos = new Point((int)pos.X, (int)pos.Y);

            // In one call: the Sdl2Window's X and Y setters would move it twice. Its cached position follows from
            // the Moved event this raises.
            Current._sdl.SetWindowPosition(w.Window.SdlWindowHandle, (int)pos.X, (int)pos.Y);
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(SetWindowPosCb), e);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void GetWindowPosCb(ImGuiViewport* vp, Vector2* outPos)
    {
        try
        {
            var w = Find(vp);
            if (w == null || !w.Window.Exists)
            {
                *outPos = vp != null ? vp->Pos : Vector2.Zero;
                return;
            }

            int x, y;
            Current._sdl.GetWindowPosition(w.Window.SdlWindowHandle, &x, &y);
            *outPos = new Vector2(x, y);
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(GetWindowPosCb), e);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SetWindowSizeCb(ImGuiViewport* vp, Vector2 size)
    {
        try
        {
            var w = Find(vp);
            if (w == null || w.IsMain)
                return;

            Current.ResizeWindow(w, (int)size.X, (int)size.Y);
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(SetWindowSizeCb), e);
        }
    }

    private void ResizeWindow(PlatformWindow w, int width, int height)
    {
        width = Math.Max(1, width);
        height = Math.Max(1, height);

        int current, currentH;
        _sdl.GetWindowSize(w.Window.SdlWindowHandle, &current, &currentH);
        if (current == width && currentH == height)
            return;

        w.LastSetSize = new Point(width, height);

        // In one call; the Sdl2Window's cached size follows from the resize event this raises
        _sdl.SetWindowSize(w.Window.SdlWindowHandle, width, height);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void GetWindowSizeCb(ImGuiViewport* vp, Vector2* outSize)
    {
        try
        {
            var w = Find(vp);
            if (w == null || !w.Window.Exists)
            {
                *outSize = vp != null ? vp->Size : Vector2.Zero;
                return;
            }

            int width, height;
            Current._sdl.GetWindowSize(w.Window.SdlWindowHandle, &width, &height);
            *outSize = new Vector2(width, height);
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(GetWindowSizeCb), e);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SetWindowFocusCb(ImGuiViewport* vp)
    {
        try
        {
            // ImGui asks this when one of its windows is focused in code (the rail's focus of a popped-out editor,
            // a jump into it): its OS window comes to the front and takes the keyboard
            var w = Find(vp);
            if (w == null || !w.Window.Exists)
                return;

            Current._sdl.RaiseWindow(w.Window.SdlWindowHandle);
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(SetWindowFocusCb), e);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static byte GetWindowFocusCb(ImGuiViewport* vp)
    {
        try
        {
            var w = Find(vp);
            return w != null && w.Window.Exists && w.Window.Focused ? (byte)1 : (byte)0;
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(GetWindowFocusCb), e);
            return 0;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static byte GetWindowMinimizedCb(ImGuiViewport* vp)
    {
        try
        {
            var w = Find(vp);
            return w != null && Current.IsMinimized(w) ? (byte)1 : (byte)0;
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(GetWindowMinimizedCb), e);
            return 0;
        }
    }

    private bool IsMinimized(PlatformWindow w)
        => w.Window.Exists &&
           (((WindowFlags)_sdl.GetWindowFlags(w.Window.SdlWindowHandle)) & WindowFlags.Minimized) != 0;

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SetWindowTitleCb(ImGuiViewport* vp, byte* title)
    {
        try
        {
            var w = Find(vp);
            if (w == null || w.IsMain || !w.Window.Exists)
                return;

            // ImGui's window name, without the "###id" part that keeps its identity
            var text = Marshal.PtrToStringUTF8((nint)title) ?? "";
            var hidden = text.IndexOf("##", StringComparison.Ordinal);
            if (hidden >= 0)
                text = text.Substring(0, hidden);

            Current._sdl.SetWindowTitle(w.Window.SdlWindowHandle, text.Length > 0 ? text : "Smithbox");
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(SetWindowTitleCb), e);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SetWindowAlphaCb(ImGuiViewport* vp, float alpha)
    {
        try
        {
            var w = Find(vp);
            if (w == null || w.IsMain || !w.Window.Exists)
                return;

            Current._sdl.SetWindowOpacity(w.Window.SdlWindowHandle, alpha);
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(SetWindowAlphaCb), e);
        }
    }

    // ---------------- Input ----------------

    /// <summary>
    /// Pumps the main window and every OS window of the backend, and returns the input of them all as one snapshot,
    /// with the mouse in desktop coordinates. Without the backend (OpenGL), the main window's snapshot as it is.
    /// </summary>
    public static InputSnapshot PumpEvents(Sdl2Window mainWindow)
    {
        var main = mainWindow.PumpEvents();
        return Current != null ? Current.Merge(main) : main;
    }

    /// <summary>True when any Smithbox OS window (the main one, or one of the backend's) has the keyboard focus</summary>
    public static bool AnyWindowFocused(Sdl2Window mainWindow)
    {
        if (mainWindow.Focused)
            return true;

        if (Current == null)
            return false;

        foreach (var w in Current._windows.Values)
        {
            if (!w.IsMain && w.Window.Exists && w.Window.Focused)
                return true;
        }

        return false;
    }

    private InputSnapshot Merge(InputSnapshot main)
    {
        // One window: the main snapshot as it is, the mouse moved into desktop coordinates
        if (!HasSecondaryWindows)
        {
            _mainOnly.Set(main, DesktopMouse(main));
            return _mainOnly;
        }

        _merged.Begin(main);

        foreach (var w in _windows.Values)
        {
            if (w.IsMain || !w.Window.Exists)
                continue;

            // Each window's own pump also accumulates its MouseDelta, which the mouse look reads
            var snapshot = w.Window.PumpEvents();
            w.LastMouse = snapshot.MousePosition;
            _merged.Add(snapshot);
        }

        // A button let go over another window (or outside them all) can leave one window's state down: the OS's own
        // button state settles it
        int gx, gy;
        var buttons = _sdl.GetGlobalMouseState(&gx, &gy);
        _merged.End(DesktopMouse(main), buttons);

        return _merged;
    }

    /// <summary>
    /// The mouse in desktop coordinates. While a Smithbox window has the focus, the OS cursor position, which stays
    /// right while ImGui moves a window under the cursor. In relative mode (mouse look, first person) and without
    /// focus, the focused (else main) window's last event position plus that window's position, as the mouse was
    /// before multi-viewports, only moved to the desktop.
    /// </summary>
    private Vector2 DesktopMouse(InputSnapshot main)
    {
        var relative = _sdl.GetRelativeMouseMode() == SdlBool.True;

        PlatformWindow focused = null;
        foreach (var w in _windows.Values)
        {
            if (w.Window.Exists && w.Window.Focused)
            {
                focused = w;
                break;
            }
        }

        if (focused != null && !relative)
        {
            int gx, gy;
            _sdl.GetGlobalMouseState(&gx, &gy);
            return new Vector2(gx, gy);
        }

        var source = focused ?? _windows[PlatformViewports.MainViewportId];
        var local = source.IsMain ? main.MousePosition : source.LastMouse;

        int x, y;
        _sdl.GetWindowPosition(source.Window.SdlWindowHandle, &x, &y);
        return local + new Vector2(x, y);
    }

    // ---------------- Rendering ----------------

    /// <summary>
    /// The start of a frame, before its command list is made: frees the windows ImGui let go of and brings each
    /// swapchain to its window's size. Both wait for the device, and the device's wait resets every frame's command
    /// pool (GraphicsDevice.WaitForIdle runs NextFrame on each slot), so a command list made before this would be
    /// left with a reset command buffer (closing a pop-out crashed in vkCmdSetViewport). Nothing here records.
    /// </summary>
    public void PrepareFrame()
    {
        if (_pendingDestroy.Count > 0)
        {
            _gd.WaitForIdle();
            foreach (var w in _pendingDestroy)
                DestroyNow(w);
            _pendingDestroy.Clear();
        }

        foreach (var w in _windows.Values)
        {
            w.ReadyThisFrame = false;
            if (w.IsMain || w.Swapchain == null || !w.Window.Exists || IsMinimized(w))
                continue;

            // ImGui's size for the viewport this frame, which its draw data is made for. The OS window follows it
            // now rather than in UpdatePlatformWindows, so the swapchain can be resized before anything draws to it
            // (the surface only allows the window's own size).
            var vp = ImGui.FindViewportByID(w.ViewportId);
            if (!vp.IsNull)
                ResizeWindow(w, (int)vp.Size.X, (int)vp.Size.Y);

            int width, height;
            _sdl.GetWindowSize(w.Window.SdlWindowHandle, &width, &height);
            if (width <= 0 || height <= 0)
                continue;

            var fb = w.Swapchain.Framebuffer;
            if (fb.Width != (uint)width || fb.Height != (uint)height)
                w.Swapchain.Resize((uint)width, (uint)height);

            w.ReadyThisFrame = true;
        }
    }

    /// <summary>
    /// Clears every secondary swapchain made ready by <see cref="PrepareFrame"/> (the editors' 3D viewports composite
    /// into them next). The main swapchain is bound and cleared after this, as before, so with no secondary window
    /// nothing is recorded here.
    /// </summary>
    public void BeginFrame(CommandList cl)
    {
        AnySecondaryBoundThisFrame = false;

        foreach (var w in _windows.Values)
        {
            w.BoundThisFrame = false;
            if (w.ReadyThisFrame && w.Swapchain != null)
                BindAndClear(cl, w);
        }
    }

    private void BindAndClear(CommandList cl, PlatformWindow w)
    {
        cl.SetFramebuffer(w.Swapchain.Framebuffer);
        cl.ClearColorTarget(0, ClearColor);
        cl.ClearDepthStencil(0.0f);
        w.BoundThisFrame = true;
        AnySecondaryBoundThisFrame = true;
    }

    /// <summary>
    /// The secondary viewports to draw this frame, after ImGui.Render and UpdatePlatformWindows: each with its draw
    /// data, framebuffer and projection resources. A window made this frame is bound and cleared here.
    /// </summary>
    public void CollectTargets(CommandList cl, List<VulkanImGuiRenderer.DrawTarget> targets)
    {
        var viewports = ImGui.GetPlatformIO().Viewports;
        for (var i = 0; i < viewports.Size; i++)
        {
            ImGuiViewportPtr vp = viewports[i];
            if (vp.ID == PlatformViewports.MainViewportId || vp.DrawData.IsNull)
                continue;
            if ((vp.Flags & ImGuiViewportFlags.IsMinimized) != 0)
                continue;
            if (!_windows.TryGetValue(vp.ID, out var w) || w.Swapchain == null || w.ProjectionSet == null ||
                !w.Window.Exists || IsMinimized(w))
                continue;

            if (!w.BoundThisFrame)
                BindAndClear(cl, w);

            targets.Add(new VulkanImGuiRenderer.DrawTarget(vp.DrawData, w.Swapchain.Framebuffer,
                w.ProjectionBuffer, w.ProjectionSet));
        }
    }

    /// <summary>Presents every secondary swapchain drawn this frame, after the main one</summary>
    public void Present()
    {
        foreach (var w in _windows.Values)
        {
            if (w.IsMain || !w.BoundThisFrame || w.Swapchain == null)
                continue;

            w.BoundThisFrame = false;
            _gd.SwapBuffers(w.Swapchain);
        }
    }

    private void DestroyNow(PlatformWindow w)
    {
        // The surface goes before the window it was made from
        w.ProjectionSet?.Dispose();
        w.ProjectionBuffer?.Dispose();
        w.Swapchain?.Dispose();
        w.Swapchain = null;
        w.ProjectionSet = null;
        w.ProjectionBuffer = null;

        if (w.Window.Exists)
            w.Window.Close();

        Smithbox.Log(typeof(ImGuiViewportBackend), LOC.Get("RVP_Window_Destroyed", w.ViewportId.ToString("X8")),
            LogLevel.Information, LogPriority.Low);
    }

    public void Dispose()
    {
        Sdl2Events.Unsubscribe(_sdlEventHandler);

        // ImGui's context goes with the renderer, so its windows are let go of here
        try
        {
            ImGui.DestroyPlatformWindows();
        }
        catch (Exception e)
        {
            ReportCallbackFailure(nameof(Dispose), e);
        }

        _gd.WaitForIdle();
        foreach (var w in _pendingDestroy)
            DestroyNow(w);
        _pendingDestroy.Clear();

        foreach (var w in _windows.Values)
        {
            if (!w.IsMain)
                DestroyNow(w);
        }
        _windows.Clear();

        PlatformViewports.SetBackend(null, null);
        PlatformViewports.SetWindowLookup(null);

        if (Current == this)
            Current = null;
    }

    // ---------------- Snapshots ----------------

    /// <summary>The main window's snapshot with the mouse in desktop coordinates; everything else passed through</summary>
    private sealed class DesktopMouseSnapshot : InputSnapshot
    {
        private InputSnapshot _inner;
        private Vector2 _mouse;

        public void Set(InputSnapshot inner, Vector2 mouse)
        {
            _inner = inner;
            _mouse = mouse;
        }

        public IReadOnlyList<KeyEvent> KeyEvents => _inner.KeyEvents;
        public IReadOnlyList<MouseEvent> MouseEvents => _inner.MouseEvents;
        public IReadOnlyList<char> KeyCharPresses => _inner.KeyCharPresses;
        public bool IsMouseDown(MouseButton button) => _inner.IsMouseDown(button);
        public Vector2 MousePosition => _mouse;
        public float WheelDelta => _inner.WheelDelta;
    }

    /// <summary>
    /// The input of every Smithbox window in one frame: each window's events in turn (main first), a button down if
    /// it is down in any window. The keyboard goes to the focused window, so its key events are the ones here.
    /// </summary>
    private sealed class MergedInputSnapshot : InputSnapshot
    {
        private readonly List<KeyEvent> _keys = new();
        private readonly List<MouseEvent> _mouseEvents = new();
        private readonly List<char> _chars = new();
        private readonly bool[] _down = new bool[13];
        private Vector2 _mouse;
        private float _wheel;

        public void Begin(InputSnapshot main)
        {
            _keys.Clear();
            _mouseEvents.Clear();
            _chars.Clear();
            Array.Clear(_down);
            _wheel = 0;
            Add(main);
        }

        public void Add(InputSnapshot s)
        {
            _keys.AddRange(s.KeyEvents);
            _mouseEvents.AddRange(s.MouseEvents);
            _chars.AddRange(s.KeyCharPresses);
            _wheel += s.WheelDelta;

            for (var i = 0; i < _down.Length; i++)
                _down[i] |= s.IsMouseDown((MouseButton)i);
        }

        public void End(Vector2 mouse, uint globalButtons)
        {
            _mouse = mouse;

            // SDL's button mask: left 1, middle 2, right 4, X1 8, X2 16
            ClearIfUp(MouseButton.Left, globalButtons & 1);
            ClearIfUp(MouseButton.Middle, globalButtons & 2);
            ClearIfUp(MouseButton.Right, globalButtons & 4);
            ClearIfUp(MouseButton.Button1, globalButtons & 8);
            ClearIfUp(MouseButton.Button2, globalButtons & 16);
        }

        private void ClearIfUp(MouseButton button, uint bit)
        {
            if (bit == 0)
                _down[(int)button] = false;
        }

        public IReadOnlyList<KeyEvent> KeyEvents => _keys;
        public IReadOnlyList<MouseEvent> MouseEvents => _mouseEvents;
        public IReadOnlyList<char> KeyCharPresses => _chars;
        public bool IsMouseDown(MouseButton button) => _down[(int)button];
        public Vector2 MousePosition => _mouse;
        public float WheelDelta => _wheel;
    }
}
