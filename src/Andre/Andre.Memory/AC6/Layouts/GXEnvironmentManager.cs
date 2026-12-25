using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXEnvironmentManager</summary>
[GameClass("GXSR::GXEnvironmentManager", Vtable = 0x3E55EA8, Size = 0xF60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF60)]
public unsafe struct GXEnvironmentManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("function 2394650 makes every sub-object with it")]
    public nint Allocator;

    /// <summary>
    /// Lights of the loaded maps.<br/>
    /// Points to a GXSR::GXLightManager<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("function 2394650 makes it with 170h bytes")]
    public nint LightManager;

    /// <summary>Keeps and blends the GPARAM values for the directional lights.</summary>
    [FieldOffset(0x28)]
    [Source("function 2394650 makes it with 970h bytes; 235F070 names its values \"Angle\" and so on")]
    public nint DirectionalLightParams;

    [FieldOffset(0x30)]
    [Source("constructor 2392370 builds it in place")]
    public GXEnvCbManager ConstantBuffers;

    /// <summary>Environment maps placed in the map and the regions they cover.</summary>
    [FieldOffset(0x130)]
    [Source("constructor 2392370 builds it in place")]
    public GXEnvMapRegionManager EnvMapRegions;

    /// <summary>Fog volumes placed in the map.</summary>
    [FieldOffset(0x7E0)]
    [Source("function 2394650 makes it with 178h bytes, text \"GXFogVolume\"")]
    public GXFogVolume* FogVolumes;

    /// <summary>Keeps and blends the GPARAM values for the sea waves.</summary>
    [FieldOffset(0x7E8)]
    [Source("function 2394650 makes it; its debug page (25A1120) is called \"Sea Wave\"")]
    public nint SeaWaveParams;

    /// <summary>Keeps and blends the GPARAM values for ambient occlusion.</summary>
    [FieldOffset(0x7F0)]
    [Source("function 2394650 makes it; its debug page (25ECEB0) is called \"SSAO\"")]
    public nint SsaoParams;

    /// <summary>Keeps and blends the GPARAM values for the general picture settings.</summary>
    [FieldOffset(0x7F8)]
    [Source("function 2394650 makes it; its debug page (259DF50) is called \"Setting Info\"")]
    public nint SettingInfoParams;

    /// <summary>Keeps and blends the GPARAM values for tone mapping.</summary>
    [FieldOffset(0x800)]
    [Source("function 2394650 makes it; its debug page (2340460) is called \"Tone Map\"")]
    public nint ToneParams;

    /// <summary>Keeps and blends the GPARAM values for the HDR colour correction.</summary>
    [FieldOffset(0x808)]
    [Source("function 2394650 makes it; its debug page (2344B70) is called \"HDR ColorCorrection\"")]
    public nint HdrColorCorrectionParams;

    /// <summary>Keeps and blends the GPARAM values for bloom.</summary>
    [FieldOffset(0x810)]
    [Source("function 2394650 makes it; its debug page (2347A60) is called \"Bloom\"")]
    public nint BloomParams;

    /// <summary>Keeps and blends the GPARAM values for light shafts.</summary>
    [FieldOffset(0x818)]
    [Source("function 2394650 makes it; its debug page (257D560) is called \"LightShaft\"")]
    public nint LightShaftParams;

    /// <summary>Keeps and blends the GPARAM values for anti-aliasing.</summary>
    [FieldOffset(0x820)]
    [Source("function 2394650 makes it; its debug page (25F0460) is called \"Anti-Alias\"")]
    public nint AntiAliasParams;

    /// <summary>Keeps and blends the GPARAM values for motion blur.</summary>
    [FieldOffset(0x828)]
    [Source("function 2394650 makes it; its debug page (234AE10, called with 0) is called \"MotionBlur\"")]
    public nint MotionBlurParams;

    /// <summary>Keeps and blends the GPARAM values for motion blur of fur.</summary>
    [FieldOffset(0x830)]
    [Source("function 2394650 makes it; its debug page (234AE10, called with 1) is called \"FurBlur\"")]
    public nint MotionBlur2Params;

    /// <summary>Keeps and blends the GPARAM values for feedback blur.</summary>
    [FieldOffset(0x838)]
    [Source("function 2394650 makes it; its debug page (2580E30) is called \"FeedBackBlur\"")]
    public nint FeedbackBlurParams;

    /// <summary>Keeps and blends the GPARAM values for colour grading.</summary>
    [FieldOffset(0x840)]
    [Source("function 2394650 makes it; its debug page (2583F90) is called \"ColorGrading\"")]
    public nint ColorGradingParams;

    /// <summary>Keeps and blends the GPARAM values for glow.</summary>
    [FieldOffset(0x848)]
    [Source("function 2394650 makes it; its debug page (234ECF0) is called \"Glow Filter\"")]
    public nint GlowParams;

    /// <summary>Keeps and blends the GPARAM values for depth of field.</summary>
    [FieldOffset(0x850)]
    [Source("function 2394650 makes it; its debug page (2352120) is called \"Lens Simulation\"")]
    public nint LensSimulationParams;

    /// <summary>Keeps and blends the GPARAM values for shadows.</summary>
    [FieldOffset(0x858)]
    [Source("function 2394650 makes it; its debug page (23F9EB0) is called \"ShadowParam\"")]
    public nint ShadowParams;

    /// <summary>Keeps and blends the GPARAM values for ripples made by things that move in water.</summary>
    [FieldOffset(0x860)]
    [Source("function 2394650 makes it; its debug page (25A6620) is called \"WaterInteraction Simulation\"")]
    public nint WaterInteractionParams;

    /// <summary>Keeps and blends the GPARAM values for ambient occlusion fields.</summary>
    [FieldOffset(0x868)]
    [Source("function 2394650 makes it; its debug page (25A9640) is called \"AOFields\"")]
    public nint AOFieldsParams;

    /// <summary>Keeps and blends the GPARAM values for the models of ambient occlusion fields.</summary>
    [FieldOffset(0x870)]
    [Source("function 2394650 makes it; its debug page (25AC680) is called \"AOFields Model\"")]
    public nint AOFieldsModelParams;

    /// <summary>Keeps and blends the GPARAM values for cloud shadows.</summary>
    [FieldOffset(0x878)]
    [Source("function 2394650 makes it; its debug page (25B11B0) is called \"Cloud Shadow\"")]
    public nint CloudShadowParams;

    /// <summary>Keeps and blends the GPARAM values for wetness.</summary>
    [FieldOffset(0x880)]
    [Source("function 2394650 makes it; its debug page (24AD820) is called \"Wet\"")]
    public nint WetParams;

    /// <summary>Keeps and blends the GPARAM values for screen space reflections.</summary>
    [FieldOffset(0x888)]
    [Source("function 2394650 makes it; its debug page (25B42F0) is called \"SSR\"")]
    public nint SsrParams;

    /// <summary>Keeps and blends the GPARAM values for volumetric fog.</summary>
    [FieldOffset(0x890)]
    [Source("function 2394650 makes it; its debug page (25B9B10) is called \"VolumetricFog\"")]
    public nint VolumetricFogParams;

    /// <summary>Keeps and blends the GPARAM values for fog volumes.</summary>
    [FieldOffset(0x898)]
    [Source("function 2394650 makes it; its debug page (2517D20) is called \"FogVolume\"")]
    public nint FogVolumeParams;

    /// <summary>Keeps and blends the GPARAM values for the environment map setup.</summary>
    [FieldOffset(0x8A0)]
    [Source("function 2394650 makes it; its debug page (25BE5D0) is called \"EnvironmentConfig\"")]
    public nint EnvironmentConfigParams;

    /// <summary>Keeps and blends the GPARAM values for the shadow map seen from above.</summary>
    [FieldOffset(0x8A8)]
    [Source("function 2394650 makes it; its debug page (25C1F80) is called \"AboveShadow\"")]
    public nint AboveShadowParams;

    /// <summary>Keeps and blends the GPARAM values for ray tracing.</summary>
    [FieldOffset(0x8B0)]
    [Source("function 2394650 makes it; its debug page (25C66A0) is called \"RayTracing\"")]
    public nint RayTracingParams;

    /// <summary>Loaded GPARAM files and their groups.</summary>
    [FieldOffset(0x8B8)]
    [Source("function 2394650 makes it with E80h bytes before every container and passes it to each; 239EFD0 updates it each frame")]
    public nint GparamTable;

    [FieldOffset(0xA30)]
    [Source("allocator of the list UpdateListBegin, set by constructor 2392370")]
    public nint UpdateListAllocator;

    /// <summary>Things to update every frame.</summary>
    [FieldOffset(0xA38)]
    [Source("function 2394650 adds an entry for the lights, the fog volumes and each GPARAM container; 2396000 runs them, in parallel if allowed")]
    public nint UpdateListBegin;

    [FieldOffset(0xA40)]
    [Source("end of the same list, 2396000")]
    public nint UpdateListEnd;

    [FieldOffset(0xA48)]
    [Source("function 2394650 compares it when adding to the list")]
    public nint UpdateListCapacityEnd;

    /// <summary>Texture repository that is asked for colour grading textures when GparamTextures is empty.</summary>
    [FieldOffset(0xA58)]
    [Source("function 2584740 looks up the colour grading textures here when GparamTextures is empty")]
    public nint FallbackGradingTextures;

    /// <summary>Texture repository that is asked for sea wave textures when GparamTextures is empty.</summary>
    [FieldOffset(0xA60)]
    [Source("function 25A3530 looks up \"SeaBubble\" and the other sea wave textures here when GparamTextures is empty")]
    public nint SeaWaveTextures;

    /// <summary>Texture repository of the GPARAM textures.</summary>
    [FieldOffset(0xA68)]
    [Source("function 2584740 looks up the colour grading textures here first, 25A3530 the sea wave textures, 25B1A30 the cloud shadow textures")]
    public nint GparamTextures;

    /// <summary>Texture repository that is asked for the images spot lights project.</summary>
    [FieldOffset(0xA70)]
    [Source("GXSpotLight (2386E60) looks up its texture by name here")]
    public nint SpotLightTextures;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0xA90)]
    public ulong Unk_A90;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xA98)]
    public ulong Unk_A98;
}
