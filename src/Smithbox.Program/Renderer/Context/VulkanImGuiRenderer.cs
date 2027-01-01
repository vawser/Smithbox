using Hexa.NET.ImGui;
using Hexa.NET.ImGuizmo;
using Hexa.NET.ImNodes;
using Hexa.NET.ImPlot;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using Veldrid;
using Veldrid.Sdl2;
using Vortice.Vulkan;

namespace StudioCore.Renderer;

/// <summary>
///     Can render draw lists produced by ImGui.
///     Also provides functions for updating ImGui input.
/// </summary>
public class VulkanImGuiRenderer : IImguiRenderer, IDisposable
{
    private readonly Assembly _assembly;

    private readonly Dictionary<Texture, TextureView> _autoViewsByTexture = new();

    //private Texture _fontTexture;
    private readonly TexturePool.TextureHandle _fontTexture;

    private readonly List<IDisposable> _ownedResources = new();
    private readonly Vector2 _scaleFactor = Vector2.One;

    // Image trackers
    private readonly Dictionary<TextureView, ResourceSetInfo> _setsByView = new();

    private readonly Dictionary<IntPtr, ResourceSetInfo> _viewsById = new();
    private bool _altDown;

    private ColorSpaceHandling _colorSpaceHandling;

    //private ResourceSet _fontTextureResourceSet;
    //private IntPtr _fontAtlasID = (IntPtr)1;
    private bool _controlDown;

    private int _firstFrame;
    private Shader _fragmentShader;
    private bool _frameBegun;
    private GraphicsDevice _gd;
    private DeviceBuffer _indexBuffer;
    private int _lastAssignedID = 100;
    private ResourceLayout _layout;
    private ResourceSet _mainResourceSet;
    private Pipeline _pipeline;
    private DeviceBuffer _projMatrixBuffer;
    private bool _shiftDown;
    private ResourceLayout _textureLayout;

    // Device objects
    private DeviceBuffer _vertexBuffer;
    private Shader _vertexShader;
    private int _windowHeight;

    private int _windowWidth;

    private ImGuiContextPtr guiContext;
    private ImNodesContextPtr nodesContext;
    private ImPlotContextPtr plotContext;

    // ImGui's multi-viewport backend: the OS windows of ImGui windows outside the main one (EnableViewports)
    private ImGuiViewportBackend _viewports;

    // The viewports drawn this frame, the main one first
    private readonly List<DrawTarget> _targets = new();

    /// <summary>
    /// One ImGui viewport's draw data and where it goes. A null framebuffer draws into whatever the command list has
    /// bound (the main swapchain, as the single window path always did).
    /// </summary>
    internal readonly record struct DrawTarget(
        ImDrawDataPtr DrawData,
        Framebuffer Framebuffer,
        DeviceBuffer ProjectionBuffer,
        ResourceSet ProjectionSet);

    /// <summary>The multi-viewport backend, or null before <see cref="EnableViewports"/></summary>
    internal ImGuiViewportBackend Viewports => _viewports;

    /// <summary>
    ///     Constructs a new ImGuiRenderer.
    /// </summary>
    /// <param name="gd">The GraphicsDevice used to create and update resources.</param>
    /// <param name="outputDescription">The output format.</param>
    /// <param name="width">The initial width of the rendering target. Can be resized.</param>
    /// <param name="height">The initial height of the rendering target. Can be resized.</param>
    public VulkanImGuiRenderer(GraphicsDevice gd, OutputDescription outputDescription, int width, int height)
        : this(gd, outputDescription, width, height, ColorSpaceHandling.Legacy)
    {
    }

    /// <summary>
    ///     Constructs a new ImGuiRenderer.
    /// </summary>
    /// <param name="gd">The GraphicsDevice used to create and update resources.</param>
    /// <param name="outputDescription">The output format.</param>
    /// <param name="width">The initial width of the rendering target. Can be resized.</param>
    /// <param name="height">The initial height of the rendering target. Can be resized.</param>
    /// <param name="colorSpaceHandling">Identifies how the renderer should treat vertex colors.</param>
    public VulkanImGuiRenderer(GraphicsDevice gd, OutputDescription outputDescription, int width, int height,
        ColorSpaceHandling colorSpaceHandling)
    {
        _gd = gd;
        _assembly = typeof(VulkanImGuiRenderer).GetTypeInfo().Assembly;
        _colorSpaceHandling = colorSpaceHandling;
        _windowWidth = width;
        _windowHeight = height;

        _fontTexture = SceneRenderer.GlobalTexturePool.AllocateTextureDescriptor();

        try
        {
            Setup(gd, outputDescription);
        }
        catch
        {
            // The caller falls back to OpenGL, which creates contexts of its own, so nothing made here is kept
            DestroyContexts();

            try
            {
                Dispose();
            }
            catch
            {
                // The setup failure is the one that matters
            }

            throw;
        }
    }

