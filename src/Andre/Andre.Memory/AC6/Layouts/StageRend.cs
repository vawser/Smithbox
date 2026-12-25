using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::StageRend</summary>
[GameClass("CS::StageRend", Vtable = 0x3AE2770, Size = 0x870)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x870)]
public unsafe struct StageRend
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Camera wrapper the scene is drawn with.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 151B1E0 makes it; 151E890 builds it from Camera with a field of view of at least 43 degrees")]
    public nint ViewCamera;

    /// <summary>Renderer camera of the current frame.</summary>
    [FieldOffset(0x18)]
    [Source("function 151E890 fills it from PersCam and builds ViewVolume and ViewCamera from it")]
    public GXCamera* Camera;

    /// <summary>Renderer camera of the previous frame.</summary>
    [FieldOffset(0x20)]
    [Source("function 151E890 copies Camera here before it fills Camera anew")]
    public GXCamera* PreviousCamera;

    /// <summary>Game camera that the frame is drawn from.</summary>
    [FieldOffset(0x28)]
    [Source("function 151E890 copies the camera manager's camera here each frame and gives it to Havok as \"RendCam\"")]
    public CSPersCam* PersCam;

    /// <summary>Camera wrapper the sub window is drawn with.</summary>
    [FieldOffset(0x30)]
    [Source("function 151E890 builds it from SubWindowCamera, as ViewCamera is built from Camera")]
    public nint SubWindowViewCamera;

    /// <summary>Renderer camera of the sub window.</summary>
    [FieldOffset(0x38)]
    [Source("function 151E890 fills it from SubWindowPersCam")]
    public GXCamera* SubWindowCamera;

    /// <summary>Game camera of the sub window, the second small picture.</summary>
    [FieldOffset(0x40)]
    [Source("constructor 151B1E0 makes it with 128FB70, as PersCam; 151E890 fills SubWindowCamera from it")]
    public CSPersCam* SubWindowPersCam;

    /// <summary>Length of the last frame in seconds.</summary>
    [FieldOffset(0x50)]
    [Source("function 151E890 copies it from the frame time it is given")]
    public float FrameTime;

    [FieldOffset(0x58)]
    [Source("constructor 151B1E0 makes it with 23EECD0 and gives it to the scene")]
    public GXWorld* World;

    [FieldOffset(0x60)]
    [Source("constructor 151B1E0 makes it with 13DED50 and adds it to World")]
    public GXSgLayerDynamicTree* DynamicTreeLayer;

    [FieldOffset(0x68)]
    [Source("constructor 151B1E0 makes it with 2467E30 and adds it to World")]
    public GXSgLayerFlat* FlatLayer;

    [FieldOffset(0x70)]
    [Source("constructor 151B1E0 gets it from the visibility test system; 151D580 runs it with ViewVolume")]
    public GXVisbTester* VisibilityTester;

    /// <summary>What the camera can see.</summary>
    [FieldOffset(0x80)]
    [Source("function 151E890 rebuilds it from Camera every frame")]
    public GXViewVolume ViewVolume;

    /// <summary>Ray tracing copy of the world.</summary>
    [FieldOffset(0x3A0)]
    [Source("constructor 151B1E0 takes it from World+38; 151E890 updates it with 24441D0 (GXRtWorld.cpp)")]
    public GXRtWorld* RayTracingWorld;

    /// <summary>Load balancer mode in use (0-4).</summary>
    [FieldOffset(0x3A8)]
    [Source("function 151FD80 stores the mode it picked and applies its LoadBalancerParam row only when it changed")]
    public int LoadBalancerMode;

    /// <summary>Load balancer mode used when nothing asks for another.</summary>
    [FieldOffset(0x3AC)]
    [Source("function 151FD80 uses it when both requests are -1; 151E2D0 sets 3 or 0")]
    public int DefaultLoadBalancerMode;

    /// <summary>Load balancer mode asked for this frame, or -1.</summary>
    [FieldOffset(0x3B0)]
    [Source("function 151FD80 takes it before the other modes and sets it back to -1")]
    public int LoadBalancerModeRequest;

    /// <summary>Second choice of load balancer mode for this frame, or -1.</summary>
    [FieldOffset(0x3B4)]
    [Source("function 151FD80 takes it when LoadBalancerModeRequest is -1 and sets it back to -1")]
    public int LoadBalancerModeRequest2;

    /// <summary>List of the scenes that are drawn.</summary>
    [FieldOffset(0x3C0)]
    [Source("constructor 151B1E0 stores its argument and adds the scene to it; 151DEC0 adds and takes out the scene")]
    public RendMan_8* SceneList;

    /// <summary>Scene drawn for the game world.</summary>
    [FieldOffset(0x3C8)]
    [Source("constructor 151B1E0 gets it from the scene factory and gives it World and ViewCamera")]
    public GXSgCompositeScene* Scene;

    /// <summary>Scene drawn into the sub window; null while that is closed.</summary>
    [FieldOffset(0x3D0)]
    [Source("function 151E890 gives it the same draw settings as Scene; 151F8B0 releases it when the sub window closes")]
    public GXSgCompositeScene* SubWindowScene;

    [FieldOffset(0x3D8)]
    [Source("vtable of an embedded CS::CSFD4SceneDrawParam, whose own fields aren't traced")]
    public nint SceneDrawParam;

    [FieldOffset(0x6D8)]
    [Source("constructor 151B1E0 builds it in place and puts it into the settings the scene is made with")]
    public CSSgCullingStrategy CullingStrategy;

    /// <summary>Scene is in SceneList, so it is drawn.</summary>
    [FieldOffset(0x6E8)]
    [Source("function 151DEC0 adds Scene to SceneList when it is 0 and clears it once the scene is taken out")]
    public bool IsSceneListed;

    /// <summary>The sub window is wanted this frame.</summary>
    [FieldOffset(0x6E9)]
    [Source("setter 151DAC0; 151E890 opens the sub window when it is set, closes it when it isn't, and clears it")]
    public bool SubWindowRequested;

    /// <summary>Frames until the closing sub window is released.</summary>
    [FieldOffset(0x6EA)]
    [Source("function 151E890 sets it to 2 when the sub window starts to close and counts it down; at 0 the scene is released")]
    public byte SubWindowFramesLeft;

    /// <summary>0 closed, 1 open, 2 closing.</summary>
    [FieldOffset(0x6EB)]
    [Source("function 151E890 goes from 0 to 1 when it opens the sub window, to 2 when that closes and back to 0")]
    public byte SubWindowState;

    /// <summary>Texture the sub window is drawn into.</summary>
    [FieldOffset(0x6F0)]
    [Source("function 151D1C0 shows it in the debug window \"SubWindow\"; constructor 151B1E0 registers it as \"SYSTEX_SUBCAMERA\"")]
    public nint SubWindowTexture;

    /// <summary>Not named yet. Seen: set to the result of C68B20; passed as rdx to 1359730.</summary>
    [FieldOffset(0x6F8)]
    public ulong Unk_6F8;

    /// <summary>The fade amount below is used this frame.</summary>
    [FieldOffset(0x710)]
    [Source("setter 151DAA0; 151E890 uses FadeAmount only when it is set and clears it")]
    public bool HasFadeRequest;

    /// <summary>Strength of the fade of the picture this frame, 0 to 1.</summary>
    [FieldOffset(0x714)]
    [Source("setter 151DAA0; 151E890 limits it to 1 and writes it into the scene context at BFE0h")]
    public float FadeAmount;

    /// <summary>Draw settings used instead of the normal ones for one frame.</summary>
    [FieldOffset(0x718)]
    [Source("function 151E890 applies it in place of SceneDrawParam and clears it")]
    public CSFD4SceneDrawParam* SceneDrawParamOverride;

    /// <summary>Draw settings that win over every other for one frame.</summary>
    [FieldOffset(0x720)]
    [Source("setter 151CE80; function 151E890 takes it before the other override and clears it")]
    public CSFD4SceneDrawParam* SceneDrawParamOverride2;

    /// <summary>One of the GPARAM pairs is emptied in the next frame.</summary>
    [FieldOffset(0x728)]
    [Source("setter 151DAB0; 151E890 empties GPARAM pair 13 of the scene context when it is set and clears it")]
    public bool ResetsGparamPair13;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (Packed128_Float32); returned by 151D790; copied to another object.</summary>
    [FieldOffset(0x74C)]
    public Vector4 Unk_74C;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x760)]
    public byte Unk_760;

    /// <summary>Frames until the cached shadow map of each cascade is drawn again; 0 when nothing waits.</summary>
    [FieldOffset(0x780)]
    [Source("function 151D580 counts each down and redraws the cached shadow map of that cascade at 0; 151DC30 stores the shorter of old and new wait")]
    public fixed int ShadowCacheDelays[4];

    /// <summary>The cached shadow maps are redrawn when it suits, not at once.</summary>
    [FieldOffset(0x790)]
    [Source("function 151D580 passes it on to 231EAF0 and sets it again; 151DC30 clears it when the redraw may not wait")]
    public bool DefersShadowCache;

    /// <summary>Shadow map seen from above is kept up to date.</summary>
    [FieldOffset(0x795)]
    [Source("setter 151DD80 passes a new value on to the scene context's above shadow object")]
    public bool AboveShadowEnabled;

    /// <summary>The world was made with ray tracing.</summary>
    [FieldOffset(0x798)]
    [Source("constructor 151B1E0 sets it when it makes World with ray tracing; the switches of 151E890 need it and the graphics card's support (CSGraphicsImp+A9)")]
    public bool HasRayTracing;

    /// <summary>Ray tracing is switched on in the scene.</summary>
    [FieldOffset(0x799)]
    [Source("function 151E890 passes a change of UsesRayTracing to the scene's ray tracing (231FFD0) and stores it here")]
    public bool IsRayTracingOn;

    /// <summary>Ray tracing is wanted.</summary>
    [FieldOffset(0x79A)]
    [Source("constructor 151B1E0 sets it; 151E890 passes it on when it differs from IsRayTracingOn")]
    public bool UsesRayTracing;

    /// <summary>Creates and tracks decals.</summary>
    [FieldOffset(0x7C0)]
    [Source("constructor 151B1E0 makes it with 12BDDC0; the task 151FE40 updates it with 12C0180")]
    public CSDecalManager* DecalManager;

    /// <summary>Draws the zoom blur at high speed.</summary>
    [FieldOffset(0x7D0)]
    [Source("constructor 151B1E0 makes it with 130D9A0 and adds it to FlatLayer; 1278930 gives it the blended Zoomblur param values")]
    public nint ZoomBlur;

    [FieldOffset(0x7D8)]
    public CSEzTask EzTask;

    /// <summary>Not named yet. Seen: set to a pointer to CS::StageRend+0.</summary>
    [FieldOffset(0x7F0)]
    public StageRend* Unk_7F0;

    /// <summary>Cached shadow maps are not kept.</summary>
    [FieldOffset(0x81C)]
    [Source("function 151D580 redraws the cached shadow map of every cascade each frame while it is set")]
    public bool RedrawsShadowCacheAlways;

    /// <summary>Environment maps of the loaded map blocks.</summary>
    [FieldOffset(0x820)]
    [Source("constructor 151B1E0 makes it with 12C80B0")]
    public CSEnvMapManager* EnvMapManager;

    /// <summary>Map blocks with lights that depend on regions.</summary>
    [FieldOffset(0x828)]
    [Source("constructor 151B1E0 makes it with 12D7C00; C5C980 gives it every map block that has region lights")]
    public CSRegionLightManager* RegionLightManager;

    /// <summary>Places and draws the grass of the map.</summary>
    [FieldOffset(0x830)]
    [Source("constructor 151B1E0 makes it with 1371990, which makes two update tasks for CS::CSGrassManager")]
    public nint GrassManager;

    /// <summary>Blur of the picture behind the menu, 0 to 1.</summary>
    [FieldOffset(0x838)]
    [Source("function 17C7B80 (garage) sets 1; 1277520 adds MenuBlurAmount2, takes the larger of the sum and the menu fade, and blurs the picture by ten times that")]
    public float MenuBlurAmount;

    /// <summary>Second blur of the picture behind the menu, 0 to 1.</summary>
    [FieldOffset(0x83C)]
    [Source("function 6EE410 sets it to the square of a fade; 1277520 adds it to MenuBlurAmount")]
    public float MenuBlurAmount2;

    /// <summary>Keeps the sub window open.</summary>
    [FieldOffset(0x848)]
    [Source("function 151E890 sets SubWindowRequested every frame while it is set")]
    public bool ShowsSubWindow;

    [FieldOffset(0x849)]
    [Source("function 151D1C0 sets it when it makes the debug window \"SubWindow\"")]
    public bool SubWindowDebugOpen;

    /// <summary>Debug window that shows the sub window's picture.</summary>
    [FieldOffset(0x850)]
    [Source("function 151D1C0 makes the debug window \"SubWindow\" and stores it here")]
    public nint SubWindowDebugWindow;

    /// <summary>Picture in the debug window.</summary>
    [FieldOffset(0x858)]
    [Source("function 151D1C0 makes the item \"TextureView\" and stores it here")]
    public nint SubWindowDebugView;

    [FieldOffset(0x860)]
    [Source("constructor 151B1E0 makes it with 61F8691 and gives it GizmoCamera")]
    public GsvGizmoManager* GizmoManager;

    [FieldOffset(0x868)]
    [Source("constructor 151B1E0 makes it with 23A7090; 151E360 fills it from PersCam before it draws the gizmos")]
    public GXCamera* GizmoCamera;
}
