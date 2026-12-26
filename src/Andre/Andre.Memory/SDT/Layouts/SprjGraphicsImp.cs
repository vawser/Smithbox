using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjGraphicsImp</summary>
[GameClass("NS_SPRJ::SprjGraphicsImp", Vtable = 0x2B5F398, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct SprjGraphicsImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Finds loaded textures and models by name.</summary>
    [FieldOffset(0x8)]
    [Source("F7FAA0 makes it, checked under the name m_gxResourceRepository")]
    public SprjGxResourceRepository* ResourceRepository;

    [FieldOffset(0x10)]
    [Source("F7FAA0 makes it, checked under the name m_gxResourceRepository_forPostProcess")]
    public SprjGxResourceRepository_forPostProcess* PostProcessResourceRepository;

    [FieldOffset(0x18)]
    [Source("F7FAA0 makes it, checked under the name m_gxResourceRepository_forDecal")]
    public SprjGxResourceRepository_forDecal* DecalResourceRepository;

    [FieldOffset(0x20)]
    [Source("F7FAA0 makes it, checked under the name m_gxResourceRepository_forEnvmap")]
    public SprjGxResourceRepository_forEnvmap* EnvMapResourceRepository;

    [FieldOffset(0x28)]
    [Source("F7FAA0 creates it, checked under the name m_gxResourceRepository_forLightmap")]
    public SprjGxResourceRepository_forLightmap* LightmapResourceRepository;

    [FieldOffset(0x30)]
    [Source("F7FAA0 creates it, checked under the name m_gxResourceRepository_forGparam")]
    public SprjGxResourceRepository_forGparam* GparamResourceRepository;

    [FieldOffset(0x38)]
    [Source("F7FAA0 creates it, checked under the name m_gxResourceRepository_forGui")]
    public SprjGxResourceRepository_forGui* GuiResourceRepository;

    /// <summary>Points to a NS_SPRJ::FdpGxShaderBundlerRepository</summary>
    [FieldOffset(0x40)]
    [Source("F7FAA0 makes it, checked under the name m_gxShaderBundleRepository")]
    public nint ShaderBundlerRepository;

    /// <summary>Points to a NS_SPRJ::FdpGxShaderBundlerDebugRepository</summary>
    [FieldOffset(0x48)]
    [Source("F7FAA0 creates it, checked under the name m_gxShaderBundleDebugRepository")]
    public nint ShaderBundlerDebugRepository;

    /// <summary>Turns loaded FLVER files into models.</summary>
    [FieldOffset(0x50)]
    [Source("F81A70 creates it; the class is known from its vtable")]
    public SprjFlverResourceFactory* FlverResourceFactory;

    /// <summary>Draws the FLVER models.</summary>
    [FieldOffset(0x58)]
    [Source("F81A70 makes it, checked under the name m_flverDrawSystem")]
    public SprjFlverDrawSystem* FlverDrawSystem;

    [FieldOffset(0x60)]
    [Source("F81A70 stores an object with the vtable of this class at F81CC4; F3D010 hands it out")]
    public SprjPostProcessManager* PostProcessManager;

    [FieldOffset(0x68)]
    [Source("F81A70 stores an object with the vtable of this class at F81D43; F80210 frees it")]
    public SprjScreenCapture* ScreenCapture;

    /// <summary>Makes environment maps from the game world.</summary>
    [FieldOffset(0x70)]
    [Source("F81A70 creates it, checked under the name m_envMapCapture")]
    public CsEnvMapCapture* EnvMapCapture;

    /// <summary>
    /// Receives the renderer's messages.<br/>
    /// Points to a NS_SPRJ::SprjFD4GxSystemMessageListener<br/>
    /// </summary>
    [FieldOffset(0x78)]
    [Source("F81420 creates it, checked under the name m_systemMessageListener")]
    public nint SystemMessageListener;

    /// <summary>Finds out what is hidden behind other things.</summary>
    [FieldOffset(0x80)]
    [Source("F81A70 creates it; 1079790 asks it for a visibility tester")]
    public GXVisbTestSystem* VisibilityTestSystem;

    /// <summary>Points to a NS_SPRJ::CSFD4FlverModelDataInitializeHelper</summary>
    [FieldOffset(0x88)]
    [Source("F81A70 creates it; F56400 uses it when a model is made")]
    public nint ModelInitializeHelper;

    /// <summary>Points to a GXBS::IGXWorkerThreadCallback</summary>
    [FieldOffset(0x90)]
    [Source("F7FAA0 creates it, checked under the name m_workerThreadCallback")]
    public nint WorkerThreadCallback;

    /// <summary>Holds the compiled shaders.</summary>
    [FieldOffset(0x98)]
    [Source("F7FAA0 creates it, checked under the name m_pGXShaderContainer")]
    public GXShaderContainer* ShaderContainer;

    /// <summary>The renderer is set up.</summary>
    [FieldOffset(0xA0)]
    [Source("F81A70 sets it at the end of the setup; 1133FB0 and 119A020 check it")]
    public bool IsReady;

    /// <summary>The scene of the game world exists.</summary>
    [FieldOffset(0xA1)]
    [Source("1078470 sets it when the game world's scene is made, 10782C0 clears it when the scene is removed")]
    public bool HasStageRend;

    /// <summary>Random numbers for the renderer.</summary>
    [FieldOffset(0xA8)]
    [Source("F7FAA0 constructs it")]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Random;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xC0)]
    public uint Unk_C0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xC4)]
    public uint Unk_C4;

    /// <summary>Asks for the next frame not to be drawn.</summary>
    [FieldOffset(0xD0)]
    [Source("F81320 sets it when the flipper asks for it and clears it once the frame is decided")]
    public bool SkipFrameRequested;

    /// <summary>Forces the next frame to be drawn.</summary>
    [FieldOffset(0xD1)]
    [Source("F812B0 sets it when a screen capture starts; F81320 then draws the frame in any case and clears it")]
    public bool DrawFrameRequested;

    /// <summary>This frame is not drawn.</summary>
    [FieldOffset(0xD2)]
    [Source("F81320: SkipFrameRequested, or false while DrawFrameRequested is set")]
    public bool IsFrameSkipped;

    /// <summary>The finished picture is handed to the screen at the start of the next step instead of at once.</summary>
    [FieldOffset(0xD3)]
    [Source("F82870; label \"Deferred Present\"; F80FF0 then only notes the present and F80F10 carries it out")]
    public bool DefersPresent;

    /// <summary>A finished picture still has to be handed to the screen.</summary>
    [FieldOffset(0xD4)]
    [Source("F80FF0 sets it when DefersPresent is set; F80F10 presents while it is set and clears it")]
    public bool IsPresentPending;

    /// <summary>Present interval of the picture that waits.</summary>
    [FieldOffset(0xD8)]
    [Source("F80FF0 copies PresentInterval of the flipper; F80F10 passes it to the present (12F3E0)")]
    public int PendingPresentInterval;

    [FieldOffset(0xDC)]
    [Source("F7FAA0 stores the property \"Performance.GpuMarkerEnable\"")]
    public bool GpuMarkersEnabled;

    [FieldOffset(0xDD)]
    [Source("F7FAA0 stores the property \"Performance.GpuMarkerColor\"")]
    public bool GpuMarkerColorsEnabled;

    [FieldOffset(0xDE)]
    [Source("F7FAA0 stores the property \"Performance.CpuMarkerEnable\"")]
    public bool CpuMarkersEnabled;

    /// <summary>Keeps the picture still for one frame.</summary>
    [FieldOffset(0xDF)]
    [Source("FC9130 and FC93D0 set it when a screen capture starts; F822C0 then gives the renderer a frame time of 0 and clears it")]
    public bool UseZeroFrameTime;

    /// <summary>The game may lower the quality to hold the frame rate.</summary>
    [FieldOffset(0xE0)]
    [Source("F82240 copies it into IsEnabled of the load balancer")]
    public bool LoadBalancerEnabled;
}