    private void DestroyContexts()
    {
        if (!plotContext.IsNull)
        {
            ImPlot.DestroyContext(plotContext);
            plotContext = default;
        }

        if (!nodesContext.IsNull)
        {
            ImNodes.DestroyContext(nodesContext);
            nodesContext = default;
        }

        if (!guiContext.IsNull)
        {
            ImGui.DestroyContext(guiContext);
            guiContext = default;
        }
    }

    private void Setup(GraphicsDevice gd, OutputDescription outputDescription)
    {
        // Create ImGui context
        guiContext = ImGui.CreateContext(null);

        // Set ImGui context
        ImGui.SetCurrentContext(guiContext);

        // Set ImGui context for ImGuizmo
        ImGuizmo.SetImGuiContext(guiContext);

        // Set ImGui context for ImPlot
        ImPlot.SetImGuiContext(guiContext);

        // Set ImGui context for ImNodes
        ImNodes.SetImGuiContext(guiContext);

        // Create and set ImNodes context and set style
        nodesContext = ImNodes.CreateContext();
        ImNodes.SetCurrentContext(nodesContext);
        ImNodes.StyleColorsDark(ImNodes.GetStyle());

        // Create and set ImPlot context and set style
        plotContext = ImPlot.CreateContext();
        ImPlot.SetCurrentContext(plotContext);
        ImPlot.StyleColorsDark(ImPlot.GetStyle());

        ImGuiIOPtr io = ImGui.GetIO();
        io.ConfigFlags |= ImGuiConfigFlags.DockingEnable;

        io.ConfigDebugHighlightIdConflicts = false;
#if DEBUG
        io.ConfigDebugHighlightIdConflicts = true;
#endif

        unsafe
        {
            ImGuiPlatformIOPtr platformIO = ImGui.GetPlatformIO();
            platformIO.PlatformSetClipboardTextFn = (void*)Marshal.GetFunctionPointerForDelegate(_setClipboardTextCallback);
            platformIO.PlatformGetClipboardTextFn = (void*)Marshal.GetFunctionPointerForDelegate(_getClipboardTextCallback);
            platformIO.PlatformClipboardUserData = (void*)GCHandle.ToIntPtr(_clipboardUserDataHandle);
        }

        ImGui.GetIO().Fonts.AddFontDefault();

        CreateDeviceResources(gd, outputDescription);

        SetPerFrameImGuiData(1f / 60f);
    }

    private static SetClipboardTextCallback _setClipboardTextCallback = SetClipboardText;
    private static GetClipboardTextCallback _getClipboardTextCallback = GetClipboardText;
    private static readonly GCHandle _clipboardUserDataHandle = GCHandle.Alloc(new object());

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void SetClipboardTextCallback(IntPtr userData, IntPtr text);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate IntPtr GetClipboardTextCallback(IntPtr userData);

    private static void SetClipboardText(IntPtr userData, IntPtr text)
    {
        string managedText = Marshal.PtrToStringUTF8(text);
        PlatformUtils.Instance.SetClipboardText(managedText);
    }

    private static IntPtr GetClipboardText(IntPtr userData)
    {
        string clipboardText = PlatformUtils.Instance.GetClipboardText();
        return Marshal.StringToCoTaskMemUTF8(clipboardText);
    }

    /// <summary>
    ///     Frees all graphics resources used by the renderer.
    /// </summary>
    /// <summary>
    /// Sets up ImGui's multi-viewport backend, so ImGui windows can leave the main window as OS windows of their own.
    /// The OpenGL renderer has none, so there ImGui keeps every window inside the main one.
    /// </summary>
    public void EnableViewports(Sdl2Window mainWindow)
    {
        if (_viewports != null)
            return;

        _viewports = new ImGuiViewportBackend(_gd, this, mainWindow);
        _viewports.Install();
    }

    /// <summary>A projection matrix buffer and its resource set, for drawing one more viewport</summary>
    internal (DeviceBuffer Buffer, ResourceSet Set) CreateProjectionResources()
    {
        var factory = _gd.ResourceFactory;
        var buffer = factory.CreateBuffer(new BufferDescription(
            64,
            VkBufferUsageFlags.UniformBuffer | VkBufferUsageFlags.TransferDst,
            VmaMemoryUsage.Auto,
            0));
        buffer.Name = "ImGui.NET Viewport Projection Buffer";
        var set = factory.CreateResourceSet(new ResourceSetDescription(_layout, buffer, _gd.PointSampler));
        return (buffer, set);
    }

