using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXBS::GXToneMapFilter points to at 0x28. It has no vtable, so the game doesn't tell its name. Draws shafts of light from bright parts of the sky. The settings are the blended GPARAM values "LightShaft".</summary>
[GameClass("GXBS::GXToneMapFilter+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct GXLightShaftFilter
{
    [FieldOffset(0x0)]
    [Source("3A91E0 makes it with 70h bytes; 3A9B80 and 3AA0D0 fill it")]
    public nint ConstantBuffer;

    [FieldOffset(0x10)]
    [Source("3A91E0 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0x18)]
    [Source("3A91E0 loads \"ToneMapVS\"")]
    public nint VertexShader;

    /// <summary>Shaders that find the sky. Every second one also shrinks the picture; the pairs are: plain, mask only, water mask, with a mask.</summary>
    [FieldOffset(0x20)]
    [Source("3A91E0 loads the eight \"LightShaft_DetectSky\" shaders into it")]
    public fixed ulong DetectSkyPixelShaders[8];

    /// <summary>Blurs the sky away from the light.</summary>
    [FieldOffset(0x60)]
    [Source("3A91E0 loads \"LightShaft_SkyMaskBlurPS\"")]
    public nint SkyMaskBlurPixelShader;

    /// <summary>Blurs the sky along parallel lines, for a light far off to the side.</summary>
    [FieldOffset(0x68)]
    [Source("3A91E0 loads \"LightShaft_SkyMaskBlurParallelPS\"")]
    public nint ParallelBlurPixelShader;

    /// <summary>Mixes the two kinds of blur.</summary>
    [FieldOffset(0x70)]
    [Source("3A91E0 loads \"LightShaft_SkyMaskBlurParallelBlendPS\"")]
    public nint ParallelBlendBlurPixelShader;

    /// <summary>Adds the shafts to the bloom image.</summary>
    [FieldOffset(0x78)]
    [Source("3A91E0 loads \"LightShaft_CompositePS\"; 3A9DB0 draws with it")]
    public nint CompositePixelShader;

    [FieldOffset(0x80)]
    [Source("3A91E0 stores the manager it loads the shaders from")]
    public GXPostProcessManager* PostProcessManager;

    [FieldOffset(0x88)]
    [Source("3A9960 copies it from the settings labelled in 2B3900; label Enable")]
    public bool IsEnabled;

    /// <summary>Up and down angle of the light in radians. Used when UsesSceneLight is false.</summary>
    [FieldOffset(0x8C)]
    [Source("3A9960; label Angle in 2B3900, first value")]
    public float LightPitch;

    /// <summary>Compass angle of the light in radians. Used when UsesSceneLight is false.</summary>
    [FieldOffset(0x90)]
    [Source("3A9960; label Angle in 2B3900, second value")]
    public float LightYaw;

    /// <summary>Whether the direction comes from a light of the scene instead of LightPitch and LightYaw.</summary>
    [FieldOffset(0x94)]
    [Source("3A9960; label EnableRefLight in 2B3900")]
    public bool UsesSceneLight;

    /// <summary>Light bank of the scene light in the settings blended from.</summary>
    [FieldOffset(0x98)]
    [Source("3A9960; label LightBankId in 2B3900")]
    public uint FromLightBankId;

    /// <summary>Light in FromLightBankId.</summary>
    [FieldOffset(0x9C)]
    [Source("3A9960; label LightId in 2B3900")]
    public uint FromLightId;

    /// <summary>Light bank of the scene light in the settings blended to.</summary>
    [FieldOffset(0xA0)]
    [Source("3A9960; 2B7580 fills it from the settings blended to")]
    public uint ToLightBankId;

    /// <summary>Light in ToLightBankId.</summary>
    [FieldOffset(0xA4)]
    [Source("3A9960; 2B7580 fills it from the settings blended to")]
    public uint ToLightId;

    /// <summary>0 is the from light, 1 the to light.</summary>
    [FieldOffset(0xA8)]
    [Source("3A9960; 2B7580 stores the blend between the two settings there")]
    public float LightBlend;

    [FieldOffset(0xB0)]
    [Source("3A9960; label HighQualitySkyMask in 2B3900")]
    public bool IsHighQualitySkyMask;

    /// <summary>How the sky is found; 0 works without a separate mask image.</summary>
    [FieldOffset(0xB4)]
    [Source("3A9960 copies it from the settings and gives SkyMaskTarget back when it is 0")]
    public int SkyMaskMode;

    [FieldOffset(0xB8)]
    [Source("3A9960; label MaskDepthThreshold in 2B3900")]
    public float MaskDepthThreshold;

    [FieldOffset(0xBC)]
    [Source("3A9960; label SkyMaskSizeAngle in 2B3900")]
    public float SkyMaskSizeAngle;

    [FieldOffset(0xC0)]
    [Source("3A9960; label SkyMaskCenterPower in 2B3900")]
    public float SkyMaskCenterPower;

    /// <summary>Colour the sky is multiplied by, one byte per channel.</summary>
    [FieldOffset(0xC4)]
    [Source("3A9960 packs the colour; label Sky Multiply Colour in 2B3900")]
    public uint SkyMultiplyColor;

    [FieldOffset(0xC8)]
    [Source("3A9960 copies the fourth value of Sky Multiply Color")]
    public float SkyMultiplyIntensity;

    /// <summary>Colour added to the sky, one byte per channel.</summary>
    [FieldOffset(0xCC)]
    [Source("3A9960 packs the colour; label Sky Add Colour in 2B3900")]
    public uint SkyAddColor;

    [FieldOffset(0xD0)]
    [Source("3A9960 copies the fourth value of Sky Add Color")]
    public float SkyAddIntensity;

    [FieldOffset(0xD4)]
    [Source("3A9960; label SkyColorSaturate in 2B3900")]
    public float SkyColorSaturation;

    [FieldOffset(0xD8)]
    [Source("3A9960; label SkyColorThreshold in 2B3900")]
    public float SkyColorThreshold;

    /// <summary>How much SkyAddColor follows the exposure.</summary>
    [FieldOffset(0xDC)]
    [Source("3A9960; label ExposureInfluenceRate AddColor in 2B3900")]
    public float AddColorExposureInfluence;

    /// <summary>Angle at which the shafts begin to turn parallel.</summary>
    [FieldOffset(0xE0)]
    [Source("3A9960; label Parallel mode begin ang in 2B3900")]
    public float ParallelBeginAngle;

    [FieldOffset(0xE4)]
    [Source("3A9960; label Parallel mode end ang in 2B3900")]
    public float ParallelEndAngle;

    /// <summary>Angle in radians at which the shafts begin to fade out.</summary>
    [FieldOffset(0xE8)]
    [Source("3A9960; label Fade out begin ang in 2B3900, shown times 57.29578")]
    public float FadeOutBeginAngle;

    /// <summary>Angle in radians at which the shafts are gone.</summary>
    [FieldOffset(0xEC)]
    [Source("3A9960; label Fade out end ang in 2B3900, shown times 57.29578")]
    public float FadeOutEndAngle;

    [FieldOffset(0xF0)]
    [Source("3A9960; label ShaftBlurRange in 2B3900")]
    public float ShaftBlurRange;

    [FieldOffset(0xF4)]
    [Source("3A9960; label ShaftBlurRange for Parallel in 2B3900")]
    public float ParallelShaftBlurRange;

    [FieldOffset(0xF8)]
    [Source("3A9960; label ShaftBlurFallOff in 2B3900")]
    public float ShaftBlurFallOff;

    [FieldOffset(0xFC)]
    [Source("3A9960; label ShaftBlurCount in 2B3900")]
    public int ShaftBlurCount;

    [FieldOffset(0x100)]
    [Source("24EB90 passes the picture's width to 3A91E0")]
    public int Width;

    [FieldOffset(0x104)]
    [Source("24EB90 passes the picture's height to 3A91E0")]
    public int Height;

    /// <summary>Image the shafts are drawn in, shared with the bloom.</summary>
    [FieldOffset(0x108)]
    [Source("24EB90 passes the first entry of BloomBlurTargets; 3A9DB0 reads the shafts from it")]
    public GXRenderTarget2D* ShaftTarget;

    /// <summary>Help image for the blur, shared with the bloom.</summary>
    [FieldOffset(0x110)]
    [Source("24EB90 passes the second entry of BloomBlurTargets")]
    public GXRenderTarget2D* BlurTarget;

    [FieldOffset(0x118)]
    [Source("3A91E0 sets it, 3A93B0 frees everything and clears it")]
    public bool IsCreated;

    /// <summary>When true, the settings above keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x119)]
    [Source("3A9960 copies the settings only while it is 0")]
    public bool IgnoresSettings;

    /// <summary>Mask that says where the sky is.</summary>
    [FieldOffset(0x120)]
    [Source("3A9960 keeps it only while SkyMaskMode needs it; 3A9150 releases it")]
    public GXRenderTarget2D* SkyMaskTarget;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 10; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;
}
