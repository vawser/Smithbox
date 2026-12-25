using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGraphicsImp</summary>
[GameClass("CS::CSGraphicsImp", Vtable = 0x2C8C848, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSGraphicsImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("class known from its vtable")]
    public CSGxResourceRepository* ResourceRepository;

    [FieldOffset(0x10)]
    [Source("class known from its vtable")]
    public CSGxResourceRepository_forPostProcess* PostProcessResourceRepository;

    [FieldOffset(0x18)]
    [Source("class known from its vtable")]
    public CSGxResourceRepository_forDecal* DecalResourceRepository;

    [FieldOffset(0x20)]
    [Source("class known from its vtable")]
    public CSGxResourceRepository_forEnvmap* EnvMapResourceRepository;

    /// <summary>Points to a CS::CSGxShaderBundlerRepository</summary>
    [FieldOffset(0x40)]
    [Source("class known from its vtable")]
    public nint ShaderBundlerRepository;

    [FieldOffset(0x50)]
    [Source("class known from its vtable")]
    public CSFlverResourceFactory* FlverResourceFactory;

    /// <summary>Draws the FLVER models.</summary>
    [FieldOffset(0x58)]
    [Source("class known from its vtable")]
    public CSFlverDrawSystem* FlverDrawSystem;

    [FieldOffset(0x60)]
    [Source("class known from its vtable")]
    public CSPostProcessManager* PostProcessManager;

    [FieldOffset(0x68)]
    [Source("class known from its vtable")]
    public CSScreenCapture* ScreenCapture;

    [FieldOffset(0x80)]
    [Source("class known from its constructor")]
    public GXVisbTestSystem* VisibilityTestSystem;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 10; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Draws trees made with SpeedTree.</summary>
    [FieldOffset(0xA0)]
    [Source("function 1FBEF30 makes the SpeedTree instance handler and vertex stream patch in it")]
    public GXSpeedTreeRenderer* SpeedTreeRenderer;

    /// <summary>The renderer is set up.</summary>
    [FieldOffset(0xB8)]
    [Source("set at the end of the setup; nothing is drawn before")]
    public bool IsReady;

    [FieldOffset(0xDC)]
    [Source("function E13490 sets 1 before RendManImp draws and 0 after it")]
    public int RenderManDrawActive;

    /// <summary>Asks for the next frame not to be drawn.</summary>
    [FieldOffset(0xE4)]
    [Source("set when the flipper asks for it; cleared once the frame is decided")]
    public bool SkipFrameRequested;

    /// <summary>Forces the next frame to be drawn.</summary>
    [FieldOffset(0xE5)]
    [Source("set when a queued screen capture starts; function C56FE0 then draws the frame even if SkipFrameRequested is set, and clears it")]
    public bool DrawFrameRequested;

    /// <summary>This frame is not drawn.</summary>
    [FieldOffset(0xE6)]
    [Source("SkipFrameRequested, or false while DrawFrameRequested is set")]
    public bool IsFrameSkipped;

    [FieldOffset(0xE8)]
    [Source("set after drawing and cleared once the picture is shown")]
    public bool PresentPending;

    /// <summary>Screen refreshes to wait for.</summary>
    [FieldOffset(0xEC)]
    [Source("copied from the flipper and given to the device before showing the picture")]
    public int PresentInterval;

    [FieldOffset(0xF1)]
    public byte Unk_F1;

    [FieldOffset(0xF8)]
    [Source("copied to the load balancer's own switch")]
    public bool IsLoadBalancerEnabled;

    /// <summary>Keeps the picture still for one frame.</summary>
    [FieldOffset(0xFB)]
    [Source("set when a queued screen capture starts; the next frame time is 0, then this is cleared")]
    public bool UseZeroFrameTime;
}
