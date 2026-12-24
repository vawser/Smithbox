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

    [FieldOffset(0x388)]
    public StageRend_388* Unk_388;

    [FieldOffset(0x390)]
    public ulong Unk_390;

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

    [FieldOffset(0x660)]
    public byte Unk_660;

    [FieldOffset(0x664)]
    public float Unk_664;

    [FieldOffset(0x668)]
    public byte Unk_668;

    [FieldOffset(0x669)]
    public byte Unk_669;

    /// <summary>Draw settings used instead of the normal ones for one frame.</summary>
    [FieldOffset(0x670)]
    [Source("setter used by two other renderers; cleared after use")]
    public CSFD4SceneDrawParam* SceneDrawParamOverride;

    /// <summary>Draw settings that win over every other for one frame.</summary>
    [FieldOffset(0x678)]
    [Source("taken before the other override; cleared after use")]
    public CSFD4SceneDrawParam* SceneDrawParamOverride2;

    [FieldOffset(0x680)]
    public byte Unk_680;

    [FieldOffset(0x6A4)]
    public Vector4 Unk_6A4;

    [FieldOffset(0x6B8)]
    public byte Unk_6B8;

    [FieldOffset(0x6C0)]
    public Vector4 Unk_6C0;

    [FieldOffset(0x6D0)]
    public uint Unk_6D0;

    [FieldOffset(0x6E0)]
    public byte Unk_6E0;

    [FieldOffset(0x6E3)]
    public byte Unk_6E3;

    [FieldOffset(0x6E5)]
    public byte Unk_6E5;

    [FieldOffset(0x6E8)]
    public StageRend_6E8* Unk_6E8;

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
    public byte Unk_6F3;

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
    public float Unk_70C;

    [FieldOffset(0x710)]
    public float Unk_710;

    /// <summary>Cuts the texture distance when memory runs short: 1, 0.5, 0.25, 0.1 or 0.</summary>
    [FieldOffset(0x714)]
    [Source("result of the memory load balancer, 1 without it; one factor of TextureLodDistanceRate")]
    public float MemoryLoadRate;

    [FieldOffset(0x718)]
    public byte Unk_718;

    [FieldOffset(0x720)]
    public StageRend_720* Unk_720;

    [FieldOffset(0x728)]
    public StageRend_728* Unk_728;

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

    [FieldOffset(0x748)]
    public float Unk_748;

    [FieldOffset(0x74C)]
    public float Unk_74C;

    [FieldOffset(0x750)]
    public float Unk_750;

    [FieldOffset(0x754)]
    public float Unk_754;

    [FieldOffset(0x758)]
    public float Unk_758;

    [FieldOffset(0x75C)]
    public float Unk_75C;

    [FieldOffset(0x760)]
    public float Unk_760;

    [FieldOffset(0x764)]
    public float Unk_764;

    [FieldOffset(0x768)]
    public float Unk_768;

    [FieldOffset(0x76C)]
    public float Unk_76C;

    [FieldOffset(0x770)]
    public float Unk_770;

    [FieldOffset(0x778)]
    [Source("copied to the camera's orthographic width and height")]
    public Vector2 OrthographicSize;

    [FieldOffset(0x780)]
    [Source("switches the camera to orthographic for one frame, then cleared")]
    public bool UseOrthographic;

    [FieldOffset(0x781)]
    public byte Unk_781;

    [FieldOffset(0x784)]
    public float Unk_784;

    [FieldOffset(0x788)]
    public byte Unk_788;

    [FieldOffset(0x78C)]
    public ulong Unk_78C;

    [FieldOffset(0x794)]
    public float Unk_794;
}
