using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXEnvironmentManager</summary>
[GameClass("GXSR::GXEnvironmentManager", Vtable = 0x3240030, Size = 0xD20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD20)]
public unsafe struct GXEnvironmentManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("188480 creates every sub-object from it")]
    public nint Allocator;

    /// <summary>Lights of the loaded maps.</summary>
    [FieldOffset(0x18)]
    [Source("188480 creates it")]
    public GXLightManager* LightManager;

    /// <summary>Shadows of local lights.</summary>
    [FieldOffset(0x20)]
    [Source("188480 creates it, listener class GXDynamicShadowManager; its editor title in F82670 is LIGHT SHADOW MANAGER and its panel 1E77D0 is called Dynamic Shadow")]
    public nint DynamicShadowManager;

    /// <summary>
    /// Keeps and blends the GPARAM values for the directional lights.<br/>
    /// Points to a GXSR::GXLightSetManager<br/>
    /// </summary>
    [FieldOffset(0x28)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class, listed in its debug menu as \"LightSet ParamEditor\"")]
    public nint DirectionalLightParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for fog.<br/>
    /// Points to a GXSR::GXFogManager<br/>
    /// </summary>
    [FieldOffset(0x30)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class; its editor title in F82670 is FOG MANAGER")]
    public nint FogParams;

    [FieldOffset(0x38)]
    [Source("188480 sets it up with the vtable of this class")]
    public GXEnvCbManager CbManager;

    /// <summary>Areas with their own environment map.</summary>
    [FieldOffset(0xF0)]
    [Source("constructed inline with the vtable of this class")]
    public GXEnvMapRegionManager EnvMapRegions;

    /// <summary>
    /// Keeps and blends the GPARAM values for sea waves.<br/>
    /// Points to a GXBS::GXSeaWaveParamManager<br/>
    /// </summary>
    [FieldOffset(0x570)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint SeaWaveParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for ambient occlusion.<br/>
    /// Points to a GXBS::GXSSAOFilterParamManager<br/>
    /// </summary>
    [FieldOffset(0x578)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint SsaoParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for the general picture settings.<br/>
    /// Points to a GXBS::GXSettingInfoFilterParamManager<br/>
    /// </summary>
    [FieldOffset(0x580)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint SettingInfoParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for tone mapping.<br/>
    /// Points to a GXBS::GXToneFilterParamManager<br/>
    /// </summary>
    [FieldOffset(0x588)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint ToneParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for bloom.<br/>
    /// Points to a GXBS::GXBloomFilterParamManager<br/>
    /// </summary>
    [FieldOffset(0x590)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint BloomParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for light shafts.<br/>
    /// Points to a GXBS::GXLightShaftFilterParamManager<br/>
    /// </summary>
    [FieldOffset(0x598)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint LightShaftParams;

    /// <summary>Meant for the GPARAM values for depth of field. The game makes the object but never uses it; see LensSimulationParams.</summary>
    [FieldOffset(0x5A0)]
    [Source("188480 creates it with 347B90; it holds GXDofFilterParam objects; no update job is made for it and nothing reads it")]
    public nint DepthOfFieldParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for anti-aliasing.<br/>
    /// Points to a GXBS::GXAntiAliasFilterParamManager<br/>
    /// </summary>
    [FieldOffset(0x5A8)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint AntiAliasParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for motion blur.<br/>
    /// Points to a GXBS::GXMotionBlurFilterParamManager<br/>
    /// </summary>
    [FieldOffset(0x5B0)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint MotionBlurParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for feedback blur.<br/>
    /// Points to a GXBS::GXFeedBackBlurFilterParamManager<br/>
    /// </summary>
    [FieldOffset(0x5B8)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint FeedbackBlurParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for colour grading.<br/>
    /// Points to a GXBS::GXColorGradingFilterParamManager<br/>
    /// </summary>
    [FieldOffset(0x5C0)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint ColorGradingParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for glow.<br/>
    /// Points to a GXBS::GXGlowFilterParamManager<br/>
    /// </summary>
    [FieldOffset(0x5C8)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint GlowParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for the lens simulation.<br/>
    /// Points to a GXBS::GXLensSimulationFilterParamManager<br/>
    /// </summary>
    [FieldOffset(0x5D0)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint LensSimulationParams;

    /// <summary>Keeps and blends the GPARAM values for shadows.</summary>
    [FieldOffset(0x5D8)]
    [Source("188480 creates it")]
    public GXShadowParamManager* ShadowParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for water ripples.<br/>
    /// Points to a GXBS::GXWaterInteractionParamManager<br/>
    /// </summary>
    [FieldOffset(0x5E0)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint WaterInteractionParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for ambient occlusion fields.<br/>
    /// Points to a GXBS::GXAOFieldsParamManager<br/>
    /// </summary>
    [FieldOffset(0x5E8)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint AOFieldsParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for the models of ambient occlusion fields.<br/>
    /// Points to a GXBS::GXAOFieldsParamModelManager<br/>
    /// </summary>
    [FieldOffset(0x5F0)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint AOFieldsModelParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for cloud shadows.<br/>
    /// Points to a GXBS::GXCloudShadowParamManager<br/>
    /// </summary>
    [FieldOffset(0x5F8)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class")]
    public nint CloudShadowParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for wetness.<br/>
    /// Points to a GXSR::GXWetParamManager<br/>
    /// </summary>
    [FieldOffset(0x600)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class; 15BA10 blends the wetness values from it")]
    public nint WetParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for screen space reflections.<br/>
    /// Points to a GXSR::GXSSRParamManager<br/>
    /// </summary>
    [FieldOffset(0x608)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class; 263920 blends the reflection settings from it")]
    public nint SsrParams;

    /// <summary>
    /// Keeps and blends the GPARAM values for volumetric fog.<br/>
    /// Points to a GXSR::GXVolumetricFogParamManager<br/>
    /// </summary>
    [FieldOffset(0x610)]
    [Source("188480 creates it and gives it to a GXUpdateJob of this class; 140FA0 blends the values from it")]
    public nint VolumetricFogParams;

    /// <summary>Loaded GPARAM files and their groups.</summary>
    [FieldOffset(0x618)]
    [Source("188480 creates it with 1793E0; 17C770 looks an entry up in it by kind, bank and id; 17CE70 lists its GPARAM banks; 179AB0 empties it; its editor title in F82670 is PARAM MANAGER")]
    public nint GparamTable;

    [FieldOffset(0x7E8)]
    [Source("18AA90 grows the list UpdateJobsBegin with it")]
    public nint UpdateJobsAllocator;

    /// <summary>Jobs that update the GPARAM managers.</summary>
    [FieldOffset(0x7F0)]
    [Source("188480 adds one for each GPARAM manager through 18A930; 1895C0 deletes them")]
    public nint UpdateJobsBegin;

    [FieldOffset(0x7F8)]
    [Source("end of the same list")]
    public nint UpdateJobsEnd;

    [FieldOffset(0x800)]
    [Source("18AA90 grows the list when UpdateJobsEnd reaches it")]
    public nint UpdateJobsCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0x850)]
    public ulong Unk_850;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x858)]
    public ulong Unk_858;
}
