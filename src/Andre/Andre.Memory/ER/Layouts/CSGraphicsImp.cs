using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGraphicsImp</summary>
[GameClass("CS::CSGraphicsImp", Vtable = 0x2B6A638, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSGraphicsImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Finds loaded textures and models by name.</summary>
    [FieldOffset(0x8)]
    [Source("B1983F creates it in the setup")]
    public CSGxResourceRepository* ResourceRepository;

    [FieldOffset(0x10)]
    [Source("B19871 creates it in the setup")]
    public CSGxResourceRepository_forPostProcess* PostProcessResourceRepository;

    [FieldOffset(0x18)]
    [Source("B198A3 creates it in the setup")]
    public CSGxResourceRepository_forDecal* DecalResourceRepository;

    [FieldOffset(0x20)]
    [Source("B198D5 creates it in the setup")]
    public CSGxResourceRepository_forEnvmap* EnvMapResourceRepository;

    [FieldOffset(0x28)]
    public CSGxResourceRepository_forLightmap* GxResourceRepository_forLightmap;

    [FieldOffset(0x30)]
    public CSGxResourceRepository_forGparam* GxResourceRepository_forGparam;

    [FieldOffset(0x38)]
    public CSGxResourceRepository_forGui* GxResourceRepository_forGui;

    /// <summary>Points to a CS::CSGxShaderBundlerRepository</summary>
    [FieldOffset(0x40)]
    [Source("B1999E creates it in the setup")]
    public nint ShaderBundlerRepository;

    /// <summary>Points to a CS::CSGxShaderBundlerDebugRepository</summary>
    [FieldOffset(0x48)]
    public nint GxShaderBundlerDebugRepository;

    [FieldOffset(0x50)]
    [Source("B1BF30 stores an object with the vtable of this class at B1C3C3; B19B50 frees it")]
    public CSFlverResourceFactory* FlverResourceFactory;

    /// <summary>Draws the FLVER models.</summary>
    [FieldOffset(0x58)]
    [Source("B1BF30 stores it at B1C130; its virtual C0 is called from 27A210; B19B50 clears it")]
    public CSFlverDrawSystem* FlverDrawSystem;

    [FieldOffset(0x60)]
    [Source("B1BF30 stores an object with the vtable of this class at B1C232; B55DD0 hands it out")]
    public CSPostProcessManager* PostProcessManager;

    [FieldOffset(0x68)]
    [Source("B1BF30 stores an object with the vtable of this class at B1C26C; B19B50 frees it")]
    public CSScreenCapture* ScreenCapture;

    [FieldOffset(0x70)]
    public CsEnvMapCapture* CsEnvMapCapture;

    /// <summary>Points to a CS::CSFD4GxSystemMessageListener</summary>
    [FieldOffset(0x78)]
    public nint CSFD4GxSystemMessageListener;

    [FieldOffset(0x80)]
    public GXVisbTestSystem* GXVisbTestSystem;

    /// <summary>Points to a GXBS::IGXWorkerThreadCallback</summary>
    [FieldOffset(0x88)]
    public nint IGXWorkerThreadCallback;

    [FieldOffset(0x90)]
    public GXShaderContainer* GXShaderContainer;

    /// <summary>Draws trees made with SpeedTree.</summary>
    [FieldOffset(0x98)]
    [Source("makes the SpeedTree instance handler and vertex stream patch")]
    public GXSpeedTreeRenderer* SpeedTreeRenderer;

    /// <summary>The renderer is set up.</summary>
    [FieldOffset(0xA8)]
    [Source("set at the end of the setup; nothing is drawn before")]
    public bool IsReady;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0xA9)]
    public byte Unk_A9;

    [FieldOffset(0xB0)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0xCC)]
    [Source("1 while RendManImp draws")]
    public int RenderManDrawActive;

    /// <summary>Asks for the next frame not to be drawn.</summary>
    [FieldOffset(0xD4)]
    [Source("set when the flipper asks for it; cleared once the frame is decided")]
    public bool SkipFrameRequested;

    /// <summary>Forces the next frame to be drawn.</summary>
    [FieldOffset(0xD5)]
    [Source("set when a queued screen capture starts; when it is on the frame is drawn even if D4h asks to skip it, then cleared")]
    public bool DrawFrameRequested;

    /// <summary>This frame is not drawn.</summary>
    [FieldOffset(0xD6)]
    [Source("SkipFrameRequested, or false while DrawFrameRequested is set")]
    public bool IsFrameSkipped;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xD7)]
    public byte Unk_D7;

    [FieldOffset(0xD8)]
    [Source("set after drawing and cleared once the picture is shown")]
    public bool PresentPending;

    /// <summary>Screen refreshes to wait for.</summary>
    [FieldOffset(0xDC)]
    [Source("copied from the flipper and given to the device before showing the picture")]
    public int PresentInterval;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xE1)]
    public byte Unk_E1;

    [FieldOffset(0xE8)]
    [Source("copied to the load balancer's own switch")]
    public bool IsLoadBalancerEnabled;

    /// <summary>Keeps the picture still for one frame.</summary>
    [FieldOffset(0xEB)]
    [Source("set when a queued screen capture starts; the next frame time is 0, then this is cleared")]
    public bool UseZeroFrameTime;

    /// <summary>Not named yet. Seen: compared with argument rdx; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;
}
