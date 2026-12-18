using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.Viewport;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Numerics;
using Veldrid;
using Veldrid.Utilities;
using Vortice.Vulkan;

namespace StudioCore.Renderer;

/// <summary>
///     The "renderer" for a scene. This pipeline is instantiated for every real or virtual viewport, and will
///     render a scene into an internally maintained framebuffer.
/// </summary>
public class SceneRenderPipeline
{
    private readonly SceneRenderer.RenderQueue _overlayQueue;
    private readonly SceneRenderer.RenderQueue _renderQueue;
    private readonly RenderScene Scene;
    private readonly GraphicsDevice Device;

    /// <summary>The settings of the sun's shadows without map lighting: Elden Ring's mapbase</summary>
    private static readonly GparamShadow DefaultShadow = new();

    /// <summary>The HDR target the scene is drawn into, before <see cref="ToneMap" /> takes it to the screen</summary>
    public SceneTarget Target { get; } = new();

    /// <summary>The material oracle's readback of <see cref="Target" />, see <see cref="MaterialOracleCapture" /></summary>
    public MaterialOracleCapture Oracle { get; } = new();

    public ToneMapPass ToneMap { get; } = new();

    /// <summary>The screen effects run on <see cref="Target" /> before <see cref="ToneMap" /> reads it</summary>
    public PostProcessChain PostProcess { get; } = new();

    /// <summary>The first of <see cref="PostProcess" />'s passes, whose adjustment the tone map and bloom read</summary>
    public AutoExposurePass AutoExposure { get; } = new();

    /// <summary>The debug view of the scene target's surface attachments, the last of <see cref="PostProcess" />'s passes</summary>
    public SurfaceViewPass SurfaceView { get; }

    /// <summary>The ambient occlusion, the first of <see cref="PostProcess" />'s passes</summary>
    public SsaoPass Ssao { get; }

    /// <summary>The screen space reflections, after <see cref="Ssao" /></summary>
    public SsrPass Ssr { get; }

    /// <summary>The temporal anti-aliasing, after <see cref="Ssr" /></summary>
    public TaaPass Taa { get; }

    /// <summary>
    ///     Whether this pipeline's scene may be jittered for <see cref="Taa" />: only where <see cref="PostProcess" />
    ///     runs, which is the viewports'. A pipeline that tone maps its target without the chain (model previews)
    ///     would show the jitter as a shake.
    /// </summary>
    public bool AllowTaa { get; set; }

    /// <summary>The camera's projection without the TAA jitter, which <see cref="SceneParams" />'s has in it</summary>
    public Matrix4x4 UnjitteredProjection { get; private set; } = Matrix4x4.Identity;

    // Counts the frames for the jitter sequence
    private long JitterFrame;

    /// <summary>The anti-aliasing after the tone map, see <see cref="FxaaPass" /></summary>
    public FxaaPass Fxaa { get; } = new();

    /// <summary>
    ///     Whether this frame's submission to the scene queue had a mesh that can write the target's glow
    ///     (MeshProvider.MayGlow). Set by RenderScene.Render, taken on by the queue's Execute.
    /// </summary>
    public bool GlowSubmitted { get; set; }

    // What the queue encoded this frame, which it draws the next
    private bool GlowEncoded = true;

    /// <summary>
    ///     Whether the draws on the target this frame (encoded the frame before) can have written its glow. False
    ///     means the glow is all black, so the Glow filter would add nothing and is skipped.
    /// </summary>
    public bool GlowDrawn { get; private set; } = true;

    /// <summary>Moves the glow flags on a frame, at the scene queue's encode, see <see cref="GlowDrawn" /></summary>
    public void AdvanceGlow(bool encoded)
    {
        GlowDrawn = GlowEncoded;
        GlowEncoded = encoded && GlowSubmitted;
        GlowSubmitted = false;
    }

    /// <summary>The copy of <see cref="Target" />'s depth that transparent draws read</summary>
    public SceneDepth SceneDepth { get; } = new();

    /// <summary>The Map Editor region icons' test against <see cref="SceneDepth" />, see <see cref="IconOcclusionPass" /></summary>
    public IconOcclusionPass IconOcclusion { get; }

    /// <summary>The scene colour behind the transparent draws, copied only while <see cref="SceneColor.Wanted" /></summary>
    public SceneColor SceneColor { get; } = new();

    /// <summary>The GPARAM's distance and height fog, laid over the scene when its depth is copied</summary>
    public VolumetricFogPass Fog { get; } = new();

    /// <summary>The light cluster grid, built before the scene's draws, see <see cref="LightClusterPass" /></summary>
    public LightClusterPass LightClusters { get; }

    /// <summary>The older games' distance fog (Demon's Souls' FogBank)</summary>
    public DistanceFogPass DistanceFog { get; } = new();

    /// <summary>The sun's shadow maps, or null for a pipeline drawn without shadows</summary>
    public ShadowCascades Shadows { get; }

    /// <summary>What the rain reaches, for wet surfaces, or null for a pipeline drawn without shadows</summary>
    public RainOcclusion Rain { get; }

    /// <summary>Where the Map Editor's Snap to Floor lands the selection, found from the scene's depth, or null for a
    /// pipeline drawn without shadows</summary>
    public SnapDepthPass SnapDepth { get; }

    // Scene Parameters
    public DeviceBuffer SceneParamBuffer { get; }
    public ResourceSet SceneParamResourceSet { get; }
    private DeviceBuffer OverlayParamBuffer { get; }
    private ResourceSet OverlayParamResourceSet { get; }

    public SceneParam SceneParams;

    /// <summary>
    ///     This view's lighting sets, read at set 0, binding 1 beside the scene params: entry 0 is the view's own
    ///     lighting (<see cref="SceneLighting" />), the rest are for per-part sets. One per pipeline, as the lighting
    ///     differs per view: the map's GPARAMs or the viewport's sun, and lights that turn with the camera.
    /// </summary>
    public DeviceBuffer SceneLightingBuffer { get; }

    /// <summary>Entry 0 of <see cref="SceneLightingBuffer" /> as last uploaded</summary>
    public SceneLightingData SceneLighting;

    /// <summary>Entries 1 onwards of <see cref="SceneLightingBuffer" />: the per-part sets, <see cref="PartLightingCount" /> in use</summary>
    private readonly SceneLightingData[] PartLighting = new SceneLightingData[SceneLightingData.MaxEntries - 1];
    private int PartLightingCount;

    /// <summary>
    ///     The viewport's own sun, from the Viewport Rendering tool: its direction (the way the light travels) and
    ///     colour with intensity in w. The scene is lit by it when the map's GPARAMs don't light it.
    /// </summary>
    public Vector4 ViewportSunDirection = new(1.0f, -0.5f, 0.0f, 0.0f);
    public Vector4 ViewportSunColor = new(1.0f, 1.0f, 1.0f, 1.0f);

