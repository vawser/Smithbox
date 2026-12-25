using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXToneMapFilter. The final image step: exposure, bloom, colour adjustments, chromatic aberration, feedback blur and vignette. The settings are the blended GPARAM values of the current map area.</summary>
[GameClass("GXBS::GXToneMapFilter", Vtable = 0x3E41B28, Size = 0xE50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE50)]
public unsafe struct GXToneMapFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("232899E passes GXRenderingSystem.PostProcessManager to 2309560, which stores it")]
    public GXPostProcessManager* PostProcessManager;

    /// <summary>Width of the images the filter works on, in pixels.</summary>
    [FieldOffset(0x10)]
    [Source("2309560 copies it from its size argument and makes the full-size targets with it")]
    public int Width;

    /// <summary>Height of the images the filter works on, in pixels.</summary>
    [FieldOffset(0x14)]
    [Source("2309560, after Width")]
    public int Height;

    /// <summary>The targets for auto exposure were created. Without them auto exposure can't run.</summary>
    [FieldOffset(0x18)]
    [Source("creation option; 2309560 makes the luminance targets only when set, 230B220 and 2311810 return when 0")]
    public bool SupportsAutoExposure;

    [FieldOffset(0x19)]
    [Source("creation option; 2309560 makes the bloom targets only when set, 230BE80 returns when 0")]
    public bool SupportsBloom;

    [FieldOffset(0x1A)]
    [Source("creation option; 2309560 makes the lookup textures only when set, 230D840 calls 230C480 only when set")]
    public bool SupportsColorGrading;

    [FieldOffset(0x1B)]
    [Source("creation option; 230D840 tests it before IsChromaticAberrationEnabled")]
    public bool SupportsChromaticAberration;

    [FieldOffset(0x1C)]
    [Source("creation option; 230D840 tests it before IsFeedbackBlurEnabled, 2309560 makes the feedback targets with it")]
    public bool SupportsFeedbackBlur;

    [FieldOffset(0x1D)]
    [Source("creation option; 2309560 sets up LightShaft and 2308AB0 asks it for work only when set")]
    public bool SupportsLightShaft;

    /// <summary>The scene is drawn in checkerboard rendering, half the pixels per frame.</summary>
    [FieldOffset(0x1F)]
    [Source("23277A0 gives it the option that also makes GXSceneBokehFilter use its CB shaders; 230BE80 and 230B5E0 halve widths with it, 230EEF0 keeps two feedback images")]
    public bool IsCheckerboardRendering;

    [FieldOffset(0x20)]
    [Source("creation option; 2309560 makes BloomFeedbackTarget0 and 1 with it, 2308AB0 mixes in the last bloom only when set")]
    public bool SupportsBloomFeedback;

    /// <summary>Draws the light shafts of the sky into the bloom image.</summary>
    [FieldOffset(0x28)]
    [Source("2304E50 creates it; 2578930 loads the \"LightShaft_\" shaders into it")]
    public GXLightShaftFilter* LightShaft;

    /// <summary>Draws dirt spots on the lens into the bloom image.</summary>
    [FieldOffset(0x30)]
    [Source("2304E50 creates it; 2585D50 loads the \"LensDirt_\" shaders into it; 230BE80 runs it when IsLensDirtEnabled is set")]
    public GXLensDirtFilter* LensDirt;

    /// <summary>Exposure in stops: +1 doubles the brightness.</summary>
    [FieldOffset(0x40)]
    [Source("230ADD0 copies the field labelled Exposure (2340460); 230B100 uses 2^value")]
    public float Exposure;

    /// <summary>The exposure scale is divided by this value.</summary>
    [FieldOffset(0x44)]
    [Source("230B100: exposure scale = 2^Exposure / this value")]
    public float ExposureDivisor;

    /// <summary>0 Filmic, 3 Reinhard, 4 RGBM, 5 Copy, 6 Gamma, 7 Sensitometric, 8 ReinhardEx.</summary>
    [FieldOffset(0x60)]
    [Source("230ADD0; label ToneMapMode and its value list in 2340460")]
    public int ToneMapMode;

    [FieldOffset(0x64)]
    [Source("230ADD0; label FilmicContrast in 2306C90")]
    public float FilmicContrast;

    [FieldOffset(0x68)]
    [Source("230ADD0; label ReinhardContrast in 2306C90")]
    public float ReinhardContrast;

    [FieldOffset(0x6C)]
    [Source("230ADD0; label ReinhardWhiteBalance in 2306C90")]
    public float ReinhardWhiteBalance;

    /// <summary>Gamma the finished picture is encoded with.</summary>
    [FieldOffset(0x70)]
    [Source("label Gamma in 2306C90; 230D840 gives the tone map shader 1 and 1 / it when AppliesAfterGamma is set, else it and 1; 2.2 by default, 2308830")]
    public float OutputGamma;

    /// <summary>Brightness of plain white on an HDR screen, in nits.</summary>
    [FieldOffset(0x74)]
    [Source("label HDR PaperWhiteNits in 2306C90; 230D840 reads it for the tone map shader; 250 by default, 2308830")]
    public float HdrPaperWhiteNits;

    /// <summary>Whether the image brightness adapts to the scene like an eye does.</summary>
    [FieldOffset(0x78)]
    [Source("230ADD0; label Enable AutoExposure")]
    public bool IsAutoExposureEnabled;

    /// <summary>The brightness auto exposure aims for.</summary>
    [FieldOffset(0x7C)]
    [Source("230ADD0; label AutoExposure Middle Gray in 2306C90")]
    public float AutoExposureMiddleGray;

    /// <summary>How fast auto exposure adapts to a brighter scene.</summary>
    [FieldOffset(0x80)]
    [Source("230ADD0; label AutoExposure LightAdapt Speed in 2306C90")]
    public float LightAdaptSpeed;

    /// <summary>How fast auto exposure adapts to a darker scene.</summary>
    [FieldOffset(0x84)]
    [Source("230ADD0; label AutoExposure DarkAdapt Speed in 2306C90")]
    public float DarkAdaptSpeed;

    /// <summary>How much more the middle of the screen counts for auto exposure.</summary>
    [FieldOffset(0x88)]
    [Source("230ADD0; label AutoExposure Center Weight in 2306C90")]
    public float CenterWeight;

    /// <summary>The most auto exposure may darken the image, in stops.</summary>
    [FieldOffset(0x8C)]
    [Source("230ADD0; label Adaption Max; 230AE90 limits positive adaption with it, 230B100 then multiplies by 2^-adaption")]
    public float AdaptionMax;

    /// <summary>The most auto exposure may brighten the image, in stops.</summary>
    [FieldOffset(0x90)]
    [Source("230ADD0; label Adaption Min; 230AE90 limits negative adaption with it, 230B100 then multiplies by 2^-adaption")]
    public float AdaptionMin;

    /// <summary>Leaves auto exposure's correction out of the image while on, instead of holding it at its current value.</summary>
    [FieldOffset(0x94)]
    [Source("230ADD0; label FreezeAdaptionFade; 230B100 uses 0 as the adaption when set")]
    public bool FreezeAdaptionFade;

    [FieldOffset(0x95)]
    [Source("230ACD0; label Enable in the bloom panel 2347A60")]
    public bool IsBloomEnabled;

    /// <summary>Number of blur levels the bloom is built from.</summary>
    [FieldOffset(0x98)]
    [Source("230ACD0; label GlareNumLevels")]
    public int GlareLevelCount;

    /// <summary>Strength of the bloom.</summary>
    [FieldOffset(0x9C)]
    [Source("230ACD0; label Glare Luminance")]
    public float GlareLuminance;

    /// <summary>Only pixels brighter than this bloom.</summary>
    [FieldOffset(0xA0)]
    [Source("230ACD0; label Glare Threshold")]
    public float GlareThreshold;

    [FieldOffset(0xA4)]
    [Source("230ACD0; label GlareBloom Alpha")]
    public float GlareBloomAlpha;

    [FieldOffset(0xA8)]
    [Source("230ACD0; label GlareBloom Saturate Ctrl")]
    public float GlareBloomSaturation;

    /// <summary>Scale of the bloom's blur radius.</summary>
    [FieldOffset(0xAC)]
    [Source("230ACD0; label GlareBloom GaussianRadiusScale")]
    public float GlareBloomRadiusScale;

    [FieldOffset(0xB0)]
    [Source("230ACD0; label GlareBloom Smooth")]
    public float GlareBloomSmoothness;

    /// <summary>How much of the last frame's bloom is kept, which steadies flickering.</summary>
    [FieldOffset(0xB4)]
    [Source("230ACD0; label GlareBloom FeedbackWeight")]
    public float GlareBloomFeedbackWeight;

    /// <summary>Whether bright light makes dirt spots on the lens visible. Off by default.</summary>
    [FieldOffset(0xB8)]
    [Source("label EnableLensDirt in the debug menu 2306430; 230BE80 runs LensDirt only when set")]
    public bool IsLensDirtEnabled;

    /// <summary>Which blur level of the bloom lights the dirt spots, 4 by default.</summary>
    [FieldOffset(0xBC)]
    [Source("label LensDirt BlurLevel in 2306430; 230BE80 picks the entry of BloomBlurTargets with it, at most GlareLevelCount - 1")]
    public int LensDirtBlurLevel;

    /// <summary>Brightness of the dirt spots.</summary>
    [FieldOffset(0xC0)]
    [Source("label LensDirt Luminance in 2306430; first value 230BE80 hands to 2585FF0")]
    public float LensDirtLuminance;

    /// <summary>Number of dirt spots, 64 by default.</summary>
    [FieldOffset(0xC4)]
    [Source("label LensDirt ParticleCount in 2306430; 2585FF0 draws that many")]
    public int LensDirtParticleCount;

    /// <summary>Size of the dirt spots, 0.05 by default.</summary>
    [FieldOffset(0xC8)]
    [Source("label LensDirt Size in 2306430; 2585FF0 scales the spots with it")]
    public float LensDirtSize;

    /// <summary>Smallest random scale of a spot, 0.5 by default.</summary>
    [FieldOffset(0xCC)]
    [Source("label LensDirt MinScale in 2306430")]
    public float LensDirtMinScale;

    /// <summary>Largest random scale of a spot, 2 by default.</summary>
    [FieldOffset(0xD0)]
    [Source("label LensDirt MaxScale in 2306430")]
    public float LensDirtMaxScale;

    [FieldOffset(0xD4)]
    [Source("label LensDirt ColorRandomRate in 2306430")]
    public float LensDirtColorRandomRate;

    [FieldOffset(0xD8)]
    [Source("230AD60; label ColorH in 2306C90")]
    public float ColorHue;

    [FieldOffset(0xDC)]
    [Source("230AD60; label ColorS in 2306C90")]
    public float ColorSaturation;

    /// <summary>Added to the colour.</summary>
    [FieldOffset(0xE0)]
    [Source("230AD60; label ColorShift in 2306C90")]
    public Vector4 ColorShift;

    /// <summary>Multiplies the colour.</summary>
    [FieldOffset(0xF0)]
    [Source("230AD60; label ColorScale in 2306C90")]
    public Vector4 ColorScale;

    [FieldOffset(0x100)]
    [Source("230AD60; label ColorV in 2306C90")]
    public float ColorBrightness;

    [FieldOffset(0x104)]
    [Source("230AD60; label Contrast in 2306C90")]
    public float Contrast;

    /// <summary>Whether colours split towards the edges of the screen.</summary>
    [FieldOffset(0x108)]
    [Source("230ADD0; label Enable Chromatic Aberration in 2306C90")]
    public bool IsChromaticAberrationEnabled;

    /// <summary>Amounts of the colour split of chromatic aberration.</summary>
    [FieldOffset(0x10C)]
    [Source("230ADD0; labels ToneLateralDispersion[0] and [1] in 2306C90")]
    public fixed float ToneLateralDispersion[2];

    /// <summary>Whether the previous frame is mixed in to leave trails.</summary>
    [FieldOffset(0x12C)]
    [Source("230AD2F; label Enable in the feedback blur panel 2580E30")]
    public bool IsFeedbackBlurEnabled;

    /// <summary>How much of the previous frame is mixed in.</summary>
    [FieldOffset(0x130)]
    [Source("230AD2F; label FeedbackWeight")]
    public float FeedbackWeight;

    /// <summary>Seconds the feedback weight refers to.</summary>
    [FieldOffset(0x134)]
    [Source("230AD2F; label FeedbackUnitTimeInSeconds")]
    public float FeedbackUnitTime;

    /// <summary>Strength of the darkening at the edges of the screen.</summary>
    [FieldOffset(0x138)]
    [Source("230ADD0; label Power under Vignetting in 2306C90")]
    public float VignettingPower;

    [FieldOffset(0x13C)]
    [Source("230ADD0; label Range under Vignetting in 2306C90")]
    public float VignettingRange;

    [FieldOffset(0x140)]
    [Source("230ADD0; label Shape under Vignetting in 2306C90")]
    public float VignettingShape;

    /// <summary>How much the vignette follows the camera's field of view.</summary>
    [FieldOffset(0x144)]
    [Source("230ADD0; label Fov Dependence in 2306C90")]
    public float VignettingFovDependence;

    [FieldOffset(0x148)]
    [Source("label AspectTrackingMax under Vignetting in 2306C90; 230D840 uses it with the vignette; 4 by default, 2308830")]
    public float VignettingAspectTrackingMax;

    [FieldOffset(0x14C)]
    [Source("label UseTable in 2306C90; 1 by default")]
    public bool UsesToneCurveTable;

    /// <summary>Whether the colour steps come after the gamma step.</summary>
    [FieldOffset(0x14D)]
    [Source("label AfterGamma in 2306C90; 230D840 picks with it which side of OutputGamma the shader gets; 1 by default")]
    public bool AppliesAfterGamma;

    /// <summary>Whether colours are replaced through a colour lookup texture (LUT). 0 is off.</summary>
    [FieldOffset(0x150)]
    [Source("23059F0 copies the block it starts from the GPARAM; label Enable in 2583F90; 230C480 tests it")]
    public int IsColorGradingEnabled;

    /// <summary>ID of the colour lookup texture, -1 for none.</summary>
    [FieldOffset(0x154)]
    [Source("label LutSourceId in 2306C90; 25754A0 finds the texture \"ColorGradingLut_%04d\" with it")]
    public int LutId;

    /// <summary>Seconds a change to another lookup texture takes.</summary>
    [FieldOffset(0x158)]
    [Source("label FadeTime in 2306C90; 230C480 passes it to the fade 230CA80")]
    public float LutFadeTime;

    /// <summary>Lookup texture ID of the settings that are blended from.</summary>
    [FieldOffset(0x15C)]
    [Source("label LutSourceIdA in 2306C90; 2574D70 fills it from the settings blended from")]
    public int FromLutId;

    /// <summary>Lookup texture ID of the settings that are blended to.</summary>
    [FieldOffset(0x160)]
    [Source("label LutSourceIdB in 2306C90; 2574D70 fills it from the settings blended to")]
    public int ToLutId;

    /// <summary>0 shows FromLutTexture, 1 shows ToLutTexture.</summary>
    [FieldOffset(0x164)]
    [Source("label LutBlend in 2306C90; 2574D70 stores the blend between the two settings")]
    public float LutBlend;

    [FieldOffset(0x378)]
    [Source("label prevId in 2306C90; 25754A0 loads FadeFromLutTexture with it")]
    public int FadeFromLutId;

    [FieldOffset(0x37C)]
    [Source("label nextId in 2306C90; 25754A0 loads FadeToLutTexture with it")]
    public int FadeToLutId;

    /// <summary>First lookup texture of the fading path.</summary>
    [FieldOffset(0x380)]
    [Source("25754A0 loads it by FadeFromLutId (block +230h, copied by 23059F0); 230C480 draws with it while UsesLutFade is set")]
    public nint FadeFromLutTexture;

    /// <summary>Second lookup texture of the fading path.</summary>
    [FieldOffset(0x388)]
    [Source("25754A0 loads it by FadeToLutId (block +238h, copied by 23059F0); 230C480 draws with it while UsesLutFade is set")]
    public nint FadeToLutTexture;

    /// <summary>0 shows FadeFromLutTexture, 1 shows FadeToLutTexture.</summary>
    [FieldOffset(0x390)]
    [Source("label ratio in 2306C90, beside prevId and nextId")]
    public float FadeLutBlend;

    /// <summary>The GPARAM resource the lookup texture settings came from.</summary>
    [FieldOffset(0x398)]
    [Source("label resource in 2306C90; 230CA80 compares it with LastLutFadeSource and restarts the fade when it changed")]
    public nint LutFadeSource;

    /// <summary>IDs of the GPARAM settings the lookup texture came from. A change restarts the fade.</summary>
    [FieldOffset(0x3A0)]
    [Source("label GParamId in 2306C90; 230CA80 compares it with LastLutFadeKey")]
    public fixed int LutParamId[2];

    /// <summary>Lookup texture of LutId.</summary>
    [FieldOffset(0x3A8)]
    [Source("23059F0 copies it with the settings, 258h of that block; 25754A0 loads it by LutId")]
    public nint LutTexture;

    /// <summary>Lookup texture of FromLutId.</summary>
    [FieldOffset(0x3B0)]
    [Source("23059F0 copies it with the settings, 260h of that block; 2574D70 takes it from LutTexture of the settings blended from; 230C480 draws with it")]
    public nint FromLutTexture;

    /// <summary>Lookup texture of ToLutId.</summary>
    [FieldOffset(0x3B8)]
    [Source("23059F0 copies it with the settings, 268h of that block; 2574D70 takes it from LutTexture of the settings blended to; 230C480 draws with it")]
    public nint ToLutTexture;

    /// <summary>The targets and shaders have been created.</summary>
    [FieldOffset(0x3C0)]
    [Source("2309560 sets it at its end, 2308EC0 frees everything and clears it")]
    public bool IsCreated;

    /// <summary>When true, bloom starts at a quarter of the screen size instead of half. Read when the targets are created.</summary>
    [FieldOffset(0x3C1)]
    [Source("2309560 divides the size of the bloom targets by 4 instead of 2 when it is set")]
    public bool UsesQuarterSizeBloom;

    /// <summary>Constant buffer of the blur, bright pass and downsample shaders.</summary>
    [FieldOffset(0x3C8)]
    [Source("2309560 makes it with 100h bytes; 230B5E0, 23101B0 and 2310C00 fill it for blurring and downsampling")]
    public nint BlurConstantBuffer;

    /// <summary>Constant buffer of the lookup texture shaders.</summary>
    [FieldOffset(0x3D8)]
    [Source("2309560 makes it with 10h bytes; 230C480 and 230CA80 fill it")]
    public nint LutConstantBuffer;

    /// <summary>Constant buffer of the tone map shaders.</summary>
    [FieldOffset(0x3E8)]
    [Source("2309560 makes it with 1A0h bytes; 230D840 fills it with the exposure, bloom, vignette and other settings")]
    public nint ToneMapConstantBuffer;

    /// <summary>Blend state that adds to the image, used to put the bloom levels together.</summary>
    [FieldOffset(0x3F8)]
    [Source("2309560 makes it with source and target factor one; 230B310 binds it")]
    public nint AdditiveBlendState;

    /// <summary>The tone curve of the current ToneMapMode as a table.</summary>
    [FieldOffset(0x400)]
    [Source("2309560 makes it 1024x1; 230D2C0 draws it with the \"ToneMap_Write...ToneMappingTable\" shaders, 230EEF0 reads it")]
    public GXRenderTarget2D* ToneCurveTarget;

    [FieldOffset(0x408)]
    [Source("2309560 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0x410)]
    [Source("2309560 makes it from AdaptVertexShader")]
    public nint AdaptInputLayout;

    [FieldOffset(0x418)]
    [Source("2309560 makes it from DynamicResolutionVertexShader")]
    public nint DynamicResolutionInputLayout;

    /// <summary>Four images that average the brightness of the picture, down to one pixel.</summary>
    [FieldOffset(0x420)]
    [Source("2309560 makes GXRenderTarget2D of 64, 16, 4 and 1 pixels; 2311810 scales the picture down through them")]
    public fixed ulong LuminanceTargets[4];

    /// <summary>First of two one-pixel images with the brightness auto exposure has adapted to. AdaptedLuminanceIndex says which is current.</summary>
    [FieldOffset(0x440)]
    [Source("2309560 makes it one pixel big; 230B220 draws it from the other one and the current brightness")]
    public GXRenderTarget2D AdaptedLuminance0;

    /// <summary>Second of two one-pixel images with the adapted brightness.</summary>
    [FieldOffset(0x4E0)]
    [Source("second entry of the array 2304E50 makes at AdaptedLuminance0")]
    public GXRenderTarget2D AdaptedLuminance1;

    [FieldOffset(0x580)]
    public GXTexture2D GXTexture2D;

    /// <summary>Lookup texture that changes nothing.</summary>
    [FieldOffset(0x5F0)]
    [Source("2309560 fills the 16x16x16 texture with colours equal to their place")]
    public GXTexture3D IdentityLut;

    /// <summary>The lookup texture in use, with all blending done.</summary>
    [FieldOffset(0x650)]
    [Source("230C750, 230C8E0 and 230CA80 write it, 230C480 returns it for the final image")]
    public GXTexture3D CurrentLut;

    /// <summary>The lookup texture as it was before the running fade.</summary>
    [FieldOffset(0x6B0)]
    [Source("230CA80 copies CurrentLut into it and mixes it with the new textures")]
    public GXTexture3D FadeStartLut;

    /// <summary>Flat version of the lookup texture that changes nothing.</summary>
    [FieldOffset(0x710)]
    [Source("2309560 fills the 256x16 texture with the same colours as IdentityLut; used by 230C750 when no texture is given")]
    public GXTexture2D IdentityLutStrip;

    [FieldOffset(0x780)]
    [Source("2309560 makes a second input layout from VertexShader")]
    public nint VertexInputLayout;

    /// <summary>When true, the tone map settings above keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x788)]
    [Source("230ADD0 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresToneMapSettings;

    /// <summary>When true, the colour settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x789)]
    [Source("230AD60 copies ColorHue to Contrast only while it is 0; label IgnoreParamFromOutside in 2306C90")]
    public bool IgnoresColorSettings;

    /// <summary>When true, the feedback blur settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x78A)]
    [Source("230AD2F copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresFeedbackBlurSettings;

    /// <summary>When true, the bloom settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x78B)]
    [Source("230ACD0 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresBloomSettings;

    /// <summary>When true, the lookup texture settings keep their values and the GPARAM values are not copied in.</summary>
    [FieldOffset(0x78C)]
    [Source("230ACAE copies the block at IsColorGradingEnabled only while it is 0; label IgnoreParamFromOutside in 2306C90")]
    public bool IgnoresColorGradingSettings;

    /// <summary>When true, a new lookup texture fades in over LutFadeTime. When false the textures are switched or mixed directly.</summary>
    [FieldOffset(0x78D)]
    [Source("230C480 takes the fading path 230CA80 with FadeFromLutTexture and FadeToLutTexture when it is set; the constructor sets 1")]
    public bool UsesLutFade;

    /// <summary>Ends the running change of the lookup texture at once. Cleared again on the next draw.</summary>
    [FieldOffset(0x78E)]
    [Source("230CA80 sets LutFadeTimeLeft to 0 when it is set, then clears it; 2309560 sets it")]
    public bool SkipLutFade;

    /// <summary>Seconds left of the current lookup texture change.</summary>
    [FieldOffset(0x790)]
    [Source("230CA80 restarts it at LutFadeTime when the texture changes and counts it down by RealFrameTime")]
    public float LutFadeTimeLeft;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x798)]
    public ulong Unk_798;

    /// <summary>Remembered to notice a change of the lookup texture.</summary>
    [FieldOffset(0x7A0)]
    [Source("230CA80 compares it with two settings values, restarts the fade when they differ and stores them")]
    public fixed int LastLutFadeKey[2];

    /// <summary>Remembered to notice a change of the lookup texture.</summary>
    [FieldOffset(0x7A8)]
    [Source("230CA80 compares it together with LastLutFadeKey and stores the new one")]
    public nint LastLutFadeSource;

    /// <summary>The picture at half size, where auto exposure and bloom start.</summary>
    [FieldOffset(0x7B0)]
    [Source("2309560 makes it half as wide and high as the picture; 23115A0 fills it with \"ToneMap_DownSample2x2PS\"")]
    public GXRenderTarget2D* HalfSizeTarget;

    /// <summary>Only the parts of the picture bright enough to bloom.</summary>
    [FieldOffset(0x7B8)]
    [Source("230C320 draws it with the \"ToneMap_BrightPassPS\" shader; 230BE80 blurs it as the first level")]
    public GXRenderTarget2D* BrightPassTarget;

    /// <summary>The finished bloom, with light shafts added.</summary>
    [FieldOffset(0x7C0)]
    [Source("230BE80 puts the blurred levels together in it; 230EEF0 reads it for the final image")]
    public GXRenderTarget2D* BloomTarget;

    /// <summary>Eight levels of the bloom blur, two images each: result and help image.</summary>
    [FieldOffset(0x7C8)]
    [Source("2309560 makes eight pairs of GXRenderTarget2D, each half the size of the one before; 230BE80 blurs into them")]
    public fixed ulong BloomBlurTargets[16];

    /// <summary>Picture between the two steps of the final image.</summary>
    [FieldOffset(0x848)]
    [Source("2309560 makes it at full size for chromatic aberration or feedback blur; 230EEF0 draws the first step into it")]
    public GXRenderTarget2D* SeparateTarget;

    /// <summary>Previous picture that feedback blur mixes in.</summary>
    [FieldOffset(0x850)]
    [Source("2309560 makes it at full size for feedback blur; 230EEF0 copies the last FeedbackTarget into it")]
    public GXRenderTarget2D* SeparateTarget2;

    /// <summary>First of two pictures kept for feedback blur.</summary>
    [FieldOffset(0x860)]
    [Source("2309560 makes it at full size; 230EEF0 draws the feedback blur into it")]
    public GXRenderTarget2D FeedbackTarget0;

    /// <summary>Second of two pictures kept for feedback blur, only made when two are needed.</summary>
    [FieldOffset(0x900)]
    [Source("2309560 makes it only with the option at 1F; 230EEF0 picks one of the two by the frame number")]
    public GXRenderTarget2D FeedbackTarget1;

    /// <summary>Resolution scale each FeedbackTarget was drawn with.</summary>
    [FieldOffset(0x9A0)]
    [Source("230EEF0 stores the resolution scale of the scene after drawing a FeedbackTarget and uses it when that one is read again")]
    public fixed float FeedbackTargetScales[2];

    /// <summary>First of two bright pass images kept from frame to frame.</summary>
    [FieldOffset(0x9B0)]
    [Source("2309560 makes it for SupportsBloomFeedback; 230C320 draws the new one from the old one")]
    public GXRenderTarget2D BloomFeedbackTarget0;

    /// <summary>Second of two bright pass images kept from frame to frame.</summary>
    [FieldOffset(0xA50)]
    [Source("second entry of the array 2304E50 makes at BloomFeedbackTarget0")]
    public GXRenderTarget2D BloomFeedbackTarget1;

    /// <summary>Which AdaptionReadback texture is next, 0 to 3.</summary>
    [FieldOffset(0xAF0)]
    [Source("2311B80 copies the brightness to this texture, then goes to the next of four")]
    public int ReadbackIndex;

    /// <summary>True once the first AdaptionReadback texture can be read.</summary>
    [FieldOffset(0xAF4)]
    [Source("2311B80 sets it once all four textures were written and reads none before")]
    public bool IsReadbackReady;

    /// <summary>First of four one-pixel textures that bring the adapted brightness back to the processor, some frames late.</summary>
    [FieldOffset(0xB00)]
    [Source("2309560 names the four textures \"AdaptionReadback\"; 2311B80 copies the adapted brightness into them")]
    public GXTexture2D AdaptionReadback0;

    [FieldOffset(0xB70)]
    [Source("2304E50 builds four textures of 70h bytes from AdaptionReadback0 on, this is the second")]
    public GXTexture2D AdaptionReadback1;

    [FieldOffset(0xBE0)]
    [Source("2304E50, third of the four")]
    public GXTexture2D AdaptionReadback2;

    [FieldOffset(0xC50)]
    [Source("2304E50, last of the four")]
    public GXTexture2D AdaptionReadback3;

    /// <summary>Auto exposure's current correction in stops, before the limits. Above 0 darkens the image, below 0 brightens it.</summary>
    [FieldOffset(0xCC0)]
    [Source("2311930 reads it back from the graphics card, 230B100 limits it with Adaption Max/Min and uses 2^-value")]
    public float Adaption;

    /// <summary>The factor the image brightness is multiplied by this frame.</summary>
    [FieldOffset(0xCC4)]
    [Source("230B100: 2^Exposure / ExposureDivisor * 2^-LimitedAdaption")]
    public float ExposureScale;

    [FieldOffset(0xCC8)]
    [Source("230BE80 multiplies GlareBloomAlpha by it and skips the bloom when the result is not above 0")]
    public float BloomAlphaScale;

    /// <summary>Frames left in which Adaption is cleared. It has no effect while auto exposure is on.</summary>
    [FieldOffset(0xCCC)]
    [Source("230B100 counts it down each frame and sets Adaption to 0 while it is above 0 and auto exposure is off")]
    public uint AdaptionResetFrames;

    /// <summary>Allows the final image to be drawn in two steps when chromatic aberration or feedback blur need it.</summary>
    [FieldOffset(0xCD0)]
    [Source("230EEF0 draws the final image in two steps with the \"SeparateBegin\" and \"SeparateEnd\" shaders only when it is set; the constructor sets 1")]
    public bool UsesSeparatePasses;

    /// <summary>Auto exposure jumps to the current brightness on the next draw instead of adapting slowly.</summary>
    [FieldOffset(0xCD1)]
    [Source("2309560 sets it; 230FA90 and 230FD20 use a shader without the slow adaption while it is set, then clear it")]
    public bool ResetsAdaptedLuminance;

    /// <summary>Which adapted brightness image is written this frame.</summary>
    [FieldOffset(0xCD4)]
    [Source("2308AB0 switches it between 0 and 1 on each draw; 230B220 picks AdaptedLuminance0 or 1 with it")]
    public int AdaptedLuminanceIndex;

    [FieldOffset(0xCE0)]
    [Source("230EEF0 goes through SeparateTarget when it is set, even without chromatic aberration and feedback blur")]
    public bool ForcesSeparateTarget;

    [FieldOffset(0xCE4)]
    [Source("2308AB0 switches it between 0 and 1 while the bloom feedback is used; 230C320 picks BloomFeedbackTarget0 or 1 with it")]
    public int BloomFeedbackParity;

    /// <summary>False on the first frame, when there is no earlier bloom to mix in.</summary>
    [FieldOffset(0xCE8)]
    [Source("2308AB0 uses a feedback weight of 0 while it is not set")]
    public bool HasBloomHistory;

    /// <summary>ExposureScale of the last frame with bloom.</summary>
    [FieldOffset(0xCEC)]
    [Source("2308AB0 passes the current exposure divided by it, then stores the current one")]
    public float LastBloomExposure;

    /// <summary>Frames in a row with feedback blur.</summary>
    [FieldOffset(0xCF0)]
    [Source("230EEF0 raises it on each draw with feedback blur, else clears it; 230D840 leaves out the feedback until enough pictures exist")]
    public int FeedbackFrameCount;

    /// <summary>Test switch that shows the lookup texture on the screen.</summary>
    [FieldOffset(0xCF4)]
    [Source("label DebugDrawLUT in 2306C90; 230D840 draws an extra pass while it is set")]
    public bool ShowsLut;

    /// <summary>Test switch that turns the colour changes off.</summary>
    [FieldOffset(0xCF5)]
    [Source("230D840 replaces the colour settings by plain ones and shows IdentityLut while it is set; 230C480 skips the lookup texture")]
    public bool UsesIdentityLut;

    /// <summary>Test switch that replaces the lookup texture by one that changes nothing.</summary>
    [FieldOffset(0xCF6)]
    [Source("230C480 uses IdentityLutStrip instead of the lookup textures while it is set")]
    public bool UsesIdentityLutStrip;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0xCF8)]
    public ulong Unk_CF8;

    /// <summary>Auto exposure's correction in stops, after the limits. Above 0 darkens the image, below 0 brightens it.</summary>
    [FieldOffset(0xD00)]
    [Source("230B100 stores the result of 230AE90 (soft limit by Adaption Max/Min)")]
    public float LimitedAdaption;

    [FieldOffset(0xD08)]
    [Source("2309560 loads \"ToneMapVS\"")]
    public nint VertexShader;

    [FieldOffset(0xD10)]
    [Source("2309560 loads \"ToneMapAdaptVS\"")]
    public nint AdaptVertexShader;

    [FieldOffset(0xD18)]
    [Source("2309560 loads \"ToneMapDynamicResolutionVS\"")]
    public nint DynamicResolutionVertexShader;

    /// <summary>Pixel shaders, counted from 0: 0 halves the picture, 1-4 write the tone curve, 5-13 tone map modes, 14-19 auto exposure, 20-25 bloom, 26 shows the lookup texture, 27-32 final image.</summary>
    [FieldOffset(0xD20)]
    [Source("2309560 loads the names listed at 4D6D7B0 in this order")]
    public fixed ulong PixelShaders[33];

    /// <summary>Compute shader that copies a flat lookup texture into CurrentLut.</summary>
    [FieldOffset(0xE28)]
    [Source("2309560 loads \"ToneMap_Copy2Dto3DLUTCS\"; 230C750 runs it")]
    public nint Copy2DTo3DLutShader;

    /// <summary>Compute shader that mixes two flat lookup textures into CurrentLut.</summary>
    [FieldOffset(0xE30)]
    [Source("2309560 loads \"ToneMap_Blend2Dto3DLUTCS\"; 230C8E0 runs it")]
    public nint Blend2DTo3DLutShader;

    [FieldOffset(0xE38)]
    [Source("2309560 loads \"ToneMap_Blend2D3Dto3DLUTCS\"")]
    public nint Blend2D3DTo3DLutShader;

    /// <summary>Compute shader that mixes two flat lookup textures and fades from FadeStartLut to the result.</summary>
    [FieldOffset(0xE40)]
    [Source("2309560 loads \"ToneMap_Blend2D2DandBlend3Dto3DLUTCS\"; 230CA80 runs it")]
    public nint Blend2D2D3DTo3DLutShader;
}
