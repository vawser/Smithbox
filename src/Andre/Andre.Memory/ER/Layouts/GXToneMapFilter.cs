using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXToneMapFilter. The final image step: exposure, bloom, colour adjustments, chromatic aberration, feedback blur and vignette. The settings are the blended GPARAM values of the current map area.</summary>
[GameClass("GXBS::GXToneMapFilter", Vtable = 0x303DBF8, Size = 0xE20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE20)]
public unsafe struct GXToneMapFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x19)]
    public byte Unk_19;

    [FieldOffset(0x1A)]
    public byte Unk_1A;

    [FieldOffset(0x1B)]
    public byte Unk_1B;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x28)]
    public GXToneMapFilter_28* Unk_28;

    /// <summary>Exposure in stops: +1 doubles the brightness.</summary>
    [FieldOffset(0x30)]
    [Source("1B91C90 copies the field labelled Exposure (1BA41E0); 1B91E20 uses 2^value")]
    public float Exposure;

    /// <summary>The exposure scale is divided by this value.</summary>
    [FieldOffset(0x34)]
    [Source("1B91E20: exposure scale = 2^Exposure / this value")]
    public float ExposureDivisor;

    /// <summary>0 Filmic, 3 Reinhard, 4 RGBM, 5 Copy, 6 Gamma, 7 Sensitometric, 8 ReinhardEx.</summary>
    [FieldOffset(0x50)]
    [Source("1B91C90; label ToneMapMode and its value list in 1BA41E0")]
    public int ToneMapMode;

    [FieldOffset(0x54)]
    [Source("1B91C90; label FilmicContrast")]
    public float FilmicContrast;

    [FieldOffset(0x58)]
    [Source("1B91C90; label ReinhardContrast")]
    public float ReinhardContrast;

    [FieldOffset(0x5C)]
    [Source("1B91C90; label ReinhardWhiteBalance")]
    public float ReinhardWhiteBalance;

    /// <summary>Whether the image brightness adapts to the scene like an eye does.</summary>
    [FieldOffset(0x68)]
    [Source("1B91C90; label Enable AutoExposure")]
    public bool IsAutoExposureEnabled;

    /// <summary>The brightness auto exposure aims for.</summary>
    [FieldOffset(0x6C)]
    [Source("1B91C90; label AutoExposure Middle Gray")]
    public float AutoExposureMiddleGray;

    /// <summary>How fast auto exposure adapts to a brighter scene.</summary>
    [FieldOffset(0x70)]
    [Source("1B91C90; label LightAdapt Speed")]
    public float LightAdaptSpeed;

    /// <summary>How fast auto exposure adapts to a darker scene.</summary>
    [FieldOffset(0x74)]
    [Source("1B91C90; label DarkAdapt Speed")]
    public float DarkAdaptSpeed;

    /// <summary>How much more the middle of the screen counts for auto exposure.</summary>
    [FieldOffset(0x78)]
    [Source("1B91C90; label Center Weight")]
    public float CenterWeight;

    /// <summary>The most auto exposure may darken the image, in stops.</summary>
    [FieldOffset(0x7C)]
    [Source("1B91C90; label Adaption Max; 1B91D90 limits positive adaption with it, 1B91E20 then multiplies by 2^-adaption")]
    public float AdaptionMax;

    /// <summary>The most auto exposure may brighten the image, in stops.</summary>
    [FieldOffset(0x80)]
    [Source("1B91C90; label Adaption Min; 1B91D90 limits negative adaption with it, 1B91E20 then multiplies by 2^-adaption")]
    public float AdaptionMin;

    /// <summary>Leaves auto exposure's correction out of the image while on, instead of holding it at its current value.</summary>
    [FieldOffset(0x84)]
    [Source("1B91C90; label FreezeAdaptionFade; 1B91E20 uses 0 as the adaption when set")]
    public bool FreezeAdaptionFade;

    [FieldOffset(0x85)]
    [Source("1B91BF0; label Enable in the bloom panel 1BA7930")]
    public bool IsBloomEnabled;

    /// <summary>Number of blur levels the bloom is built from.</summary>
    [FieldOffset(0x88)]
    [Source("1B91BF0; label GlareNumLevels")]
    public int GlareLevelCount;

    /// <summary>Strength of the bloom.</summary>
    [FieldOffset(0x8C)]
    [Source("1B91BF0; label Glare Luminance")]
    public float GlareLuminance;

    /// <summary>Only pixels brighter than this bloom.</summary>
    [FieldOffset(0x90)]
    [Source("1B91BF0; label Glare Threshold")]
    public float GlareThreshold;

    [FieldOffset(0x94)]
    [Source("1B91BF0; label GlareBloom Alpha")]
    public float GlareBloomAlpha;

    [FieldOffset(0x98)]
    [Source("1B91BF0; label GlareBloom Saturate Ctrl")]
    public float GlareBloomSaturation;

    /// <summary>Scale of the bloom's blur radius.</summary>
    [FieldOffset(0x9C)]
    [Source("1B91BF0; label GlareBloom GaussianRadiusScale")]
    public float GlareBloomRadiusScale;

    [FieldOffset(0xA0)]
    [Source("1B91BF0; label GlareBloom Smooth")]
    public float GlareBloomSmoothness;

    /// <summary>How much of the last frame's bloom is kept, which steadies flickering.</summary>
    [FieldOffset(0xA4)]
    [Source("1B91BF0; label GlareBloom FeedbackWeight")]
    public float GlareBloomFeedbackWeight;

    [FieldOffset(0xA8)]
    [Source("1B91C90; label ColorH")]
    public float ColorHue;

    [FieldOffset(0xAC)]
    [Source("1B91C90; label ColorS")]
    public float ColorSaturation;

    /// <summary>Added to the colour.</summary>
    [FieldOffset(0xB0)]
    [Source("1B91C90; label ColorShift")]
    public Vector4 ColorShift;

    /// <summary>Multiplies the colour.</summary>
    [FieldOffset(0xC0)]
    [Source("1B91C90; label ColorScale")]
    public Vector4 ColorScale;

    [FieldOffset(0xD0)]
    [Source("1B91C90; label ColorV")]
    public float ColorBrightness;

    [FieldOffset(0xD4)]
    [Source("1B91C90; label Contrast")]
    public float Contrast;

    /// <summary>Whether colours split towards the edges of the screen.</summary>
    [FieldOffset(0xD8)]
    [Source("1B91C90; label Enable Chromatic Aberration")]
    public bool IsChromaticAberrationEnabled;

    /// <summary>Amounts of the colour split of chromatic aberration.</summary>
    [FieldOffset(0xDC)]
    [Source("1B91C90; labels ToneLateralDispersion 0 and 1")]
    public fixed float ToneLateralDispersion[2];

    /// <summary>Whether the previous frame is mixed in to leave trails.</summary>
    [FieldOffset(0xFC)]
    [Source("1B91C50; label Enable in the feedback blur panel 1BB0890")]
    public bool IsFeedbackBlurEnabled;

    /// <summary>How much of the previous frame is mixed in.</summary>
    [FieldOffset(0x100)]
    [Source("1B91C50; label FeedbackWeight")]
    public float FeedbackWeight;

    /// <summary>Seconds the feedback weight refers to.</summary>
    [FieldOffset(0x104)]
    [Source("1B91C50; label FeedbackUnitTimeInSeconds")]
    public float FeedbackUnitTime;

    /// <summary>Strength of the darkening at the edges of the screen.</summary>
    [FieldOffset(0x108)]
    [Source("1B91C90; label Vignetting Power")]
    public float VignettingPower;

    [FieldOffset(0x10C)]
    [Source("1B91C90; label Vignetting Range")]
    public float VignettingRange;

    [FieldOffset(0x110)]
    [Source("1B91C90; label Vignetting Shape")]
    public float VignettingShape;

    /// <summary>How much the vignette follows the camera's field of view.</summary>
    [FieldOffset(0x114)]
    [Source("1B91C90; label Vignetting Fov Dependence")]
    public float VignettingFovDependence;

    [FieldOffset(0x390)]
    public byte Unk_390;

    [FieldOffset(0x391)]
    public byte Unk_391;

    [FieldOffset(0x398)]
    public ulong Unk_398;

    [FieldOffset(0x3A8)]
    public ulong Unk_3A8;

    [FieldOffset(0x3B8)]
    public ulong Unk_3B8;

    [FieldOffset(0x3C8)]
    public ulong Unk_3C8;

    [FieldOffset(0x3D0)]
    public ulong Unk_3D0;

    [FieldOffset(0x3D8)]
    public ulong Unk_3D8;

    [FieldOffset(0x3E0)]
    public ulong Unk_3E0;

    [FieldOffset(0x3E8)]
    public ulong Unk_3E8;

    [FieldOffset(0x3F0)]
    public ulong Unk_3F0;

    [FieldOffset(0x3F8)]
    public ulong Unk_3F8;

    [FieldOffset(0x408)]
    public ulong Unk_408;

    [FieldOffset(0x410)]
    public ulong Unk_410;

    [FieldOffset(0x550)]
    public GXTexture2D GXTexture2D;

    [FieldOffset(0x5C0)]
    public GXTexture3D GXTexture3D;

    [FieldOffset(0x620)]
    public GXTexture3D GXTexture3D_620;

    [FieldOffset(0x680)]
    public GXTexture3D GXTexture3D_680;

    [FieldOffset(0x6E0)]
    public GXTexture2D GXTexture2D_6E0;

    /// <summary>When true, the tone map settings above keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x758)]
    [Source("1B91C90 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresToneMapSettings;

    /// <summary>When true, the feedback blur settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x759)]
    [Source("1B91C50 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresFeedbackBlurSettings;

    /// <summary>When true, the bloom settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x75A)]
    [Source("1B91BF0 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresBloomSettings;

    [FieldOffset(0x75C)]
    public byte Unk_75C;

    [FieldOffset(0x75D)]
    public byte Unk_75D;

    [FieldOffset(0x760)]
    public float Unk_760;

    [FieldOffset(0x768)]
    public ulong Unk_768;

    [FieldOffset(0x770)]
    public uint Unk_770;

    [FieldOffset(0x774)]
    public uint Unk_774;

    [FieldOffset(0x778)]
    public ulong Unk_778;

    [FieldOffset(0x780)]
    public ulong Unk_780;

    [FieldOffset(0x788)]
    public ulong Unk_788;

    [FieldOffset(0x790)]
    public ulong Unk_790;

    [FieldOffset(0x798)]
    public ulong Unk_798;

    [FieldOffset(0x7A0)]
    public ulong Unk_7A0;

    [FieldOffset(0x818)]
    public ulong Unk_818;

    [FieldOffset(0x820)]
    public ulong Unk_820;

    [FieldOffset(0x830)]
    public ulong Unk_830;

    [FieldOffset(0x980)]
    public ulong Unk_980;

    [FieldOffset(0xAC0)]
    public uint Unk_AC0;

    [FieldOffset(0xAC4)]
    public byte Unk_AC4;

    [FieldOffset(0xAD0)]
    public ulong Unk_AD0;

    /// <summary>Auto exposure's current correction in stops, before the limits. Above 0 darkens the image, below 0 brightens it.</summary>
    [FieldOffset(0xC90)]
    [Source("1B97C80 reads it back from the graphics card, 1B91E20 limits it with Adaption Max/Min and uses 2^-value")]
    public float Adaption;

    /// <summary>The factor the image brightness is multiplied by this frame.</summary>
    [FieldOffset(0xC94)]
    [Source("1B91E20: 2^Exposure / ExposureDivisor * 2^-LimitedAdaption")]
    public float ExposureScale;

    [FieldOffset(0xC98)]
    public float Unk_C98;

    /// <summary>Frames left in which Adaption is cleared. It has no effect while auto exposure is on.</summary>
    [FieldOffset(0xC9C)]
    [Source("1B91E20 counts it down each frame and sets Adaption to 0 while it is above 0 and auto exposure is off")]
    public uint AdaptionResetFrames;

    [FieldOffset(0xCA0)]
    public ushort Unk_CA0;

    [FieldOffset(0xCA4)]
    public uint Unk_CA4;

    [FieldOffset(0xCB0)]
    public byte Unk_CB0;

    [FieldOffset(0xCB4)]
    public uint Unk_CB4;

    [FieldOffset(0xCC0)]
    public uint Unk_CC0;

    [FieldOffset(0xCC4)]
    public ushort Unk_CC4;

    [FieldOffset(0xCC6)]
    public byte Unk_CC6;

    [FieldOffset(0xCC8)]
    public ulong Unk_CC8;

    /// <summary>Auto exposure's correction in stops, after the limits. Above 0 darkens the image, below 0 brightens it.</summary>
    [FieldOffset(0xCD0)]
    [Source("1B91E20 stores the result of 1B91D90 (soft limit by Adaption Max/Min)")]
    public float LimitedAdaption;

    [FieldOffset(0xCD8)]
    public ulong Unk_CD8;

    [FieldOffset(0xCE0)]
    public ulong Unk_CE0;

    [FieldOffset(0xCE8)]
    public ulong Unk_CE8;

    [FieldOffset(0xCF0)]
    public ulong Unk_CF0;

    [FieldOffset(0xDD0)]
    public ulong Unk_DD0;

    [FieldOffset(0xDD8)]
    public ulong Unk_DD8;

    [FieldOffset(0xDE0)]
    public ulong Unk_DE0;

    [FieldOffset(0xDF8)]
    public ulong Unk_DF8;

    [FieldOffset(0xE00)]
    public ulong Unk_E00;

    [FieldOffset(0xE10)]
    public ulong Unk_E10;
}
