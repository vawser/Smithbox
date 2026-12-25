using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem points to at 0x13A60. It has no vtable, so the game doesn't tell its name. The graphics quality settings in use. Filled from the Gconfig params of systemparam, one row for each quality level the player chose.</summary>
[GameClass("GXSR::GXRenderingSystem+13A60", Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct GXQualitySettings
{
    /// <summary>Filter of the texture samplers.</summary>
    [FieldOffset(0x0)]
    [Source("copied from Gconfig_TextureFilterQuality.filter")]
    public int TextureFilter;

    /// <summary>Highest anisotropy level of the texture samplers.</summary>
    [FieldOffset(0x4)]
    [Source("copied from Gconfig_TextureFilterQuality.maxAnisoLevel")]
    public int MaxAnisotropy;

    [FieldOffset(0x8)]
    [Source("copied from Gconfig_AAQuality.enabled")]
    public bool AntiAliasingEnabled;

    [FieldOffset(0x9)]
    [Source("copied from Gconfig_AAQuality.forceFXAA2")]
    public bool ForceFxaa2;

    /// <summary>Ambient occlusion can be drawn.</summary>
    [FieldOffset(0xA)]
    [Source("copied from Gconfig_SSAOQuality.enabled")]
    public bool SsaoEnabled;

    /// <summary>The scene's own setting may switch reprojection on.</summary>
    [FieldOffset(0xB)]
    [Source("Gconfig_SSAOQuality.cs_reprojEnabledType is not 1")]
    public bool SsaoReprojectionAllowed;

    /// <summary>The scene's own setting may switch upscaling on.</summary>
    [FieldOffset(0xC)]
    [Source("Gconfig_SSAOQuality.cs_upScaleEnabledType is not 1")]
    public bool SsaoUpscaleAllowed;

    /// <summary>The scene's own setting may switch the use of normals on.</summary>
    [FieldOffset(0xD)]
    [Source("Gconfig_SSAOQuality.cs_useNormalEnabledType is not 1")]
    public bool SsaoNormalsAllowed;

    /// <summary>Reprojection is on whatever the scene says.</summary>
    [FieldOffset(0xE)]
    [Source("Gconfig_SSAOQuality.cs_reprojEnabledType is 2")]
    public bool SsaoReprojectionForced;

    /// <summary>Upscaling is on whatever the scene says.</summary>
    [FieldOffset(0xF)]
    [Source("Gconfig_SSAOQuality.cs_upScaleEnabledType is 2")]
    public bool SsaoUpscaleForced;

    /// <summary>Normals are used whatever the scene says.</summary>
    [FieldOffset(0x10)]
    [Source("Gconfig_SSAOQuality.cs_useNormalEnabledType is 2")]
    public bool SsaoNormalsForced;

    [FieldOffset(0x14)]
    [Source("copied from Gconfig_DOFQuality.enabled")]
    public bool DepthOfFieldEnabled;

    /// <summary>Below 0 off, 0 the scene decides, above 0 on.</summary>
    [FieldOffset(0x18)]
    [Source("copied from Gconfig_DOFQuality.forceHiResoBlur")]
    public int ForceHighResBlur;

    /// <summary>Upper limit for the scene's depth of field blur level.</summary>
    [FieldOffset(0x1C)]
    [Source("copied from Gconfig_DOFQuality.maxBlurLevel")]
    public int DofMaxBlurLevel;

    [FieldOffset(0x20)]
    [Source("copied from Gconfig_MotionBlurQuality.enabled")]
    public bool MotionBlurEnabled;

    [FieldOffset(0x21)]
    [Source("copied from Gconfig_MotionBlurQuality.ombEnabled")]
    public bool ObjectMotionBlurEnabled;

    [FieldOffset(0x22)]
    [Source("copied from Gconfig_MotionBlurQuality.forceScaleVelocityBuffer")]
    public bool ForceScaledVelocityBuffer;

    /// <summary>Added to the number of blur samples, which then stays within 2 to 32 and is made even.</summary>
    [FieldOffset(0x24)]
    [Source("copied from Gconfig_MotionBlurQuality.sampleCountBias")]
    public int MotionBlurSampleBias;

    /// <summary>Added to the number of blur passes, which then stays within 1 to 4.</summary>
    [FieldOffset(0x28)]
    [Source("copied from Gconfig_MotionBlurQuality.recurrenceCountBias")]
    public int MotionBlurPassBias;

    /// <summary>Multiplies the longest blur length.</summary>
    [FieldOffset(0x2C)]
    [Source("copied from Gconfig_MotionBlurQuality.blurMaxLengthScale")]
    public float MotionBlurLengthScale;

    [FieldOffset(0x30)]
    [Source("copied from Gconfig_MotionBlurQuality.cheapFilterMode")]
    public bool MotionBlurCheapFilter;

    [FieldOffset(0x34)]
    [Source("copied from Gconfig_ShadowQuality.enabled")]
    public bool ShadowEnabled;

    /// <summary>Shadow map size is the scene's size times this, divided by ShadowSizeDivider.</summary>
    [FieldOffset(0x38)]
    [Source("copied from Gconfig_ShadowQuality.textureSizeScaler")]
    public uint ShadowSizeMultiplier;

    [FieldOffset(0x3C)]
    [Source("copied from Gconfig_ShadowQuality.textureSizeDivider")]
    public uint ShadowSizeDivider;

    /// <summary>Smallest shadow map size, in pixels.</summary>
    [FieldOffset(0x40)]
    [Source("copied from Gconfig_ShadowQuality.textureMinSize")]
    public uint ShadowMinSize;

    /// <summary>Largest shadow map size, in pixels.</summary>
    [FieldOffset(0x44)]
    [Source("copied from Gconfig_ShadowQuality.textureMaxSize")]
    public uint ShadowMaxSize;

    /// <summary>Added to the number of shadow blur passes.</summary>
    [FieldOffset(0x48)]
    [Source("copied from Gconfig_ShadowQuality.blurCountBias")]
    public int ShadowBlurCountBias;

    /// <summary>Upper limit for the scene's shadow filter level.</summary>
    [FieldOffset(0x4C)]
    [Source("copied from Gconfig_ShadowQuality.maxFilterLevel")]
    public int ShadowMaxFilterLevel;

    /// <summary>Multiplies the distance up to which local lights are drawn.</summary>
    [FieldOffset(0x50)]
    [Source("copied from Gconfig_LightingQuality.localLightDistFactor")]
    public float LocalLightDistanceFactor;

    [FieldOffset(0x54)]
    [Source("copied from Gconfig_LightingQuality.localLightShadowEnabled")]
    public bool LocalLightShadowEnabled;

    [FieldOffset(0x55)]
    [Source("copied from Gconfig_LightingQuality.forwardPassLightingEnabled")]
    public bool ForwardPassLightingEnabled;

    /// <summary>Highest spec level of a local light that still gets a shadow.</summary>
    [FieldOffset(0x58)]
    [Source("copied from Gconfig_LightingQuality.localLightShadowSpecLevelMax")]
    public int LocalLightShadowSpecMax;

    [FieldOffset(0x5C)]
    [Source("copied from Gconfig_EffectQuality.softParticleEnabled")]
    public bool SoftParticlesEnabled;

    [FieldOffset(0x5D)]
    [Source("copied from Gconfig_EffectQuality.glowEnabled")]
    public bool EffectGlowEnabled;

    [FieldOffset(0x5E)]
    [Source("copied from Gconfig_EffectQuality.distortionEnable")]
    public bool EffectDistortionEnabled;

    /// <summary>Effects drawn in the smaller buffer may be upscaled.</summary>
    [FieldOffset(0x5F)]
    [Source("Gconfig_EffectQuality.cs_upScaleEnabledType is not 1")]
    public bool EffectUpscaleAllowed;

    [FieldOffset(0x60)]
    [Source("Gconfig_EffectQuality.cs_upScaleEnabledType is 2")]
    public bool EffectUpscaleForced;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x64)]
    public uint Unk_64;

    /// <summary>Multiplies the number of particles emitted at once, kept within 0.5 to 1.</summary>
    [FieldOffset(0x68)]
    [Source("copied from Gconfig_EffectQuality.fNumOnceEmitsScale")]
    public float EffectEmitCountScale;

    /// <summary>Multiplies the time between emissions, at least 1.</summary>
    [FieldOffset(0x6C)]
    [Source("copied from Gconfig_EffectQuality.fEmitSpanScale")]
    public float EffectEmitSpanScale;

    /// <summary>Multiply the effects' LOD distances 1 to 4.</summary>
    [FieldOffset(0x70)]
    [Source("copied from Gconfig_EffectQuality.fLodDistance1Scale to fLodDistance4Scale")]
    public fixed float EffectLodDistanceScales[4];

    /// <summary>Multiplies the distance that decides whether an effect goes to the smaller buffer.</summary>
    [FieldOffset(0x80)]
    [Source("copied from Gconfig_EffectQuality.fScaleRenderDistanceScale")]
    public float EffectReducedBufferDistanceScale;

    [FieldOffset(0x84)]
    [Source("copied from Gconfig_DecalQuality.enabled")]
    public bool DecalsEnabled;

    [FieldOffset(0x88)]
    [Source("copied from Gconfig_ReflectionQuality.enabled")]
    public bool ReflectionEnabled;

    [FieldOffset(0x89)]
    [Source("copied from Gconfig_ReflectionQuality.localLightEnabled")]
    public bool ReflectionLocalLightsEnabled;

    [FieldOffset(0x8A)]
    [Source("copied from Gconfig_ReflectionQuality.localLightForceEnabled")]
    public bool ReflectionLocalLightsForced;

    /// <summary>Nothing was found that reads it.</summary>
    [FieldOffset(0x8C)]
    [Source("copied from Gconfig_ReflectionQuality.resolutionDivider")]
    public uint ReflectionResolutionDivider;

    /// <summary>Nothing was found that reads it.</summary>
    [FieldOffset(0x90)]
    [Source("copied from Gconfig_ReflectionQuality.ssrEnabled")]
    public bool SsrEnabled;

    [FieldOffset(0x91)]
    [Source("copied from Gconfig_ReflectionQuality.ssrGaussianBlurEnabled")]
    public bool SsrGaussianBlurEnabled;

    [FieldOffset(0x94)]
    [Source("copied from Gconfig_ReflectionQuality.ssrDepthRejectThresholdScale")]
    public float SsrDepthRejectScale;

    [FieldOffset(0x98)]
    [Source("copied from Gconfig_ReflectionQuality.ssrRayTraceStepScale")]
    public float SsrRayStepScale;

    [FieldOffset(0x9C)]
    [Source("copied from Gconfig_ReflectionQuality.ssrFadeToViewerBias")]
    public float SsrFadeToViewerBias;

    [FieldOffset(0xA0)]
    [Source("copied from Gconfig_ReflectionQuality.ssrFresnelRejectBias")]
    public float SsrFresnelRejectBias;

    [FieldOffset(0xA4)]
    [Source("copied from Gconfig_WaterQuality.interactionEnabled")]
    public bool WaterInteractionEnabled;

    [FieldOffset(0xA5)]
    [Source("copied from Gconfig_ShaderQuality.sssEnabled")]
    public bool SubsurfaceScatteringEnabled;

    [FieldOffset(0xA6)]
    [Source("copied from Gconfig_ShaderQuality.tessellationEnabled")]
    public bool TessellationEnabled;

    [FieldOffset(0xA7)]
    [Source("copied from Gconfig_ShaderQuality.highPrecisionNormalEnabled")]
    public bool HighPrecisionNormalsEnabled;

    [FieldOffset(0xA8)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogEnabled")]
    public bool VolumetricFogEnabled;

    [FieldOffset(0xA9)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogShadowEnabled")]
    public bool VolumetricFogShadowEnabled;

    /// <summary>Added to the number of fog shadow samples, which then stays within 1 to 32.</summary>
    [FieldOffset(0xAC)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogShadowSampleCountBias")]
    public int VolumetricFogShadowSampleBias;

    /// <summary>Multiplies the distance up to which local lights light the fog.</summary>
    [FieldOffset(0xB0)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogLocalLightDistScale")]
    public float VolumetricFogLightDistanceScale;

    /// <summary>The fog grid's width and height are multiplied by this and divided by the next value; at least 16 cells.</summary>
    [FieldOffset(0xB4)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogVolueSizeScaler")]
    public uint VolumetricFogSizeMultiplier;

    [FieldOffset(0xB8)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogVolueSizeDivider")]
    public uint VolumetricFogSizeDivider;

    /// <summary>The fog grid's depth slices are multiplied by this and divided by the next value; at least 4 slices.</summary>
    [FieldOffset(0xBC)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogVolumeDepthScaler")]
    public uint VolumetricFogDepthMultiplier;

    [FieldOffset(0xC0)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogVolumeDepthDivider")]
    public uint VolumetricFogDepthDivider;

    [FieldOffset(0xC4)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogVolumeEnabled")]
    public bool FogVolumesEnabled;

    /// <summary>0, 1 or 2 as in the param.</summary>
    [FieldOffset(0xC5)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogVolumeResolution")]
    public byte FogVolumeResolution;

    [FieldOffset(0xC6)]
    [Source("set when Gconfig_VolumetricEffectQuality.fogVolumeUpScaleType is 2")]
    public bool FogVolumeUpscaleIsType2;

    [FieldOffset(0xC7)]
    [Source("set when Gconfig_VolumetricEffectQuality.fogVolumeUpScaleType is 0 or 1")]
    public bool FogVolumeUpscaleIsNotType2;

    /// <summary>0 to 3 as in the param.</summary>
    [FieldOffset(0xC8)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogVolumeEdgeCorrectionLevel")]
    public byte FogVolumeEdgeCorrectionLevel;

    /// <summary>Added to the sample count of each fog volume, which stays between 8 and 64; 0 changes nothing.</summary>
    [FieldOffset(0xC9)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogVolumeRayMarcingSampleCountOffset; 1A3A380 and 1A3AAB0 add it as a signed number to the ray marching sample count of a fog volume")]
    public sbyte FogVolumeSampleOffset;

    [FieldOffset(0xCA)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogVolumeShadowEnabled")]
    public bool FogVolumeShadowEnabled;

    [FieldOffset(0xCB)]
    [Source("copied from Gconfig_VolumetricEffectQuality.fogVolumeForceShadowing")]
    public bool FogVolumeForceShadow;

    [FieldOffset(0xCC)]
    [Source("copied from Gconfig_RaytracingQuality.enabled")]
    public bool RaytracingEnabled;

    [FieldOffset(0xCD)]
    [Source("copied from Gconfig_RaytracingQuality.dirLightShadowEnabled")]
    public bool RaytracedSunShadowEnabled;

    [FieldOffset(0xCE)]
    [Source("copied from Gconfig_RaytracingQuality.aoEnabled")]
    public bool RaytracedAoEnabled;

    /// <summary>Multiplies the number of sun shadow rays.</summary>
    [FieldOffset(0xD0)]
    [Source("copied from Gconfig_RaytracingQuality.dirLightShadowRaySampleScale")]
    public float RaytracedShadowRayScale;

    /// <summary>Added to the number of sun shadow rays, which then stays within 1 to 16.</summary>
    [FieldOffset(0xD4)]
    [Source("copied from Gconfig_RaytracingQuality.dirLightShadowRaySampleOffset")]
    public float RaytracedShadowRayOffset;

    /// <summary>Multiplies the number of ambient occlusion rays.</summary>
    [FieldOffset(0xD8)]
    [Source("copied from Gconfig_RaytracingQuality.aoRaySampleScale")]
    public float RaytracedAoRayScale;

    /// <summary>Added to the number of ambient occlusion rays, which then stays within 1 to 32.</summary>
    [FieldOffset(0xDC)]
    [Source("copied from Gconfig_RaytracingQuality.aoRaySampleOffset")]
    public float RaytracedAoRayOffset;

    /// <summary>Multiplies the angle of the sun shadow cone.</summary>
    [FieldOffset(0xE0)]
    [Source("copied from Gconfig_RaytracingQuality.dirLightShadowConeScale")]
    public float RaytracedShadowConeScale;

    /// <summary>Multiplies the distance up to which ray-traced results are blended in.</summary>
    [FieldOffset(0xE4)]
    [Source("copied from Gconfig_RaytracingQuality.compositeDistScale")]
    public float RaytracingCompositeDistanceScale;
}
