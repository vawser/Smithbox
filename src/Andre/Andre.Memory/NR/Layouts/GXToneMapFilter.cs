using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXToneMapFilter. Its size isn't known: the struct ends at the last field found. The final image step: exposure, bloom, colour adjustments, chromatic aberration, feedback blur and vignette. The settings are the blended GPARAM values of the current map area.</summary>
[GameClass("GXBS::GXToneMapFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF98)]
public unsafe struct GXToneMapFilter
{
    /// <summary>Points to a GXBS::GXPostProcessManager</summary>
    [FieldOffset(0x10)]
    [Source("function 1D68C80 stores its second argument and loads the shaders from it")]
    public nint PostProcessManager;

    /// <summary>Width of the images the filter works on, in pixels.</summary>
    [FieldOffset(0x18)]
    [Source("function 1D68C80 copies it from its size argument and makes the full-size targets with it")]
    public int Width;

    /// <summary>Height of the images the filter works on, in pixels.</summary>
    [FieldOffset(0x1C)]
    [Source("function 1D68C80, after Width")]
    public int Height;

    /// <summary>The targets for auto exposure were created. Without them auto exposure can't run.</summary>
    [FieldOffset(0x20)]
    [Source("creation option; 1D68C80 makes the luminance targets only when set, 1D6A670 returns when 0")]
    public bool SupportsAutoExposure;

    [FieldOffset(0x21)]
    [Source("creation option; 1D68C80 makes the bloom targets only when set, 1D6B530 returns when 0")]
    public bool SupportsBloom;

    [FieldOffset(0x22)]
    [Source("creation option; 1D68C80 makes the lookup textures only when set")]
    public bool SupportsColorGrading;

    [FieldOffset(0x23)]
    [Source("creation option; 1D68C80 makes SeparateTarget with it or with SupportsFeedbackBlur")]
    public bool SupportsChromaticAberration;

    [FieldOffset(0x24)]
    [Source("creation option; 1D68C80 makes SeparateTarget2 and the feedback targets with it")]
    public bool SupportsFeedbackBlur;

    [FieldOffset(0x25)]
    [Source("creation option; 1D68C80 sets up LightShaft and 1D67C30 asks it for work only when set")]
    public bool SupportsLightShaft;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x27)]
    public byte Unk_27;

    [FieldOffset(0x28)]
    [Source("creation option; 1D68C80 makes BloomFeedbackTarget0 and 1 with it, 1D67C30 mixes in the last bloom only when set")]
    public bool SupportsBloomFeedback;

    /// <summary>Filter that draws the light shafts of the sky into the bloom image.</summary>
    [FieldOffset(0x30)]
    [Source("1D68C80 gives it to 1E6EE80, which loads the \"LightShaft_\" shaders; 1D67C30 asks it for work")]
    public nint LightShaft;

    /// <summary>Filter that draws dirt on the lens.</summary>
    [FieldOffset(0x38)]
    [Source("1D68C80 gives it to 1E710E0, which loads \"LensDirt_DrawDirtPS\"")]
    public nint LensDirt;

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

    /// <summary>Lookup texture ID of the settings that are blended from.</summary>
    [FieldOffset(0x1AC)]
    [Source("function 1D646D0 copies the LutId of the settings blended from")]
    public int FromLutId;

    /// <summary>Lookup texture ID of the settings that are blended to.</summary>
    [FieldOffset(0x1B0)]
    [Source("function 1D646D0 copies the LutId of the settings blended to")]
    public int ToLutId;

    /// <summary>0 shows FromLutTexture, 1 shows ToLutTexture.</summary>
    [FieldOffset(0x1B4)]
    [Source("function 1D646D0 stores the blend between the two settings")]
    public float LutBlend;

    [FieldOffset(0x3B0)]
    [Source("function 1D64C80 loads FadeFromLutTexture with it")]
    public int FadeFromLutId;

    [FieldOffset(0x3B4)]
    [Source("function 1D64C80 loads FadeToLutTexture with it")]
    public int FadeToLutId;

    /// <summary>First lookup texture of the fading path.</summary>
    [FieldOffset(0x3B8)]
    [Source("function 1D64C80 loads it by FadeFromLutId; 1D6B9C0 uses it when UsesLutFade is set")]
    public nint FadeFromLutTexture;

    /// <summary>Second lookup texture of the fading path.</summary>
    [FieldOffset(0x3C0)]
    [Source("function 1D64C80 loads it by FadeToLutId; 1D6B9C0 uses it when UsesLutFade is set")]
    public nint FadeToLutTexture;

    /// <summary>0 shows FadeFromLutTexture, 1 shows FadeToLutTexture.</summary>
    [FieldOffset(0x3C8)]
    [Source("function 1D64C80 hands it on with the two fade textures; 1D6BF90 mixes them by it")]
    public float FadeLutBlend;

    [FieldOffset(0x3E0)]
    [Source("function 1D64C80 loads it by LutId")]
    public nint LutTexture;

    [FieldOffset(0x3E8)]
    [Source("function 1D646D0 copies it from the settings blended from; 1D6B9C0 uses it when UsesLutFade is 0")]
    public nint FromLutTexture;

    [FieldOffset(0x3F0)]
    [Source("function 1D646D0 copies it from the settings blended to; 1D6B9C0 uses it when UsesLutFade is 0")]
    public nint ToLutTexture;

    /// <summary>The targets and shaders have been created.</summary>
    [FieldOffset(0x3F8)]
    [Source("function 1D68C80 sets it at its end, 1D684B0 frees everything")]
    public bool IsCreated;

    /// <summary>When true, bloom starts at a quarter of the screen size instead of half. Read when the targets are created.</summary>
    [FieldOffset(0x3F9)]
    [Source("function 1D68C80 divides the size of the bloom targets by 4 instead of 2 when it is set")]
    public bool UsesQuarterSizeBloom;

    /// <summary>Constant buffer of the blur, bright pass and downsample shaders.</summary>
    [FieldOffset(0x400)]
    [Source("function 1D68C80 makes it with 100h bytes; same place and size as in ER")]
    public nint BlurConstantBuffer;

    /// <summary>Constant buffer of the lookup texture shaders.</summary>
    [FieldOffset(0x410)]
    [Source("function 1D68C80 makes it with 10h bytes; 1D6BF90 fills it")]
    public nint LutConstantBuffer;

    /// <summary>Constant buffer of the tone map shaders.</summary>
    [FieldOffset(0x420)]
    [Source("function 1D68C80 makes it with 1F0h bytes; same place as in ER")]
    public nint ToneMapConstantBuffer;

    [FieldOffset(0x430)]
    [Source("function 1D68C80 makes it with 20h bytes; 1D70200 fills it for the local exposure grid")]
    public nint LocalExposureConstantBuffer;

    /// <summary>Blend state that adds to the image, used to put the bloom levels together.</summary>
    [FieldOffset(0x440)]
    [Source("function 1D68C80 makes it with source and target factor one")]
    public nint AdditiveBlendState;

    /// <summary>The tone curve of the current tone map mode as a table.</summary>
    [FieldOffset(0x448)]
    [Source("function 1D68C80 makes it 1024x1; 1D6E6F0 reads it for the final image")]
    public GXRenderTarget2D* ToneCurveTarget;

    [FieldOffset(0x450)]
    [Source("function 1D68C80 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0x458)]
    [Source("function 1D68C80 makes it from AdaptVertexShader")]
    public nint AdaptInputLayout;

    [FieldOffset(0x460)]
    [Source("function 1D68C80 makes it from DynamicResolutionVertexShader")]
    public nint DynamicResolutionInputLayout;

    /// <summary>Four images that average the brightness of the picture, down to one pixel.</summary>
    [FieldOffset(0x468)]
    [Source("function 1D68C80 makes GXRenderTarget2D of 64, 16, 4 and 1 pixels; 1D6A670 reads the last one")]
    public fixed ulong LuminanceTargets[4];

    /// <summary>First of two one-pixel images with the brightness auto exposure has adapted to.</summary>
    [FieldOffset(0x490)]
    [Source("function 1D68C80 makes it one pixel big; 1D6A670 draws it from the other one and the current brightness")]
    public GXRenderTarget2D AdaptedLuminance0;

    /// <summary>Second of two one-pixel images with the adapted brightness.</summary>
    [FieldOffset(0x530)]
    [Source("second entry of the array 1D66920 makes at AdaptedLuminance0")]
    public GXRenderTarget2D AdaptedLuminance1;

    /// <summary>Small picture of the logarithm of the brightness, for local exposure.</summary>
    [FieldOffset(0x640)]
    [Source("function 1D68C80 makes it an eighth of the picture's size with two values a pixel; 1D6E6F0 gives it to the final image")]
    public GXRenderTarget2D* LogLuminanceTarget;

    /// <summary>Second image of the same kind as LogLuminanceTarget.</summary>
    [FieldOffset(0x648)]
    [Source("function 1D68C80 makes it like LogLuminanceTarget")]
    public GXRenderTarget2D* LogLuminanceTarget2;

    /// <summary>3D texture of the brightness around each part of the picture.</summary>
    [FieldOffset(0x650)]
    [Source("function 1D70200 reads its width, height and depth and fills it with the bilateral grid shaders")]
    public nint LocalExposureGrid;

    /// <summary>Lookup texture that changes nothing.</summary>
    [FieldOffset(0x660)]
    [Source("function 1D68C80 fills the 16x16x16 texture with colours equal to their place")]
    public GXTexture3D IdentityLut;

    /// <summary>The lookup texture in use, with all blending done.</summary>
    [FieldOffset(0x6C0)]
    [Source("functions 1D6BC60, 1D6BDF0 and 1D6BF90 write it, 1D6B9C0 returns it for the final image")]
    public GXTexture3D CurrentLut;

    /// <summary>The lookup texture as it was before the running fade.</summary>
    [FieldOffset(0x720)]
    [Source("function 1D6BF90 copies CurrentLut into it and mixes it with the new textures")]
    public GXTexture3D FadeStartLut;

    /// <summary>Flat version of the lookup texture that changes nothing.</summary>
    [FieldOffset(0x780)]
    [Source("function 1D68C80 fills the 256x16 texture with the same colours as IdentityLut")]
    public GXTexture2D IdentityLutStrip;

    [FieldOffset(0x7F0)]
    [Source("function 1D68C80 makes a second input layout from VertexShader")]
    public nint VertexInputLayout;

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

    /// <summary>Remembered to notice a change of the lookup texture.</summary>
    [FieldOffset(0x810)]
    [Source("function 1D6BF90 compares it with two settings values, restarts the fade when they differ and stores them")]
    public fixed int LastLutFadeKey[2];

    /// <summary>Remembered to notice a change of the lookup texture.</summary>
    [FieldOffset(0x818)]
    [Source("function 1D6BF90 compares it together with LastLutFadeKey and stores the new one")]
    public nint LastLutFadeSource;

    /// <summary>The picture at half size, where auto exposure and bloom start.</summary>
    [FieldOffset(0x820)]
    [Source("function 1D68C80 makes it half as wide and high as the picture")]
    public GXRenderTarget2D* HalfSizeTarget;

    /// <summary>Only the parts of the picture bright enough to bloom.</summary>
    [FieldOffset(0x828)]
    [Source("function 1D68C80 makes it at the bloom size; 1D6B530 blurs it as the first level")]
    public GXRenderTarget2D* BrightPassTarget;

    /// <summary>The finished bloom, with light shafts added.</summary>
    [FieldOffset(0x830)]
    [Source("function 1D6B530 puts the blurred levels together in it; 1D6E6F0 reads it for the final image")]
    public GXRenderTarget2D* BloomTarget;

    /// <summary>Eight levels of the bloom blur, two images each: result and help image.</summary>
    [FieldOffset(0x838)]
    [Source("function 1D68C80 makes eight pairs of GXRenderTarget2D, each half the size of the one before; 1D6B530 blurs into them")]
    public fixed ulong BloomBlurTargets[16];

    /// <summary>Picture between the two steps of the final image.</summary>
    [FieldOffset(0x8B8)]
    [Source("function 1D68C80 makes it at full size for chromatic aberration or feedback blur; 1D6E6F0 draws the first step into it")]
    public GXRenderTarget2D* SeparateTarget;

    /// <summary>Previous picture that feedback blur mixes in.</summary>
    [FieldOffset(0x8C0)]
    [Source("function 1D68C80 makes it at full size for feedback blur; 1D6E6F0 copies the last feedback picture into it")]
    public GXRenderTarget2D* SeparateTarget2;

    /// <summary>First of two pictures kept for feedback blur.</summary>
    [FieldOffset(0x8D0)]
    [Source("function 1D68C80 makes it at full size; 1D6E6F0 draws the feedback blur into it")]
    public GXRenderTarget2D FeedbackTarget0;

    /// <summary>Second of two pictures kept for feedback blur, only made when two are needed.</summary>
    [FieldOffset(0x970)]
    [Source("function 1D68C80 makes it only with the option at 27")]
    public GXRenderTarget2D FeedbackTarget1;

    /// <summary>Resolution scale each FeedbackTarget was drawn with.</summary>
    [FieldOffset(0xA10)]
    [Source("1D6E6F0 stores the resolution scale of the scene after drawing a FeedbackTarget and uses it when that one is read again")]
    public fixed float FeedbackTargetScales[2];

    /// <summary>First of two bright pass images kept from frame to frame.</summary>
    [FieldOffset(0xA20)]
    [Source("function 1D68C80 makes it for SupportsBloomFeedback")]
    public GXRenderTarget2D BloomFeedbackTarget0;

    /// <summary>Second of two bright pass images kept from frame to frame.</summary>
    [FieldOffset(0xAC0)]
    [Source("second entry of the array 1D66920 makes at BloomFeedbackTarget0")]
    public GXRenderTarget2D BloomFeedbackTarget1;

    /// <summary>First of four one-pixel textures that bring the adapted brightness back to the processor, some frames late.</summary>
    [FieldOffset(0xB70)]
    [Source("function 1D68C80 names the four textures \"AdaptionReadback\"")]
    public GXTexture2D AdaptionReadback0;

    [FieldOffset(0xBE0)]
    [Source("second entry of the array at AdaptionReadback0")]
    public GXTexture2D AdaptionReadback1;

    [FieldOffset(0xC50)]
    [Source("third entry of the array at AdaptionReadback0")]
    public GXTexture2D AdaptionReadback2;

    [FieldOffset(0xCC0)]
    [Source("fourth entry of the array at AdaptionReadback0")]
    public GXTexture2D AdaptionReadback3;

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

    /// <summary>Allows the final image to be drawn in two steps when chromatic aberration or feedback blur need it.</summary>
    [FieldOffset(0xE08)]
    [Source("function 1D6E6F0 tests it for the two-step final image; the constructor sets 1")]
    public bool UsesSeparatePasses;

    /// <summary>Auto exposure jumps to the current brightness on the next draw instead of adapting slowly.</summary>
    [FieldOffset(0xE09)]
    [Source("function 1D68C80 sets it; 1D6F310 clears it after its draw")]
    public bool ResetsAdaptedLuminance;

    /// <summary>Which adapted brightness image is written this frame.</summary>
    [FieldOffset(0xE0C)]
    [Source("1D67C30 switches it between 0 and 1 on each draw; 1D6A670 picks AdaptedLuminance0 or 1 with it")]
    public int AdaptedLuminanceIndex;

    [FieldOffset(0xE18)]
    [Source("function 1D6E6F0 goes through SeparateTarget when it is set, even without chromatic aberration and feedback blur")]
    public bool ForcesSeparateTarget;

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

    /// <summary>Test switch that turns the lookup texture off.</summary>
    [FieldOffset(0xE2D)]
    [Source("function 1D6B9C0 skips the lookup texture while it is set")]
    public bool UsesIdentityLut;

    /// <summary>Test switch that replaces the lookup texture by one that changes nothing.</summary>
    [FieldOffset(0xE2E)]
    [Source("function 1D6B9C0 uses IdentityLutStrip instead of the lookup textures while it is set")]
    public bool UsesIdentityLutStrip;

    /// <summary>Auto exposure's correction in stops, after the limits. Above 0 darkens the image, below 0 brightens it.</summary>
    [FieldOffset(0xE38)]
    [Source("1D6A5A0 stores the result of 1D6A500 (soft limit by Adaption Max/Min)")]
    public float LimitedAdaption;

    [FieldOffset(0xE40)]
    [Source("function 1D68C80 loads \"ToneMapVS\"")]
    public nint VertexShader;

    [FieldOffset(0xE48)]
    [Source("function 1D68C80 loads \"ToneMapAdaptVS\"")]
    public nint AdaptVertexShader;

    [FieldOffset(0xE50)]
    [Source("function 1D68C80 loads \"ToneMapDynamicResolutionVS\"")]
    public nint DynamicResolutionVertexShader;

    /// <summary>Pixel shaders, counted from 0: 0 halves the picture, 1-4 write the tone curve, 5-13 tone map modes, 14-19 auto exposure, 20 local exposure, 21-26 bloom, 27 shows the lookup texture, 28-33 final image.</summary>
    [FieldOffset(0xE58)]
    [Source("function 1D68C80 loads the 34 \"ToneMap_\" names listed at 3AB18D0, from DownSample2x2 to PostOETFFeedBack")]
    public fixed ulong PixelShaders[34];

    /// <summary>Compute shader that copies a flat lookup texture into CurrentLut.</summary>
    [FieldOffset(0xF68)]
    [Source("function 1D68C80 loads \"ToneMap_Copy2Dto3DLUTCS\"; 1D6BC60 runs it")]
    public nint Copy2DTo3DLutShader;

    /// <summary>Compute shader that mixes two flat lookup textures into CurrentLut.</summary>
    [FieldOffset(0xF70)]
    [Source("function 1D68C80 loads \"ToneMap_Blend2Dto3DLUTCS\"; 1D6BDF0 runs it")]
    public nint Blend2DTo3DLutShader;

    [FieldOffset(0xF78)]
    [Source("function 1D68C80 loads \"ToneMap_Blend2D3Dto3DLUTCS\"")]
    public nint Blend2D3DTo3DLutShader;

    /// <summary>Compute shader that mixes two flat lookup textures and fades from FadeStartLut to the result.</summary>
    [FieldOffset(0xF80)]
    [Source("function 1D68C80 loads \"ToneMap_Blend2D2DandBlend3Dto3DLUTCS\"; 1D6BF90 runs it")]
    public nint Blend2D2D3DTo3DLutShader;

    /// <summary>Compute shader that fills the grid for local exposure.</summary>
    [FieldOffset(0xF88)]
    [Source("function 1D68C80 loads \"ToneMap_LocalExposureMakeBilateralGridCS\"")]
    public nint MakeBilateralGridShader;

    /// <summary>Compute shader that blurs the grid for local exposure.</summary>
    [FieldOffset(0xF90)]
    [Source("function 1D68C80 loads \"ToneMap_LocalExposureBlurBilateralGridCS\"")]
    public nint BlurBilateralGridShader;
}