    public void Dispose()
    {
        // The OS windows' swapchains go before the device objects they were drawn with
        try
        {
            _viewports?.Dispose();
        }
        catch
        {
            // Shutting down: the rest must still be freed
        }
        _viewports = null;

        // Null-safe, as it also cleans up after a constructor that failed part way
        _vertexBuffer?.Dispose();
        _indexBuffer?.Dispose();
        _projMatrixBuffer?.Dispose();
        _fontTexture?.Dispose();
        _vertexShader?.Dispose();
        _fragmentShader?.Dispose();
        _layout?.Dispose();
        _textureLayout?.Dispose();
        _pipeline?.Dispose();
        _mainResourceSet?.Dispose();

        foreach (IDisposable resource in _ownedResources)
        {
            resource.Dispose();
        }
        GC.SuppressFinalize(this);
    }

    public void OnSetupDone()
    {
        ImGui.NewFrame();
        _frameBegun = true;
    }

    /// <summary>
    ///     Recreates the device texture used to render text.
    /// </summary>
    public void RecreateFontDeviceTexture()
    {
        RecreateFontDeviceTexture(_gd);
    }

    // Vulkan guarantees at least 4096
    public int MaxFontTextureSize => (int)Math.Max(4096u, _gd.MaxTextureDimension2D);

    /// <summary>
    ///     Updates ImGui input and IO configuration state.
    /// </summary>
    public void Update(float deltaSeconds, InputSnapshot snapshot, Action updateFontAction)
    {
        BeginUpdate(deltaSeconds);
        if (updateFontAction != null)
        {
            updateFontAction.Invoke();
        }

        UpdateImGuiInput(snapshot);
        EndUpdate();
    }

    public void WindowResized(int width, int height)
    {
        _windowWidth = width;
        _windowHeight = height;
    }

    public void DestroyDeviceObjects()
    {
        Dispose();
    }

    public void CreateDeviceResources(GraphicsDevice gd, OutputDescription outputDescription)
    {
        CreateDeviceResources(gd, outputDescription, _colorSpaceHandling);
    }

    public void CreateDeviceResources(GraphicsDevice gd, OutputDescription outputDescription,
        ColorSpaceHandling colorSpaceHandling)
    {
        _gd = gd;
        _colorSpaceHandling = colorSpaceHandling;
        ResourceFactory factory = gd.ResourceFactory;
        _vertexBuffer = factory.CreateBuffer(
            new BufferDescription(
                10000,
                VkBufferUsageFlags.VertexBuffer | VkBufferUsageFlags.TransferDst,
                VmaMemoryUsage.Auto,
                0));
        _vertexBuffer.Name = "ImGui.NET Vertex Buffer";
        _indexBuffer = factory.CreateBuffer(
            new BufferDescription(
                2000,
                VkBufferUsageFlags.IndexBuffer | VkBufferUsageFlags.TransferDst,
                VmaMemoryUsage.Auto,
                0));
        _indexBuffer.Name = "ImGui.NET Index Buffer";

        _projMatrixBuffer = factory.CreateBuffer(
            new BufferDescription(
                64,
                VkBufferUsageFlags.UniformBuffer | VkBufferUsageFlags.TransferDst,
                VmaMemoryUsage.Auto,
                0));
        _projMatrixBuffer.Name = "ImGui.NET Projection Buffer";

        Tuple<Shader, Shader> res = StaticResourceCache.GetShaders(gd, gd.ResourceFactory, "imgui").ToTuple();
        _vertexShader = res.Item1;
        _fragmentShader = res.Item2;

        VertexLayoutDescription[] vertexLayouts =
        {
            new(
                new VertexElementDescription("in_position", VkFormat.R32G32Sfloat),
                new VertexElementDescription("in_texCoord", VkFormat.R32G32Sfloat),
                new VertexElementDescription("in_color", VkFormat.R8G8B8A8Unorm))
        };

        _layout = factory.CreateResourceLayout(new ResourceLayoutDescription(
            new ResourceLayoutElementDescription("ProjectionMatrixBuffer", VkDescriptorType.UniformBuffer,
                VkShaderStageFlags.Vertex),
            new ResourceLayoutElementDescription("MainSampler", VkDescriptorType.Sampler,
                VkShaderStageFlags.Fragment)));
        _textureLayout = factory.CreateResourceLayout(new ResourceLayoutDescription(
            new ResourceLayoutElementDescription("MainTexture", VkDescriptorType.SampledImage,
                VkShaderStageFlags.Fragment)));

        GraphicsPipelineDescription pd = new(
            BlendStateDescription.SingleAlphaBlend,
            new DepthStencilStateDescription(false, false, VkCompareOp.Always),
            new RasterizerStateDescription(VkCullModeFlags.None, VkPolygonMode.Fill, VkFrontFace.Clockwise, true,
                true),
            VkPrimitiveTopology.TriangleList,
            new ShaderSetDescription(
                vertexLayouts,
                new[] { _vertexShader, _fragmentShader },
                new[]
                {
                    new SpecializationConstant(0, gd.IsClipSpaceYInverted),
                    new SpecializationConstant(1, _colorSpaceHandling == ColorSpaceHandling.Legacy)
                }),
            new[] { _layout, SceneRenderer.GlobalTexturePool.GetLayout() },
            outputDescription);
        _pipeline = factory.CreateGraphicsPipeline(ref pd);
        _pipeline.Name = "ImGuiPipeline";

        _mainResourceSet = factory.CreateResourceSet(new ResourceSetDescription(_layout,
            _projMatrixBuffer,
            gd.PointSampler));

        RecreateFontDeviceTexture(gd);
    }

