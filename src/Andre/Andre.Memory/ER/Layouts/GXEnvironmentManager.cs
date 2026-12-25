using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXEnvironmentManager</summary>
[GameClass("GXSR::GXEnvironmentManager", Vtable = 0x2F1EFA0, Size = 0xF00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF00)]
public unsafe struct GXEnvironmentManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("1A95ED0 creates every sub-object from it")]
    public nint Allocator;

    /// <summary>Lights of the loaded maps.</summary>
    [FieldOffset(0x18)]
    [Source("1A95ED0 creates it")]
    public GXLightManager* LightManager;

    /// <summary>Keeps and blends the GPARAM values for the directional lights.</summary>
    [FieldOffset(0x28)]
    [Source("1A95ED0 creates it; its values fill the light of the scene context")]
    public nint DirectionalLightParams;

    [FieldOffset(0x30)]
    public GXEnvCbManager GXEnvCbManager;

    [FieldOffset(0x130)]
    public GXEnvMapRegionManager GXEnvMapRegionManager;

    /// <summary>Fog volumes placed in the map.</summary>
    [FieldOffset(0x7C0)]
    [Source("1A95ED0 creates it")]
    public GXFogVolume* FogVolumes;

    /// <summary>Keeps and blends the GPARAM values for the sea waves.</summary>
    [FieldOffset(0x7C8)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint SeaWaveParams;

    /// <summary>Keeps and blends the GPARAM values for ambient occlusion.</summary>
    [FieldOffset(0x7D0)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint SsaoParams;

    /// <summary>Keeps and blends the GPARAM values for the general picture settings.</summary>
    [FieldOffset(0x7D8)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint SettingInfoParams;

    /// <summary>Keeps and blends the GPARAM values for tone mapping.</summary>
    [FieldOffset(0x7E0)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint ToneParams;

    /// <summary>Keeps and blends the GPARAM values for bloom.</summary>
    [FieldOffset(0x7E8)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint BloomParams;

    /// <summary>Keeps and blends the GPARAM values for light shafts.</summary>
    [FieldOffset(0x7F0)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint LightShaftParams;

    /// <summary>Keeps and blends the GPARAM values for anti-aliasing.</summary>
    [FieldOffset(0x7F8)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint AntiAliasParams;

    /// <summary>Keeps and blends the GPARAM values for motion blur.</summary>
    [FieldOffset(0x800)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint MotionBlurParams;

    /// <summary>Keeps and blends the GPARAM values for the second motion blur.</summary>
    [FieldOffset(0x808)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint MotionBlur2Params;

    /// <summary>Keeps and blends the GPARAM values for feedback blur.</summary>
    [FieldOffset(0x810)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint FeedbackBlurParams;

    /// <summary>Keeps and blends the GPARAM values for colour grading.</summary>
    [FieldOffset(0x818)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint ColorGradingParams;

    /// <summary>Keeps and blends the GPARAM values for glow.</summary>
    [FieldOffset(0x820)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint GlowParams;

    /// <summary>Keeps and blends the GPARAM values for depth of field.</summary>
    [FieldOffset(0x828)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint LensSimulationParams;

    /// <summary>Keeps and blends the GPARAM values for shadows.</summary>
    [FieldOffset(0x830)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint ShadowParams;

    /// <summary>Keeps and blends the GPARAM values for water ripples.</summary>
    [FieldOffset(0x838)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint WaterInteractionParams;

    /// <summary>Keeps and blends the GPARAM values for ambient occlusion fields.</summary>
    [FieldOffset(0x840)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint AOFieldsParams;

    /// <summary>Keeps and blends the GPARAM values for the models of ambient occlusion fields.</summary>
    [FieldOffset(0x848)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint AOFieldsModelParams;

    /// <summary>Keeps and blends the GPARAM values for cloud shadows.</summary>
    [FieldOffset(0x850)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint CloudShadowParams;

    /// <summary>Keeps and blends the GPARAM values for wetness.</summary>
    [FieldOffset(0x858)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint WetParams;

    /// <summary>Keeps and blends the GPARAM values for screen space reflections.</summary>
    [FieldOffset(0x860)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint SsrParams;

    /// <summary>Keeps and blends the GPARAM values for volumetric fog.</summary>
    [FieldOffset(0x868)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint VolumetricFogParams;

    /// <summary>Keeps and blends the GPARAM values for fog volumes.</summary>
    [FieldOffset(0x870)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint FogVolumeParams;

    /// <summary>Keeps and blends the GPARAM values for the environment map setup.</summary>
    [FieldOffset(0x878)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint EnvironmentConfigParams;

    /// <summary>Keeps and blends the GPARAM values for ray tracing.</summary>
    [FieldOffset(0x880)]
    [Source("1A95ED0 creates it; 1A94F60 loads the groups of a GPARAM file into it")]
    public nint RayTracingParams;

    /// <summary>Loaded GPARAM files and their groups.</summary>
    [FieldOffset(0x888)]
    [Source("1A95ED0 creates it with E68h bytes; the groups of a GPARAM file are looked up in it by 1A4DCB0")]
    public nint GparamTable;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x9D8)]
    public ulong Unk_9D8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x9E0)]
    public ulong Unk_9E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0xA30)]
    public ulong Unk_A30;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xA38)]
    public ulong Unk_A38;
}
