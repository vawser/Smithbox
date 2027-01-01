using StudioCore.Application;
using StudioCore.Utilities;
using Veldrid;
using Veldrid.Sdl2;
using Veldrid.StartupUtilities;
using Vortice.Vulkan;

namespace StudioCore.Renderer;

public class VulkanGraphicsContext : IGraphicsContext
{
    private const bool UseRenderdoc = false;
    public static readonly RenderDoc RenderDocManager;
    private readonly bool _colorSrgb = false;
    private GraphicsDevice _gd;

    private VulkanImGuiRenderer _imGuiRenderer;

    private Sdl2Window _window;
    private bool _windowMoved = true;

    private bool _windowResized = true;

    // Window framebuffer
    private Texture MainWindowColorTexture;
    private Framebuffer MainWindowFramebuffer;
    //private ResourceSet MainWindowResourceSet;

    public IImguiRenderer ImguiRenderer => _imGuiRenderer;
    public Sdl2Window Window => _window;
    public GraphicsDevice Device => _gd;

    public void Initialize()
    {
        //if (UseRenderdoc)
        //{
        //    RenderDoc.Load(out RenderDocManager);
        //    RenderDocManager.OverlayEnabled = false;
        //}

        WindowCreateInfo windowCI = new()
        {
            X = RenderSettings.Graphics.GFX_Display_X,
            Y = RenderSettings.Graphics.GFX_Display_Y,
            WindowWidth = RenderSettings.Graphics.GFX_Display_Width,
            WindowHeight = RenderSettings.Graphics.GFX_Display_Height,
            WindowInitialState = WindowState.Maximized
        };
        WindowPlacement.Sanitize(ref windowCI);

        GraphicsDeviceOptions gdOptions = new(false, VkFormat.D32Sfloat, true, true, true, _colorSrgb);

#if DEBUG
        gdOptions.Debug = true;
#endif

        _window = VeldridStartup.CreateWindow(ref windowCI);

        // A window started minimized (such as from a shortcut set to run minimized) has no area, and a swapchain
        // can't be created for it, so it is brought up before the graphics device is created
        if (_window.WindowState == WindowState.Minimized)
        {
            _window.WindowState = WindowState.Maximized;
            Sdl2Events.ProcessEvents();
            _window.PumpEvents();
        }

        _gd = VeldridStartup.CreateGraphicsDevice(_window, gdOptions);

        _window.Resized += () => _windowResized = true;
        _window.Moved += p => _windowMoved = true;

        SceneRenderer.Initialize(_gd);

        ResourceFactory factory = _gd.ResourceFactory;
        _imGuiRenderer = new VulkanImGuiRenderer(_gd, _gd.SwapchainFramebuffer.OutputDescription,
            RenderSettings.Graphics.GFX_Display_Width,
            RenderSettings.Graphics.GFX_Display_Height, ColorSpaceHandling.Legacy);

        // ImGui windows can leave the main window as OS windows of their own (UI Flexibility Plan.md section 8)
        _imGuiRenderer.EnableViewports(_window);
    }

    public void Draw(ProjectOrchestrator projectManager)
    {
        //Debug.Assert(_window.Exists);
        var width = _window.Width;
        var height = _window.Height;
        var x = _window.X;
        var y = _window.Y;

        _gd.NextFrame();
        GraphicsDevice.WaitAfterEachSubmit = CFG.Current.Viewport.Viewport_GPU_Wait_After_Submit;

        if (_windowResized)
        {
            _windowResized = false;

            if (width == 0 || height == 0)
                return;

            RenderSettings.Graphics.GFX_Display_Width = width;
            RenderSettings.Graphics.GFX_Display_Height = height;

            _gd.ResizeMainWindow((uint)width, (uint)height);
            CommandList cl = _gd.ResourceFactory.CreateCommandList();
            cl.Name = "WindowResize";
            RecreateWindowFramebuffers(cl);
            _imGuiRenderer.WindowResized(width, height);

            projectManager.EditorResized(Window, null);

            _gd.SubmitCommands(cl);
        }

        if (_windowMoved)
        {
            _windowMoved = false;

            if (WindowPlacement.ShouldSavePosition(_window))
            {
                RenderSettings.Graphics.GFX_Display_X = x;
                RenderSettings.Graphics.GFX_Display_Y = y;
            }
        }

        // Before the command list is made: freeing closed windows and resizing swapchains wait for the device, which
        // resets the frames' command pools
        _imGuiRenderer.PrepareFrame();

        CommandList mainWindowCommandList = _gd.ResourceFactory.CreateCommandList(QueueType.Graphics);
        mainWindowCommandList.Name = "MainWindow";

        // Frame order with multi-viewports: every other OS window's swapchain is cleared first (nothing is recorded
        // when there is none), then the main one as before; the editors' viewports composite into the window their
        // ImGui window is on; ImGui draws the main window's draw data, then each other window's; one submit; the main
        // swapchain is presented, then the others.
        _imGuiRenderer.BeginFrame(mainWindowCommandList);

        mainWindowCommandList.SetFramebuffer(_gd.SwapchainFramebuffer);
        mainWindowCommandList.ClearColorTarget(0, new RgbaFloat(0.176f, 0.176f, 0.188f, 1.0f));
        mainWindowCommandList.ClearDepthStencil(0.0f);
        mainWindowCommandList.SetFullViewport(0);

        projectManager.Draw(_gd, mainWindowCommandList);

        Fence fence = SceneRenderer.Frame(mainWindowCommandList, false);

        mainWindowCommandList.SetFullViewport(0);
        mainWindowCommandList.SetFullScissorRects();
        _imGuiRenderer.Render(_gd, mainWindowCommandList);
        _gd.SubmitCommands(mainWindowCommandList, fence);
        SceneRenderer.SubmitPostDrawCommandLists();

        _gd.SwapBuffers();
        _imGuiRenderer.PresentViewports();

    }

    public void Dispose()
    {
        _imGuiRenderer?.Dispose();
        MainWindowColorTexture?.Dispose();
        MainWindowFramebuffer?.Dispose();
        //MainWindowResourceSet?.Dispose();
        _gd?.Dispose();
        GC.SuppressFinalize(this);
    }

    private void RecreateWindowFramebuffers(CommandList cl)
    {
        MainWindowColorTexture?.Dispose();
        MainWindowFramebuffer?.Dispose();
        //MainWindowResourceSet?.Dispose();

        ResourceFactory factory = _gd.ResourceFactory;
        TextureDescription mainColorDesc = TextureDescription.Texture2D(
            _gd.SwapchainFramebuffer.Width,
            _gd.SwapchainFramebuffer.Height,
            1,
            1,
            VkFormat.R8G8B8A8Unorm,
            VkImageUsageFlags.ColorAttachment | VkImageUsageFlags.Sampled,
            VkImageCreateFlags.None,
            VkImageTiling.Optimal,
            VkSampleCountFlags.Count1);
        MainWindowColorTexture = factory.CreateTexture(ref mainColorDesc);
        MainWindowFramebuffer = factory.CreateFramebuffer(new FramebufferDescription(null, MainWindowColorTexture));
    }
}
