using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSGraphicsImp</summary>
[GameClass("CS::CSGraphicsImp", Vtable = 0x3A66CB8, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CSGraphicsImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 1294DE0 makes it with 1316E50; 13940A0 gets shaders from it")]
    public CSGxResourceRepository* ResourceRepository;

    [FieldOffset(0x10)]
    [Source("constructor 1294DE0 makes it with 1317FC0; 130AEB0 hands its shader part to the post process manager")]
    public CSGxResourceRepository_forPostProcess* PostProcessResourceRepository;

    [FieldOffset(0x18)]
    [Source("constructor 1294DE0 makes it")]
    public CSGxResourceRepository_forDecal* DecalResourceRepository;

    [FieldOffset(0x20)]
    [Source("constructor 1294DE0 makes it")]
    public CSGxResourceRepository_forEnvmap* EnvMapResourceRepository;

    [FieldOffset(0x28)]
    [Source("constructor 1294DE0 makes it with 1317ED0")]
    public CSGxResourceRepository_forLightmap* LightmapResourceRepository;

    [FieldOffset(0x30)]
    [Source("constructor 1294DE0 makes it with 1317830")]
    public CSGxResourceRepository_forGparam* GparamResourceRepository;

    [FieldOffset(0x38)]
    [Source("constructor 1294DE0 makes it with 1317920")]
    public CSGxResourceRepository_forGui* GuiResourceRepository;

    /// <summary>Points to a CS::CSGxShaderBundlerRepository</summary>
    [FieldOffset(0x40)]
    [Source("constructor 1294DE0 makes it with 13181F0; 12951F0 frees it")]
    public nint ShaderBundlerRepository;

    /// <summary>Points to a CS::CSGxShaderBundlerDebugRepository</summary>
    [FieldOffset(0x48)]
    [Source("constructor 1294DE0 makes it with 13180A0")]
    public nint DebugShaderBundlerRepository;

    [FieldOffset(0x50)]
    [Source("1296C10 stores an object with the vtable of this class; 12951F0 frees it")]
    public CSFlverResourceFactory* FlverResourceFactory;

    /// <summary>Draws the FLVER models.</summary>
    [FieldOffset(0x58)]
    [Source("1296C10 stores it; its virtual C0 is called from 4BEC30; 12951F0 clears it")]
    public CSFlverDrawSystem* FlverDrawSystem;

    [FieldOffset(0x60)]
    [Source("1296C10 stores an object with the vtable of this class; 130B030 hands it out")]
    public CSPostProcessManager* PostProcessManager;

    [FieldOffset(0x68)]
    [Source("1296C10 stores an object with the vtable of this class; 12951F0 frees it")]
    public CSScreenCapture* ScreenCapture;

    [FieldOffset(0x70)]
    [Source("1296C10 makes it with 139D580 and stores it; 12951F0 frees it")]
    public CsEnvMapCapture* EnvMapCapture;

    /// <summary>Tests on the graphics card which parts of the world are hidden behind others.</summary>
    [FieldOffset(0x80)]
    [Source("1296C10 stores it; 12951F0 frees it with 23B5960, a function of GXVisbTestSystem")]
    public GXVisbTestSystem* VisibilityTestSystem;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>The renderer is set up.</summary>
    [FieldOffset(0xA8)]
    [Source("set at the end of the setup 1296C10; 1292A90 draws nothing before")]
    public bool IsReady;

    /// <summary>The graphics card can do ray tracing.</summary>
    [FieldOffset(0xA9)]
    [Source("12964B0 sets it while it sets up the device; 129BB80 loads GXRayTracing.shaderbnd only when it is set")]
    public bool HasRayTracing;

    /// <summary>vtable of an embedded CS::CSRandXorshift, whose own fields aren't traced</summary>
    [FieldOffset(0xB0)]
    public nint RandXorshift;

    /// <summary>Asks for the next frame not to be drawn.</summary>
    [FieldOffset(0xD4)]
    [Source("12963A0 sets it when the flipper asks for it and clears it once the frame is decided")]
    public bool SkipFrameRequested;

    /// <summary>Forces the next frame to be drawn.</summary>
    [FieldOffset(0xD5)]
    [Source("when it is on, 12963A0 draws the frame even if D4h asks to skip it, then clears both")]
    public bool DrawFrameRequested;

    /// <summary>This frame is not drawn.</summary>
    [FieldOffset(0xD6)]
    [Source("12963A0 copies SkipFrameRequested, or 0 while DrawFrameRequested is set; 1295D40 and 1295EF0 leave out their work when it is set")]
    public bool IsFrameSkipped;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xD7)]
    public byte Unk_D7;

    [FieldOffset(0xD8)]
    [Source("set after drawing; 1296050 shows the picture only when it is set and then clears it")]
    public bool PresentPending;

    /// <summary>Screen refreshes to wait for.</summary>
    [FieldOffset(0xDC)]
    [Source("12960B0 stores it; 1296050 gives it to the device before showing the picture")]
    public int PresentInterval;

    /// <summary>Not named yet. Seen: compared with 1; set to 0.</summary>
    [FieldOffset(0xE4)]
    public uint Unk_E4;

    [FieldOffset(0xE8)]
    [Source("on from constructor 1294DE0; 12972E0 hands it out as the load balancer's own switch")]
    public bool IsLoadBalancerEnabled;

    /// <summary>Asks for named sections in captures of the graphics card.</summary>
    [FieldOffset(0xE9)]
    [Source("constructor 1294DE0 reads the setting CS.Performance.GpuMarkerEnable into it")]
    public bool IsGpuMarkerEnabled;

    /// <summary>Named sections are marked for a profiler.</summary>
    [FieldOffset(0xEA)]
    [Source("constructor 1294DE0 reads the setting CS.Performance.CpuMarkerEnable into it; 1709A30 starts the marking with 32524A0 only when it is set")]
    public bool IsCpuMarkerEnabled;

    /// <summary>The next frame is drawn with a frame time of 0, then this is off again.</summary>
    [FieldOffset(0xEB)]
    [Source("12973A0 clears it at the start of the next frame and passes 0 as the frame time to 12974D0; 13DE610 and 13DEA40 set it for a screen capture")]
    public bool UseZeroFrameTime;

    [FieldOffset(0xF0)]
    [Source("129C540 stores function 129DD60, which loads material:/AllMaterial.matbinbnd")]
    public nint MaterialLoadFunction;
}
