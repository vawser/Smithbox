using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXBS::GXToneMapFilter points to at 0x28. It has no vtable, so the game doesn't tell its name. Draws shafts of light from bright parts of the sky. The settings are the blended GPARAM values "LightShaft".</summary>
[GameClass("GXBS::GXToneMapFilter+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct GXLightShaftFilter
{
    [FieldOffset(0x0)]
    [Source("2578930 makes it with 70h bytes; 2578230 and 25784F0 fill it")]
    public nint ConstantBuffer;

    [FieldOffset(0x10)]
    [Source("2578930 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0x18)]
    [Source("2578930 makes it from DynamicResolutionVertexShader")]
    public nint DynamicResolutionInputLayout;

    [FieldOffset(0x20)]
    [Source("2578930 loads \"ToneMapVS\"")]
    public nint VertexShader;

    [FieldOffset(0x28)]
    [Source("2578930 loads \"ToneMapDynamicResolutionVS\"")]
    public nint DynamicResolutionVertexShader;

    /// <summary>Shaders that find the sky, each normal and downsampling: plain, with transparent parts held back, mask only and with mask.</summary>
    [FieldOffset(0x30)]
    [Source("2578930 loads the shaders listed at 4D70A00, the first eight are \"LightShaft_DetectSky\"")]
    public fixed ulong DetectSkyPixelShaders[8];

    /// <summary>Blurs the sky away from the light.</summary>
    [FieldOffset(0x70)]
    [Source("2578930 loads \"LightShaft_SkyMaskBlurPS\", ninth of the list at 4D70A00")]
    public nint SkyMaskBlurPixelShader;

    /// <summary>Blurs the sky along parallel lines, for a light far off to the side.</summary>
    [FieldOffset(0x78)]
    [Source("2578930 loads \"LightShaft_SkyMaskBlurParallelPS\", tenth of the list at 4D70A00")]
    public nint ParallelBlurPixelShader;

    /// <summary>Mixes the two kinds of blur.</summary>
    [FieldOffset(0x80)]
    [Source("2578930 loads \"LightShaft_SkyMaskBlurParallelBlendPS\", eleventh of the list at 4D70A00")]
    public nint ParallelBlendBlurPixelShader;

    /// <summary>Copies the scene into TransparentSceneTarget.</summary>
    [FieldOffset(0x88)]
    [Source("2578930 loads \"LightShaft_CopyScenePS\", twelfth of the list at 4D70A00")]
    public nint CopyScenePixelShader;

    /// <summary>Adds the shafts to the bloom image.</summary>
    [FieldOffset(0x90)]
    [Source("2578930 loads \"LightShaft_CompositePS\"; 2577F10 draws with it")]
    public nint CompositePixelShader;

    [FieldOffset(0x98)]
    [Source("2578930 stores the manager it loads the shaders from")]
    public GXPostProcessManager* PostProcessManager;

    [FieldOffset(0xA0)]
    [Source("2578B60 copies the setting; label Enable in 257D560")]
    public bool IsEnabled;

    /// <summary>Up and down angle of the light in radians. Used when UsesSceneLight is false.</summary>
    [FieldOffset(0xA4)]
    [Source("2578B60; label Angle, first value; 2578E00 turns the direction by it")]
    public float LightPitch;

    /// <summary>Compass angle of the light in radians. Used when UsesSceneLight is false.</summary>
    [FieldOffset(0xA8)]
    [Source("2578B60; label Angle, second value; 2578E00 turns the direction by it")]
    public float LightYaw;

    /// <summary>Whether the direction comes from a light of the scene instead of LightPitch and LightYaw.</summary>
    [FieldOffset(0xAC)]
    [Source("2578B60; label EnableRefLight; 2578E00 then asks 235EBE0 for a light by its IDs")]
    public bool UsesSceneLight;

    /// <summary>Light bank of the scene light in the settings blended from.</summary>
    [FieldOffset(0xB0)]
    [Source("2578B60; label LightBankId; 2578E00 passes it to 235EBE0")]
    public uint FromLightBankId;

    /// <summary>Light in FromLightBankId.</summary>
    [FieldOffset(0xB4)]
    [Source("2578B60; label LightId in 257D560")]
    public uint FromLightId;

    /// <summary>Light bank of the scene light in the settings blended to.</summary>
    [FieldOffset(0xB8)]
    [Source("2578B60 copies it; 2594DA0 fills it from the settings blended to")]
    public uint ToLightBankId;

    /// <summary>Light in ToLightBankId.</summary>
    [FieldOffset(0xBC)]
    [Source("2578B60 copies it; 2594DA0 fills it from the settings blended to")]
    public uint ToLightId;

    /// <summary>0 is the from light, 1 the to light.</summary>
    [FieldOffset(0xC0)]
    [Source("2578B60 copies it; 2594DA0 stores the blend between the two settings there")]
    public float LightBlend;

    [FieldOffset(0xC8)]
    [Source("2578B60; label HighQualitySkyMask")]
    public bool IsHighQualitySkyMask;

    /// <summary>Where the sky is found: 0 scene depth, 1 depth before the transparent things, 2 water.</summary>
    [FieldOffset(0xCC)]
    [Source("2578B60; label SkyMaskMode with SceneDepth, PreTransparentDepth and Water in 257D560; 2578E00 makes SkyMaskTarget when it is not 0")]
    public int SkyMaskMode;

    /// <summary>Keeps transparent things such as effects from making light shafts.</summary>
    [FieldOffset(0xD0)]
    [Source("2578B60; label SuppressTransparent in 257D560; 2578E00 makes TransparentSceneTarget when it is set")]
    public bool SuppressesTransparent;

    [FieldOffset(0xD4)]
    [Source("2578B60; label MaskDepthThreshold")]
    public float MaskDepthThreshold;

    [FieldOffset(0xD8)]
    [Source("2578B60; label SkyMaskSizeAngle")]
    public float SkyMaskSizeAngle;

    [FieldOffset(0xDC)]
    [Source("2578B60; label SkyMaskCenterPower")]
    public float SkyMaskCenterPower;

    /// <summary>Colour the sky is multiplied by, one byte per channel.</summary>
    [FieldOffset(0xE0)]
    [Source("2578B60 packs the colour; label Sky Multiply Color")]
    public uint SkyMultiplyColor;

    [FieldOffset(0xE4)]
    [Source("2578B60 copies the fourth value of Sky Multiply Color; 2578E00 multiplies it by LightShaftFade")]
    public float SkyMultiplyIntensity;

    /// <summary>Colour added to the sky, one byte per channel.</summary>
    [FieldOffset(0xE8)]
    [Source("2578B60 packs the colour; label Sky Add Color")]
    public uint SkyAddColor;

    [FieldOffset(0xEC)]
    [Source("2578B60 copies the fourth value of Sky Add Color; 2578E00 multiplies it by LightShaftFade")]
    public float SkyAddIntensity;

    [FieldOffset(0xF0)]
    [Source("2578B60; label SkyColorSaturate")]
    public float SkyColorSaturation;

    [FieldOffset(0xF4)]
    [Source("2578B60; label SkyColorThreshold")]
    public float SkyColorThreshold;

    /// <summary>How much SkyAddColor follows the exposure.</summary>
    [FieldOffset(0xF8)]
    [Source("2578B60; label ExposureInfluenceRate AddColor")]
    public float AddColorExposureInfluence;

    /// <summary>Angle at which the shafts begin to turn parallel.</summary>
    [FieldOffset(0xFC)]
    [Source("2578B60; label Parallel mode begin ang")]
    public float ParallelBeginAngle;

    [FieldOffset(0x100)]
    [Source("2578B60; label Parallel mode end ang")]
    public float ParallelEndAngle;

    /// <summary>Angle in radians at which the shafts begin to fade out.</summary>
    [FieldOffset(0x104)]
    [Source("2578B60; label Fade out begin ang")]
    public float FadeOutBeginAngle;

    /// <summary>Angle in radians at which the shafts are gone.</summary>
    [FieldOffset(0x108)]
    [Source("2578B60; label Fade out end ang")]
    public float FadeOutEndAngle;

    [FieldOffset(0x10C)]
    [Source("2578B60; label ShaftBlurRange")]
    public float ShaftBlurRange;

    [FieldOffset(0x110)]
    [Source("2578B60; label ShaftBlurRange for Parallel")]
    public float ParallelShaftBlurRange;

    [FieldOffset(0x114)]
    [Source("2578B60; label ShaftBlurFallOff")]
    public float ShaftBlurFallOff;

    [FieldOffset(0x118)]
    [Source("2578B60; label ShaftBlurCount")]
    public int ShaftBlurCount;

    [FieldOffset(0x120)]
    [Source("2309560 passes the picture's width; 2578E00 makes SkyMaskTarget with half of it")]
    public int Width;

    [FieldOffset(0x124)]
    [Source("2578930 copies the size it is given to 120; 2578E00 makes SkyMaskTarget with half of it")]
    public int Height;

    /// <summary>Image the shafts are drawn in, shared with the bloom.</summary>
    [FieldOffset(0x128)]
    [Source("2309560 passes the first entry of BloomBlurTargets; 2577F10 reads the shafts from it")]
    public GXRenderTarget2D* ShaftTarget;

    /// <summary>Help image for the blur, shared with the bloom.</summary>
    [FieldOffset(0x130)]
    [Source("2309560 passes the second entry of BloomBlurTargets")]
    public GXRenderTarget2D* BlurTarget;

    [FieldOffset(0x138)]
    [Source("2578930 sets it, 25786C0 frees everything and clears it")]
    public bool IsCreated;

    /// <summary>When true, the settings above keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x139)]
    [Source("2578B60 copies the settings only while it is 0")]
    public bool IgnoresSettings;

    /// <summary>Mask that says where the sky is.</summary>
    [FieldOffset(0x140)]
    [Source("2578E00 makes it at half size when SkyMaskMode is not 0, 2578B60 frees it otherwise")]
    public GXRenderTarget2D* SkyMaskTarget;

    /// <summary>Picture that lets the filter tell transparent things from the sky.</summary>
    [FieldOffset(0x148)]
    [Source("2578E00 makes it at half size with colour when SuppressesTransparent is set, 2578B60 frees it otherwise")]
    public GXRenderTarget2D* TransparentSceneTarget;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 10; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;
}