    /// <summary>
    ///     Gets or creates a handle for a texture to be drawn with ImGui.
    ///     Pass the returned handle to Image() or ImageButton().
    /// </summary>
    public IntPtr GetOrCreateImGuiBinding(ResourceFactory factory, TextureView textureView)
    {
        if (!_setsByView.TryGetValue(textureView, out ResourceSetInfo rsi))
        {
            ResourceSet resourceSet =
                factory.CreateResourceSet(new ResourceSetDescription(_textureLayout, textureView));
            rsi = new ResourceSetInfo(GetNextImGuiBindingID(), resourceSet);

            _setsByView.Add(textureView, rsi);
            _viewsById.Add(rsi.ImGuiBinding, rsi);
            _ownedResources.Add(resourceSet);
        }

        return rsi.ImGuiBinding;
    }

    public void RemoveImGuiBinding(TextureView textureView)
    {
        if (_setsByView.TryGetValue(textureView, out ResourceSetInfo rsi))
        {
            _setsByView.Remove(textureView);
            _viewsById.Remove(rsi.ImGuiBinding);
            _ownedResources.Remove(rsi.ResourceSet);
            rsi.ResourceSet.Dispose();
        }
    }

    private IntPtr GetNextImGuiBindingID()
    {
        var newID = _lastAssignedID++;
        return newID;
    }

    /// <summary>
    ///     Gets or creates a handle for a texture to be drawn with ImGui.
    ///     Pass the returned handle to Image() or ImageButton().
    /// </summary>
    public IntPtr GetOrCreateImGuiBinding(ResourceFactory factory, Texture texture)
    {
        if (!_autoViewsByTexture.TryGetValue(texture, out TextureView textureView))
        {
            textureView = factory.CreateTextureView(texture);
            _autoViewsByTexture.Add(texture, textureView);
            _ownedResources.Add(textureView);
        }

        return GetOrCreateImGuiBinding(factory, textureView);
    }

    public void RemoveImGuiBinding(Texture texture)
    {
        if (_autoViewsByTexture.TryGetValue(texture, out TextureView textureView))
        {
            _autoViewsByTexture.Remove(texture);
            _ownedResources.Remove(textureView);
            textureView.Dispose();
            RemoveImGuiBinding(textureView);
        }
    }

    /// <summary>
    ///     Retrieves the shader texture binding for the given helper handle.
    /// </summary>
    public ResourceSet GetImageResourceSet(IntPtr imGuiBinding)
    {
        if (!_viewsById.TryGetValue(imGuiBinding, out ResourceSetInfo rsi))
        {
            throw new InvalidOperationException(LOC.Get("INTERFACE_ImGui_Binding_Error",  imGuiBinding));
        }

        return rsi.ResourceSet;
    }

    public void ClearCachedImageResources()
    {
        foreach (IDisposable resource in _ownedResources)
        {
            resource.Dispose();
        }

        _ownedResources.Clear();
        _setsByView.Clear();
        _viewsById.Clear();
        _autoViewsByTexture.Clear();
        _lastAssignedID = 100;
    }

    private string GetEmbeddedResourceText(string resourceName)
    {
        using (StreamReader sr = new(_assembly.GetManifestResourceStream(resourceName)))
        {
            return sr.ReadToEnd();
        }
    }

    private byte[] GetEmbeddedResourceBytes(string resourceName)
    {
        using (Stream s = _assembly.GetManifestResourceStream(resourceName))
        {
            var ret = new byte[s.Length];
            s.ReadExactly(ret, 0, (int)s.Length);
            return ret;
        }
    }

