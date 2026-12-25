using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::StageRend</summary>
[GameClass("CS::StageRend", Vtable = 0x2BA4820, Size = 0x7A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7A0)]
public unsafe struct StageRend
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to a table of 4-byte steps (UInt32).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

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

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint FD4TimeTemplate_float;

    /// <summary>Length of the last frame in seconds.</summary>
    [FieldOffset(0x38)]
    [Source("copied from the frame time passed to the update")]
    public float FrameTime;

    [FieldOffset(0x40)]
    [Source("GXWorld made in the constructor and given to the scene")]
    public GXWorld* World;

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
    [Source("function CCE4C0 updates it with the camera position each frame; B13FD0 uses it to say whether a model takes part in ray tracing")]
    public CSRayTracingCuller* RayTracingCuller;

    /// <summary>List of the scenes that are drawn.</summary>
    [FieldOffset(0x390)]
    [Source("constructor CCBED0 stores its argument and adds the scene to it; CCDA90 takes the scene out")]
    public RendMan_8* SceneList;

    /// <summary>Scene drawn for the game world.</summary>
    [FieldOffset(0x398)]
    [Source("made by the GXSgSceneFactory; given the world and the camera")]
    public GXSgCompositeScene* Scene;

    [FieldOffset(0x3A0)]
    [Source("applied to the scene when no override is set")]
    public CSFD4SceneDrawParam SceneDrawParam;

    [FieldOffset(0x628)]
    [Source("passed in the scene's creation settings")]
    public CSSgCullingStrategy CullingStrategy;

    /// <summary>Load balancer mode in use (0-3).</summary>
    [FieldOffset(0x638)]
    [Source("selects the LoadBalancerParam row when it changes")]
    public int LoadBalancerMode;

    /// <summary>Load balancer mode used when nothing asks for another.</summary>
    [FieldOffset(0x63C)]
    [Source("used when neither request is set")]
    public int DefaultLoadBalancerMode;

    /// <summary>Load balancer mode asked for this frame, or -1.</summary>
    [FieldOffset(0x640)]
    [Source("taken first, reset to -1 each update")]
    public int LoadBalancerModeRequest;

    /// <summary>Second choice of load balancer mode for this frame, or -1.</summary>
    [FieldOffset(0x644)]
    [Source("taken when the first request is -1, reset each update")]
    public int LoadBalancerModeRequest2;

    /// <summary>The fade amount below is used this frame.</summary>
    [FieldOffset(0x660)]
    [Source("setter CCDB00, called by CSFade, sets it with FadeAmount; CCE4C0 clears it after use")]
    public bool HasFadeRequest;

    /// <summary>Strength of the fade of the picture this frame, 0 to 1.</summary>
    [FieldOffset(0x664)]
    [Source("function CCE4C0 passes it, at most 1, to the scene context when above 0")]
    public float FadeAmount;

    /// <summary>Asks for a frame in which no time passes.</summary>
    [FieldOffset(0x668)]
    [Source("function CCE4C0 copies it into IsZeroFrameTime and clears it")]
    public bool ZeroFrameTimeRequest;

    /// <summary>No time passes in the current frame.</summary>
    [FieldOffset(0x669)]
    [Source("function CCE4C0 copies ZeroFrameTimeRequest into it; B31A10 checks it when it updates a model")]
    public bool IsZeroFrameTime;

    /// <summary>Draw settings used instead of the normal ones for one frame.</summary>
    [FieldOffset(0x670)]
    [Source("setter used by two other renderers; cleared after use")]
    public CSFD4SceneDrawParam* SceneDrawParamOverride;

    /// <summary>Draw settings that win over every other for one frame.</summary>
    [FieldOffset(0x678)]
    [Source("taken before the other override; cleared after use")]
    public CSFD4SceneDrawParam* SceneDrawParamOverride2;

    /// <summary>The last of the 14 GPARAM pairs is emptied in the next frame.</summary>
    [FieldOffset(0x680)]
    [Source("setter CCDB10; function CCE4C0 then sets the scene's GPARAM pair 13 to no id with 1A1F000 and clears it")]
    public bool ResetsGparamPair13;

    /// <summary>Not named yet. Seen: returned by CCA500; returned by CCD900; asked for through CCD900 by CCA500.</summary>
    [FieldOffset(0x6A4)]
    public Vector4 Unk_6A4;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x6B8)]
    public byte Unk_6B8;

    /// <summary>Not named yet. Seen: passed as xmm0 to CCD270.</summary>
    [FieldOffset(0x6C0)]
    public Vector4 Unk_6C0;

    /// <summary>Frames until the cached shadow map of each cascade is drawn again; 0 when nothing waits.</summary>
    [FieldOffset(0x6D0)]
    [Source("function CCD770 counts each down and redraws the cached shadow map of that cascade when it reaches 0; CCDC20 sets them")]
    public fixed int ShadowCacheDelays[4];

    /// <summary>The cached shadow maps are redrawn when it suits, not at once.</summary>
    [FieldOffset(0x6E0)]
    [Source("function CCD770 passes it on to 1AE69A0, which only marks the cascade when it is set and else resets it at once; true again after use")]
    public bool DefersShadowCache;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x6E3)]
    public byte Unk_6E3;

    /// <summary>Shadow map seen from above is kept up to date.</summary>
    [FieldOffset(0x6E5)]
    [Source("setter CCDCD0 passes a new value on to the scene context's above shadow object at B9F0h")]
    public bool AboveShadowEnabled;

    /// <summary>Creates and tracks decals.</summary>
    [FieldOffset(0x6E8)]
    [Source("made by CCBED0 with B2B940; holds the class CS::DecalManager::ICSPreMapDecalDataEditorImpl")]
    public CSDecalManager* DecalManager;

    /// <summary>The distance for high resolution textures is reduced after a load.</summary>
    [FieldOffset(0x6F0)]
    [Source("on while TextureRampEnabled and the option beside it are both set, also after the rate has reached 1")]
    public bool IsTextureRampOn;

    [FieldOffset(0x6F1)]
    [Source("previous frame's value; a change makes the LOD update run for everything")]
    public bool WasTextureRampOn;

    /// <summary>False holds TextureRampRate at 0.</summary>
    [FieldOffset(0x6F2)]
    [Source("set to false in STEP_BeginInit of the map load and to true again later in it")]
    public bool TextureRampEnabled;

    [FieldOffset(0x6F3)]
    [Source("set once from a game option by function CCBED0; TextureRampRate only grows in CCE4C0 while it and TextureRampEnabled are set")]
    public bool TextureRampAllowed;

    /// <summary>Share of the normal distance within which models get their high resolution textures back after a load (0 to 1).</summary>
    [FieldOffset(0x6F4)]
    [Source("grows from 0 to 1 over TextureRampTime, 0 while off; the LOD code scales the return distance of high resolution textures with it")]
    public float TextureRampRate;

    /// <summary>Seconds TextureRampRate takes from 0 to 1.</summary>
    [FieldOffset(0x6F8)]
    [Source("frame time is divided by it, set to 3")]
    public float TextureRampTime;

    /// <summary>Multiplies the distance at which models drop to their low resolution textures.</summary>
    [FieldOffset(0x6FC)]
    [Source("multiplies PartsDrawParam.tex_lv01_BorderDist plus its play distance before the camera distance is compared with it; product of three rates")]
    public float TextureLodDistanceRate;

    [FieldOffset(0x700)]
    [Source("copied from TextureLodDistanceRate before it is worked out; a difference makes the LOD update run for everything")]
    public float PreviousTextureLodDistanceRate;

    /// <summary>Multiplies the distance at which models go back to their high resolution textures.</summary>
    [FieldOffset(0x704)]
    [Source("TextureLodDistanceRate times TextureRampRate; multiplies PartsDrawParam.tex_lv01_BorderDist minus its play distance")]
    public float TextureReturnDistanceRate;

    [FieldOffset(0x708)]
    [Source("copied from TextureReturnDistanceRate before it is worked out")]
    public float PreviousTextureReturnDistanceRate;

    [FieldOffset(0x70C)]
    [Source("one of the three factors function CCE4C0 multiplies into TextureLodDistanceRate; starts at 1")]
    public float TextureDistanceFactor1;

    [FieldOffset(0x710)]
    [Source("second of the three factors function CCE4C0 multiplies into TextureLodDistanceRate; starts at 1")]
    public float TextureDistanceFactor2;

    /// <summary>Cuts the texture distance when memory runs short: 1, 0.5, 0.25, 0.1 or 0.</summary>
    [FieldOffset(0x714)]
    [Source("result of the memory load balancer, 1 without it; one factor of TextureLodDistanceRate")]
    public float MemoryLoadRate;

    /// <summary>Cached shadow maps are not kept.</summary>
    [FieldOffset(0x718)]
    [Source("function CCD770 redraws the cached shadow map of every cascade each frame while it is set")]
    public bool RedrawsShadowCacheAlways;

    /// <summary>Environment maps of the loaded map blocks.</summary>
    [FieldOffset(0x720)]
    [Source("function B344C0, source file CSEnvMapManager.cpp, adds a map block to it")]
    public CSEnvMapManager* EnvMapManager;

    /// <summary>Map blocks with lights that depend on regions.</summary>
    [FieldOffset(0x728)]
    [Source("function 72EEE0 gives it every map block that has region lights")]
    public CSRegionLightManager* RegionLightManager;

    /// <summary>Places and draws the grass of the map.</summary>
    [FieldOffset(0x730)]
    [Source("function B971E0 sets it up, its two update tasks are made for CS::CSGrassManager; updated every frame with the view volume")]
    public GrassManager* GrassManager;

    [FieldOffset(0x738)]
    [Source("class known from its constructor")]
    public GsvGizmoManager* GizmoManager;

    [FieldOffset(0x740)]
    [Source("camera made for the gizmo manager, near plane set to 0.1")]
    public GXCamera* GizmoCamera;

    /// <summary>Slowest speed at which a character makes waves in water.</summary>
    [FieldOffset(0x748)]
    [Source("function 4005C0 makes no waves for a character whose squared speed is below its square; starts at 1")]
    public float WaterWaveMinSpeed;

    /// <summary>Wave strength before the speed is counted.</summary>
    [FieldOffset(0x74C)]
    [Source("added to the two speed terms by function 4005C0; starts at 0")]
    public float WaterWaveBaseStrength;

    [FieldOffset(0x750)]
    [Source("lower limit of the strength in function 4005C0; starts at 0")]
    public float WaterWaveMinStrength;

    [FieldOffset(0x754)]
    [Source("upper limit of the strength in function 4005C0; starts at 4")]
    public float WaterWaveMaxStrength;

    /// <summary>Wave strength per unit of vertical speed.</summary>
    [FieldOffset(0x758)]
    [Source("multiplied by the character's vertical speed in function 4005C0; starts at 0.01")]
    public float WaterWaveVerticalRate;

    /// <summary>Wave strength per unit of horizontal speed.</summary>
    [FieldOffset(0x75C)]
    [Source("multiplied by the character's horizontal speed in function 4005C0; starts at 0.005")]
    public float WaterWaveHorizontalRate;

    [FieldOffset(0x760)]
    [Source("lower limit of capsule radius times WaterWaveRadiusRate in function 4005C0; starts at 0.1")]
    public float WaterWaveMinRadius;

    [FieldOffset(0x764)]
    [Source("upper limit of capsule radius times WaterWaveRadiusRate in function 4005C0; starts at 4")]
    public float WaterWaveMaxRadius;

    /// <summary>Size of the waves for the size of the character.</summary>
    [FieldOffset(0x768)]
    [Source("the character's capsule radius is multiplied by it in function 4005C0; starts at 0.5")]
    public float WaterWaveRadiusRate;

    /// <summary>Shortest way between two waves that are joined.</summary>
    [FieldOffset(0x76C)]
    [Source("function 4005C0 compares the way moved with it; starts at 0.1")]
    public float WaterWaveMinMove;

    /// <summary>Longest way between two waves that are joined; a longer one counts as a warp.</summary>
    [FieldOffset(0x770)]
    [Source("function 4005C0 compares the same way with it; starts at 4")]
    public float WaterWaveMaxMove;

    [FieldOffset(0x778)]
    [Source("copied to the camera's orthographic width and height")]
    public Vector2 OrthographicSize;

    [FieldOffset(0x780)]
    [Source("switches the camera to orthographic for one frame, then cleared")]
    public bool UseOrthographic;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x781)]
    public byte Unk_781;

    /// <summary>Not named yet. Seen: copied to another object; set to 1f.</summary>
    [FieldOffset(0x784)]
    public float Unk_784;

    /// <summary>Not named yet. Seen: copied to another object; set to 1.</summary>
    [FieldOffset(0x788)]
    public byte Unk_788;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x78C)]
    public ulong Unk_78C;

    /// <summary>Not named yet. Seen: passed as xmm0 to D94BC0; copied to another object; set to 0.</summary>
    [FieldOffset(0x794)]
    public float Unk_794;
}
