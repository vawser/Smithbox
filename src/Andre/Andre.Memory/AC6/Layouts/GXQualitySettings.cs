using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXRenderingSystem points to at 0x13CC0. It has no vtable, so the game doesn't tell its name. The graphics quality settings in use. Filled from the GraphicsConfig params, one row for each quality level the player chose.</summary>
[GameClass("GXSR::GXRenderingSystem+13CC0", Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct GXQualitySettings
{
    /// <summary>Filter of the texture samplers, 0 to 3 as in the param.</summary>
    [FieldOffset(0x0)]
    [Source("copied from GraphicsConfig_TextureFilterQuality.filter; function 24A48D0 turns 0 to 3 into sampler filter 0, 6, 7 or 8")]
    public int TextureFilter;

    /// <summary>Highest anisotropy level of the texture samplers.</summary>
    [FieldOffset(0x4)]
    [Source("copied from GraphicsConfig_TextureFilterQuality.maxAnisoLevel, given to the samplers by function 24A48D0")]
    public uint MaxAnisotropy;

    [FieldOffset(0x8)]
    [Source("copied from GraphicsConfig_AAQuality.enabled")]
    public bool AntiAliasingEnabled;

    [FieldOffset(0x9)]
    [Source("copied from GraphicsConfig_AAQuality.forceFXAA2")]
    public bool ForceFxaa2;

    /// <summary>Ambient occlusion can be drawn.</summary>
    [FieldOffset(0xA)]
    [Source("copied from GraphicsConfig_SSAOQuality.enabled")]
    public bool SsaoEnabled;

    /// <summary>The scene's own setting may switch reprojection on.</summary>
    [FieldOffset(0xB)]
    [Source("GraphicsConfig_SSAOQuality.cs_reprojEnabledType is not 1")]
    public bool SsaoReprojectionAllowed;

    /// <summary>The scene's own setting may switch upscaling on.</summary>
    [FieldOffset(0xC)]
    [Source("GraphicsConfig_SSAOQuality.cs_upScaleEnabledType is not 1")]
    public bool SsaoUpscaleAllowed;

    /// <summary>The scene's own setting may switch the use of normals on.</summary>
    [FieldOffset(0xD)]
    [Source("GraphicsConfig_SSAOQuality.cs_useNormalEnabledType is not 1")]
    public bool SsaoNormalsAllowed;

    /// <summary>Reprojection is on whatever the scene says.</summary>
    [FieldOffset(0xE)]
    [Source("GraphicsConfig_SSAOQuality.cs_reprojEnabledType is 2")]
    public bool SsaoReprojectionForced;

    /// <summary>Upscaling is on whatever the scene says.</summary>
    [FieldOffset(0xF)]
    [Source("GraphicsConfig_SSAOQuality.cs_upScaleEnabledType is 2")]
    public bool SsaoUpscaleForced;

    /// <summary>Normals are used whatever the scene says.</summary>
    [FieldOffset(0x10)]
    [Source("GraphicsConfig_SSAOQuality.cs_useNormalEnabledType is 2")]
    public bool SsaoNormalsForced;

    [FieldOffset(0x14)]
    [Source("copied from GraphicsConfig_DOFQuality.enabled")]
    public bool DepthOfFieldEnabled;

    /// <summary>Depth of field in high resolution: below 0 never, above 0 always, 0 as the scene says.</summary>
    [FieldOffset(0x18)]
    [Source("copied from GraphicsConfig_DOFQuality.forceHiResoBlur; function 2337A80")]
    public int ForceHighResBlur;

    /// <summary>Upper limit for the scene's depth of field blur level.</summary>
    [FieldOffset(0x1C)]
    [Source("copied from GraphicsConfig_DOFQuality.maxBlurLevel")]
    public int DofMaxBlurLevel;

    [FieldOffset(0x20)]
    [Source("copied from GraphicsConfig_MotionBlurQuality.enabled")]
    public bool MotionBlurEnabled;

    [FieldOffset(0x21)]
    [Source("copied from GraphicsConfig_MotionBlurQuality.ombEnabled")]
    public bool ObjectMotionBlurEnabled;

    [FieldOffset(0x22)]
    [Source("copied from GraphicsConfig_MotionBlurQuality.forceScaleVelocityBuffer")]
    public bool ForceScaledVelocityBuffer;

    /// <summary>Added to the number of blur samples, which then stays within 2 to 32 and is made even.</summary>
    [FieldOffset(0x24)]
    [Source("copied from GraphicsConfig_MotionBlurQuality.sampleCountBias")]
    public int MotionBlurSampleBias;

    /// <summary>Added to the number of blur passes, which then stays within 1 to 4.</summary>
    [FieldOffset(0x28)]
    [Source("copied from GraphicsConfig_MotionBlurQuality.recurrenceCountBias")]
    public int MotionBlurPassBias;

    /// <summary>Multiplies the longest blur length.</summary>
    [FieldOffset(0x2C)]
    [Source("copied from GraphicsConfig_MotionBlurQuality.blurMaxLengthScale")]
    public float MotionBlurLengthScale;

    [FieldOffset(0x30)]
    [Source("copied from GraphicsConfig_MotionBlurQuality.cheapFilterMode")]
    public bool MotionBlurCheapFilter;

    [FieldOffset(0x34)]
    [Source("copied from GraphicsConfig_ShadowQuality.enabled")]
    public bool ShadowEnabled;

    /// <summary>Shadow map size is the scene's size times this, divided by ShadowSizeDivider.</summary>
    [FieldOffset(0x38)]
    [Source("copied from GraphicsConfig_ShadowQuality.textureSizeScaler")]
    public uint ShadowSizeMultiplier;

    [FieldOffset(0x3C)]
    [Source("copied from GraphicsConfig_ShadowQuality.textureSizeDivider")]
    public uint ShadowSizeDivider;

    /// <summary>Smallest shadow map size, in pixels.</summary>
    [FieldOffset(0x40)]
    [Source("copied from GraphicsConfig_ShadowQuality.textureMinSize")]
    public uint ShadowMinSize;

    /// <summary>Largest shadow map size, in pixels.</summary>
    [FieldOffset(0x44)]
    [Source("copied from GraphicsConfig_ShadowQuality.textureMaxSize")]
    public uint ShadowMaxSize;

    /// <summary>Added to the number of shadow blur passes.</summary>
    [FieldOffset(0x48)]
    [Source("copied from GraphicsConfig_ShadowQuality.blurCountBias")]
    public int ShadowBlurCountBias;

    /// <summary>Upper limit for the scene's shadow filter level.</summary>
    [FieldOffset(0x4C)]
    [Source("copied from GraphicsConfig_ShadowQuality.maxFilterLevel")]
    public int ShadowMaxFilterLevel;

    /// <summary>Multiplies the distance up to which local lights are drawn.</summary>
    [FieldOffset(0x50)]
    [Source("copied from GraphicsConfig_LightingQuality.localLightDistFactor")]
    public float LocalLightDistanceFactor;

    [FieldOffset(0x54)]
    [Source("copied from GraphicsConfig_LightingQuality.localLightShadowEnabled")]
    public bool LocalLightShadowEnabled;

    /// <summary>Local lights light what the forward pass draws.</summary>
    [FieldOffset(0x55)]
    [Source("copied from GraphicsConfig_LightingQuality.forwardPassLightingEnabled; function 24D2070 does nothing without it")]
    public bool ForwardPassLightingEnabled;

    /// <summary>Highest spec level of a local light that still gets a shadow.</summary>
    [FieldOffset(0x58)]
    [Source("copied from GraphicsConfig_LightingQuality.localLightShadowSpecLevelMax")]
    public int LocalLightShadowSpecMax;

    [FieldOffset(0x5C)]
    [Source("copied from GraphicsConfig_EffectQuality.softParticleEnabled")]
    public bool SoftParticlesEnabled;

    [FieldOffset(0x5D)]
    [Source("copied from GraphicsConfig_EffectQuality.glowEnabled")]
    public bool EffectGlowEnabled;

    [FieldOffset(0x5E)]
    [Source("copied from GraphicsConfig_EffectQuality.distortionEnable")]
    public bool EffectDistortionEnabled;

    /// <summary>Effects drawn in the smaller buffer may be upscaled.</summary>
    [FieldOffset(0x5F)]
    [Source("GraphicsConfig_EffectQuality.cs_upScaleEnabledType is not 1")]
    public bool EffectUpscaleAllowed;

    [FieldOffset(0x60)]
    [Source("GraphicsConfig_EffectQuality.cs_upScaleEnabledType is 2")]
    public bool EffectUpscaleForced;

    /// <summary>Way in which effects from the smaller buffer are upscaled. No param sets it.</summary>
    [FieldOffset(0x64)]
    [Source("function 24C1F50 gives it to the effect composition pass when upscaling is on, else 0; the param copy leaves it alone")]
    public int EffectUpscaleMode;

    /// <summary>Multiplies the number of particles emitted at once, kept within 0.5 to 1.</summary>
    [FieldOffset(0x68)]
    [Source("copied from GraphicsConfig_EffectQuality.fNumOnceEmitsScale")]
    public float EffectEmitCountScale;

    /// <summary>Multiplies the time between emissions, at least 1.</summary>
    [FieldOffset(0x6C)]
    [Source("copied from GraphicsConfig_EffectQuality.fEmitSpanScale")]
    public float EffectEmitSpanScale;

    /// <summary>Multiply the effects' LOD distances 1 to 4.</summary>
    [FieldOffset(0x70)]
    [Source("copied from GraphicsConfig_EffectQuality.fLodDistance1Scale to fLodDistance4Scale")]
    public fixed float EffectLodDistanceScales[4];

    /// <summary>Multiplies the distance that decides whether an effect goes to the smaller buffer.</summary>
    [FieldOffset(0x80)]
    [Source("copied from GraphicsConfig_EffectQuality.fScaleRenderDistanceScale")]
    public float EffectReducedBufferDistanceScale;

    [FieldOffset(0x84)]
    [Source("copied from GraphicsConfig_DecalQuality.enabled")]
    public bool DecalsEnabled;

    [FieldOffset(0x88)]
    [Source("copied from GraphicsConfig_ReflectionQuality.enabled")]
    public bool ReflectionEnabled;

    /// <summary>Reflections may contain local lights.</summary>
    [FieldOffset(0x89)]
    [Source("copied from GraphicsConfig_ReflectionQuality.localLightEnabled, tested by 24B6D10")]
    public bool ReflectionLocalLightsEnabled;

    [FieldOffset(0x8A)]
    [Source("copied from GraphicsConfig_ReflectionQuality.localLightForceEnabled")]
    public bool ReflectionLocalLightsForced;

    /// <summary>Nothing was seen that reads it.</summary>
    [FieldOffset(0x8C)]
    [Source("copied from GraphicsConfig_ReflectionQuality.resolutionDivider")]
    public uint ReflectionResolutionDivider;

    /// <summary>Nothing was seen that reads it.</summary>
    [FieldOffset(0x90)]
    [Source("copied from GraphicsConfig_ReflectionQuality.ssrEnabled")]
    public bool SsrEnabled;

    [FieldOffset(0x91)]
    [Source("copied from GraphicsConfig_ReflectionQuality.ssrGaussianBlurEnabled")]
    public bool SsrGaussianBlurEnabled;

    [FieldOffset(0x94)]
    [Source("copied from GraphicsConfig_ReflectionQuality.ssrDepthRejectThresholdScale")]
    public float SsrDepthRejectScale;

    [FieldOffset(0x98)]
    [Source("copied from GraphicsConfig_ReflectionQuality.ssrRayTraceStepScale")]
    public float SsrRayStepScale;

    [FieldOffset(0x9C)]
    [Source("copied from GraphicsConfig_ReflectionQuality.ssrFadeToViewerBias")]
    public float SsrFadeToViewerBias;

    [FieldOffset(0xA0)]
    [Source("copied from GraphicsConfig_ReflectionQuality.ssrFresnelRejectBias")]
    public float SsrFresnelRejectBias;

    [FieldOffset(0xA4)]
    [Source("copied from GraphicsConfig_WaterQuality.interactionEnabled")]
    public bool WaterInteractionEnabled;

    [FieldOffset(0xA5)]
    [Source("copied from GraphicsConfig_ShaderQuality.sssEnabled")]
    public bool SubsurfaceScatteringEnabled;

    [FieldOffset(0xA6)]
    [Source("copied from GraphicsConfig_ShaderQuality.tessellationEnabled; function 24483B0 tests it")]
    public bool TessellationEnabled;

    [FieldOffset(0xA7)]
    [Source("copied from GraphicsConfig_ShaderQuality.highPrecisionNormalEnabled")]
    public bool HighPrecisionNormalsEnabled;

    [FieldOffset(0xA8)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogEnabled")]
    public bool VolumetricFogEnabled;

    [FieldOffset(0xA9)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogShadowEnabled")]
    public bool VolumetricFogShadowEnabled;

    /// <summary>Added to the number of fog shadow samples, which then stays within 1 to 32.</summary>
    [FieldOffset(0xAC)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogShadowSampleCountBias")]
    public int VolumetricFogShadowSampleBias;

    /// <summary>Multiplies the distance up to which local lights light the fog.</summary>
    [FieldOffset(0xB0)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogLocalLightDistScale")]
    public float VolumetricFogLightDistanceScale;

    /// <summary>The fog grid's width and height are multiplied by this and divided by the next value; at least 16 cells.</summary>
    [FieldOffset(0xB4)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogVolumeSizeScaler")]
    public uint VolumetricFogSizeMultiplier;

    [FieldOffset(0xB8)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogVolumeSizeDivider")]
    public uint VolumetricFogSizeDivider;

    /// <summary>The fog grid's depth slices are multiplied by this and divided by the next value; at least 4 slices.</summary>
    [FieldOffset(0xBC)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogVolumeDepthScaler")]
    public uint VolumetricFogDepthMultiplier;

    [FieldOffset(0xC0)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogVolumeDepthDivider")]
    public uint VolumetricFogDepthDivider;

    [FieldOffset(0xC4)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogVolumeEnabled")]
    public bool FogVolumesEnabled;

    /// <summary>0, 1 or 2 as in the param.</summary>
    [FieldOffset(0xC5)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogVolumeResolution")]
    public byte FogVolumeResolution;

    [FieldOffset(0xC6)]
    [Source("function 1295730 sets it when GraphicsConfig_VolumetricEffectQuality.fogVolumeUpScaleType is 2")]
    public bool FogVolumeUpscaleIsType2;

    [FieldOffset(0xC7)]
    [Source("function 1295730 sets it when GraphicsConfig_VolumetricEffectQuality.fogVolumeUpScaleType is 0 or 1")]
    public bool FogVolumeUpscaleIsNotType2;

    /// <summary>0 to 3 as in the param.</summary>
    [FieldOffset(0xC8)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogVolumeEdgeCorrectionLevel")]
    public byte FogVolumeEdgeCorrectionLevel;

    /// <summary>Added to the number of ray marching samples of a fog volume, which then stays within 8 to 64.</summary>
    [FieldOffset(0xC9)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogVolumeRayMarcingSampleCountOffset (6359CD); added in functions 2376E70 and 2377560")]
    public sbyte FogVolumeSampleOffset;

    [FieldOffset(0xCA)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogVolumeShadowEnabled")]
    public bool FogVolumeShadowEnabled;

    [FieldOffset(0xCB)]
    [Source("copied from GraphicsConfig_VolumetricEffectQuality.fogVolumeForceShadowing")]
    public bool FogVolumeForceShadow;

    [FieldOffset(0xCC)]
    [Source("copied from GraphicsConfig_RaytracingQuality.enabled")]
    public bool RaytracingEnabled;

    [FieldOffset(0xCD)]
    [Source("copied from GraphicsConfig_RaytracingQuality.dirLightShadowEnabled")]
    public bool RaytracedSunShadowEnabled;

    [FieldOffset(0xCE)]
    [Source("copied from GraphicsConfig_RaytracingQuality.aoEnabled")]
    public bool RaytracedAoEnabled;

    /// <summary>Multiplies the number of sun shadow rays.</summary>
    [FieldOffset(0xD0)]
    [Source("copied from GraphicsConfig_RaytracingQuality.dirLightShadowRaySampleScale")]
    public float RaytracedShadowRayScale;

    /// <summary>Added to the number of sun shadow rays, which then stays within 1 to 16.</summary>
    [FieldOffset(0xD4)]
    [Source("copied from GraphicsConfig_RaytracingQuality.dirLightShadowRaySampleOffset")]
    public float RaytracedShadowRayOffset;

    /// <summary>Multiplies the number of ambient occlusion rays.</summary>
    [FieldOffset(0xD8)]
    [Source("copied from GraphicsConfig_RaytracingQuality.aoRaySampleScale")]
    public float RaytracedAoRayScale;

    /// <summary>Added to the number of ambient occlusion rays, which then stays within 1 to 32.</summary>
    [FieldOffset(0xDC)]
    [Source("copied from GraphicsConfig_RaytracingQuality.aoRaySampleOffset")]
    public float RaytracedAoRayOffset;

    /// <summary>Multiplies the angle of the sun shadow cone.</summary>
    [FieldOffset(0xE0)]
    [Source("copied from GraphicsConfig_RaytracingQuality.dirLightShadowConeScale")]
    public float RaytracedShadowConeScale;

    /// <summary>Multiplies the distance up to which ray-traced results are blended in. No GraphicsConfig field of this game sets it.</summary>
    [FieldOffset(0xE4)]
    [Source("functions 25D2FE0, 25D34B0 and 25D3170 multiply the blend distances by it")]
    public float RaytracingCompositeDistanceScale;
}