    /// <summary>
    ///     Recreates the device texture used to render text.
    /// </summary>
    public unsafe void RecreateFontDeviceTexture(GraphicsDevice gd)
    {
        ImGuiIOPtr io = ImGui.GetIO();

        byte* pixels;
        int width;
        int height;
        int bytesPerPixel;

        // Build
        io.Fonts.GetTexDataAsRGBA32(&pixels, &width, &height, &bytesPerPixel);

        // Store our identifier
        io.Fonts.SetTexID(_fontTexture.TexHandle);

        //_fontTexture?.Dispose();
        Texture tex = gd.ResourceFactory.CreateTexture(TextureDescription.Texture2D(
            (uint)width,
            (uint)height,
            1,
            1,
            VkFormat.R8G8B8A8Unorm,
            VkImageUsageFlags.Sampled,
            VkImageCreateFlags.None,
            VkImageTiling.Optimal));
        tex.Name = "ImGui.NET Font Texture";
        gd.UpdateTexture(
            tex,
            (IntPtr)pixels,
            (uint)(bytesPerPixel * width * height),
            0,
            0,
            0,
            (uint)width,
            (uint)height,
            1,
            0,
            0);
        _fontTexture.FillWithGPUTexture(tex);

        //_fontTextureResourceSet?.Dispose();
        //_fontTextureResourceSet = gd.ResourceFactory.CreateResourceSet(new ResourceSetDescription(_textureLayout, _fontTexture));

        io.Fonts.ClearTexData();
    }

    /// <summary>
    ///     Renders the ImGui draw list data.
    /// </summary>
    public void Render(GraphicsDevice gd, CommandList cl)
    {
        if (!_frameBegun)
            return;

        _frameBegun = false;
        ImGui.Render();

        if (_viewports == null)
        {
            RenderImDrawData(ImGui.GetDrawData(), gd, cl);
            return;
        }

        // Creates, moves, resizes and destroys the OS windows for this frame's viewports
        ImGui.UpdatePlatformWindows();

        _targets.Clear();
        _viewports.CollectTargets(cl, _targets);

        // With only the main window the main swapchain is still bound, as it always was. Once another window's
        // swapchain was bound this frame (cleared, or drawn to by an editor's viewport), the main one is bound again.
        var rebindMain = _viewports.AnySecondaryBoundThisFrame;
        _targets.Insert(0, new DrawTarget(ImGui.GetDrawData(), rebindMain ? gd.SwapchainFramebuffer : null,
            _projMatrixBuffer, _mainResourceSet));

        RenderTargets(_targets, gd, cl);
    }

    /// <summary>Called by the graphics context at the start of its drawing, before anything else is recorded</summary>
    internal void PrepareFrame() => _viewports?.PrepareFrame();

    internal void BeginFrame(CommandList cl) => _viewports?.BeginFrame(cl);

    /// <summary>Presents the secondary windows drawn this frame, after the main swapchain</summary>
    internal void PresentViewports() => _viewports?.Present();

    /// <summary>
    ///     Called before we handle the input in <see cref="Update(float, InputSnapshot)" />.
    ///     This render ImGui and update the state.
    /// </summary>
    protected void BeginUpdate(float deltaSeconds)
    {
        if (_frameBegun)
        {
            // A frame that wasn't drawn (the main window had no area) still ends as ImGui expects
            ImGui.Render();
            if (_viewports != null)
                ImGui.UpdatePlatformWindows();
        }

        _viewports?.NewFrame();

        SetPerFrameImGuiData(deltaSeconds);
    }

    /// <summary>
    ///     Called at the end of <see cref="Update(float, InputSnapshot)" />.
    ///     This tells ImGui that we are on the next frame.
    /// </summary>
    protected void EndUpdate()
    {
        _frameBegun = true;
        ImGui.NewFrame();
    }

    /// <summary>
    ///     Sets per-frame data based on the associated window.
    ///     This is called by Update(float).
    /// </summary>
    private void SetPerFrameImGuiData(float deltaSeconds)
    {
        ImGuiIOPtr io = ImGui.GetIO();
        io.DisplaySize = new Vector2(
            _windowWidth / _scaleFactor.X,
            _windowHeight / _scaleFactor.Y);
        io.DisplayFramebufferScale = _scaleFactor;
        io.DeltaTime = deltaSeconds; // DeltaTime is in seconds.
    }

    private readonly Dictionary<Key, bool> _keyStates = new();

