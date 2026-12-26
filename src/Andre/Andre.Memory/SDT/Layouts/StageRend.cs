using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::StageRend</summary>
[GameClass("NS_SPRJ::StageRend", Vtable = 0x2B8C028, Size = 0x610)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x610)]
public unsafe struct StageRend
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>List of the scenes that are drawn.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 1079790 stores its argument and adds the scene to it with 1F8370; 107A3E0 takes the scene out")]
    public RendMan_8* SceneList;

    /// <summary>Length of the last frame in seconds.</summary>
    [FieldOffset(0x20)]
    [Source("107B640 copies it from the time passed to the update")]
    public float FrameTime;

    /// <summary>Camera wrapper the scene is drawn with.</summary>
    [FieldOffset(0x28)]
    [Source("1079790, checked under the name m_sgCamera; 107B640 builds it from Camera")]
    public GXSgCamera* ViewCamera;

    /// <summary>Renderer camera of the current frame.</summary>
    [FieldOffset(0x30)]
    [Source("1079790, checked under the name m_gxCamera; 107B640 fills it from PersCam and builds the view volume from it")]
    public GXCamera* Camera;

    /// <summary>Renderer camera of the previous frame.</summary>
    [FieldOffset(0x38)]
    [Source("1079790, checked under the name m_gxPrevCamera; 107B640 copies Camera here before it is updated")]
    public GXCamera* PreviousCamera;

    /// <summary>Game camera that the frame is drawn from.</summary>
    [FieldOffset(0x40)]
    [Source("107B640 copies it from the camera manager each frame and gives it to Havok as \"RendCam\"")]
    public SprjPersCam* PersCam;

    [FieldOffset(0x48)]
    [Source("1079790 creates it, checked under the name m_nextRendCam; nothing else that uses it was found")]
    public SprjPersCam* NextPersCam;

    [FieldOffset(0x50)]
    [Source("1079790 creates it, checked under the name m_sgWorld, and gives it to the scene")]
    public GXWorld* World;

    [FieldOffset(0x58)]
    [Source("1079790 creates it, checked under the name m_sgLayer, and adds it to World")]
    public GXSgLayerDynamicTree* DynamicTreeLayer;

    [FieldOffset(0x60)]
    [Source("1079790 takes it from the visibility test system; 107AF20 runs it with ViewVolume")]
    public GXVisbTester* VisibilityTester;

    /// <summary>What the camera can see.</summary>
    [FieldOffset(0x70)]
    [Source("1079790 constructs it with 1BB250; 107B640 rebuilds it from Camera every frame")]
    public GXViewVolume ViewVolume;

    /// <summary>Scene drawn for the game world.</summary>
    [FieldOffset(0x350)]
    [Source("1079790 gets it from the scene factory and gives it World and ViewCamera; 107BEC0 shows it as the scene")]
    public GXSgCompositeScene* Scene;

    /// <summary>Draw settings (GPARAM) of the game world.</summary>
    [FieldOffset(0x358)]
    [Source("1079790 constructs it with F7A7D0; 107B640 applies it to the scene when neither override is set")]
    public SprjFD4SceneDrawParam SceneDrawParam;

    /// <summary>Picks the level of detail of every model.</summary>
    [FieldOffset(0x560)]
    [Source("1079790 makes it with F3B4C0, source file CSLodWorld.cpp")]
    public CSLodWorld* LodWorld;

    /// <summary>The fade amount below is used this frame.</summary>
    [FieldOffset(0x568)]
    [Source("setter 107B220, called by F298A0; 107B640 uses FadeAmount only when it is set and clears it")]
    public bool HasFadeRequest;

    /// <summary>How far the picture is faded this frame, at most 1.</summary>
    [FieldOffset(0x56C)]
    [Source("setter 107B220 stores it; 107B640 limits it to 1 and stores it as ToneBlend of the scene context")]
    public float FadeAmount;

    /// <summary>Draw settings used instead of the normal ones for one frame.</summary>
    [FieldOffset(0x570)]
    [Source("setter 107AA50; 107B640 uses it instead of SceneDrawParam and clears it")]
    public SprjFD4SceneDrawParam* SceneDrawParamOverride;

    /// <summary>Draw settings that win over every other for one frame, used by cutscenes.</summary>
    [FieldOffset(0x578)]
    [Source("setter 107AA60, called by the cutscene code A76CC0; 107B640 takes it before the other override and clears it")]
    public SprjFD4SceneDrawParam* SceneDrawParamOverride2;

    /// <summary>The lens simulation GPARAM values go back to the default for the next frame.</summary>
    [FieldOffset(0x580)]
    [Source("setter 107B230, called by the free camera 83B150; when it is set 107B640 puts the GPARAM pair with index 12 back to id 0, time id -1 and weight 0 and clears it; the lens simulation 2D7BB0 reads that pair")]
    public bool ResetsLensSimulation;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (Packed128_Float32); points to an object: reads its +10 (Packed128_Float32); returned by 107B150.</summary>
    [FieldOffset(0x588)]
    public Vector4 Unk_588;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x598)]
    public Vector4 Unk_598;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (Packed128_Float32); returned by 107B140; copied to another object.</summary>
    [FieldOffset(0x5A8)]
    public Vector4 Unk_5A8;

    [FieldOffset(0x5BC)]
    [Source("1079790 stores the result of 96F9B0, the property \"Game.CpuGpuLightMode\"")]
    public int LightMode;

    [FieldOffset(0x5C1)]
    [Source("107AF20 then puts TestShadowDirection into the scene's shadow settings and redraws the kept shadows")]
    public bool HasTestShadowDirection;

    /// <summary>Frames until the kept shadow map of each cascade is drawn again; 0 when none is due.</summary>
    [FieldOffset(0x5C2)]
    [Source("107B640 counts each down and redraws the kept shadow map of that cascade when it reaches 0; 107B240 sets them")]
    public fixed byte ShadowCacheDelays[4];

    /// <summary>The kept shadow maps are redrawn when it suits, not at once.</summary>
    [FieldOffset(0x5C6)]
    [Source("107B640 passes it on when it redraws the kept shadow maps and sets it to 1 again; 107B240 can clear it")]
    public bool DefersShadowCache;

    [FieldOffset(0x5D0)]
    [Source("107AF20 copies it into the scene's shadow settings when HasTestShadowDirection is set")]
    public Vector4 TestShadowDirection;

    /// <summary>Creates and tracks decals.</summary>
    [FieldOffset(0x5E0)]
    [Source("constructor 1079790 makes it with F0B650")]
    public CSDecalManager* DecalManager;

    /// <summary>Test card with colour patches that can be shown in the world.</summary>
    [FieldOffset(0x5E8)]
    [Source("1079790 creates it; 107B390 gives it the matrix to stand at")]
    public CSColorChecker* ColorChecker;

    /// <summary>Models may load their high resolution textures.</summary>
    [FieldOffset(0x5F0)]
    [Source("107BEC0; label \"HiResTexture\"; A6BE60 clears it and A70020 sets it during a map load")]
    public bool HighTexturesEnabled;

    /// <summary>Same switch for cutscenes. All three must be on.</summary>
    [FieldOffset(0x5F1)]
    [Source("107BEC0; label \"HiResTexture(forRemo)\"; A774B0 sets it")]
    public bool HighTexturesEnabledByCutscene;

    /// <summary>Same switch for the debug menu.</summary>
    [FieldOffset(0x5F2)]
    [Source("107BEC0; label \"HiResTexture(forDebug)\"; 1079790 reads it from the property \"Draw.HiResTexEnable\"")]
    public bool HighTexturesEnabledByDebug;

    /// <summary>Environment maps of the loaded map blocks.</summary>
    [FieldOffset(0x5F8)]
    [Source("F1F030, source file CSEnvMapManager.cpp, adds a map block to it; 107BEC0 lists it under the environment maps")]
    public CSEnvMapManager* EnvMapManager;

    /// <summary>Places and draws the grass of the map.</summary>
    [FieldOffset(0x600)]
    [Source("1079790 creates it; 107BEC0 lists it as \"Grass\"; 107B640 updates it with ViewVolume every frame")]
    public nint GrassManager;

    /// <summary>Things hidden behind others may be left out this frame.</summary>
    [FieldOffset(0x608)]
    [Source("107AF20 copies it into the visibility tester and sets it to 1 again; the cutscene code A76CC0 clears it")]
    public bool IsOcclusionTestAllowed;
}
