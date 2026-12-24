using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGraphicsImp</summary>
[GameClass("CS::CSGraphicsImp", Vtable = 0x2B6A638, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSGraphicsImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSGxResourceRepository* GxResourceRepository;

    [FieldOffset(0x10)]
    public CSGxResourceRepository_forPostProcess* GxResourceRepository_forPostProcess;

    [FieldOffset(0x18)]
    public CSGxResourceRepository_forDecal* GxResourceRepository_forDecal;

    [FieldOffset(0x20)]
    public CSGxResourceRepository_forEnvmap* GxResourceRepository_forEnvmap;

    [FieldOffset(0x28)]
    public CSGxResourceRepository_forLightmap* GxResourceRepository_forLightmap;

    [FieldOffset(0x30)]
    public CSGxResourceRepository_forGparam* GxResourceRepository_forGparam;

    [FieldOffset(0x38)]
    public CSGxResourceRepository_forGui* GxResourceRepository_forGui;

    /// <summary>Points to a CS::CSGxShaderBundlerRepository</summary>
    [FieldOffset(0x40)]
    public nint GxShaderBundlerRepository;

    /// <summary>Points to a CS::CSGxShaderBundlerDebugRepository</summary>
    [FieldOffset(0x48)]
    public nint GxShaderBundlerDebugRepository;

    [FieldOffset(0x50)]
    public CSFlverResourceFactory* FlverResourceFactory;

    [FieldOffset(0x58)]
    public CSFlverDrawSystem* FlverDrawSystem;

    [FieldOffset(0x60)]
    public CSPostProcessManager* PostProcessManager;

    [FieldOffset(0x68)]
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

    [FieldOffset(0xD7)]
    public byte Unk_D7;

    [FieldOffset(0xD8)]
    [Source("set after drawing and cleared once the picture is shown")]
    public bool PresentPending;

    /// <summary>Screen refreshes to wait for.</summary>
    [FieldOffset(0xDC)]
    [Source("copied from the flipper and given to the device before showing the picture")]
    public int PresentInterval;

    [FieldOffset(0xE1)]
    public byte Unk_E1;

    [FieldOffset(0xE8)]
    [Source("copied to the load balancer's own switch")]
    public bool IsLoadBalancerEnabled;

    /// <summary>Keeps the picture still for one frame.</summary>
    [FieldOffset(0xEB)]
    [Source("set when a queued screen capture starts; the next frame time is 0, then this is cleared")]
    public bool UseZeroFrameTime;

    [FieldOffset(0x128)]
    public ulong Unk_128;
}