    private void UpdateImGuiInput(InputSnapshot snapshot)
    {
        ImGuiIOPtr io = ImGui.GetIO();

        // Mouse input
        var leftPressed = false;
        var middlePressed = false;
        var rightPressed = false;
        for (int i = 0; i < snapshot.MouseEvents.Count; i++)
        {
            MouseEvent me = snapshot.MouseEvents[i];
            if (me.Down)
            {
                switch (me.MouseButton)
                {
                    case MouseButton.Left: leftPressed = true; break;
                    case MouseButton.Middle: middlePressed = true; break;
                    case MouseButton.Right: rightPressed = true; break;
                }
            }
        }

        io.MouseDown[0] = leftPressed || snapshot.IsMouseDown(MouseButton.Left);
        io.MouseDown[1] = rightPressed || snapshot.IsMouseDown(MouseButton.Right);
        io.MouseDown[2] = middlePressed || snapshot.IsMouseDown(MouseButton.Middle);
        io.MousePos = snapshot.MousePosition;
        io.MouseWheel = snapshot.WheelDelta;

        // Text input
        foreach (char c in snapshot.KeyCharPresses)
        {
            io.AddInputCharacter(c);
        }

        // Key events
        foreach (KeyEvent keyEvent in snapshot.KeyEvents)
        {
            _keyStates[keyEvent.Key] = keyEvent.Down;
        }

        foreach ((Key key, bool isDown) in _keyStates)
        {
            ImGuiKey imguiKey = MapToImGuiKey(key);
            if (imguiKey != ImGuiKey.None)
            {
                io.AddKeyEvent(imguiKey, isDown);
            }
        }

        io.AddKeyEvent(ImGuiKey.ModCtrl, _keyStates.GetValueOrDefault(Key.ControlLeft) || _keyStates.GetValueOrDefault(Key.ControlRight));
        io.AddKeyEvent(ImGuiKey.ModShift, _keyStates.GetValueOrDefault(Key.ShiftLeft) || _keyStates.GetValueOrDefault(Key.ShiftRight));
        io.AddKeyEvent(ImGuiKey.ModAlt, _keyStates.GetValueOrDefault(Key.AltLeft) || _keyStates.GetValueOrDefault(Key.AltRight));

        // Optional legacy fields
        io.KeyCtrl = _keyStates.GetValueOrDefault(Key.ControlLeft) || _keyStates.GetValueOrDefault(Key.ControlRight);
        io.KeyShift = _keyStates.GetValueOrDefault(Key.ShiftLeft) || _keyStates.GetValueOrDefault(Key.ShiftRight);
        io.KeyAlt = _keyStates.GetValueOrDefault(Key.AltLeft) || _keyStates.GetValueOrDefault(Key.AltRight);
    }

    private ImGuiKey MapToImGuiKey(Key key)
    {
        return key switch
        {
            Key.Tab => ImGuiKey.Tab,
            Key.Left => ImGuiKey.LeftArrow,
            Key.Right => ImGuiKey.RightArrow,
            Key.Up => ImGuiKey.UpArrow,
            Key.Down => ImGuiKey.DownArrow,
            Key.PageUp => ImGuiKey.PageUp,
            Key.PageDown => ImGuiKey.PageDown,
            Key.Home => ImGuiKey.Home,
            Key.End => ImGuiKey.End,
            Key.Insert => ImGuiKey.Insert,
            Key.Delete => ImGuiKey.Delete,
            Key.BackSpace => ImGuiKey.Backspace,
            Key.Space => ImGuiKey.Space,
            Key.Enter => ImGuiKey.Enter,
            Key.Escape => ImGuiKey.Escape,
            Key.A => ImGuiKey.A,
            Key.B => ImGuiKey.B,
            Key.C => ImGuiKey.C,
            Key.D => ImGuiKey.D,
            Key.E => ImGuiKey.E,
            Key.F => ImGuiKey.F,
            Key.G => ImGuiKey.G,
            Key.H => ImGuiKey.H,
            Key.I => ImGuiKey.I,
            Key.J => ImGuiKey.J,
            Key.K => ImGuiKey.K,
            Key.L => ImGuiKey.L,
            Key.M => ImGuiKey.M,
            Key.N => ImGuiKey.N,
            Key.O => ImGuiKey.O,
            Key.P => ImGuiKey.P,
            Key.Q => ImGuiKey.Q,
            Key.R => ImGuiKey.R,
            Key.S => ImGuiKey.S,
            Key.T => ImGuiKey.T,
            Key.U => ImGuiKey.U,
            Key.V => ImGuiKey.V,
            Key.W => ImGuiKey.W,
            Key.X => ImGuiKey.X,
            Key.Y => ImGuiKey.Y,
            Key.Z => ImGuiKey.Z,
            Key.ControlLeft => ImGuiKey.LeftCtrl,
            Key.ControlRight => ImGuiKey.RightCtrl,
            Key.ShiftLeft => ImGuiKey.LeftShift,
            Key.ShiftRight => ImGuiKey.RightShift,
            Key.AltLeft => ImGuiKey.LeftAlt,
            Key.AltRight => ImGuiKey.RightAlt,
            Key.WinLeft => ImGuiKey.LeftShift,
            Key.WinRight => ImGuiKey.RightShift,
            Key.F1 => ImGuiKey.F1,
            Key.F2 => ImGuiKey.F2,
            Key.F3 => ImGuiKey.F3,
            Key.F4 => ImGuiKey.F4,
            Key.F5 => ImGuiKey.F5,
            Key.F6 => ImGuiKey.F6,
            Key.F7 => ImGuiKey.F7,
            Key.F8 => ImGuiKey.F8,
            Key.F9 => ImGuiKey.F9,
            Key.F10 => ImGuiKey.F10,
            Key.F11 => ImGuiKey.F11,
            Key.F12 => ImGuiKey.F12,
            Key.F13 => ImGuiKey.F13,
            Key.F14 => ImGuiKey.F14,
            Key.F15 => ImGuiKey.F15,
            Key.F16 => ImGuiKey.F16,
            Key.F17 => ImGuiKey.F17,
            Key.F18 => ImGuiKey.F18,
            Key.F19 => ImGuiKey.F19,
            Key.F20 => ImGuiKey.F20,
            Key.F21 => ImGuiKey.F21,
            Key.F22 => ImGuiKey.F22,
            Key.F23 => ImGuiKey.F23,
            Key.F24 => ImGuiKey.F24,
            Key.CapsLock => ImGuiKey.CapsLock,
            Key.ScrollLock => ImGuiKey.ScrollLock,
            Key.PrintScreen => ImGuiKey.PrintScreen,
            Key.Pause => ImGuiKey.Pause,
            Key.NumLock => ImGuiKey.NumLock,
            Key.Keypad0 => ImGuiKey.Keypad0,
            Key.Keypad1 => ImGuiKey.Keypad1,
            Key.Keypad2 => ImGuiKey.Keypad2,
            Key.Keypad3 => ImGuiKey.Keypad3,
            Key.Keypad4 => ImGuiKey.Keypad4,
            Key.Keypad5 => ImGuiKey.Keypad5,
            Key.Keypad6 => ImGuiKey.Keypad6,
            Key.Keypad7 => ImGuiKey.Keypad7,
            Key.Keypad8 => ImGuiKey.Keypad8,
            Key.Keypad9 => ImGuiKey.Keypad9,
            Key.KeypadDivide => ImGuiKey.KeypadDivide,
            Key.KeypadMultiply => ImGuiKey.KeypadMultiply,
            Key.KeypadSubtract => ImGuiKey.KeypadSubtract,
            Key.KeypadAdd => ImGuiKey.KeypadAdd,
            Key.KeypadDecimal => ImGuiKey.KeypadDecimal,
            Key.KeypadEnter => ImGuiKey.KeypadEnter,
            _ => ImGuiKey.None,
        };
    }