    // Picking Results
    public DeviceBuffer PickingResultsBuffer { get; }
    public ResourceSet PickingResultResourceSet { get; }
    public DeviceBuffer PickingResultReadbackBuffer { get; }
    public bool PickingResultsReady { get; set; }

    /// <summary>
    /// The depth (gl_FragCoord.z) of the nearest pickable surface under the cursor in the last picking pass, or 0 if
    /// nothing was hit. The depth is reversed, so nearer surfaces have larger values.
    /// </summary>
    public float PickingDepth { get; private set; }

    /// <summary>True while a picking request is waiting for its result.</summary>
    public bool IsPickingPending => _pickingEnabled;
    private int _pickingEntity { get; set; }

    private bool _pickingEnabled;

    public PickingResult PickingResult;

    public Vector3 Eye { get; private set; }

    /// <summary>
    ///     True while the camera is orthographic or oblique (the projection keeps w at 1). Such a view has no eye: it
    ///     draws a slab around the camera's position, behind it too, so the effects measured from the eye (fog, light
    ///     shafts, reflections, the camera clip) are left out, and the shadows are fitted to the focus.
    /// </summary>
    public bool IsOrthographic { get; private set; }

    /// <summary>
    ///     How far ahead of the camera its focus is (ViewportCamera.FocusDistance), which an orthographic view's
    ///     shadows are centred on. Set by the viewport before each <see cref="UpdateSceneParameters" />.
    /// </summary>
    public float FocusDepth { get; set; } = 10.0f;

    public float CPURenderTime => _renderQueue.CPURenderTime;

    /// <summary>
    ///     Number of renderables submitted by the last <see cref="RenderScene" />, up until the queue is executed.
    /// </summary>
    public int QueuedDrawCount => _renderQueue.Count;

    public uint EnvMapTexture = 0;

    /// <summary>
    ///     Whether models are lit by the irradiance volumes of <see cref="VolumeTable" />
    /// </summary>
    public bool UseIrradianceVolumes = false;

    /// <summary>
    ///     The irradiance volumes this pipeline lights with: the Map Editor's loaded maps in
    ///     <see cref="SceneRenderer.IrradianceVolumes" /> by default, or the borrowed bake of the Model and Time Act
    ///     Editors' viewport environment
    /// </summary>
    public IrradianceVolumeTable VolumeTable;

    /// <summary>
    ///     Whether the sun and the exposure come from <see cref="MapLightingSource" /> instead of the viewport's own
    ///     settings
    /// </summary>
    public bool UseMapLighting = false;

    /// <summary>
    ///     The GPARAM lighting this pipeline is lit with under <see cref="UseMapLighting" />: the Map Editor's loaded
    ///     maps in <see cref="SceneRenderer.MapLighting" /> by default, or the default map of the Model and Time Act
    ///     Editors' viewport environment
    /// </summary>
    public Func<GparamLighting> MapLightingSource;

    /// <summary>
    ///     Whether models are lit by the map's lights in <see cref="SceneRenderer.MapLights" />. Only the Map Editor's
    ///     viewports are, as the table holds the BTL lights of its loaded maps.
    /// </summary>
    public bool UseMapLights = false;

    /// <summary>
    ///     Whether this pipeline is one of the Map Editor's, which Game mode reduces to the map's lights for a game whose
    ///     profile asks for it, see <see cref="MapLightsOnly" />
    /// </summary>
    public bool CanReduceToMapLights = false;

    /// <summary>
    ///     Whether Game mode lights this frame with the map's BTL lights (and the camera light) alone, over Editor
    ///     mode's sun and environment map: no GPARAM lighting, GI, shadows, fog or screen effects, and no tone map,
    ///     as in Editor mode. See <see cref="GparamProfile.MapLightsOnly" />.
    /// </summary>
    public bool MapLightsOnly => CanReduceToMapLights && RenderMode.MapLightsOnly;

    /// <summary>Whether the screen effects run in this pipeline this frame, see <see cref="RenderMode.PostEffects" /></summary>
    public bool PostEffects => RenderMode.PostEffects && !MapLightsOnly;

    /// <summary>
    ///     The map lighting this pipeline is lit with this frame, or null if it uses its own settings. None in Editor
    ///     mode, or with <see cref="MapLightsOnly" />, which takes the fog, background and screen effects that follow
    ///     from it along.
    /// </summary>
    public GparamLighting ActiveMapLighting => UseMapLighting && RenderSettings.Viewport.Viewport_Map_Lighting && RenderMode.IsGame &&
                                               !MapLightsOnly
        ? MapLightingSource != null ? MapLightingSource() : SceneRenderer.MapLighting
        : null;

    /// <summary>The irradiance volume table this pipeline reads, see <see cref="VolumeTable" /></summary>
    public IrradianceVolumeTable ActiveVolumeTable => VolumeTable ?? SceneRenderer.IrradianceVolumes;

    /// <summary>
    ///     The viewport's background as linear light, which <see cref="Target" /> is cleared to. With map lighting it is
    ///     the GPARAM's BG color, which is in the game's units like its lights, so it takes their exposure; otherwise
    ///     the background color of the settings, which is a display value, so is squared to undo the tone map's gamma.
    /// </summary>
    public RgbaFloat BackgroundColor
    {
        get
        {
            var lighting = ActiveMapLighting;

            if (lighting == null || !RenderSettings.Viewport.Viewport_Map_Lighting_Background)
            {
                var display = RenderSettings.Viewport.Viewport_Bg_Color;
                return new RgbaFloat(display.X * display.X, display.Y * display.Y, display.Z * display.Z, 1.0f);
            }

            var bg = lighting.BackgroundColor;
            var exposure = lighting.Exposure * RenderSettings.Viewport.Viewport_Map_Lighting_Exposure_Scale;
            var linear = Vector3.Max(new Vector3(bg.X, bg.Y, bg.Z) * bg.W * exposure, Vector3.Zero);

            return new RgbaFloat(linear.X, linear.Y, linear.Z, 1.0f);
        }
    }

    /// <summary>
    ///     A light that follows the camera, handy for looking at dark interiors. Off by default.
    ///     Its position is set every frame; the rest can be changed freely.
    /// </summary>
    public SceneLight CameraLight { get; } = new()
    {
        Type = SceneLightType.Point,
        Enabled = false,
        Intensity = 8.0f,
        Range = 25.0f
    };

