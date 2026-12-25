using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXBS::GXToneMapFilter points to at 0x28. It has no vtable, so the game doesn't tell its name. Draws shafts of light from bright parts of the sky. The settings are the blended GPARAM values "LightShaft".</summary>
[GameClass("GXBS::GXToneMapFilter+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct GXLightShaftFilter
{
    [FieldOffset(0x0)]
    [Source("1C826B0 makes it with 70h bytes; 1C82200 and 1C82370 fill it")]
    public nint ConstantBuffer;

    [FieldOffset(0x10)]
    [Source("1C826B0 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0x18)]
    [Source("1C826B0 makes it from DynamicResolutionVertexShader")]
    public nint DynamicResolutionInputLayout;

    [FieldOffset(0x20)]
    [Source("1C826B0 loads \"ToneMapVS\"")]
    public nint VertexShader;

    [FieldOffset(0x28)]
    [Source("1C826B0 loads \"ToneMapDynamicResolutionVS\"")]
    public nint DynamicResolutionVertexShader;

    /// <summary>Shaders that find the sky: plain and downsampling, each normal, mask only and with mask.</summary>
    [FieldOffset(0x30)]
    [Source("1C826B0 loads the six \"LightShaft_DetectSky\" names from 3C2CF90; 1C82D40 picks one")]
    public fixed ulong DetectSkyPixelShaders[6];

    /// <summary>Blurs the sky away from the light.</summary>
    [FieldOffset(0x60)]
    [Source("1C826B0 loads \"LightShaft_SkyMaskBlurPS\"")]
    public nint SkyMaskBlurPixelShader;

    /// <summary>Blurs the sky along parallel lines, for a light far off to the side.</summary>
    [FieldOffset(0x68)]
    [Source("1C826B0 loads \"LightShaft_SkyMaskBlurParallelPS\"")]
    public nint ParallelBlurPixelShader;

    /// <summary>Mixes the two kinds of blur.</summary>
    [FieldOffset(0x70)]
    [Source("1C826B0 loads \"LightShaft_SkyMaskBlurParallelBlendPS\"")]
    public nint ParallelBlendBlurPixelShader;

    /// <summary>Adds the shafts to the bloom image.</summary>
    [FieldOffset(0x78)]
    [Source("1C826B0 loads \"LightShaft_CompositePS\"; 1C81EE0 draws with it")]
    public nint CompositePixelShader;

    [FieldOffset(0x80)]
    [Source("1C826B0 stores the manager it loads the shaders from")]
    public GXPostProcessManager* PostProcessManager;

    [FieldOffset(0x88)]
    [Source("1C82810 copies the setting; label Enable in 1BAA6B0")]
    public bool IsEnabled;

    /// <summary>Up and down angle of the light in radians. Used when UsesSceneLight is false.</summary>
    [FieldOffset(0x8C)]
    [Source("1C82810; label Angle, first value; 1C82A30 turns the direction by it")]
    public float LightPitch;

    /// <summary>Compass angle of the light in radians. Used when UsesSceneLight is false.</summary>
    [FieldOffset(0x90)]
    [Source("1C82810; label Angle, second value; 1C82A30 turns the direction by it")]
    public float LightYaw;

    /// <summary>Whether the direction comes from a light of the scene instead of LightPitch and LightYaw.</summary>
    [FieldOffset(0x94)]
    [Source("1C82810; label EnableRefLight; 1C82A30 then asks 1A439C0 for a light by its IDs")]
    public bool UsesSceneLight;

    /// <summary>Light bank of the scene light in the settings blended from.</summary>
    [FieldOffset(0x98)]
    [Source("1C82810; label LightBankId; 1C82A30 passes it to 1A439C0")]
    public uint FromLightBankId;

    /// <summary>Light in FromLightBankId.</summary>
    [FieldOffset(0x9C)]
    [Source("1C82810; label LightId in 1BAA6B0")]
    public uint FromLightId;

    /// <summary>Light bank of the scene light in the settings blended to.</summary>
    [FieldOffset(0xA0)]
    [Source("1C82810 copies it; 1B99530 fills it from the settings blended to")]
    public uint ToLightBankId;

    /// <summary>Light in ToLightBankId.</summary>
    [FieldOffset(0xA4)]
    [Source("1C82810 copies it; 1B99530 fills it from the settings blended to")]
    public uint ToLightId;

    /// <summary>0 is the from light, 1 the to light.</summary>
    [FieldOffset(0xA8)]
    [Source("1C82810 copies it; 1B99530 stores the blend between the two settings there")]
    public float LightBlend;

    [FieldOffset(0xB0)]
    [Source("1C82810; label HighQualitySkyMask")]
    public bool IsHighQualitySkyMask;

    /// <summary>How the sky is found; 0 works without a separate mask image.</summary>
    [FieldOffset(0xB4)]
    [Source("1C82810; label SkyMaskMode; 1C82A30 makes SkyMaskTarget when it is not 0")]
    public int SkyMaskMode;

    [FieldOffset(0xB8)]
    [Source("1C82810; label MaskDepthThreshold")]
    public float MaskDepthThreshold;

    [FieldOffset(0xBC)]
    [Source("1C82810; label SkyMaskSizeAngle")]
    public float SkyMaskSizeAngle;

    [FieldOffset(0xC0)]
    [Source("1C82810; label SkyMaskCenterPower")]
    public float SkyMaskCenterPower;

    /// <summary>Colour the sky is multiplied by, one byte per channel.</summary>
    [FieldOffset(0xC4)]
    [Source("1C82810 packs the colour; label Sky Multiply Color")]
    public uint SkyMultiplyColor;

    [FieldOffset(0xC8)]
    [Source("1C82810 copies the fourth value of Sky Multiply Color; 1C82A30 multiplies it by LightShaftFade")]
    public float SkyMultiplyIntensity;

    /// <summary>Colour added to the sky, one byte per channel.</summary>
    [FieldOffset(0xCC)]
    [Source("1C82810 packs the colour; label Sky Add Color")]
    public uint SkyAddColor;

    [FieldOffset(0xD0)]
    [Source("1C82810 copies the fourth value of Sky Add Color; 1C82A30 multiplies it by LightShaftFade")]
    public float SkyAddIntensity;

    [FieldOffset(0xD4)]
    [Source("1C82810; label SkyColorSaturate")]
    public float SkyColorSaturation;

    [FieldOffset(0xD8)]
    [Source("1C82810; label SkyColorThreshold")]
    public float SkyColorThreshold;

    /// <summary>How much SkyAddColor follows the exposure.</summary>
    [FieldOffset(0xDC)]
    [Source("1C82810; label ExposureInfluenceRate AddColor")]
    public float AddColorExposureInfluence;

    /// <summary>Angle at which the shafts begin to turn parallel.</summary>
    [FieldOffset(0xE0)]
    [Source("1C82810; label Parallel mode begin ang")]
    public float ParallelBeginAngle;

    [FieldOffset(0xE4)]
    [Source("1C82810; label Parallel mode end ang")]
    public float ParallelEndAngle;

    /// <summary>Angle in radians at which the shafts begin to fade out.</summary>
    [FieldOffset(0xE8)]
    [Source("1C82810; label Fade out begin ang, shown times 57.29578")]
    public float FadeOutBeginAngle;

    /// <summary>Angle in radians at which the shafts are gone.</summary>
    [FieldOffset(0xEC)]
    [Source("1C82810; label Fade out end ang, shown times 57.29578")]
    public float FadeOutEndAngle;

    [FieldOffset(0xF0)]
    [Source("1C82810; label ShaftBlurRange")]
    public float ShaftBlurRange;

    [FieldOffset(0xF4)]
    [Source("1C82810; label ShaftBlurRange for Parallel")]
    public float ParallelShaftBlurRange;

    [FieldOffset(0xF8)]
    [Source("1C82810; label ShaftBlurFallOff")]
    public float ShaftBlurFallOff;

    [FieldOffset(0xFC)]
    [Source("1C82810; label ShaftBlurCount")]
    public int ShaftBlurCount;

    [FieldOffset(0x100)]
    [Source("1B90B10 passes the picture's width; 1C82A30 makes SkyMaskTarget with half of it")]
    public int Width;

    [FieldOffset(0x104)]
    [Source("1B90B10 passes the picture's height; 1C82A30 makes SkyMaskTarget with half of it")]
    public int Height;

    /// <summary>Image the shafts are drawn in, shared with the bloom.</summary>
    [FieldOffset(0x108)]
    [Source("1B90B10 passes the first entry of BloomBlurTargets; 1C81EE0 reads the shafts from it")]
    public GXRenderTarget2D* ShaftTarget;

    /// <summary>Help image for the blur, shared with the bloom.</summary>
    [FieldOffset(0x110)]
    [Source("1B90B10 passes the second entry of BloomBlurTargets")]
    public GXRenderTarget2D* BlurTarget;

    [FieldOffset(0x118)]
    [Source("1C826B0 sets it, 1C824D0 frees everything and clears it")]
    public bool IsCreated;

    /// <summary>When true, the settings above keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x119)]
    [Source("1C82810 copies the settings only while it is 0")]
    public bool IgnoresSettings;

    /// <summary>Mask that says where the sky is.</summary>
    [FieldOffset(0x120)]
    [Source("1C82A30 makes it at half size when SkyMaskMode is not 0, 1C82810 frees it otherwise")]
    public GXRenderTarget2D* SkyMaskTarget;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 10; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;
}
