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
    [Source("1A21A1F passes GXRenderingSystem.PostProcessManager to 1B90B10, which stores it")]
    public GXPostProcessManager* PostProcessManager;

    /// <summary>Width of the images the filter works on, in pixels.</summary>
    [FieldOffset(0x10)]
    [Source("1B90B10 copies it from its size argument and makes the full-size targets with it")]
    public int Width;

    /// <summary>Height of the images the filter works on, in pixels.</summary>
    [FieldOffset(0x14)]
    [Source("1B90B10, after Width")]
    public int Height;

    /// <summary>The targets for auto exposure were created. Without them auto exposure can't run.</summary>
    [FieldOffset(0x18)]
    [Source("creation option; 1B90B10 makes the luminance targets only when set, 1B91EF0 and 1B97BC0 return when 0")]
    public bool SupportsAutoExposure;

    [FieldOffset(0x19)]
    [Source("creation option; 1B90B10 makes the bloom targets only when set, 1B92810 returns when 0")]
    public bool SupportsBloom;

    [FieldOffset(0x1A)]
    [Source("creation option; 1B90B10 makes the lookup textures only when set, 1B93D80 calls 1B92D90 only when set")]
    public bool SupportsColorGrading;

    [FieldOffset(0x1B)]
    [Source("creation option; 1B93D80 tests it before IsChromaticAberrationEnabled")]
    public bool SupportsChromaticAberration;

    [FieldOffset(0x1C)]
    [Source("creation option; 1B93D80 tests it before IsFeedbackBlurEnabled, 1B90B10 makes the feedback targets with it")]
    public bool SupportsFeedbackBlur;

    [FieldOffset(0x1D)]
    [Source("creation option; 1B90B10 sets up LightShaft and 1B90170 asks it for work only when set")]
    public bool SupportsLightShaft;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0.</summary>
    [FieldOffset(0x1F)]
    public byte Unk_1F;

    [FieldOffset(0x20)]
    [Source("creation option; 1B90B10 makes BloomFeedbackTarget0 and 1 with it, 1B90170 mixes in the last bloom only when set")]
    public bool SupportsBloomFeedback;

    /// <summary>Draws the light shafts of the sky into the bloom image.</summary>
    [FieldOffset(0x28)]
    [Source("1B8F4E0 creates it; 1C826B0 loads the \"LightShaft_\" shaders into it")]
    public GXLightShaftFilter* LightShaft;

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

    /// <summary>Whether colours are replaced through a colour lookup texture (LUT). 0 is off.</summary>
    [FieldOffset(0x120)]
    [Source("1B8D110 copies the block it starts from the GPARAM; label Enable in 1BB31E0; 1B92D90 tests it")]
    public int IsColorGradingEnabled;

    /// <summary>ID of the colour lookup texture, -1 for none.</summary>
    [FieldOffset(0x124)]
    [Source("1B8D110; label LutSourceId in 1BB31E0; 1B8E060 finds the texture \"ColorGradingLut_%04d\" with it")]
    public int LutId;

    /// <summary>Seconds a change to another lookup texture takes.</summary>
    [FieldOffset(0x128)]
    [Source("1B8D110; label FadeTime in 1BB31E0; 1B92D90 passes it to the fade 1B93390")]
    public float LutFadeTime;

    /// <summary>Lookup texture ID of the settings that are blended from.</summary>
    [FieldOffset(0x12C)]
    [Source("1B8D9D0 copies the LutId of the settings blended from")]
    public int FromLutId;

    /// <summary>Lookup texture ID of the settings that are blended to.</summary>
    [FieldOffset(0x130)]
    [Source("1B8D9D0 copies the LutId of the settings blended to")]
    public int ToLutId;

    /// <summary>0 shows FromLutTexture, 1 shows ToLutTexture.</summary>
    [FieldOffset(0x134)]
    [Source("1B8D9D0 stores the blend between the two settings; 1B92D90 mixes the two textures with it")]
    public float LutBlend;

    [FieldOffset(0x348)]
    [Source("1B8E060 loads FadeFromLutTexture with it")]
    public int FadeFromLutId;

    [FieldOffset(0x34C)]
    [Source("1B8E060 loads FadeToLutTexture with it")]
    public int FadeToLutId;

    /// <summary>First lookup texture of the fading path.</summary>
    [FieldOffset(0x350)]
    [Source("1B8E060 loads it by FadeFromLutId; 1B92D90 uses it when UsesLutFade is set")]
    public nint FadeFromLutTexture;

    /// <summary>Second lookup texture of the fading path.</summary>
    [FieldOffset(0x358)]
    [Source("1B8E060 loads it by FadeToLutId; 1B92D90 uses it when UsesLutFade is set")]
    public nint FadeToLutTexture;

    /// <summary>0 shows FadeFromLutTexture, 1 shows FadeToLutTexture.</summary>
    [FieldOffset(0x360)]
    [Source("1B92D90 passes it to 1B93390, which copies the first texture at 0, the second at 1 and mixes them between")]
    public float FadeLutBlend;

    [FieldOffset(0x378)]
    [Source("1B8E060 loads it by LutId")]
    public nint LutTexture;

    [FieldOffset(0x380)]
    [Source("1B8D9D0 copies the LutTexture of the settings blended from; 1B92D90 uses it when UsesLutFade is 0")]
    public nint FromLutTexture;

    [FieldOffset(0x388)]
    [Source("1B8D9D0 copies the LutTexture of the settings blended to; 1B92D90 uses it when UsesLutFade is 0")]
    public nint ToLutTexture;

    /// <summary>The targets and shaders have been created.</summary>
    [FieldOffset(0x390)]
    [Source("1B90B10 sets it at its end, 1B90530 frees everything and clears it")]
    public bool IsCreated;

    /// <summary>When true, bloom starts at a quarter of the screen size instead of half. Read when the targets are created.</summary>
    [FieldOffset(0x391)]
    [Source("1B90B10 divides the size of the bloom targets by 4 instead of 2 when it is set")]
    public bool UsesQuarterSizeBloom;

    /// <summary>Constant buffer of the blur, bright pass and downsample shaders.</summary>
    [FieldOffset(0x398)]
    [Source("1B90B10 makes it with 100h bytes; 1B922B0, 1B96560 and 1B96FB0 fill it for blurring and downsampling")]
    public nint BlurConstantBuffer;

    /// <summary>Constant buffer of the lookup texture shaders.</summary>
    [FieldOffset(0x3A8)]
    [Source("1B90B10 makes it with 10h bytes; 1B92D90 and 1B93390 fill it")]
    public nint LutConstantBuffer;

    /// <summary>Constant buffer of the tone map shaders.</summary>
    [FieldOffset(0x3B8)]
    [Source("1B90B10 makes it with 1A0h bytes; 1B93D80 fills it with the exposure, bloom, vignette and other settings")]
    public nint ToneMapConstantBuffer;

    /// <summary>Blend state that adds to the image, used to put the bloom levels together.</summary>
    [FieldOffset(0x3C8)]
    [Source("1B90B10 makes it with source and target factor one; 1B91FE0 binds it")]
    public nint AdditiveBlendState;

    /// <summary>The tone curve of the current ToneMapMode as a table.</summary>
    [FieldOffset(0x3D0)]
    [Source("1B90B10 makes it 1024x1; 1B93810 draws it with the \"ToneMap_Write...ToneMappingTable\" shaders, 1B953F0 reads it")]
    public GXRenderTarget2D* ToneCurveTarget;

    [FieldOffset(0x3D8)]
    [Source("1B90B10 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0x3E0)]
    [Source("1B90B10 makes it from AdaptVertexShader")]
    public nint AdaptInputLayout;

    [FieldOffset(0x3E8)]
    [Source("1B90B10 makes it from DynamicResolutionVertexShader")]
    public nint DynamicResolutionInputLayout;

    /// <summary>Four images that average the brightness of the picture, down to one pixel.</summary>
    [FieldOffset(0x3F0)]
    [Source("1B90B10 makes GXRenderTarget2D of 64, 16, 4 and 1 pixels; 1B97BC0 scales the picture down through them")]
    public fixed ulong LuminanceTargets[4];

    /// <summary>First of two one-pixel images with the brightness auto exposure has adapted to. AdaptedLuminanceIndex says which is current.</summary>
    [FieldOffset(0x410)]
    [Source("1B90B10 makes it one pixel big; 1B91EF0 draws it from the other one and the current brightness")]
    public GXRenderTarget2D AdaptedLuminance0;

    /// <summary>Second of two one-pixel images with the adapted brightness.</summary>
    [FieldOffset(0x4B0)]
    [Source("second entry of the array 1B8F4E0 makes at AdaptedLuminance0")]
    public GXRenderTarget2D AdaptedLuminance1;

    [FieldOffset(0x550)]
    public GXTexture2D GXTexture2D;

    /// <summary>Lookup texture that changes nothing.</summary>
    [FieldOffset(0x5C0)]
    [Source("1B90B10 fills the 16x16x16 texture with colours equal to their place")]
    public GXTexture3D IdentityLut;

    /// <summary>The lookup texture in use, with all blending done.</summary>
    [FieldOffset(0x620)]
    [Source("1B93060, 1B931F0 and 1B93390 write it, 1B92D90 returns it for the final image")]
    public GXTexture3D CurrentLut;

    /// <summary>The lookup texture as it was before the running fade.</summary>
    [FieldOffset(0x680)]
    [Source("1B93390 copies CurrentLut into it and mixes it with the new textures")]
    public GXTexture3D FadeStartLut;

    /// <summary>Flat version of the lookup texture that changes nothing.</summary>
    [FieldOffset(0x6E0)]
    [Source("1B90B10 fills the 256x16 texture with the same colours as IdentityLut; used by 1B93060 when no texture is given")]
    public GXTexture2D IdentityLutStrip;

    [FieldOffset(0x750)]
    [Source("1B90B10 makes a second input layout from VertexShader")]
    public nint VertexInputLayout;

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

    /// <summary>When true, a new lookup texture fades in over LutFadeTime. When false the textures are switched or mixed directly.</summary>
    [FieldOffset(0x75C)]
    [Source("1B92D90 takes the fading path 1B93390 with FadeFromLutTexture and FadeToLutTexture when it is set; the constructor sets 1")]
    public bool UsesLutFade;

    /// <summary>Ends the running change of the lookup texture at once. Cleared again on the next draw.</summary>
    [FieldOffset(0x75D)]
    [Source("1B93390 sets LutFadeTimeLeft to 0 when it is set, then clears it; 1B90B10 sets it")]
    public bool SkipLutFade;

    /// <summary>Seconds left of the current lookup texture change.</summary>
    [FieldOffset(0x760)]
    [Source("1B93390 restarts it at LutFadeTime when the texture changes and counts it down by RealFrameTime")]
    public float LutFadeTimeLeft;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x768)]
    public ulong Unk_768;

    /// <summary>Remembered to notice a change of the lookup texture.</summary>
    [FieldOffset(0x770)]
    [Source("1B93390 compares it with two settings values, restarts the fade when they differ and stores them")]
    public fixed int LastLutFadeKey[2];

    /// <summary>Remembered to notice a change of the lookup texture.</summary>
    [FieldOffset(0x778)]
    [Source("1B93390 compares it together with LastLutFadeKey and stores the new one")]
    public nint LastLutFadeSource;

    /// <summary>The picture at half size, where auto exposure and bloom start.</summary>
    [FieldOffset(0x780)]
    [Source("1B90B10 makes it half as wide and high as the picture; 1B97950 fills it with \"ToneMap_DownSample2x2PS\"")]
    public GXRenderTarget2D* HalfSizeTarget;

    /// <summary>Only the parts of the picture bright enough to bloom.</summary>
    [FieldOffset(0x788)]
    [Source("1B92C30 draws it with the \"ToneMap_BrightPassPS\" shader; 1B92810 blurs it as the first level")]
    public GXRenderTarget2D* BrightPassTarget;

    /// <summary>The finished bloom, with light shafts added.</summary>
    [FieldOffset(0x790)]
    [Source("1B92810 puts the blurred levels together in it; 1B953F0 reads it for the final image")]
    public GXRenderTarget2D* BloomTarget;

    /// <summary>Eight levels of the bloom blur, two images each: result and help image.</summary>
    [FieldOffset(0x798)]
    [Source("1B90B10 makes eight pairs of GXRenderTarget2D, each half the size of the one before; 1B92810 blurs into them")]
    public fixed ulong BloomBlurTargets[16];

    /// <summary>Picture between the two steps of the final image.</summary>
    [FieldOffset(0x818)]
    [Source("1B90B10 makes it at full size for chromatic aberration or feedback blur; 1B953F0 draws the first step into it")]
    public GXRenderTarget2D* SeparateTarget;

    /// <summary>Previous picture that feedback blur mixes in.</summary>
    [FieldOffset(0x820)]
    [Source("1B90B10 makes it at full size for feedback blur; 1B953F0 copies the last FeedbackTarget into it")]
    public GXRenderTarget2D* SeparateTarget2;

    /// <summary>First of two pictures kept for feedback blur.</summary>
    [FieldOffset(0x830)]
    [Source("1B90B10 makes it at full size; 1B953F0 draws the feedback blur into it")]
    public GXRenderTarget2D FeedbackTarget0;

    /// <summary>Second of two pictures kept for feedback blur, only made when two are needed.</summary>
    [FieldOffset(0x8D0)]
    [Source("1B90B10 makes it only with the option at 1F; 1B953F0 picks one of the two by the frame number")]
    public GXRenderTarget2D FeedbackTarget1;

    /// <summary>Resolution scale each FeedbackTarget was drawn with.</summary>
    [FieldOffset(0x970)]
    [Source("1B953F0 stores the resolution scale of the scene after drawing a FeedbackTarget and uses it when that one is read again")]
    public fixed float FeedbackTargetScales[2];

    /// <summary>First of two bright pass images kept from frame to frame.</summary>
    [FieldOffset(0x980)]
    [Source("1B90B10 makes it for SupportsBloomFeedback; 1B92C30 draws the new one from the old one")]
    public GXRenderTarget2D BloomFeedbackTarget0;

    /// <summary>Second of two bright pass images kept from frame to frame.</summary>
    [FieldOffset(0xA20)]
    [Source("second entry of the array 1B8F4E0 makes at BloomFeedbackTarget0")]
    public GXRenderTarget2D BloomFeedbackTarget1;

    /// <summary>Which AdaptionReadback texture is next, 0 to 3.</summary>
    [FieldOffset(0xAC0)]
    [Source("1B97D20 copies the brightness to this texture, then goes to the next of four")]
    public int ReadbackIndex;

    /// <summary>True once the first AdaptionReadback texture can be read.</summary>
    [FieldOffset(0xAC4)]
    [Source("1B97D20 sets it once all four textures were written and reads none before")]
    public bool IsReadbackReady;

    /// <summary>First of four one-pixel textures that bring the adapted brightness back to the processor, some frames late.</summary>
    [FieldOffset(0xAD0)]
    [Source("1B90B10 names the four textures \"AdaptionReadback\"; 1B97D20 copies the adapted brightness into them")]
    public GXTexture2D AdaptionReadback0;

    [FieldOffset(0xB40)]
    [Source("second entry of the array at AdaptionReadback0")]
    public GXTexture2D AdaptionReadback1;

    [FieldOffset(0xBB0)]
    [Source("third entry of the array at AdaptionReadback0")]
    public GXTexture2D AdaptionReadback2;

    [FieldOffset(0xC20)]
    [Source("fourth entry of the array at AdaptionReadback0")]
    public GXTexture2D AdaptionReadback3;

    /// <summary>Auto exposure's current correction in stops, before the limits. Above 0 darkens the image, below 0 brightens it.</summary>
    [FieldOffset(0xC90)]
    [Source("1B97C80 reads it back from the graphics card, 1B91E20 limits it with Adaption Max/Min and uses 2^-value")]
    public float Adaption;

    /// <summary>The factor the image brightness is multiplied by this frame.</summary>
    [FieldOffset(0xC94)]
    [Source("1B91E20: 2^Exposure / ExposureDivisor * 2^-LimitedAdaption")]
    public float ExposureScale;

    [FieldOffset(0xC98)]
    [Source("1B92810 multiplies GlareBloomAlpha by it and skips the bloom when the result is not above 0")]
    public float BloomAlphaScale;

    /// <summary>Frames left in which Adaption is cleared. It has no effect while auto exposure is on.</summary>
    [FieldOffset(0xC9C)]
    [Source("1B91E20 counts it down each frame and sets Adaption to 0 while it is above 0 and auto exposure is off")]
    public uint AdaptionResetFrames;

    /// <summary>Allows the final image to be drawn in two steps when chromatic aberration or feedback blur need it.</summary>
    [FieldOffset(0xCA0)]
    [Source("1B953F0 draws the final image in two steps with the \"SeparateBegin\" and \"SeparateEnd\" shaders only when it is set; the constructor sets 1")]
    public bool UsesSeparatePasses;

    /// <summary>Auto exposure jumps to the current brightness on the next draw instead of adapting slowly.</summary>
    [FieldOffset(0xCA1)]
    [Source("1B90B10 sets it; 1B95E40 and 1B960D0 use a shader without the slow adaption while it is set, then clear it")]
    public bool ResetsAdaptedLuminance;

    /// <summary>Which adapted brightness image is written this frame.</summary>
    [FieldOffset(0xCA4)]
    [Source("1B90170 switches it between 0 and 1 on each draw; 1B91EF0 picks AdaptedLuminance0 or 1 with it")]
    public int AdaptedLuminanceIndex;

    [FieldOffset(0xCB0)]
    [Source("1B953F0 goes through SeparateTarget when it is set, even without chromatic aberration and feedback blur")]
    public bool ForcesSeparateTarget;

    [FieldOffset(0xCB4)]
    [Source("1B90170 switches it between 0 and 1 while the bloom feedback is used; 1B92C30 picks BloomFeedbackTarget0 or 1 with it")]
    public int BloomFeedbackParity;

    /// <summary>False on the first frame, when there is no earlier bloom to mix in.</summary>
    [FieldOffset(0xCB8)]
    [Source("1B90170 uses a feedback weight of 0 while it is not set")]
    public bool HasBloomHistory;

    /// <summary>ExposureScale of the last frame with bloom.</summary>
    [FieldOffset(0xCBC)]
    [Source("1B90170 passes the current exposure divided by it, then stores the current one")]
    public float LastBloomExposure;

    /// <summary>Frames in a row with feedback blur.</summary>
    [FieldOffset(0xCC0)]
    [Source("1B953F0 raises it on each draw with feedback blur, else clears it; 1B93D80 leaves out the feedback until enough pictures exist")]
    public int FeedbackFrameCount;

    /// <summary>Test switch that turns the colour changes off.</summary>
    [FieldOffset(0xCC5)]
    [Source("1B93D80 replaces the colour settings by plain ones and shows IdentityLut while it is set; 1B92D90 skips the lookup texture")]
    public bool UsesIdentityLut;

    /// <summary>Test switch that replaces the lookup texture by one that changes nothing.</summary>
    [FieldOffset(0xCC6)]
    [Source("1B92D90 uses IdentityLutStrip instead of the lookup textures while it is set")]
    public bool UsesIdentityLutStrip;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0xCC8)]
    public ulong Unk_CC8;

    /// <summary>Auto exposure's correction in stops, after the limits. Above 0 darkens the image, below 0 brightens it.</summary>
    [FieldOffset(0xCD0)]
    [Source("1B91E20 stores the result of 1B91D90 (soft limit by Adaption Max/Min)")]
    public float LimitedAdaption;

    [FieldOffset(0xCD8)]
    [Source("1B90B10 loads \"ToneMapVS\"")]
    public nint VertexShader;

    [FieldOffset(0xCE0)]
    [Source("1B90B10 loads \"ToneMapAdaptVS\"")]
    public nint AdaptVertexShader;

    [FieldOffset(0xCE8)]
    [Source("1B90B10 loads \"ToneMapDynamicResolutionVS\"")]
    public nint DynamicResolutionVertexShader;

    /// <summary>Pixel shaders, counted from 0: 0 halves the picture, 1-4 write the tone curve, 5-13 tone map modes, 14-19 auto exposure, 20-25 bloom, 26 shows the lookup texture, 27-32 final image.</summary>
    [FieldOffset(0xCF0)]
    [Source("1B90B10 loads the 33 \"ToneMap_\" names listed at 3C2C790, from DownSample2x2 to PostOETFFeedBack")]
    public fixed ulong PixelShaders[33];

    /// <summary>Compute shader that copies a flat lookup texture into CurrentLut.</summary>
    [FieldOffset(0xDF8)]
    [Source("1B90B10 loads \"ToneMap_Copy2Dto3DLUTCS\"; 1B93060 runs it")]
    public nint Copy2DTo3DLutShader;

    /// <summary>Compute shader that mixes two flat lookup textures into CurrentLut.</summary>
    [FieldOffset(0xE00)]
    [Source("1B90B10 loads \"ToneMap_Blend2Dto3DLUTCS\"; 1B931F0 runs it")]
    public nint Blend2DTo3DLutShader;

    [FieldOffset(0xE08)]
    [Source("1B90B10 loads \"ToneMap_Blend2D3Dto3DLUTCS\"")]
    public nint Blend2D3DTo3DLutShader;

    /// <summary>Compute shader that mixes two flat lookup textures and fades from FadeStartLut to the result.</summary>
    [FieldOffset(0xE10)]
    [Source("1B90B10 loads \"ToneMap_Blend2D2DandBlend3Dto3DLUTCS\"; 1B93390 runs it")]
    public nint Blend2D2D3DTo3DLutShader;
}