    /// <param name="shadows">Whether the sun casts shadows in this pipeline's scene</param>
    public unsafe SceneRenderPipeline(RenderScene scene, GraphicsDevice device, int width, int height,
        bool shadows = true)
    {
        Scene = scene;
        Device = device;
        LightClusters = new LightClusterPass(this);

        Ssao = new SsaoPass(this);
        Ssr = new SsrPass(this);
        Taa = new TaaPass(this);
        SurfaceView = new SurfaceViewPass(Ssao, Ssr);

        // SSAO and SSR change the scene's own light, so they go before the auto exposure measures it. Auto exposure
        // next, so the passes after it see this frame's adjustment.
        // The bloom and glow at the end of the chain are added by the tone map, see PostProcessChain.Additions
        ToneMap.Chain = PostProcess;

        PostProcess.Add(Ssao);
        PostProcess.Add(Ssr);

        // Smooths their noise along with the edges
        PostProcess.Add(Taa);
        PostProcess.Add(AutoExposure);
        PostProcess.Add(new LightShaftPass(this, AutoExposure));
        PostProcess.Add(new BloomPass(AutoExposure));

        // The Glow Filter, the same chain fed by what surfaces give off themselves
        PostProcess.Add(new BloomPass(AutoExposure, glow: true, drawsGlow: () => GlowDrawn));

        // Last, as it replaces the image
        PostProcess.Add(SurfaceView);

        ResourceFactory factory = device.ResourceFactory;

        // Setup scene param uniform buffer.
        SceneParamBuffer = factory.CreateBuffer(
            new BufferDescription( (uint)sizeof(SceneParam), VkBufferUsageFlags.UniformBuffer | VkBufferUsageFlags.TransferDst, VmaMemoryUsage.Auto, 0)
        );

        SceneParams = new SceneParam();
        SceneParams.Projection = ViewportUtils.CreatePerspective(device, true, RenderSettings.Viewport.Viewport_Camera_FOV * (float)Math.PI / 180.0f, width / (float)height, 0.1f, 2000.0f);
        SceneParams.View = Matrix4x4.CreateLookAt(new Vector3(0.0f, 2.0f, 0.0f), new Vector3(1.0f, 2.0f, 0.0f), Vector3.UnitY);
        SceneParams.EyePosition = new Vector4(0.0f, 2.0f, 0.0f, 0.0f);
        SceneParams.EnvMap = EnvMapTexture;
        SceneParams.CursorPosition[0] = 0;
        SceneParams.CursorPosition[1] = 0;
        SceneParams.CursorPosition[2] = 0;
        SceneParams.CursorPosition[3] = 0;
        SceneParams.AmbientLightMult = 1.0f;
        SceneParams.DirectLightMult = 1.0f;
        SceneParams.IndirectLightMult = 1.0f;
        SceneParams.EmissiveMapMult = 1.0f;
        SceneParams.SceneBrightness = 1.0f;
        SceneParams.SimpleFlver_Brightness = 1.0f;
        SceneParams.SimpleFlver_Saturation = 0.5f;
        SceneParams.SelectionColor = new Vector4(1.0f, 0.5f, 0.0f, 1.0f);
        SceneParams.OutlineColor = new Vector4(1.0f, 0.5f, 0.0f, 1.0f);
        SceneParams.EnableDithering = 1;
        SceneParams.EnableTinting = 1;
        SceneParams.DitherOpacity = 0.5f;
        SceneParams.LightCount = 0;
        SceneParams.CollisionOpacity = 1.0f;

        device.UpdateBuffer(SceneParamBuffer, 0, ref SceneParams, (uint)sizeof(SceneParam));

        // The view's lighting sets, all entries zeroed, then entry 0 lit by the viewport's sun until the first frame
        SceneLightingBuffer = factory.CreateBuffer(new BufferDescription(
            (uint)(SceneLightingData.Size * SceneLightingData.MaxEntries),
            VkBufferUsageFlags.StorageBuffer | VkBufferUsageFlags.TransferDst, VmaMemoryUsage.Auto, 0));
        SceneLighting = ViewportLighting();
        var initialLighting = new SceneLightingData[SceneLightingData.MaxEntries];
        initialLighting[0] = SceneLighting;
        device.UpdateBuffer(SceneLightingBuffer, 0, initialLighting);

        ResourceLayout sceneParamLayout = StaticResourceCache.GetResourceLayout(device.ResourceFactory,StaticResourceCache.SceneParamLayoutDescription);

        SceneParamResourceSet = StaticResourceCache.GetResourceSet(device.ResourceFactory,
            new ResourceSetDescription(sceneParamLayout, SceneParamBuffer, SceneLightingBuffer));

        // The overlays' copy, which differs in the cursor: they are drawn on the swapchain, and the scene in its target
        OverlayParamBuffer = factory.CreateBuffer(
            new BufferDescription((uint)sizeof(SceneParam), VkBufferUsageFlags.UniformBuffer | VkBufferUsageFlags.TransferDst, VmaMemoryUsage.Auto, 0));
        device.UpdateBuffer(OverlayParamBuffer, 0, ref SceneParams, (uint)sizeof(SceneParam));
        OverlayParamResourceSet = factory.CreateResourceSet(
            new ResourceSetDescription(sceneParamLayout, OverlayParamBuffer, SceneLightingBuffer));

        // Setup picking uniform buffer
        PickingResultsBuffer = factory.CreateBuffer(
            new BufferDescription(
                (uint)sizeof(PickingResult),
                VkBufferUsageFlags.StorageBuffer | VkBufferUsageFlags.TransferSrc | VkBufferUsageFlags.TransferDst,
                VmaMemoryUsage.Auto,
                0,
                (uint)sizeof(PickingResult)
            ));

        PickingResult = new PickingResult();
        PickingResult.depth = 0; // int.MaxValue;
        PickingResult.entityID = ulong.MaxValue;
        device.UpdateBuffer(PickingResultsBuffer, 0, ref PickingResult, (uint)sizeof(PickingResult));
        ResourceLayout pickingResultLayout = StaticResourceCache.GetResourceLayout(
            device.ResourceFactory,
            StaticResourceCache.PickingResultDescription);
        PickingResultResourceSet = StaticResourceCache.GetResourceSet(device.ResourceFactory,
            new ResourceSetDescription(pickingResultLayout,
                PickingResultsBuffer));

        PickingResultReadbackBuffer = factory.CreateBuffer(
            new BufferDescription(
                (uint)sizeof(PickingResult),
                VkBufferUsageFlags.TransferDst,
                VmaMemoryUsage.Auto,
                VmaAllocationCreateFlags.Mapped));
        device.UpdateBuffer(PickingResultReadbackBuffer, 0, ref PickingResult, (uint)sizeof(PickingResult));

        // The queues run in the order they are registered: the shadow maps have to be drawn before the scene that
        // reads them, and all of a pipeline's queues have to be together, as binding another framebuffer in between
        // would discard its target
        if (shadows)
        {
            Shadows = new ShadowCascades(device, this);
            Rain = new RainOcclusion(device, this);

            // Drawn only on request, ahead of the pipeline's scene like the maps above
            SnapDepth = new SnapDepthPass(device, this);
        }

        IconOcclusion = new IconOcclusionPass(this);

        // The scene goes into the pipeline's own HDR target, on the offscreen list, so it is drawn before the
        // overlay queue tone maps it onto the swapchain
        _renderQueue = new SceneRenderer.RenderQueue("Viewport Render", device, this)
        {
            CapturesSceneDepth = true,
            IsOffscreen = true,
            BuildsLightClusters = true
        };
        SceneRenderer.RegisterRenderQueue(_renderQueue);

        _overlayQueue = new SceneRenderer.RenderQueue("Overlay Render", device, this)
        {
            SceneParamSet = OverlayParamResourceSet
        };
        SceneRenderer.RegisterRenderQueue(_overlayQueue);
    }

