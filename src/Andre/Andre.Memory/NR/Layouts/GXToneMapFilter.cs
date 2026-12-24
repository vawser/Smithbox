using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXToneMapFilter. Its size isn't known: the struct ends at the last field found. The final image step: exposure, bloom, colour adjustments, chromatic aberration, feedback blur and vignette. The settings are the blended GPARAM values of the current map area.</summary>
[GameClass("GXBS::GXToneMapFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF88)]
public unsafe struct GXToneMapFilter
{
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x21)]
    public byte Unk_21;

    [FieldOffset(0x27)]
    public byte Unk_27;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Exposure in stops: +1 doubles the brightness.</summary>
    [FieldOffset(0x40)]
    [Source("1D6A1F0 copies it; 1D6A5A0 uses 2^Exposure")]
    public float Exposure;

    /// <summary>The exposure scale is divided by this value.</summary>
    [FieldOffset(0x44)]
    [Source("1D6A1F0; 1D6A5A0: exposure scale = 2^Exposure / this value")]
    public float ExposureDivisor;

    /// <summary>0 Filmic, 3 Reinhard, 4 RGBM, 5 Copy, 6 Gamma, 7 Sensitometric, 8 ReinhardEx.</summary>
    [FieldOffset(0x60)]
    [Source("1D6A1F0; label ToneMapMode and its value list in 1D7E990")]
    public int ToneMapMode;

    [FieldOffset(0x64)]
    [Source("1D6A1F0; label FilmicContrast in 1D7E990")]
    public float FilmicContrast;

    [FieldOffset(0x68)]
    [Source("1D6A1F0; label ReinhardContrast in 1D7E990")]
    public float ReinhardContrast;

    [FieldOffset(0x6C)]
    [Source("1D6A1F0; label ReinhardWhiteBalance in 1D7E990")]
    public float ReinhardWhiteBalance;

    /// <summary>Whether the image brightness adapts to the scene like an eye does.</summary>
    [FieldOffset(0x78)]
    [Source("1D6A1F0; 1D6A5A0 reads it")]
    public bool IsAutoExposureEnabled;

    /// <summary>The brightness auto exposure aims for.</summary>
    [FieldOffset(0x7C)]
    [Source("1D6A1F0; label AutoExposure Middle Gray in 1D7E990")]
    public float AutoExposureMiddleGray;

    /// <summary>How fast auto exposure adapts to a brighter scene.</summary>
    [FieldOffset(0x80)]
    [Source("1D6A1F0; label LightAdapt Speed")]
    public float LightAdaptSpeed;

    /// <summary>How fast auto exposure adapts to a darker scene.</summary>
    [FieldOffset(0x84)]
    [Source("1D6A1F0; label DarkAdapt Speed")]
    public float DarkAdaptSpeed;

    /// <summary>How much more the middle of the screen counts for auto exposure.</summary>
    [FieldOffset(0x88)]
    [Source("1D6A1F0; label Center Weight")]
    public float CenterWeight;

    /// <summary>The most auto exposure may darken the image, in stops.</summary>
    [FieldOffset(0x8C)]
    [Source("1D6A1F0; 1D6A500 limits the correction with it")]
    public float AdaptionMax;

    /// <summary>The most auto exposure may brighten the image, in stops.</summary>
    [FieldOffset(0x90)]
    [Source("1D6A1F0; 1D6A500 limits the correction with it")]
    public float AdaptionMin;

    /// <summary>Leaves auto exposure's correction out of the image while on, instead of holding it at its current value.</summary>
    [FieldOffset(0x94)]
    [Source("1D6A1F0; 1D6A5A0 skips the correction while it is set")]
    public bool FreezeAdaptionFade;

    /// <summary>Whether dark and bright parts of the image get their own exposure.</summary>
    [FieldOffset(0x98)]
    [Source("1D6A1F0; label Enable of Local Exposure in 1D7E990")]
    public bool IsLocalExposureEnabled;

    [FieldOffset(0x9C)]
    [Source("1D6A1F0; label of Local Exposure in 1D7E990")]
    public float LocalExposureMiddleOffset;

    [FieldOffset(0xA0)]
    [Source("1D6A1F0; label of Local Exposure in 1D7E990")]
    public float LocalExposureMiddleRange;

    [FieldOffset(0xA4)]
    [Source("1D6A1F0; label of Local Exposure in 1D7E990")]
    public float LocalExposureHighlight;

    [FieldOffset(0xA8)]
    [Source("1D6A1F0; label of Local Exposure in 1D7E990")]
    public float LocalExposureShadow;

    [FieldOffset(0xB8)]
    [Source("1D6A1F0; label of Local Exposure in 1D7E990")]
    public float LocalExposureMiddleContrast;

    [FieldOffset(0xD4)]
    [Source("1D6A0F0; label Enable in the bloom panel 1D84C90")]
    public bool IsBloomEnabled;

    /// <summary>Number of blur levels the bloom is built from.</summary>
    [FieldOffset(0xD8)]
    [Source("1D6A0F0; label GlareNumLevels")]
    public int GlareLevelCount;

    /// <summary>Strength of the bloom.</summary>
    [FieldOffset(0xDC)]
    [Source("1D6A0F0; label Glare Luminance")]
    public float GlareLuminance;

    /// <summary>Only pixels brighter than this bloom.</summary>
    [FieldOffset(0xE0)]
    [Source("1D6A0F0; label Glare Threshold")]
    public float GlareThreshold;

    [FieldOffset(0xE4)]
    [Source("1D6A0F0; label GlareBloom Alpha")]
    public float GlareBloomAlpha;

    [FieldOffset(0xE8)]
    [Source("1D6A0F0; label GlareBloom Saturate Ctrl")]
    public float GlareBloomSaturation;

    /// <summary>Scale of the bloom's blur radius.</summary>
    [FieldOffset(0xEC)]
    [Source("1D6A0F0; label GlareBloom GaussianRadiusScale")]
    public float GlareBloomRadiusScale;

    [FieldOffset(0xF0)]
    [Source("1D6A0F0; label GlareBloom Smooth")]
    public float GlareBloomSmoothness;

    /// <summary>How much of the last frame's bloom is kept, which steadies flickering.</summary>
    [FieldOffset(0xF4)]
    [Source("1D6A0F0; label GlareBloom FeedbackWeight")]
    public float GlareBloomFeedbackWeight;

    [FieldOffset(0x118)]
    [Source("1D6A180; label ColorH in 1D824A0")]
    public float ColorHue;

    [FieldOffset(0x11C)]
    [Source("1D6A180; label ColorS in 1D824A0")]
    public float ColorSaturation;

    /// <summary>Added to the colour.</summary>
    [FieldOffset(0x120)]
    [Source("1D6A180; label ColorShift in 1D824A0")]
    public Vector4 ColorShift;

    /// <summary>Multiplies the colour.</summary>
    [FieldOffset(0x130)]
    [Source("1D6A180; label ColorScale in 1D824A0")]
    public Vector4 ColorScale;

    [FieldOffset(0x140)]
    [Source("1D6A180; label ColorV in 1D824A0")]
    public float ColorBrightness;

    [FieldOffset(0x144)]
    [Source("1D6A180; label Contrast in 1D824A0")]
    public float Contrast;

    /// <summary>Whether colours split towards the edges of the screen.</summary>
    [FieldOffset(0x148)]
    [Source("1D6A1F0; label Enable Chromatic Aberration in 1D7E990")]
    public bool IsChromaticAberrationEnabled;

    /// <summary>Amounts of the colour split of chromatic aberration.</summary>
    [FieldOffset(0x14C)]
    [Source("1D6A1F0; labels ToneLateralDispersion 0 and 1")]
    public fixed float ToneLateralDispersion[2];

    /// <summary>Whether the previous frame is mixed in to leave trails.</summary>
    [FieldOffset(0x16C)]
    [Source("1D6A150; label Enable in the feedback blur panel 1D8D880")]
    public bool IsFeedbackBlurEnabled;

    /// <summary>How much of the previous frame is mixed in.</summary>
    [FieldOffset(0x170)]
    [Source("1D6A150; label FeedbackWeight")]
    public float FeedbackWeight;

    /// <summary>Seconds the feedback weight refers to.</summary>
    [FieldOffset(0x174)]
    [Source("1D6A150; label FeedbackUnitTimeInSeconds in 1D8D880")]
    public float FeedbackUnitTime;

    /// <summary>Strength of the darkening at the edges of the screen.</summary>
    [FieldOffset(0x178)]
    [Source("1D6A1F0; label Vignetting Power")]
    public float VignettingPower;

    [FieldOffset(0x17C)]
    [Source("1D6A1F0; label Vignetting Range")]
    public float VignettingRange;

    [FieldOffset(0x180)]
    [Source("1D6A1F0; label Vignetting Shape")]
    public float VignettingShape;

    /// <summary>How much the vignette follows the camera's field of view.</summary>
    [FieldOffset(0x184)]
    [Source("1D6A1F0; label Vignetting Fov Dependence")]
    public float VignettingFovDependence;

    [FieldOffset(0x188)]
    [Source("1D6A1F0; label in 1D7E990")]
    public float VignettingAspectTrackingMax;

    /// <summary>Colour the edges are blended to, as red, green, blue and alpha.</summary>
    [FieldOffset(0x18C)]
    [Source("1D6A1F0 packs four floats, each held within 0 to 1 and times 255")]
    public fixed byte VignettingColor[4];

    /// <summary>Alpha of VignettingColor without the limit of 1.</summary>
    [FieldOffset(0x190)]
    [Source("1D6A1F0 stores the alpha of the vignette colour before it is packed")]
    public float VignettingColorAlpha;

    /// <summary>Whether colours are replaced through a colour lookup texture (LUT). 0 is off.</summary>
    [FieldOffset(0x1A0)]
    [Source("1D67380 copies it; label Enable in 1D90090; 1D6B9C0 tests it")]
    public int IsColorGradingEnabled;

    /// <summary>ID of the colour lookup texture, -1 for none.</summary>
    [FieldOffset(0x1A4)]
    [Source("1D67380; label LutSourceId in 1D90090")]
    public int LutId;

    /// <summary>Seconds a change to another lookup texture takes.</summary>
    [FieldOffset(0x1A8)]
    [Source("1D67380; label FadeTime; passed to the fade 1D6BF90")]
    public float LutFadeTime;

    [FieldOffset(0x3F8)]
    public byte Unk_3F8;

    [FieldOffset(0x450)]
    public ulong Unk_450;

    [FieldOffset(0x460)]
    public ulong Unk_460;

    [FieldOffset(0x6C0)]
    public ulong Unk_6C0;

    [FieldOffset(0x720)]
    public ulong Unk_720;

    [FieldOffset(0x780)]
    public ulong Unk_780;

    /// <summary>When true, the tone map settings above keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x7F8)]
    [Source("1D6A1F0 copies the settings only while it is 0")]
    public bool IgnoresToneMapSettings;

    /// <summary>When true, the hue to contrast settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x7F9)]
    [Source("1D6A180 copies the settings only while it is 0")]
    public bool IgnoresColorCorrectionSettings;

    /// <summary>When true, the feedback blur settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x7FA)]
    [Source("1D6A150 copies the settings only while it is 0")]
    public bool IgnoresFeedbackBlurSettings;

    /// <summary>When true, the bloom settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x7FB)]
    [Source("1D6A0F0 copies the settings only while it is 0")]
    public bool IgnoresBloomSettings;

    /// <summary>When true, the lookup texture settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x7FC)]
    [Source("1D6A0D0 copies the settings only while it is 0")]
    public bool IgnoresColorGradingSettings;

    [FieldOffset(0x7FD)]
    [Source("inferred: 1D6B9C0 takes the fading path 1D6BF90 when it is set")]
    public bool UsesLutFade;

    /// <summary>Ends the running change of the lookup texture at once. Cleared again on the next draw.</summary>
    [FieldOffset(0x7FE)]
    [Source("1D6BF90 ends the fade at once when it is set, then clears it")]
    public bool SkipLutFade;

    /// <summary>Seconds left of the current lookup texture change.</summary>
    [FieldOffset(0x800)]
    [Source("1D6BF90 restarts it at LutFadeTime when the texture changes and counts it down by the frame time")]
    public float LutFadeTimeLeft;

    [FieldOffset(0x810)]
    public uint Unk_810;

    [FieldOffset(0x814)]
    public uint Unk_814;

    [FieldOffset(0x818)]
    public ulong Unk_818;

    [FieldOffset(0x828)]
    public ulong Unk_828;

    [FieldOffset(0x830)]
    public ulong Unk_830;

    [FieldOffset(0x838)]
    public ulong Unk_838;

    /// <summary>Auto exposure's current correction in stops, before the limits. Above 0 darkens the image, below 0 brightens it.</summary>
    [FieldOffset(0xD30)]
    [Source("1D717F0 reads it back from the graphics card, 1D6A5A0 limits it with Adaption Max/Min and uses 2^-value")]
    public float Adaption;

    /// <summary>The factor the image brightness is multiplied by this frame.</summary>
    [FieldOffset(0xD34)]
    [Source("1D6A5A0: 2^Exposure / ExposureDivisor * 2^-LimitedAdaption")]
    public float ExposureScale;

    [FieldOffset(0xE00)]
    [Source("1D67C30 multiplies GlareBloomAlpha by it and skips the bloom when the result is not above 0")]
    public float BloomAlphaScale;

    /// <summary>Frames left in which Adaption is cleared. It has no effect while auto exposure is on.</summary>
    [FieldOffset(0xE04)]
    [Source("1D6A5A0 counts it down each frame and sets Adaption to 0 while it is above 0 and auto exposure is off")]
    public uint AdaptionResetFrames;

    [FieldOffset(0xE09)]
    public byte Unk_E09;

    [FieldOffset(0xE0C)]
    [Source("1D67C30 switches it between 0 and 1 on each draw")]
    public int BloomFrameParity;

    [FieldOffset(0xE1C)]
    [Source("1D67C30 switches it between 0 and 1 while the bloom feedback is used")]
    public int BloomFeedbackParity;

    /// <summary>False on the first frame, when there is no earlier bloom to mix in.</summary>
    [FieldOffset(0xE20)]
    [Source("1D67C30 uses a feedback weight of 0 while it is not set")]
    public bool HasBloomHistory;

    /// <summary>ExposureScale of the last frame with bloom.</summary>
    [FieldOffset(0xE24)]
    [Source("1D67C30 passes the current exposure divided by it, then stores the current one")]
    public float LastBloomExposure;

    [FieldOffset(0xE2D)]
    public byte Unk_E2D;

    [FieldOffset(0xE2E)]
    public byte Unk_E2E;

    /// <summary>Auto exposure's correction in stops, after the limits. Above 0 darkens the image, below 0 brightens it.</summary>
    [FieldOffset(0xE38)]
    [Source("1D6A5A0 stores the result of 1D6A500 (soft limit by Adaption Max/Min)")]
    public float LimitedAdaption;

    [FieldOffset(0xE40)]
    public ulong Unk_E40;

    [FieldOffset(0xE48)]
    public ulong Unk_E48;

    [FieldOffset(0xE50)]
    public ulong Unk_E50;

    [FieldOffset(0xF68)]
    public ulong Unk_F68;

    [FieldOffset(0xF70)]
    public ulong Unk_F70;

    [FieldOffset(0xF80)]
    public ulong Unk_F80;
}