    private void RenderImDrawData(ImDrawDataPtr draw_data, GraphicsDevice gd, CommandList cl)
    {
        _targets.Clear();
        _targets.Add(new DrawTarget(draw_data, null, _projMatrixBuffer, _mainResourceSet));
        RenderTargets(_targets, gd, cl);
    }

    /// <summary>
    /// Draws the draw data of each viewport into its framebuffer. The vertices and indices of them all go into the
    /// shared buffers first, as a buffer copy can't be recorded inside a render pass; then each viewport is drawn
    /// with its own projection, made from its DisplayPos and DisplaySize (desktop coordinates with multi-viewports,
    /// the origin with one window).
    /// </summary>
    private unsafe void RenderTargets(List<DrawTarget> targets, GraphicsDevice gd, CommandList cl)
    {
        if (_firstFrame < 30)
        {
            _firstFrame++;
            return;
        }

        long totalVtx = 0;
        long totalIdx = 0;
        foreach (var t in targets)
        {
            if (t.DrawData.CmdListsCount == 0)
                continue;

            totalVtx += t.DrawData.TotalVtxCount;
            totalIdx += t.DrawData.TotalIdxCount;
        }

        if (totalVtx == 0 && totalIdx == 0)
        {
            return;
        }

        var totalVBSize = (uint)(totalVtx * sizeof(ImDrawVert));
        if (totalVBSize > _vertexBuffer.SizeInBytes)
        {
            _vertexBuffer.Dispose();
            _vertexBuffer = gd.ResourceFactory.CreateBuffer(
                new BufferDescription((uint)(totalVBSize * 1.5f),
                    VkBufferUsageFlags.VertexBuffer | VkBufferUsageFlags.TransferDst,
                    VmaMemoryUsage.Auto,
                    0));
        }

        var totalIBSize = (uint)(totalIdx * sizeof(ushort));
        if (totalIBSize > _indexBuffer.SizeInBytes)
        {
            _indexBuffer.Dispose();
            _indexBuffer = gd.ResourceFactory.CreateBuffer(
                new BufferDescription((uint)(totalIBSize * 1.5f),
                    VkBufferUsageFlags.IndexBuffer | VkBufferUsageFlags.TransferDst,
                    VmaMemoryUsage.Auto,
                    0));
        }

        uint vertexOffsetInVertices = 0;
        uint indexOffsetInElements = 0;

        foreach (var t in targets)
        {
            var draw_data = t.DrawData;
            for (var i = 0; i < draw_data.CmdListsCount; i++)
            {
                ImDrawListPtr cmd_list = draw_data.CmdLists[i];

                void* vtxPtr = (void*)cmd_list.VtxBuffer.Data;
                void* idxPtr = (void*)cmd_list.IdxBuffer.Data;

                uint vtxSize = (uint)(cmd_list.VtxBuffer.Size * sizeof(ImDrawVert));
                uint idxSize = (uint)(cmd_list.IdxBuffer.Size * sizeof(ushort));

                cl.UpdateBuffer(
                    _vertexBuffer,
                    vertexOffsetInVertices * (uint)sizeof(ImDrawVert),
                    (IntPtr)vtxPtr,
                    vtxSize);

                cl.UpdateBuffer(
                    _indexBuffer,
                    indexOffsetInElements * sizeof(ushort),
                    (IntPtr)idxPtr,
                    idxSize);

                vertexOffsetInVertices += (uint)cmd_list.VtxBuffer.Size;
                indexOffsetInElements += (uint)cmd_list.IdxBuffer.Size;
            }
        }

        cl.Barrier(VkPipelineStageFlags2.Transfer,
            VkAccessFlags2.TransferWrite,
            VkPipelineStageFlags2.VertexInput,
            VkAccessFlags2.VertexAttributeRead | VkAccessFlags2.IndexRead);

        // Render command lists
        var vtx_offset = 0;
        var idx_offset = 0;
        foreach (var t in targets)
        {
            var draw_data = t.DrawData;
            if (draw_data.CmdListsCount == 0)
                continue;

            if (t.Framebuffer != null)
            {
                cl.SetFramebuffer(t.Framebuffer);
                cl.SetFullViewport(0);
                cl.SetFullScissorRects();
            }

            var target = t.Framebuffer ?? gd.SwapchainFramebuffer;
            var displayPos = draw_data.DisplayPos;
            var displaySize = draw_data.DisplaySize;
            var fbScale = draw_data.FramebufferScale;
            if (fbScale.X <= 0 || fbScale.Y <= 0)
                fbScale = Vector2.One;

            // Setup orthographic projection matrix into the viewport's constant buffer
            var mvp = Matrix4x4.CreateOrthographicOffCenter(
                displayPos.X,
                displayPos.X + displaySize.X,
                displayPos.Y + displaySize.Y,
                displayPos.Y,
                -1.0f,
                1.0f);

            _gd.UpdateBuffer(t.ProjectionBuffer, 0, ref mvp);

            cl.SetVertexBuffer(0, _vertexBuffer);
            cl.SetIndexBuffer(_indexBuffer, VkIndexType.Uint16);
            cl.SetPipeline(_pipeline);
            cl.SetGraphicsResourceSet(0, t.ProjectionSet);

            for (var n = 0; n < draw_data.CmdListsCount; n++)
            {
                ImDrawListPtr cmd_list = draw_data.CmdLists[n];

                for (var cmd_i = 0; cmd_i < cmd_list.CmdBuffer.Size; cmd_i++)
                {
                    ImDrawCmd pcmd = cmd_list.CmdBuffer.Data[cmd_i];

                    if (pcmd.UserCallback != null)
                    {
                        throw new NotImplementedException();
                    }

                    SceneRenderer.GlobalTexturePool.BindTexturePool(cl, 1);

                    // The clip rectangle in the framebuffer's pixels, kept inside it
                    var x0 = Math.Max((pcmd.ClipRect.X - displayPos.X) * fbScale.X, 0);
                    var y0 = Math.Max((pcmd.ClipRect.Y - displayPos.Y) * fbScale.Y, 0);
                    var x1 = Math.Min((pcmd.ClipRect.Z - displayPos.X) * fbScale.X, target.Width);
                    var y1 = Math.Min((pcmd.ClipRect.W - displayPos.Y) * fbScale.Y, target.Height);
                    if (x1 <= x0 || y1 <= y0)
                        continue;

                    cl.SetScissorRect(
                        0,
                        (uint)x0,
                        (uint)y0,
                        (uint)(x1 - x0),
                        (uint)(y1 - y0));

                    cl.DrawIndexed(pcmd.ElemCount, 1, (uint)idx_offset + pcmd.IdxOffset, vtx_offset,
                        (uint)pcmd.TextureId.Handle);
                }

                idx_offset += cmd_list.IdxBuffer.Size;
                vtx_offset += cmd_list.VtxBuffer.Size;
            }
        }
    }

    private struct ResourceSetInfo
    {
        public readonly IntPtr ImGuiBinding;
        public readonly ResourceSet ResourceSet;

        public ResourceSetInfo(IntPtr imGuiBinding, ResourceSet resourceSet)
        {
            ImGuiBinding = imGuiBinding;
            ResourceSet = resourceSet;
        }
    }
}
