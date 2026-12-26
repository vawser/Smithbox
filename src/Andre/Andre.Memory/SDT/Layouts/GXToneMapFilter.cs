using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXToneMapFilter. The final image step: exposure, bloom, colour adjustments, chromatic aberration, feedback blur and vignette. The settings are the blended GPARAM values of the current map area.</summary>
[GameClass("GXBS::GXToneMapFilter", Vtable = 0x324F1A8, Size = 0xE30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE30)]
public unsafe struct GXToneMapFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("13ED4B passes GXRenderingSystem.PostProcessManager to 24EB90, which stores it")]
    public GXPostProcessManager* PostProcessManager;

    /// <summary>Width of the images the filter works on, in pixels.</summary>
    [FieldOffset(0x10)]
    [Source("24EB90 copies it from its size argument and makes the full-size targets with it")]
    public int Width;

    /// <summary>Height of the images the filter works on, in pixels.</summary>
    [FieldOffset(0x14)]
    [Source("24EB90, after Width")]
    public int Height;

    /// <summary>The targets for auto exposure were created. Without them auto exposure can't run.</summary>
    [FieldOffset(0x18)]
    [Source("creation option; 24EB90 makes the luminance targets only when set, 254620 and 253A10 return when 0")]
    public bool SupportsAutoExposure;

    [FieldOffset(0x19)]
    [Source("creation option; 24EB90 makes the bloom targets only when set, 2536C0 returns when 0")]
    public bool SupportsBloom;

    /// <summary>Colour lookup textures were created.</summary>
    [FieldOffset(0x1A)]
    [Source("creation option; 24EB90 makes the lookup textures only when it is set")]
    public bool SupportsColorGrading;

    [FieldOffset(0x1B)]
    [Source("creation option; 2508B0 tests it before IsChromaticAberrationEnabled")]
    public bool SupportsChromaticAberration;

    [FieldOffset(0x1C)]
    [Source("creation option; 2508B0 tests it before IsFeedbackBlurEnabled, 24EB90 makes the feedback targets with it")]
    public bool SupportsFeedbackBlur;

    [FieldOffset(0x1D)]
    [Source("2519B1 and 253050 only draw the light shafts when it is set")]
    public bool SupportsLightShaft;

    /// <summary>Feedback blur mixes in the picture from two frames ago instead of the last one.</summary>
    [FieldOffset(0x1F)]
    [Source("creation option; 24EB90 makes FeedbackTarget1 only when it is set, 252D30 then picks one of the two by the frame number; 2508B0 waits for one more picture with it")]
    public bool UsesTwoFeedbackTargets;

    [FieldOffset(0x20)]
    [Source("24E3F0 clears it beside the other options")]
    public bool SupportsBloomFeedback;

    /// <summary>Draws the light shafts of the sky into the bloom image.</summary>
    [FieldOffset(0x28)]
    [Source("24E3F0 creates it; 3A91E0 loads the \"LightShaft_\" shaders into it")]
    public GXLightShaftFilter* LightShaft;

    /// <summary>Exposure in stops: +1 doubles the brightness.</summary>
    [FieldOffset(0x30)]
    [Source("2565A0 copies the field labelled Exposure (2A3160); 250060 uses 2^value")]
    public float Exposure;

    /// <summary>The exposure scale is divided by this value.</summary>
    [FieldOffset(0x34)]
    [Source("250060: exposure scale = 2^Exposure / this value")]
    public float ExposureDivisor;

    /// <summary>Old debug setting.</summary>
    [FieldOffset(0x40)]
    [Source("menu 2566B0, \"Scaler\" under \"Deprecated\", a field of three numbers; no drawing code was seen to read it")]
    public fixed float OldScaler[3];

    /// <summary>0 Filmic, 3 Reinhard, 4 RGBM, 5 Copy, 6 Gamma, 7 Sensitometric, 8 ReinhardEx.</summary>
    [FieldOffset(0x50)]
    [Source("2565A0 copies it from the settings labelled ToneMapMode in 2A3160, which lists the values")]
    public int ToneMapMode;

    [FieldOffset(0x54)]
    [Source("2565A0; label FilmicContrast in 2A3160")]
    public float FilmicContrast;

    [FieldOffset(0x58)]
    [Source("2565A0; label ReinhardContrast in 2A3160")]
    public float ReinhardContrast;

    [FieldOffset(0x5C)]
    [Source("2565A0; label ReinhardWhiteBalance in 2A3160")]
    public float ReinhardWhiteBalance;

    /// <summary>Gamma of the final picture.</summary>
    [FieldOffset(0x60)]
    [Source("menu 2566B0, \"Gamma\" in the group for the output curve")]
    public float OutputGamma;

    /// <summary>Brightness of white on an HDR screen, in nits.</summary>
    [FieldOffset(0x64)]
    [Source("menu 2566B0, \"HDR PaperWhiteNits\"")]
    public float HdrPaperWhiteNits;

    /// <summary>Whether the image brightness adapts to the scene like an eye does.</summary>
    [FieldOffset(0x68)]
    [Source("2565A0; label Enable AutoExposure")]
    public bool IsAutoExposureEnabled;

    /// <summary>The brightness auto exposure aims for.</summary>
    [FieldOffset(0x6C)]
    [Source("2565A0; label AutoExposure Middle Gray in 2A3160")]
    public float AutoExposureMiddleGray;

    /// <summary>How fast auto exposure adapts to a brighter scene.</summary>
    [FieldOffset(0x70)]
    [Source("2565A0; label AutoExposure LightAdapt Speed in 2A3160")]
    public float LightAdaptSpeed;

    /// <summary>How fast auto exposure adapts to a darker scene.</summary>
    [FieldOffset(0x74)]
    [Source("2565A0; label AutoExposure DarkAdapt Speed in 2A3160")]
    public float DarkAdaptSpeed;

    /// <summary>How much more the middle of the screen counts for auto exposure.</summary>
    [FieldOffset(0x78)]
    [Source("2565A0; label AutoExposure Center Weight in 2A3160")]
    public float CenterWeight;

    /// <summary>The most auto exposure may darken the image, in stops.</summary>
    [FieldOffset(0x7C)]
    [Source("2565A0; label Adaption Max; 24D920 limits positive adaption with it, 250060 then multiplies by 2^-adaption")]
    public float AdaptionMax;

    /// <summary>The most auto exposure may brighten the image, in stops.</summary>
    [FieldOffset(0x80)]
    [Source("2565A0; label Adaption Min; 24D920 limits negative adaption with it, 250060 then multiplies by 2^-adaption")]
    public float AdaptionMin;

    /// <summary>Leaves auto exposure's correction out of the image while on, instead of holding it at its current value.</summary>
    [FieldOffset(0x84)]
    [Source("2565A0; label FreezeAdaptionFade; 250060 uses 0 as the adaption when set")]
    public bool FreezeAdaptionFade;

    [FieldOffset(0x85)]
    [Source("140FA0 copies the blended bloom settings; label Enable in 2AD1D0")]
    public bool IsBloomEnabled;

    /// <summary>Number of blur levels the bloom is built from.</summary>
    [FieldOffset(0x88)]
    [Source("140FA0; label GlareNumLevels in 2AD1D0")]
    public int GlareLevelCount;

    /// <summary>Strength of the bloom.</summary>
    [FieldOffset(0x8C)]
    [Source("140FA0; label Glare Luminance in 2AD1D0")]
    public float GlareLuminance;

    /// <summary>Only pixels brighter than this bloom.</summary>
    [FieldOffset(0x90)]
    [Source("140FA0; label Glare Threshold in 2AD1D0")]
    public float GlareThreshold;

    [FieldOffset(0x94)]
    [Source("140FA0; label GlareBloom Alpha in 2AD1D0")]
    public float GlareBloomAlpha;

    [FieldOffset(0x98)]
    [Source("140FA0; label GlareBloom Saturate Ctrl in 2AD1D0")]
    public float GlareBloomSaturation;

    /// <summary>Scale of the bloom's blur radius.</summary>
    [FieldOffset(0x9C)]
    [Source("140FA0; label GlareBloom GaussianRadiusScale in 2AD1D0")]
    public float GlareBloomRadiusScale;

    [FieldOffset(0xA0)]
    [Source("140FA0; label GlareBloom Smooth in 2AD1D0")]
    public float GlareBloomSmoothness;

    /// <summary>How much of the last frame's bloom is kept, which steadies flickering.</summary>
    [FieldOffset(0xA4)]
    [Source("140FA0; label GlareBloom FeedbackWeight in 2AD1D0")]
    public float GlareBloomFeedbackWeight;

    [FieldOffset(0xA8)]
    [Source("2565A0; label ColorH in 2A3160")]
    public float ColorHue;

    [FieldOffset(0xAC)]
    [Source("2565A0; label ColorS in 2A3160")]
    public float ColorSaturation;

    [FieldOffset(0xB0)]
    [Source("2565A0; label ColorV in 2A3160")]
    public float ColorBrightness;

    [FieldOffset(0xB4)]
    [Source("2565A0; label Contrast in 2A3160")]
    public float Contrast;

    /// <summary>Whether colours split towards the edges of the screen.</summary>
    [FieldOffset(0xB8)]
    [Source("2565A0; label Enable Chromatic Aberration in 2A3160")]
    public bool IsChromaticAberrationEnabled;

    /// <summary>Amounts of the colour split of chromatic aberration.</summary>
    [FieldOffset(0xBC)]
    [Source("2565A0; labels ToneLateralDispersion 0 and 1 in 2A3160")]
    public fixed float ToneLateralDispersion[2];

    /// <summary>Whether the previous frame is mixed in to leave trails.</summary>
    [FieldOffset(0xDC)]
    [Source("140FA0; label Enable in 2B01B0")]
    public bool IsFeedbackBlurEnabled;

    /// <summary>How much of the previous frame is mixed in.</summary>
    [FieldOffset(0xE0)]
    [Source("140FA0; label FeedbackWeight in 2B01B0")]
    public float FeedbackWeight;

    /// <summary>Seconds the feedback weight refers to.</summary>
    [FieldOffset(0xE4)]
    [Source("140FA0; label FeedbackUnitTimeInSeconds in 2B01B0")]
    public float FeedbackUnitTime;

    /// <summary>Strength of the darkening at the edges of the screen.</summary>
    [FieldOffset(0xE8)]
    [Source("2565A0; label Power under Vignetting in 2A3160")]
    public float VignettingPower;

    [FieldOffset(0xEC)]
    [Source("2565A0; label Range under Vignetting in 2A3160")]
    public float VignettingRange;

    [FieldOffset(0xF0)]
    [Source("2565A0; label Shape under Vignetting in 2A3160")]
    public float VignettingShape;

    /// <summary>How much the vignette follows the camera's field of view.</summary>
    [FieldOffset(0xF4)]
    [Source("2565A0; label Fov Dependence under Vignetting in 2A3160")]
    public float VignettingFovDependence;

    /// <summary>Old debug setting.</summary>
    [FieldOffset(0xF8)]
    [Source("menu 2566B0, \"UseTable\" under \"Deprecated\"; no drawing code was seen to read it")]
    public bool UsesOldTable;

    /// <summary>Old debug setting.</summary>
    [FieldOffset(0xF9)]
    [Source("menu 2566B0, \"AfterGamma\" under \"Deprecated\"; no drawing code was seen to read it")]
    public bool OldAfterGamma;

    /// <summary>Whether colours are replaced through a colour lookup texture (LUT). 0 is off.</summary>
    [FieldOffset(0x100)]
    [Source("24D7A0 copies the block it starts from the GPARAM; label Enable in 2A8650; 2525E0 tests it")]
    public int IsColorGradingEnabled;

    /// <summary>ID of the colour lookup texture, -1 for none.</summary>
    [FieldOffset(0x104)]
    [Source("24D7A0 copies it; label LutSourceId in 2A8650; 13BE40 starts it at -1")]
    public int LutId;

    /// <summary>Lookup texture ID of the settings that are blended from.</summary>
    [FieldOffset(0x108)]
    [Source("2AB260 copies the LutId of the settings blended from")]
    public int FromLutId;

    /// <summary>Lookup texture ID of the settings that are blended to.</summary>
    [FieldOffset(0x10C)]
    [Source("2AB260 copies the LutId of the settings blended to")]
    public int ToLutId;

    /// <summary>0 shows FromLutTexture, 1 shows ToLutTexture.</summary>
    [FieldOffset(0x110)]
    [Source("2AB260 stores the blend between the two settings, 0 or 1 at the ends; 2525E0 hands it to the shader that mixes the two textures")]
    public float LutBlend;

    /// <summary>Lookup texture of LutId.</summary>
    [FieldOffset(0x328)]
    [Source("2AB260 copies it between the settings blocks, beside LutId")]
    public nint LutTexture;

    [FieldOffset(0x330)]
    [Source("2AB260 copies the LutTexture of the settings blended from; 2525E0 reads it")]
    public nint FromLutTexture;

    [FieldOffset(0x338)]
    [Source("2AB260 copies the LutTexture of the settings blended to; 2525E0 reads it")]
    public nint ToLutTexture;

    /// <summary>The targets and shaders have been created.</summary>
    [FieldOffset(0x348)]
    [Source("24EB90 sets it at its end, 24FBC0 frees everything and clears it")]
    public bool IsCreated;

    /// <summary>When true, bloom starts at a quarter of the screen size instead of half. Read when the targets are created.</summary>
    [FieldOffset(0x349)]
    [Source("24EB90 divides the size of the bloom targets by 4 instead of 2 when it is set")]
    public bool UsesQuarterSizeBloom;

    /// <summary>Constant buffer of the tone map shaders.</summary>
    [FieldOffset(0x350)]
    [Source("24EB90 makes it with 1A0h bytes; 2508B0 fills it with the exposure, bloom, vignette and other settings")]
    public nint ToneMapConstantBuffer;

    /// <summary>Constant buffer of the lookup texture shaders.</summary>
    [FieldOffset(0x360)]
    [Source("24EB90 makes it (1F7D60); 24E8E0 releases it")]
    public nint LutConstantBuffer;

    /// <summary>Constant buffer of the blur, bright pass and downsample shaders.</summary>
    [FieldOffset(0x370)]
    [Source("24EB90 makes it with 100h bytes; 253AA0 fills it")]
    public nint BlurConstantBuffer;

    /// <summary>Blend state that adds to the image, used to put the bloom levels together.</summary>
    [FieldOffset(0x380)]
    [Source("24EB90 makes it with source and target factor one; 255C90 binds it")]
    public nint AdditiveBlendState;

    /// <summary>The tone curve of the current ToneMapMode as a table.</summary>
    [FieldOffset(0x388)]
    [Source("24EB90 makes it 1024x1; 252430 draws it with the \"ToneMap_Write...ToneMappingTable\" shaders, 252D30 reads it")]
    public GXRenderTarget2D* ToneCurveTarget;

    [FieldOffset(0x390)]
    [Source("24EB90 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0x398)]
    [Source("24EB90 makes it from AdaptVertexShader")]
    public nint AdaptInputLayout;

    /// <summary>Four images that average the brightness of the picture, down to one pixel.</summary>
    [FieldOffset(0x3A0)]
    [Source("24EB90 makes GXRenderTarget2D of 64, 16, 4 and 1 pixels; 253A10 scales the picture down through them")]
    public fixed ulong LuminanceTargets[4];

    /// <summary>First of two one-pixel images with the brightness auto exposure has adapted to. AdaptedLuminanceIndex says which is current.</summary>
    [FieldOffset(0x3C0)]
    [Source("24EB90 makes it one pixel big; 254620 draws it from the other one and the current brightness")]
    public GXRenderTarget2D AdaptedLuminance0;

    /// <summary>Second of two one-pixel images with the adapted brightness.</summary>
    [FieldOffset(0x490)]
    [Source("second entry of the array 24E3F0 makes at AdaptedLuminance0")]
    public GXRenderTarget2D AdaptedLuminance1;

    /// <summary>Fixed brightness the final image step reads. The adapted brightness reaches the picture through ExposureScale instead, unless that switch is turned off.</summary>
    [FieldOffset(0x560)]
    [Source("24EB90 makes it one pixel big with fixed numbers; 2508B0 gives it to the shader in place of AdaptedLuminance when SupportsAutoExposure is off or the switch \"Adapt via CPU\" of the menu 2566B0 is on, as it is from the start")]
    public GXTexture2D FixedLuminance;

    /// <summary>Lookup texture that changes nothing.</summary>
    [FieldOffset(0x5D0)]
    [Source("24EB90 fills the 16x16x16 texture with colours equal to their place")]
    public GXTexture3D IdentityLut;

    /// <summary>The lookup texture in use, with all blending done.</summary>
    [FieldOffset(0x630)]
    [Source("24EB90 makes it as a 3D texture; 24E8E0 releases it")]
    public GXTexture3D CurrentLut;

    /// <summary>Flat version of the lookup texture that changes nothing.</summary>
    [FieldOffset(0x690)]
    [Source("24EB90 fills the 256x16 texture with the same colours as IdentityLut; used by 252880 when no texture is given")]
    public GXTexture2D IdentityLutStrip;

    [FieldOffset(0x700)]
    [Source("24EB90 makes a second input layout from VertexShader")]
    public nint VertexInputLayout;

    /// <summary>When true, the exposure, tone map, vignette and colour values above are kept and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x708)]
    [Source("140FA0 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresToneMapSettings;

    /// <summary>When true, the feedback blur settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x709)]
    [Source("140FA0 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresFeedbackBlurSettings;

    /// <summary>When true, the bloom settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x70A)]
    [Source("140FA0 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresBloomSettings;

    /// <summary>When true, the lookup texture settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x70B)]
    [Source("140FA0 copies the block at IsColorGradingEnabled only while it is 0; the constructor sets 0")]
    public bool IgnoresColorGradingSettings;

    /// <summary>The picture at half size, where auto exposure and bloom start.</summary>
    [FieldOffset(0x710)]
    [Source("24EB90 makes it half as wide and high as the picture; 251FD0 fills it with \"ToneMap_DownSample2x2PS\"")]
    public GXRenderTarget2D* HalfSizeTarget;

    /// <summary>Only the parts of the picture bright enough to bloom.</summary>
    [FieldOffset(0x718)]
    [Source("253560 draws it with the \"ToneMap_BrightPassPS\" shader; 2536C0 blurs it as the first level")]
    public GXRenderTarget2D* BrightPassTarget;

    /// <summary>The finished bloom, with light shafts added.</summary>
    [FieldOffset(0x720)]
    [Source("2536C0 puts the blurred levels together in it; 252D30 reads it for the final image")]
    public GXRenderTarget2D* BloomTarget;

    /// <summary>Eight levels of the bloom blur, two images each: result and help image.</summary>
    [FieldOffset(0x728)]
    [Source("24EB90 makes eight pairs of GXRenderTarget2D, each half the size of the one before; 2536C0 blurs into them")]
    public fixed ulong BloomBlurTargets[16];

    /// <summary>Picture between the two steps of the final image.</summary>
    [FieldOffset(0x7A8)]
    [Source("24EB90 makes it at full size for chromatic aberration or feedback blur; 252D30 draws the first step into it")]
    public GXRenderTarget2D* SeparateTarget;

    /// <summary>Previous picture that feedback blur mixes in.</summary>
    [FieldOffset(0x7B0)]
    [Source("24EB90 makes it at full size for feedback blur; 252D30 copies the last FeedbackTarget into it")]
    public GXRenderTarget2D* SeparateTarget2;

    /// <summary>First of two pictures kept for feedback blur.</summary>
    [FieldOffset(0x7C0)]
    [Source("24EB90 makes it at full size; 252D30 draws the feedback blur into it")]
    public GXRenderTarget2D FeedbackTarget0;

    /// <summary>Second of two pictures kept for feedback blur, only made when two are needed.</summary>
    [FieldOffset(0x890)]
    [Source("24EB90 makes it only with the option at 1F; 252D30 picks one of the two by the frame number")]
    public GXRenderTarget2D FeedbackTarget1;

    /// <summary>First of two bright pass images kept from frame to frame.</summary>
    [FieldOffset(0x960)]
    [Source("24EB90 makes it for SupportsBloomFeedback; 253560 draws the new one from the old one")]
    public GXRenderTarget2D BloomFeedbackTarget0;

    /// <summary>Second of two bright pass images kept from frame to frame.</summary>
    [FieldOffset(0xA30)]
    [Source("second entry of the array 24E3F0 makes at BloomFeedbackTarget0")]
    public GXRenderTarget2D BloomFeedbackTarget1;

    /// <summary>Which AdaptionReadback texture is next, 0 to 3.</summary>
    [FieldOffset(0xB00)]
    [Source("255F30 copies the brightness to this texture, then goes to the next of four")]
    public int ReadbackIndex;

    /// <summary>True once the first AdaptionReadback texture can be read.</summary>
    [FieldOffset(0xB04)]
    [Source("255F30 sets it once all four textures were written and reads none before")]
    public bool IsReadbackReady;

    /// <summary>First of four one-pixel textures that bring the adapted brightness back to the processor, some frames late.</summary>
    [FieldOffset(0xB10)]
    [Source("24EB90 names the four textures \"AdaptionReadback\"; 255F30 copies the adapted brightness into them")]
    public GXTexture2D AdaptionReadback0;

    [FieldOffset(0xB80)]
    [Source("24EB90 makes four textures of 70h bytes, starting at AdaptionReadback0")]
    public GXTexture2D AdaptionReadback1;

    [FieldOffset(0xBF0)]
    [Source("24EB90, third of the four")]
    public GXTexture2D AdaptionReadback2;

    [FieldOffset(0xC60)]
    [Source("24EB90, last of the four")]
    public GXTexture2D AdaptionReadback3;

    /// <summary>Auto exposure's current correction in stops, before the limits. Above 0 darkens the image, below 0 brightens it.</summary>
    [FieldOffset(0xCD0)]
    [Source("2560E0 reads it back from the graphics card, 250060 limits it with Adaption Max/Min and uses 2^-value")]
    public float Adaption;

    /// <summary>The factor the image brightness is multiplied by this frame.</summary>
    [FieldOffset(0xCD4)]
    [Source("250060: 2^Exposure / ExposureDivisor * 2^-LimitedAdaption")]
    public float ExposureScale;

    [FieldOffset(0xCD8)]
    [Source("2536C0 multiplies GlareBloomAlpha by it and skips the bloom when the result is not above 0")]
    public float BloomAlphaScale;

    /// <summary>Frames left in which auto exposure adapts at a high fixed rate instead of its own two speeds. With auto exposure off, Adaption is cleared during them. Only a button of the debug menu (256180) was found to set it, to 5; otherwise it stays 0.</summary>
    [FieldOffset(0xCDC)]
    [Source("250060 counts it down and sets Adaption to 0 while it is above 0 and auto exposure is off; 250130 sets a flag from it, with which 2508B0 gives the shader the rate 4 in place of the two speeds")]
    public uint AdaptionResetFrames;

    /// <summary>Auto exposure jumps to the current brightness on the next draw instead of adapting slowly.</summary>
    [FieldOffset(0xCE0)]
    [Source("the constructor and 24EB90 set it; 254700 uses a shader without the slow adaption while it is set, then clears it")]
    public bool ResetsAdaptedLuminance;

    /// <summary>Which adapted brightness image is written this frame.</summary>
    [FieldOffset(0xCE4)]
    [Source("254620 draws into this one of the two and reads the other; 250130 swaps it each frame")]
    public int AdaptedLuminanceIndex;

    [FieldOffset(0xCF0)]
    [Source("252D30 goes through SeparateTarget when it is set, even without chromatic aberration and feedback blur")]
    public bool ForcesSeparateTarget;

    [FieldOffset(0xCF4)]
    [Source("250130 swaps it each frame; 253560 picks one of the two bloom images with it and draws into the other")]
    public int BloomFeedbackParity;

    /// <summary>False on the first frame, when there is no earlier bloom to mix in.</summary>
    [FieldOffset(0xCF8)]
    [Source("250130 sets it after drawing the bloom and clears it without feedback; 24FBC0 clears it")]
    public bool HasBloomHistory;

    /// <summary>ExposureScale of the last frame with bloom.</summary>
    [FieldOffset(0xCFC)]
    [Source("250130 divides the current exposure by it and stores the current one")]
    public float LastBloomExposure;

    /// <summary>Frames in a row with feedback blur.</summary>
    [FieldOffset(0xD00)]
    [Source("252D30 raises it on each draw with feedback blur, else clears it; 2508B0 leaves out the feedback until enough pictures exist")]
    public int FeedbackFrameCount;

    /// <summary>Test switch that shows the colour lookup texture on the screen.</summary>
    [FieldOffset(0xD04)]
    [Source("2508B0 draws the lookup texture in use on the screen (256190, shader \"ToneMap_VisualizeLUTPS\") while it is set")]
    public bool ShowsLut;

    /// <summary>Test switch that turns the colour changes off.</summary>
    [FieldOffset(0xD05)]
    [Source("2508B0 replaces the colour settings by plain ones and shows IdentityLut while it is set; 2525E0 skips the lookup texture")]
    public bool UsesIdentityLut;

    /// <summary>Test switch that replaces the lookup texture by one that changes nothing.</summary>
    [FieldOffset(0xD06)]
    [Source("2525E0 uses IdentityLutStrip instead of the lookup textures while it is set")]
    public bool UsesIdentityLutStrip;

    /// <summary>Corners of the lookup texture preview that ShowsLut turns on.</summary>
    [FieldOffset(0xD08)]
    [Source("24EB90 makes it with 60h bytes; 256190 writes the corners into it and draws with it")]
    public nint LutPreviewVertexBuffer;

    /// <summary>Auto exposure's correction in stops, after the limits. Above 0 darkens the image, below 0 brightens it.</summary>
    [FieldOffset(0xD10)]
    [Source("250060 stores the result of 24D920 (soft limit by Adaption Max/Min)")]
    public float LimitedAdaption;

    [FieldOffset(0xD18)]
    [Source("24EB90 loads \"ToneMapVS\"")]
    public nint VertexShader;

    [FieldOffset(0xD20)]
    [Source("24EB90 loads \"ToneMapAdaptVS\"")]
    public nint AdaptVertexShader;

    /// <summary>Pixel shaders, counted from 0: 0 halves the picture, 1-4 write the tone curve, 5-13 tone map modes, 14-19 auto exposure, 20-25 bloom, 26 shows the lookup texture, 27-30 final image.</summary>
    [FieldOffset(0xD28)]
    [Source("24EB90 loads the 31 \"ToneMap_\" names listed at 3114B00, from DownSample2x2 to LUTFeedBackSeparateEnd")]
    public fixed ulong PixelShaders[31];

    /// <summary>Compute shader that copies a flat lookup texture into CurrentLut.</summary>
    [FieldOffset(0xE20)]
    [Source("24EB90 loads \"ToneMap_Copy2Dto3DLUTCS\"; 252880 runs it")]
    public nint Copy2DTo3DLutShader;

    /// <summary>Compute shader that mixes two flat lookup textures into CurrentLut.</summary>
    [FieldOffset(0xE28)]
    [Source("24EB90 loads \"ToneMap_Blend2Dto3DLUTCS\"; 252AC0 runs it")]
    public nint Blend2DTo3DLutShader;
}