    /// <summary>
    ///     Draws this pipeline's overlays on the offscreen list too, for a pipeline that doesn't reach the swapchain.
    /// </summary>
    public void SetOffscreen()
    {
        _overlayQueue.IsOffscreen = true;
    }

    private bool _disposed;

    /// <summary>
    ///     Stops the pipeline's queues and releases its GPU resources and those of its passes, for a viewport that is
    ///     going away. Everything is released through <see cref="SceneRenderer.DisposeAfterFramesInFlight" />, so
    ///     frames still executing can finish with it. The pipeline must not be drawn with afterwards.
    ///     The scene param and picking sets come from <see cref="StaticResourceCache" />, which keeps them.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        SceneRenderer.UnregisterRenderQueue(_renderQueue);
        SceneRenderer.UnregisterRenderQueue(_overlayQueue);

        Shadows?.Dispose();
        Rain?.Dispose();
        SnapDepth?.Dispose();
        IconOcclusion?.Dispose();

        // Holds SSAO, SSR, TAA, auto exposure, light shafts, both blooms and the surface view
        PostProcess.Dispose();
        ToneMap.Dispose();
        Fxaa.Dispose();
        Fog.Dispose();
        DistanceFog.Dispose();
        LightClusters.Dispose();
        SceneDepth.Dispose();
        SceneColor.Dispose();
        Target.Dispose();

        SceneRenderer.DisposeAllAfterFramesInFlight(OverlayParamResourceSet, OverlayParamBuffer,
            SceneParamBuffer, SceneLightingBuffer);

