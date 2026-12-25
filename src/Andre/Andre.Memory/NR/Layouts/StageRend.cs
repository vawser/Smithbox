using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::StageRend</summary>
[GameClass("CS::StageRend", Vtable = 0x2CA4D60, Size = 0x7C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7C0)]
public unsafe struct StageRend
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Camera wrapper the scene is drawn with.</summary>
    [FieldOffset(0x10)]
    [Source("built from Camera, handed to the scene each frame with the widened field of view")]
    public nint ViewCamera;

    /// <summary>Renderer camera of the current frame.</summary>
    [FieldOffset(0x18)]
    [Source("filled from PersCam every frame, then used for the view volume")]
    public GXCamera* Camera;

    /// <summary>Renderer camera of the previous frame.</summary>
    [FieldOffset(0x20)]
    [Source("Camera is copied here before it is updated")]
    public GXCamera* PreviousCamera;

    /// <summary>Game camera that the frame is drawn from.</summary>
    [FieldOffset(0x28)]
    [Source("copied from the camera manager each frame; given to Havok as \"RendCam\"")]
    public CSPersCam* PersCam;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint FD4Time;

    /// <summary>Length of the last frame in seconds.</summary>
    [FieldOffset(0x38)]
    [Source("copied from the frame time passed to the update")]
    public float FrameTime;

    /// <summary>Points to a GXSR::GXWorld</summary>
    [FieldOffset(0x40)]
    [Source("GXWorld made in the constructor and given to the scene")]
    public nint World;

    [FieldOffset(0x48)]
    [Source("GXSgLayerDynamicTree added to the world")]
    public GXSgLayerDynamicTree* DynamicTreeLayer;

    [FieldOffset(0x50)]
    [Source("GXSgLayerFlat added to the world")]
    public GXSgLayerFlat* FlatLayer;

    [FieldOffset(0x58)]
    [Source("made by the visibility test system, run with the view volume")]
    public GXVisbTester* VisibilityTester;

    /// <summary>What the camera can see.</summary>
    [FieldOffset(0x60)]
    [Source("rebuilt from Camera every frame")]
    public GXViewVolume ViewVolume;

    /// <summary>Ray tracing copy of the world.</summary>
    [FieldOffset(0x380)]
    [Source("taken from the world, updated by a function with GXRtWorld::Update messages")]
    public nint RayTracingWorld;

    /// <summary>Leaves far models out of ray tracing.</summary>
    [FieldOffset(0x388)]
    [Source("function E16A20 updates it with C504B0 each frame; C503E0 uses it to say whether a model takes part in ray tracing")]
    public CSRayTracingCuller* RayTracingCuller;

    /// <summary>List of the scenes that are drawn.</summary>
    [FieldOffset(0x390)]
    [Source("constructor E14620 stores its argument; 1C8EC70 adds a scene to it and 1C8EFE0 takes one out")]
    public RendMan_8* SceneList;

    /// <summary>Scene drawn for the game world.</summary>
    [FieldOffset(0x398)]
    [Source("made by the GXSgSceneFactory; given the world and the camera")]
    public GXSgCompositeScene* Scene;

    [FieldOffset(0x3A0)]
    [Source("applied to the scene when no override is set")]
    public CSFD4SceneDrawParam SceneDrawParam;

    [FieldOffset(0x678)]
    [Source("passed in the scene's creation settings")]
    public CSSgCullingStrategy CullingStrategy;

    /// <summary>Load balancer mode in use (0-3).</summary>
    [FieldOffset(0x688)]
    [Source("selects the LoadBalancerParam row when it changes")]
    public int LoadBalancerMode;

    /// <summary>Load balancer mode used when nothing asks for another.</summary>
    [FieldOffset(0x68C)]
    [Source("used when neither request is set")]
    public int DefaultLoadBalancerMode;

    /// <summary>Load balancer mode asked for this frame, or -1.</summary>
    [FieldOffset(0x690)]
    [Source("taken first, reset to -1 each update")]
    public int LoadBalancerModeRequest;

    /// <summary>Second choice of load balancer mode for this frame, or -1.</summary>
    [FieldOffset(0x694)]
    [Source("setter E16140 stores it; function E14620 takes it when the first request is -1 and resets both")]
    public int LoadBalancerModeRequest2;

    /// <summary>The second request applies its LoadBalancerParam row again in any case.</summary>
    [FieldOffset(0x698)]
    [Source("setter E16140 stores it with LoadBalancerModeRequest2; function E14620 then applies the param row even when the mode stays the same, and clears it")]
    public bool ReloadsLoadBalancer;

    /// <summary>The fade amount below is used this frame.</summary>
    [FieldOffset(0x6B4)]
    [Source("setter E16110, called by CSFade, sets it with FadeAmount; cleared after use")]
    public bool HasFadeRequest;

    /// <summary>Strength of the fade of the picture this frame, 0 to 1.</summary>
    [FieldOffset(0x6B8)]
    [Source("setter E16110; function E16A20 passes it, at most 1, to the scene context when above 0")]
    public float FadeAmount;

    /// <summary>Asks for a frame in which no time passes.</summary>
    [FieldOffset(0x6BC)]
    [Source("setter E13BD0 sets it together with CSGraphics' UseZeroFrameTime; cleared every update")]
    public bool ZeroFrameTimeRequest;

    /// <summary>No time passes in the current frame.</summary>
    [FieldOffset(0x6BD)]
    [Source("function E16A20 copies ZeroFrameTimeRequest into it before clearing that")]
    public bool IsZeroFrameTime;

    /// <summary>Draw settings used instead of the normal ones for one frame.</summary>
    [FieldOffset(0x6C0)]
    [Source("setter used by two other renderers; cleared after use")]
    public CSFD4SceneDrawParam* SceneDrawParamOverride;

    /// <summary>Draw settings that win over every other for one frame.</summary>
    [FieldOffset(0x6C8)]
    [Source("taken before the other override; cleared after use")]
    public CSFD4SceneDrawParam* SceneDrawParamOverride2;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0x6D0)]
    public byte Unk_6D0;

    /// <summary>Not named yet. Seen: set through E161B0 to 4, by 627480; set through E161B0 to 4, by 627450; set to argument rdx.</summary>
    [FieldOffset(0x704)]
    public uint Unk_704;

    /// <summary>Not named yet. Seen: tested for 0; set to 1.</summary>
    [FieldOffset(0x708)]
    public uint Unk_708;

    /// <summary>Not named yet. Seen: tested for 0; set to 1.</summary>
    [FieldOffset(0x70C)]
    public uint Unk_70C;

    /// <summary>Not named yet. Seen: compared with 1; tested for 0; set to 1.</summary>
    [FieldOffset(0x710)]
    public uint Unk_710;

    /// <summary>Shadow map seen from above is kept up to date.</summary>
    [FieldOffset(0x719)]
    [Source("setter E16250, called by the world's weather, passes a new value on to the scene context's above shadow object at 8F40")]
    public bool AboveShadowEnabled;

    /// <summary>Creates and tracks decals.</summary>
    [FieldOffset(0x720)]
    [Source("made by constructor E14620 with C65D00")]
    public CSDecalManager* DecalManager;

    /// <summary>The distance for high resolution textures is reduced after a load.</summary>
    [FieldOffset(0x728)]
    [Source("on while TextureRampEnabled and the option beside it are both set, also after the rate has reached 1")]
    public bool IsTextureRampOn;

    [FieldOffset(0x729)]
    [Source("previous frame's value; a change makes the LOD update run for everything")]
    public bool WasTextureRampOn;

    /// <summary>False holds TextureRampRate at 0.</summary>
    [FieldOffset(0x72A)]
    [Source("set to false in STEP_BeginInit of the map load and to true again later in it")]
    public bool TextureRampEnabled;

    [FieldOffset(0x72B)]
    [Source("set once from a game option by function E14620; TextureRampRate only grows while it and TextureRampEnabled are set")]
    public bool TextureRampAllowed;

    /// <summary>Share of the normal distance within which models get their high resolution textures back after a load (0 to 1).</summary>
    [FieldOffset(0x72C)]
    [Source("grows from 0 to 1 over TextureRampTime, 0 while off; the LOD code scales the return distance of high resolution textures with it")]
    public float TextureRampRate;

    /// <summary>Seconds TextureRampRate takes from 0 to 1.</summary>
    [FieldOffset(0x730)]
    [Source("frame time is divided by it, set to 3")]
    public float TextureRampTime;

    /// <summary>Multiplies the distance at which models drop to their low resolution textures.</summary>
    [FieldOffset(0x734)]
    [Source("multiplies PartsDrawParam.tex_lv01_BorderDist plus its play distance before the camera distance is compared with it; product of three rates")]
    public float TextureLodDistanceRate;

    [FieldOffset(0x738)]
    [Source("copied from TextureLodDistanceRate before it is worked out; a difference makes the LOD update run for everything")]
    public float PreviousTextureLodDistanceRate;

    /// <summary>Multiplies the distance at which models go back to their high resolution textures.</summary>
    [FieldOffset(0x73C)]
    [Source("TextureLodDistanceRate times TextureRampRate; multiplies PartsDrawParam.tex_lv01_BorderDist minus its play distance")]
    public float TextureReturnDistanceRate;

    [FieldOffset(0x740)]
    [Source("copied from TextureReturnDistanceRate before it is worked out")]
    public float PreviousTextureReturnDistanceRate;

    [FieldOffset(0x744)]
    [Source("function E16A20 multiplies it with TextureDistanceFactor2 for the texture distance; starts at 1")]
    public float TextureDistanceFactor1;

    [FieldOffset(0x748)]
    [Source("function E16A20 multiplies it with TextureDistanceFactor1; starts at 1")]
    public float TextureDistanceFactor2;

    /// <summary>Cuts the texture distance when memory runs short: 1, 0.5, 0.25, 0.1 or 0.</summary>
    [FieldOffset(0x74C)]
    [Source("result of the memory load balancer, 1 without it; one factor of TextureLodDistanceRate")]
    public float MemoryLoadRate;

    /// <summary>Environment maps of the loaded map blocks.</summary>
    [FieldOffset(0x758)]
    [Source("made by constructor E14620 with C6D910; function 65B780 waits until its blocks are ready")]
    public CSEnvMapManager* EnvMapManager;

    /// <summary>Map blocks with lights that depend on regions.</summary>
    [FieldOffset(0x760)]
    [Source("function E16A20 calls C7A350, which updates every map block in it with the player's and the camera's position")]
    public CSRegionLightManager* RegionLightManager;

    /// <summary>Places and draws the grass of the map.</summary>
    [FieldOffset(0x768)]
    [Source("CD6D80 sets it up, its update task is made for CS::CSGrassManager; updated every frame with the view volume")]
    public GrassManager* GrassManager;

    [FieldOffset(0x770)]
    [Source("class known from its constructor")]
    public GsvGizmoManager* GizmoManager;

    [FieldOffset(0x778)]
    [Source("camera made for the gizmo manager, near plane set to 0.1")]
    public GXCamera* GizmoCamera;

    /// <summary>Slowest speed at which a character makes waves in water.</summary>
    [FieldOffset(0x780)]
    [Source("function 3E0F80 makes no waves for a character whose squared speed is below its square; starts at 1")]
    public float WaterWaveMinSpeed;

    /// <summary>Wave strength before the speed is counted.</summary>
    [FieldOffset(0x784)]
    [Source("added to the two speed terms by function 3E0F80; starts at 0")]
    public float WaterWaveBaseStrength;

    [FieldOffset(0x788)]
    [Source("lower limit of the strength in function 3E0F80; starts at 0")]
    public float WaterWaveMinStrength;

    [FieldOffset(0x78C)]
    [Source("upper limit of the strength in function 3E0F80; starts at 4")]
    public float WaterWaveMaxStrength;

    /// <summary>Wave strength per unit of vertical speed.</summary>
    [FieldOffset(0x790)]
    [Source("multiplied by the character's vertical speed in function 3E0F80; starts at 0.01")]
    public float WaterWaveVerticalRate;

    /// <summary>Wave strength per unit of horizontal speed.</summary>
    [FieldOffset(0x794)]
    [Source("multiplied by the character's horizontal speed in function 3E0F80; starts at 0.005")]
    public float WaterWaveHorizontalRate;

    [FieldOffset(0x798)]
    [Source("lower limit of capsule radius times WaterWaveRadiusRate in function 3E0F80; starts at 0.1")]
    public float WaterWaveMinRadius;

    [FieldOffset(0x79C)]
    [Source("upper limit of capsule radius times WaterWaveRadiusRate in function 3E0F80; starts at 4")]
    public float WaterWaveMaxRadius;

    /// <summary>Size of the waves for the size of the character.</summary>
    [FieldOffset(0x7A0)]
    [Source("the character's capsule radius is multiplied by it in function 3E0F80; starts at 0.5")]
    public float WaterWaveRadiusRate;

    /// <summary>Shortest way between two waves that are joined.</summary>
    [FieldOffset(0x7A4)]
    [Source("function 3E0F80 compares the way moved since LastWaterInteractionPosition with it; starts at 0.1")]
    public float WaterWaveMinMove;

    /// <summary>Longest way between two waves that are joined; a longer one counts as a warp.</summary>
    [FieldOffset(0x7A8)]
    [Source("function 3E0F80 compares the same way with it; starts at 4")]
    public float WaterWaveMaxMove;

    [FieldOffset(0x7B0)]
    [Source("copied to the camera's orthographic width and height")]
    public Vector2 OrthographicSize;

    [FieldOffset(0x7B8)]
    [Source("switches the camera to orthographic for one frame, then cleared")]
    public bool UseOrthographic;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x7B9)]
    public byte Unk_7B9;

    /// <summary>Not named yet. Seen: copied to another object; set to 1f.</summary>
    [FieldOffset(0x7BC)]
    public uint Unk_7BC;
}