        // A pick may still be waiting for its readback
        SceneRenderer.DisposeAfterFramesInFlight(PickingResultsBuffer, SceneRenderer.ReadbackReleaseFrames);
        SceneRenderer.DisposeAfterFramesInFlight(PickingResultReadbackBuffer, SceneRenderer.ReadbackReleaseFrames);
    }

    /// <summary>
    ///     Copies <see cref="Target" />'s depth for the transparent draws that follow, see <see cref="SceneDepth" />,
    ///     and lays the fog over the opaque draws, which reads it
    /// </summary>
    public void CaptureSceneDepth(CommandList cl)
    {
        // The material oracle's attachments, before anything is laid over the opaque draws
        Oracle.Record(Device, cl, Target);

        SceneDepth.Capture(Device, cl, Target.Depth);

        // Before the volumetric fog's draw: the copy has ended the target's render pass, and the distance fog's
        // parameters can only be written outside one (the two fogs are never on for the same game). The volumetric
        // fog's volume was filled ahead of the scene's draws (VolumetricFogPass.Build), so only its draw is here.
        DistanceFog.Apply(Device, cl, this);
        Fog.Draw(cl, this);
    }

    /// <summary>
    ///     Copies <see cref="Target" />'s colour for the FX Editor's screen effects (Distortion, RadialBlur), only while
    ///     one asks for it. Taken before the first of them, which sort after every other draw
    ///     (<see cref="RenderKey.ScreenEffect" />), so the copy has the fog and the translucent draws in it too.
    ///     Taken after the opaque draws instead, a screen effect painted that over the particles drawn before it
    ///     (FFX plan §20.34).
    /// </summary>
    public void CaptureSceneColor(CommandList cl)
    {
        SceneColor.Capture(Device, cl, Target.Color);
    }

    public void SetViewportSetupAction(Action<GraphicsDevice, CommandList> action)
    {
        _renderQueue.SetPredrawSetupAction(action);
    }

    public void SetOverlayViewportSetupAction(Action<GraphicsDevice, CommandList> action)
    {
        _overlayQueue.SetPredrawSetupAction(action);
    }

    /// <param name="cursorx">The cursor in the pixels of the framebuffer the overlays are drawn to</param>
    /// <param name="targetx">Where <see cref="Target" />'s first pixel is in that framebuffer, so the scene's picking
    /// can take the cursor in its own pixels</param>
    public unsafe void UpdateSceneParameters(Matrix4x4 proj, Matrix4x4 view, Vector3 eye, int cursorx, int cursory,
        int targetx = 0, int targety = 0)
    {
        var selectionColor = new Vector4(
            RenderSettings.Viewport.Viewport_Selection_Tint_Color.X, 
            RenderSettings.Viewport.Viewport_Selection_Tint_Color.Y, 
            RenderSettings.Viewport.Viewport_Selection_Tint_Color.Z, 
            RenderSettings.Viewport.Viewport_Selection_Tint_Strength);

        if(!RenderSettings.Viewport.Viewport_Enable_Texturing)
        {
            selectionColor = new Vector4(
            RenderSettings.Viewport.Viewport_Untextured_Selection_Tint_Color.X,
            RenderSettings.Viewport.Viewport_Untextured_Selection_Tint_Color.Y,
            RenderSettings.Viewport.Viewport_Untextured_Selection_Tint_Color.Z,
            RenderSettings.Viewport.Viewport_Selection_Tint_Strength);
        }

        var outlineColor = new Vector4(
            RenderSettings.Viewport.Viewport_Selection_Outline_Color.X,
            RenderSettings.Viewport.Viewport_Selection_Outline_Color.Y,
            RenderSettings.Viewport.Viewport_Selection_Outline_Color.Z,
            1.0f);

        uint enableDithering = 1;
        if (!RenderSettings.Viewport.Viewport_Enable_Selection_Dithering)
            enableDithering = 0;

        uint enableTinting = 1;
        if (!RenderSettings.Viewport.Viewport_Enable_Selection_Tint)
            enableTinting = 0;

        Eye = eye;
        var orthographic = MathF.Abs(proj.M34) < 1e-6f;
        IsOrthographic = orthographic;

        // The Viewport Rendering tool's Scene Lighting settings, kept in the configuration's viewport section (RenderSettings.Viewport) so they persist and every
        // viewport shares them. Set before the sun is read for the shadows below.
        var lightDirection = RenderSettings.Viewport.Viewport_Scene_Light_Direction;
        var sunColor = RenderSettings.Viewport.Viewport_Scene_Sun_Color;
        ViewportSunDirection = new Vector4(lightDirection, 0.0f);
        // Game mode reduced to the map's lights dims the base under them, the sun and the environment map's ambient,
        // by the Rendering tool's Base Light, so the lights stand out from it
        var baseLight = MapLightsOnly ? Math.Clamp(RenderSettings.Viewport.Viewport_Map_Lights_Only_Base_Scale, 0.0f, 1.0f) : 1.0f;
        SceneParams.AmbientLightMult = baseLight;

        ViewportSunColor = new Vector4(sunColor, RenderSettings.Viewport.Viewport_Scene_Sun_Intensity * baseLight);
        SceneParams.DirectLightMult = RenderSettings.Viewport.Viewport_Scene_Direct_Light_Mult;
        SceneParams.IndirectLightMult = RenderSettings.Viewport.Viewport_Scene_Indirect_Light_Mult;
        SceneParams.SceneBrightness = RenderSettings.Viewport.Viewport_Scene_Brightness;

        CameraLight.Enabled = RenderSettings.Viewport.Viewport_Camera_Light;
        CameraLight.Color = RenderSettings.Viewport.Viewport_Camera_Light_Color;
        CameraLight.Intensity = RenderSettings.Viewport.Viewport_Camera_Light_Intensity;
        CameraLight.Range = RenderSettings.Viewport.Viewport_Camera_Light_Range;

        // Editor mode lights by the viewport's sun and the environment map alone: no lights are gathered, and the
        // shader gets none to loop over
        var gameMode = RenderMode.IsGame;

        // Game mode reduced to the lights keeps their loops, but none of the map's own lighting: GI and shadows
        var fullLighting = gameMode && !MapLightsOnly;

        // Lights are gathered here, where the scene can't change under us, and copied in below
        List<SceneLightData> lights = new(SceneLightList.MaxLights);
        if (gameMode)
        {
            if (CameraLight.Enabled)
            {
                CameraLight.Position = eye;
                lights.Add(CameraLight.ToGpu());
            }

            Scene.Lights.CollectEnabled(lights);
        }

        var materialTime = MaterialClock.Time;
        Vector4 wind = MaterialClock.Wind;
        var sceneDepth = _renderQueue.CapturesSceneDepth ? SceneDepth.TextureIndex : 0;
        var shadowStrength = Math.Clamp(RenderSettings.Viewport.Viewport_Shadow_Strength, 0.0f, 1.0f);

        CollisionTransparency.Refresh();
        var collisionOpacity = Math.Clamp(RenderSettings.Viewport.Viewport_Collision_Opacity, 0.0f, 1.0f);
        var navVolumeSliceHeight = NavVolumeSlice.Height;
        var navVolumeSliceFlags = NavVolumeSlice.Flags;
        var volumeTable = ActiveVolumeTable;
        var useIrradianceVolumes = UseIrradianceVolumes && RenderSettings.Viewport.Viewport_GI_Enable && fullLighting;
        var irradianceExposure = RenderSettings.Viewport.Viewport_GI_Intensity *
            (RenderSettings.Viewport.Viewport_GI_Auto_Exposure ? volumeTable.AutoExposure : 1.0f);
        var irradianceFlags = RenderSettings.Viewport.Viewport_GI_Normalize_Reflections ? 1u : 0u;

        // The map's GPARAM lighting is in the game's units, as the volumes' light is, so both take the GPARAM's
        // exposure instead of the volumes' auto exposure. The viewport's own sun settings are left as they are,
        // so they come back when map lighting is switched off.
        var mapLighting = ActiveMapLighting;

        // TAA's sub-pixel jitter, in the scene's projection only: the overlays, drawn after, and the shadow
        // cascades, which are fitted to the view, keep the steady one. None while a click is picking, so what is
        // under the cursor is what it selects.
        var renderProj = proj;
        if (AllowTaa && PostEffects && TaaPass.Wants(mapLighting) &&!_pickingEnabled && Target.Width > 0 && Target.Height > 0)
        {
            var count = (mapLighting?.PostEffects.AntiAlias ?? new GparamAntiAlias()).JitterCount;
            var jitter = TaaPass.JitterFor(JitterFrame++, count);
            var ndcX = jitter.X * 2.0f / Target.Width;
            var ndcY = jitter.Y * 2.0f / Target.Height;

            // A perspective's clip x and y are divided by w = depth x M34, so the offset is scaled by it to stay the
            // same on screen; an orthographic projection keeps w at 1
            if (MathF.Abs(proj.M34) > 1e-6f)
            {
                renderProj.M31 += ndcX * proj.M34;
                renderProj.M32 += ndcY * proj.M34;
            }
            else
            {
                renderProj.M41 += ndcX;
                renderProj.M42 += ndcY;
            }
        }

        var mapLightDirection = Vector4.Zero;
        var mapSunColor = Vector4.Zero;
        var mapEnvMapScale = Vector4.One;
        var mapEnvMapSaturate = 1.0f;
        var mapLightingFlags = 0u;
        var mapExposure = 0.0f;
        var cameraYaw = 0.0f;
        var withModels = false;

        if (mapLighting != null)
        {
            var exposure = mapLighting.Exposure * RenderSettings.Viewport.Viewport_Map_Lighting_Exposure_Scale;
            mapExposure = exposure;
            var sun = mapLighting.Sun;

            // For the shadows and fog below; the shaders' sun is in the lighting sets, see FoldLighting
            mapLightDirection = new Vector4(sun.Direction, 0.0f);
            mapSunColor = new Vector4(sun.Diffuse.X, sun.Diffuse.Y, sun.Diffuse.Z, sun.Diffuse.W * exposure);
            irradianceExposure = RenderSettings.Viewport.Viewport_GI_Intensity * exposure;

            mapEnvMapScale = new Vector4(new Vector3(mapLighting.EnvMapScale.X, mapLighting.EnvMapScale.Y, mapLighting.EnvMapScale.Z) * mapLighting.EnvMapScale.W, 1.0f);
            mapEnvMapSaturate = mapLighting.EnvMapSaturate;

            // DS3 and Bloodborne's probe grids are the whole ambient where they are; their shaders have no hemisphere
            var hemiInsideVolumes = RenderSettings.Viewport.Viewport_Map_Lighting_Hemi_Inside_Volumes && !GparamProfile.Current.HasLightProbes;
            mapLightingFlags = 1u | (hemiInsideVolumes ? 2u : 0u);

            // Characters take the model set: its own sun, the fill lights, and its hemisphere
            withModels = mapLighting.Models != null && RenderSettings.Viewport.Viewport_Map_Lighting_Model_Lights;

            if (withModels)
            {
                // Light1 can turn with the camera, by the camera's yaw on the GPARAM angles' scale
                if (Matrix4x4.Invert(view, out var cameraWorld))
                {
                    var forward = Vector3.TransformNormal(-Vector3.UnitZ, cameraWorld);
                    cameraYaw = MathF.Atan2(forward.X, forward.Z);
                }

                mapLightingFlags |= 4u;
            }
        }

        // The cascades follow the sun the shaders light with, and the GPARAM's Shadows group
        var sunDirection = mapLighting != null ? mapLightDirection : ViewportSunDirection;
        var sunIntensity = mapLighting != null ? mapSunColor.W : ViewportSunColor.W;
        var castShadows = RenderSettings.Viewport.Viewport_Shadows && sunIntensity > 0.0f && fullLighting;

        // Demon's Souls casts its shadows along a light of their own (ShadowBank), not the sun
        var shadowTravel = mapLighting?.Shadow.LightAngle is { } shadowAngle
            ? GparamLighting.AngleToDirection(shadowAngle)
            : new Vector3(sunDirection.X, sunDirection.Y, sunDirection.Z);

        Shadows?.Update(castShadows, view, proj, shadowTravel, mapLighting?.Shadow ?? DefaultShadow,
            orthographic ? FocusDepth : null);

        // Both fogs grow with distance from the eye, which an orthographic view doesn't have, so it goes without
        var fogLighting = orthographic ? null : mapLighting;
        Fog.Prepare(view, renderProj, fogLighting, new Vector3(sunDirection.X, sunDirection.Y, sunDirection.Z));
        DistanceFog.Prepare(fogLighting);

        // For the transparent draws, which come after the fog's own pass this frame
        var fogVolume = RenderSettings.Viewport.Viewport_Post_Fog_Transparents ? Fog.VolumeTextureIndex : 0;
        var fog = Fog.Parameters;
        var fogTargetSize = new Vector2(Target.Width, Target.Height);

        // Wet surfaces, from the chosen weather's Wet values
        var wet = mapLighting?.PostEffects.Wet;
        var wetness = PostEffects && RenderSettings.Viewport.Viewport_Post_Wet && wet != null
            ? Math.Clamp(wet.Wetness, 0.0f, 1.0f)
            : 0.0f;
        var wetAlbedo = wet != null
            ? new Vector4(wet.OverrideAlbedo.X, wet.OverrideAlbedo.Y, wet.OverrideAlbedo.Z, Math.Clamp(wet.AlbedoRate, 0.0f, 1.0f) * wetness)
            : Vector4.Zero;
        var wetShininess = wet != null
            ? new Vector4(wet.OverrideShininess, Math.Clamp(wet.ShininessRate, 0.0f, 1.0f) * wetness, 0.0f, 0.0f)
            : Vector4.Zero;

        // The map of what the rain reaches, drawn again only when the camera has moved far or the casters changed
        var wetting = wetAlbedo.W > 0.0f || wetShininess.Y > 0.0f;
        var rainMask = wetting && RenderSettings.Viewport.Viewport_Post_Wet_Rain_Mask;
        Rain?.Update(rainMask, eye,
            rainMask ? Scene.OpaqueRenderables.ShadowCasterSignature(Scene.DrawFilter, Scene.DisplayGroup) : 0);
        SnapDepth?.Update();

        var rainTexture = Rain?.TextureIndex ?? 0;
        var rainMatrix = Rain?.Lookup ?? Matrix4x4.Identity;

        var shadowParams = Shadows?.Parameters ?? default;
        var shadowCount = (uint)(Shadows?.ActiveCount ?? 0);
        var shadowTexture = Shadows?.TextureIndex ?? 0;
        var shadowMapSize = Shadows?.MapSize ?? 0.0f;

        SceneRenderer.AddBackgroundUploadTask((d, cl) =>
        {
            SceneParams.Projection = renderProj;
            UnjitteredProjection = proj;
            SceneParams.View = view;
            SceneParams.EyePosition = new Vector4(eye, 0.0f);
            SceneParams.EnvMap = EnvMapTexture;
            SceneParams.CursorPosition[0] = cursorx - targetx;
            SceneParams.CursorPosition[1] = cursory - targety;

            SceneParams.SimpleFlver_Brightness = RenderSettings.Viewport.Viewport_Flat_Model_Brightness;
            SceneParams.SimpleFlver_Saturation = RenderSettings.Viewport.Viewport_Flat_Model_Saturation;
            SceneParams.SelectionColor = selectionColor;
            SceneParams.OutlineColor = outlineColor;
            SceneParams.EnableDithering = enableDithering;
            SceneParams.EnableTinting = enableTinting;
            SceneParams.DitherOpacity = RenderSettings.Viewport.Viewport_Selection_Dither_Opacity;
            SceneParams.MaterialTime = materialTime;
            SceneParams.WindPeriod = MaterialClock.WindPeriod;
            SceneParams.MaterialFeatures = (uint)MaterialClock.Features;
            SceneParams.SceneDepthTexture = sceneDepth;
            SceneParams.Wind = wind;
            SceneParams.CollisionOpacity = collisionOpacity;
            SceneParams.NavVolumeSliceHeight = navVolumeSliceHeight;
            SceneParams.NavVolumeSliceFlags = navVolumeSliceFlags;

            // Read here, on the upload, so the count only covers entries whose data is already on the GPU
            SceneParams.IrradianceVolumeStart = volumeTable.Start;
            SceneParams.IrradianceVolumeCount = useIrradianceVolumes ? volumeTable.Count : 0;
            SceneParams.IrradianceVolumeExposure = irradianceExposure;
            SceneParams.IrradianceVolumeFlags = irradianceFlags;

            // As with the volumes, read here so the count only covers lights already on the GPU
            SceneParams.MapLightStart = SceneRenderer.MapLights.Start;
            SceneParams.MapLightCount = UseMapLights && gameMode ? SceneRenderer.MapLights.Count : 0;
            SceneParams.LightmapStart = SceneRenderer.Lightmaps?.Start ?? 0;
            SceneParams.LightingDebugView = MaterialOracleCapture.Active
                ? MaterialOracleCapture.LightingView
                : gameMode
                    ? (uint)Math.Clamp(RenderSettings.Viewport.Viewport_Lighting_Debug_View, 0, 3)
                    : RenderMode.FullbrightView;

            SceneParams.LightCount = (uint)lights.Count;
            fixed (float* destination = SceneParams.Lights)
            {
                var gpuLights = (SceneLightData*)destination;
                for (var i = 0; i < lights.Count; i++)
                {
                    gpuLights[i] = lights[i];
                }
            }

            SceneParams.MapLightingFlags = mapLightingFlags;

            SceneParams.EnvMapScale = mapEnvMapScale;
            SceneParams.EnvMapSaturate = mapEnvMapSaturate;

            // The view's own lighting, entry 0 of the lighting sets: the map's GPARAM lighting where it lights the
            // scene, otherwise the viewport's sun
            SceneLighting = mapLighting != null
                ? FoldLighting(mapLighting, mapExposure, cameraYaw, withModels)
                : ViewportLighting();

            // The per-part sets after it (Demon's Souls' parts lit by their own LightIDs), folded the same way at the
            // scene's exposure, so a part lit by its row looks as the whole scene would lit by that row
            var partSets = mapLighting != null ? SceneRenderer.MapLightSets : null;
            PartLightingCount = Math.Min(partSets?.Count ?? 0, SceneLightingData.MaxEntries - 1);
            for (var i = 0; i < PartLightingCount; i++)
                PartLighting[i] = FoldLighting(partSets[i], mapExposure, cameraYaw, withModels);

            SceneParams.ShadowMatrix0 = shadowParams.Matrix0;
            SceneParams.ShadowMatrix1 = shadowParams.Matrix1;
            SceneParams.ShadowMatrix2 = shadowParams.Matrix2;
            SceneParams.ShadowMatrix3 = shadowParams.Matrix3;
            SceneParams.ShadowSplits = shadowParams.Splits;
            SceneParams.ShadowTexelSizes = shadowParams.TexelSizes;
            SceneParams.ShadowDepthScales = shadowParams.DepthScales;
            SceneParams.ShadowTexture = shadowTexture;
            SceneParams.ShadowCascadeCount = shadowTexture != 0 ? shadowCount : 0;
            SceneParams.ShadowFadeStart = shadowParams.FadeStart;
            SceneParams.ShadowFadeEnd = shadowParams.FadeEnd;
            SceneParams.ShadowDepthBias = shadowParams.DepthBias;
            SceneParams.ShadowSlopeBias = shadowParams.SlopeBias;
            SceneParams.ShadowCascadeFade = shadowParams.CascadeFade;
            // The viewport's strength, times the map's shadow density where it gives one (ShadowBank densityRatio)
            SceneParams.ShadowStrength = shadowStrength * Math.Clamp(mapLighting?.Shadow.Density ?? 1.0f, 0.0f, 1.0f);
            SceneParams.ShadowMapSize = shadowMapSize;

            SceneParams.WetAlbedo = wetAlbedo;
            SceneParams.WetShininess = wetShininess;

            SceneParams.RainMatrix = rainMatrix;
            SceneParams.RainTexture = rainTexture;
            SceneParams.RainMapSize = RainOcclusion.Resolution;
            SceneParams.RainTexelSize = RainOcclusion.TexelSize;
            SceneParams.RainDepthScale = RainOcclusion.DepthScale;

            // An orthographic camera sits in the middle of what it draws, so a clip round it would cut a hole there
            SceneParams.CameraClip = new Vector4(
                RenderSettings.Viewport.Viewport_Camera_Clip_Enabled && !orthographic ? RenderSettings.Viewport.Viewport_Camera_Clip_Radius : 0.0f,
                0.0f, 0.0f, 0.0f);

            // Read by the _wire shader variants alone, which only draw while the wireframe view is on
            SceneParams.WireframeColor = new Vector4(RenderSettings.Viewport.Viewport_Wireframe_Line_Color,
                Math.Clamp(RenderSettings.Viewport.Viewport_Wireframe_Line_Opacity, 0.0f, 1.0f));
            SceneParams.WireframeParams = new Vector4(Math.Clamp(RenderSettings.Viewport.Viewport_Wireframe_Line_Width, 0.5f, 8.0f),
                RenderSettings.Viewport.Viewport_Wireframe_Only ? 1.0f : 0.0f, 0.0f, 0.0f);

            SceneParams.FogVolumeTexture = fogVolume;
            SceneParams.FogNear = fog.DepthRange.X;
            SceneParams.FogLogRatio = fog.DepthRange.Z;
            SceneParams.FogSlices = fog.Volume.Z;
            // The end is only past the far depth with EnableAnalyticalFog, as the fog's own pass reads it
            SceneParams.FogRange = new Vector4(fog.DepthRange.Y, fog.Flags.Y > 0.5f ? fog.DepthRange.W : 0.0f,
                fogTargetSize.X, fogTargetSize.Y);
            SceneParams.FogDensity = fog.Density;
            SceneParams.FogExtinction = fog.Extinction;
            SceneParams.FogSky = fog.Sky;
            SceneParams.FogDirect = fog.Direct;
            SceneParams.FogOpposite = fog.Opposite;
            SceneParams.FogSun = fog.Sun;

            // Once the tables' counts above are set: the grid lists their entries
            LightClusters.Prepare(ref SceneParams, orthographic);

            var uploaded = SceneParams;

            cl.UpdateBuffer(SceneParamBuffer, 0, ref uploaded, (uint)sizeof(SceneParam));

            // Entry 0, then the per-part sets in use. Entries past them keep old values, which no instance names.
            var lighting = SceneLighting;
            cl.UpdateBuffer(SceneLightingBuffer, 0, ref lighting, (uint)SceneLightingData.Size);

            if (PartLightingCount > 0)
            {
                cl.UpdateBuffer(SceneLightingBuffer, (uint)SceneLightingData.Size, ref PartLighting[0],
                    (uint)(SceneLightingData.Size * PartLightingCount));
            }
            Shadows?.Upload(cl, uploaded);
            Rain?.Upload(cl, uploaded);
            SnapDepth?.Upload(cl, uploaded);

            var overlay = uploaded;
            overlay.Projection = proj;
            overlay.CursorPosition[0] = cursorx;
            overlay.CursorPosition[1] = cursory;
            cl.UpdateBuffer(OverlayParamBuffer, 0, ref overlay, (uint)sizeof(SceneParam));
        });
    }

    /// <summary>
    ///     A GPARAM directional light as the shaders read it, at the exposure. A light that is off gets an intensity
    ///     of 0; one that follows the camera turns by <paramref name="cameraYaw" />.
    /// </summary>
    private static MapDirectionalLightData ToGpu(GparamDirectionalLight light, float exposure, float cameraYaw)
    {
        var intensity = light.Enabled ? exposure : 0.0f;
        var angle = light.FollowCamera ? new Vector2(light.Angle.X, light.Angle.Y + cameraYaw) : light.Angle;

        return new MapDirectionalLightData
        {
            Direction = new Vector4(GparamLighting.AngleToDirection(angle), 0.0f),
            Color = new Vector4(light.Diffuse.X, light.Diffuse.Y, light.Diffuse.Z, light.Diffuse.W * intensity),
            SpecColor = new Vector4(light.Specular.X, light.Specular.Y, light.Specular.Z, light.Specular.W * intensity)
        };
    }

    /// <summary>
    ///     A lighting set from GPARAM lighting at <paramref name="exposure" />, as the shaders read it: colours with
    ///     intensity × exposure in a, hemispheres pre-multiplied. With <paramref name="withModels" />, the model set's
    ///     lights too (the lighting's own when it has none), Light1 turned by <paramref name="cameraYaw" /> where it
    ///     follows the camera. Also its env cubemaps (Demon's Souls).
    /// </summary>
    private static SceneLightingData FoldLighting(GparamLighting lighting, float exposure, float cameraYaw, bool withModels)
    {
        var sun = lighting.Sun;
        var data = new SceneLightingData
        {
            Sun = new MapDirectionalLightData
            {
                Direction = new Vector4(sun.Direction, 0.0f),
                Color = new Vector4(sun.Diffuse.X, sun.Diffuse.Y, sun.Diffuse.Z, sun.Diffuse.W * exposure),
                SpecColor = new Vector4(sun.Specular.X, sun.Specular.Y, sun.Specular.Z, sun.Specular.W * exposure)
            },
            HemiUp = FoldHemi(lighting.HemiUp, exposure),
            HemiDown = FoldHemi(lighting.HemiDown, exposure)
        };

        if (withModels)
        {
            var models = lighting.Models ?? lighting;
            data.ModelLight0 = ToGpu(models.Sun, exposure, cameraYaw);
            data.ModelLight1 = ToGpu(models.Light1, exposure, cameraYaw);
            data.ModelLight2 = ToGpu(models.LocalLight1, exposure, cameraYaw);
            data.ModelLight3 = ToGpu(models.LocalLight2, exposure, cameraYaw);
            data.ModelHemiUp = FoldHemi(models.HemiUp, exposure);
            data.ModelHemiDown = FoldHemi(models.HemiDown, exposure);
        }

        data.SetEnv(lighting.Env, exposure);
        return data;
    }

    /// <summary>A hemisphere colour as the shader takes it: rgb × intensity × exposure</summary>
    private static Vector4 FoldHemi(Vector4 color, float exposure)
    {
        return new Vector4(new Vector3(color.X, color.Y, color.Z) * color.W * exposure, 1.0f);
    }

    /// <summary>The view lit by the viewport's own sun alone, without the map's hemisphere or model lights</summary>
    private SceneLightingData ViewportLighting()
    {
        var lighting = new SceneLightingData
        {
            Sun = new MapDirectionalLightData
            {
                Direction = ViewportSunDirection, Color = ViewportSunColor, SpecColor = ViewportSunColor
            }
        };
        lighting.SetEnv(null, 0.0f);
        return lighting;
    }

    /// <param name="sceneParams">The scene parameters to draw with, or null for this pipeline's own</param>
    public void BindResources(CommandList cl, ResourceSet sceneParams = null)
    {
        cl.SetGraphicsResourceSet(0, sceneParams ?? SceneParamResourceSet);
        cl.SetGraphicsResourceSet(6, PickingResultResourceSet);
    }

    public void RenderScene(BoundingFrustum frustum)
    {
        Scene.Render(_renderQueue, _overlayQueue, frustum, this);
        Shadows?.Submit(Scene.OpaqueRenderables, Scene.DrawFilter, Scene.DisplayGroup);
        Rain?.Submit(Scene.OpaqueRenderables, Scene.DrawFilter, Scene.DisplayGroup);
        SnapDepth?.Submit(Scene.OpaqueRenderables, Scene.DrawFilter, Scene.DisplayGroup);
    }

    /// <summary>
    /// Triggered by mouse click: pick out entities from viewport
    /// </summary>
    public unsafe void CreateAsyncPickingRequest(bool selectPrimitives = false)
    {
        if (_pickingEnabled)
        {
            return;
        }

        _pickingEnabled = true;

        if (selectPrimitives)
        {
            Scene.SendPrimitivePickingRequest(_overlayQueue);
        }
        else
        {
            Scene.SendGPUPickingRequest(_renderQueue, _overlayQueue);
        }

        SceneRenderer.AddAsyncReadback(PickingResultReadbackBuffer, PickingResultsBuffer, d =>
        {
            MappedResourceView<PickingResult> result = d.Map<PickingResult>(PickingResultReadbackBuffer, MapMode.Read);

            var results = new Span<PickingResult>(result.MappedResource.Data.ToPointer(), 1);

            _pickingEntity = results[0].entityID != ulong.MaxValue ? (int)results[0].entityID : -1;

            // The nearest picked surface's window depth (reverse depth, so 0 is nothing hit)
            PickingDepth = BitConverter.UInt32BitsToSingle(results[0].depth);

            PickingResultsReady = true;
            _pickingEnabled = false;

            SceneRenderer.AddBackgroundUploadTask((d, cl) =>
            {
                cl.UpdateBuffer(PickingResultsBuffer, 0, ref PickingResult, (uint)sizeof(PickingResult));
            });
        });
    }

    public ISelectable GetSelection()
    {
        if (!PickingResultsReady)
        {
            throw new Exception(LOC.Get("REND_Picking_Results_Not_Ready"));
        }

        PickingResultsReady = false;

        if (_pickingEntity == -1)
        {
            return null;
        }

        var renderableSystemIndex = (uint)_pickingEntity >> 30;
        WeakReference<ISelectable> sel;
        if (renderableSystemIndex == 0)
        {
            // TODO: Logging?
            if ((_pickingEntity & 0x3FFFFFFF) >= Scene.OpaqueRenderables.cSelectables.Length)
            {
                return null;
            }

            sel = Scene.OpaqueRenderables.cSelectables[_pickingEntity & 0x3FFFFFFF];
        }
        else
        {
            if ((_pickingEntity & 0x3FFFFFFF) >= Scene.OverlayRenderables.cSelectables.Length)
            {
                return null;
            }

            sel = Scene.OverlayRenderables.cSelectables[_pickingEntity & 0x3FFFFFFF];
        }

        ISelectable selected;
        if (sel != null && sel.TryGetTarget(out selected))
        {
            return selected;
        }

        return null;
    }
}
