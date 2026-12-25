using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPhotoModeMan. Its size isn't known: the struct ends at the last field found. Photo mode: its free camera and the picture settings chosen in its menu</summary>
[GameClass("CSPhotoModeMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x438)]
public unsafe struct CSPhotoModeMan
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CSPhotoModeMan.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>True while photo mode is on</summary>
    [FieldOffset(0x10)]
    [Source("A53B40 returns it to the HUD, the menus and the frame timing; A53240 clears it when photo mode ends")]
    public bool IsActive;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x11)]
    public byte Unk_11;

    /// <summary>State of the graphics load balancer to go back to after photo mode</summary>
    [FieldOffset(0x12)]
    [Source("inferred: A53240 hands it back to 1297370, which switches the graphics load balancer")]
    public bool WasLoadBalancerOn;

    /// <summary>Seconds the current frame took</summary>
    [FieldOffset(0x14)]
    [Source("A54230 stores the step it is called with and divides MotionBlurIntensity by it times MotionBlurShutterSpeed")]
    public float FrameTime;

    /// <summary>Position and orientation of the photo mode camera</summary>
    [FieldOffset(0x30)]
    [Source("A54230 hands it to the player camera each frame (B9A770)")]
    public Matrix4x4 CameraMatrix;

    /// <summary>Movement of the camera: sideways, up and forward</summary>
    [FieldOffset(0x150)]
    [Source("A50C90 moves these towards the stick input with GameSystemParam.PhotModeMoveIpo; a reset sets 0")]
    public fixed float CameraMoveSpeed[3];

    /// <summary>Turning of the camera from the stick input</summary>
    [FieldOffset(0x15C)]
    [Source("A50C90 smooths them like CameraMoveSpeed, then turns CameraOrientation by them")]
    public fixed float CameraTurnSpeed[2];

    /// <summary>Roll angle the camera should have, in radians</summary>
    [FieldOffset(0x164)]
    [Source("A54230 copies ChosenCameraRoll here (A50790)")]
    public float CameraRoll;

    /// <summary>Roll angle of the last frame, in radians</summary>
    [FieldOffset(0x168)]
    [Source("A50C90 takes it off CameraRoll and turns the camera by the difference")]
    public float LastCameraRoll;

    /// <summary>Orientation of the camera</summary>
    [FieldOffset(0x170)]
    [Source("A50C90 turns it by the stick input and the roll")]
    public Matrix4x4 CameraOrientation;

    /// <summary>Orientation and, in its last row, position the camera goes back to on a reset</summary>
    [FieldOffset(0x1C0)]
    [Source("A50C90 copies it back when the camera is reset")]
    public Matrix4x4 StartMatrix;

    /// <summary>Not named yet. Seen: passed as xmm3 to B9A770.</summary>
    [FieldOffset(0x200)]
    public float Unk_200;

    /// <summary>Not named yet. Seen: passed as xmm1 to B9A770.</summary>
    [FieldOffset(0x204)]
    public float Unk_204;

    /// <summary>Not named yet. Seen: passed as xmm2 to B9A770.</summary>
    [FieldOffset(0x208)]
    public float Unk_208;

    /// <summary>Roll angle chosen in the menu, in radians</summary>
    [FieldOffset(0x20C)]
    [Source("A54230 hands it to the camera (A50790)")]
    public float ChosenCameraRoll;

    /// <summary>Kind of motion blur; 0 off, 1 from moving objects, 2 as if the camera moved</summary>
    [FieldOffset(0x214)]
    [Source("A54230: 0 clears the enable flag it hands to the motion blur filter, 1 leaves DisablesObjectMotionBlur off, 2 uses MotionBlurCameraOffset")]
    public byte MotionBlurMode;

    /// <summary>1 when the older glow effect is on</summary>
    [FieldOffset(0x218)]
    [Source("A54230 gives the block to the glow filter (23175B0)")]
    public int IsGlowEnabled;

    /// <summary>Number of blur levels of the glow</summary>
    [FieldOffset(0x21C)]
    [Source("23175B0 copies it to GlowFilter.LevelCount")]
    public int GlowLevelCount;

    /// <summary>Smoothness of the glow</summary>
    [FieldOffset(0x220)]
    [Source("23175B0 copies it to GlowFilter.BlurSmoothness")]
    public float GlowSmoothness;

    /// <summary>Strength of the glow</summary>
    [FieldOffset(0x224)]
    [Source("23175B0 copies it to GlowFilter.FinalColorScale")]
    public float GlowColorScale;

    /// <summary>Width of the glow's blur</summary>
    [FieldOffset(0x228)]
    [Source("23175B0 copies it to GlowFilter.BlurSampleScale")]
    public float GlowSampleScale;

    /// <summary>Colour factor of the glow's blur</summary>
    [FieldOffset(0x22C)]
    [Source("23175B0 copies it to GlowFilter.BlurRgbScale")]
    public float GlowRgbScale;

    /// <summary>Alpha factor of the glow's blur</summary>
    [FieldOffset(0x230)]
    [Source("23175B0 copies it to GlowFilter.BlurAlphaScale")]
    public float GlowAlphaScale;

    [FieldOffset(0x234)]
    public Vector4 Unk_234;

    [FieldOffset(0x244)]
    public Vector4 Unk_244;

    [FieldOffset(0x254)]
    public Vector4 Unk_254;

    /// <summary>Has no effect of its own; MotionBlurMode decides whether motion blur is on</summary>
    [FieldOffset(0x26C)]
    [Source("same place in the block at 0x234 as MotionBlurFilter.IsEnabled (232FCD0), but A54230 sets the copy from MotionBlurMode")]
    public bool IsMotionBlurEnabled;

    /// <summary>Strength of the motion blur</summary>
    [FieldOffset(0x270)]
    [Source("A54230 divides it by FrameTime times MotionBlurShutterSpeed, then 232FCD0 copies the result to MotionBlurFilter.Intensity")]
    public float MotionBlurIntensity;

    /// <summary>Longest blur allowed</summary>
    [FieldOffset(0x274)]
    [Source("232FCD0 copies it to MotionBlurFilter.BlurMaxLength")]
    public float MotionBlurMaxLength;

    /// <summary>Shutter speed of the motion blur, as one part of a second</summary>
    [FieldOffset(0x278)]
    [Source("232FCD0 copies it to MotionBlurFilter.ShutterSpeed")]
    public float MotionBlurShutterSpeed;

    /// <summary>Samples taken along the blur of each pixel</summary>
    [FieldOffset(0x27C)]
    [Source("232FCD0 copies it to MotionBlurFilter.SampleCount")]
    public int MotionBlurSampleCount;

    /// <summary>How many times the blur pass is repeated</summary>
    [FieldOffset(0x280)]
    [Source("232FCD0 copies it to MotionBlurFilter.BlurRecurrenceCount")]
    public int MotionBlurRepeatCount;

    /// <summary>Has no effect of its own; the blur goes both ways unless MotionBlurMode is 2</summary>
    [FieldOffset(0x284)]
    [Source("same place in the block at 0x234 as MotionBlurFilter.IsBidirectional (232FCD0), but A54230 sets the copy from MotionBlurMode")]
    public bool IsMotionBlurBidirectional;

    /// <summary>Blurs shorter than this many pixels are skipped</summary>
    [FieldOffset(0x288)]
    [Source("232FCD0 copies it to MotionBlurFilter.BlurCutoffPixels")]
    public float MotionBlurCutoffPixels;

    /// <summary>Movement the camera is blurred with, as seen from the camera</summary>
    [FieldOffset(0x290)]
    [Source("A54230 turns it by the camera and gives it to the motion blur filter in mode 2")]
    public Vector3 MotionBlurCameraOffset;

    /// <summary>True when depth of field is on</summary>
    [FieldOffset(0x29C)]
    [Source("A54230 gives the block to the lens filter (233CE80)")]
    public bool IsDepthOfFieldEnabled;

    /// <summary>Distance in metres where the far blur starts</summary>
    [FieldOffset(0x2A0)]
    [Source("233CE80 copies it to LensSimulationFilter.FarStart")]
    public float FarBlurStart;

    /// <summary>Distance in metres where the far blur is strongest</summary>
    [FieldOffset(0x2A4)]
    [Source("233CE80 copies it to LensSimulationFilter.FarEnd")]
    public float FarBlurEnd;

    /// <summary>Distance in metres where the near blur starts</summary>
    [FieldOffset(0x2A8)]
    [Source("233CE80 copies it to LensSimulationFilter.NearStart")]
    public float NearBlurStart;

    /// <summary>Distance in metres where the near blur is strongest</summary>
    [FieldOffset(0x2AC)]
    [Source("233CE80 copies it to LensSimulationFilter.NearEnd")]
    public float NearBlurEnd;

    /// <summary>Distance in metres that is in focus</summary>
    [FieldOffset(0x2B0)]
    [Source("A54230 also hands it to the camera; 233CE80 copies it to LensSimulationFilter.FocusDistance")]
    public float FocusDistance;

    /// <summary>The lens's f-number</summary>
    [FieldOffset(0x2BC)]
    [Source("233CE80 copies it to LensSimulationFilter.LensF")]
    public float LensF;

    /// <summary>Aperture value; a higher one gives less blur</summary>
    [FieldOffset(0x2C0)]
    [Source("233CE80 copies it to LensSimulationFilter.Av")]
    public float ApertureValue;

    /// <summary>Shape of blurred lights; 0 circle, 1 hexagon</summary>
    [FieldOffset(0x2C4)]
    [Source("233CE80 copies it to LensSimulationFilter.ApertureShape")]
    public int ApertureShape;

    /// <summary>Rotation of the aperture shape</summary>
    [FieldOffset(0x2C8)]
    [Source("233CE80 copies it to LensSimulationFilter.DiaphragmRotation")]
    public float ApertureRotation;

    /// <summary>Height of the film in metres</summary>
    [FieldOffset(0x2CC)]
    [Source("233CE80 copies it to LensSimulationFilter.FilmSize")]
    public float FilmSize;

    /// <summary>Size of the near blur when DepthOfFieldMode is 0</summary>
    [FieldOffset(0x2D0)]
    [Source("233CE80 copies it to LensSimulationFilter.LinearCocFactorNear")]
    public float NearBlurSize;

    /// <summary>Size of the far blur when DepthOfFieldMode is 0</summary>
    [FieldOffset(0x2D4)]
    [Source("233CE80 copies it to LensSimulationFilter.LinearCocFactorFar")]
    public float FarBlurSize;

    /// <summary>Highest blur level of the depth of field</summary>
    [FieldOffset(0x2E4)]
    [Source("233CE80 copies it to LensSimulationFilter.MaxBlurLevel")]
    public int MaxBlurLevel;

    /// <summary>How the blur size is found; 0 from the near and far distances, 1 from the lens values</summary>
    [FieldOffset(0x2E8)]
    [Source("233CE80 copies it to LensSimulationFilter.CocMode")]
    public int DepthOfFieldMode;

    /// <summary>Linear mode of the near blur size</summary>
    [FieldOffset(0x2EC)]
    [Source("233CE80 copies it to LensSimulationFilter.IsNearCocLinear")]
    public bool IsNearBlurLinear;

    /// <summary>Linear mode of the far blur size</summary>
    [FieldOffset(0x2ED)]
    [Source("233CE80 copies it to LensSimulationFilter.IsFarCocLinear")]
    public bool IsFarBlurLinear;

    /// <summary>True to blur at a higher resolution</summary>
    [FieldOffset(0x2EE)]
    [Source("233CE80 copies it to LensSimulationFilter.IsHighResolutionBlur")]
    public bool IsHighResolutionBlur;

    /// <summary>True to take the focus distance from the camera</summary>
    [FieldOffset(0x2EF)]
    [Source("233CE80 copies it to LensSimulationFilter.UseCameraFocus")]
    public bool UseCameraFocus;

    /// <summary>True to blur the near and the far part separately</summary>
    [FieldOffset(0x2F0)]
    [Source("233CE80 copies it to LensSimulationFilter.IsNearFarSeparated")]
    public bool IsNearFarSeparated;

    /// <summary>Brightness in stops; +1 doubles it</summary>
    [FieldOffset(0x300)]
    [Source("A54230 gives the block to the tone map filter (230ADD0)")]
    public float Exposure;

    /// <summary>Tone curve; 0 filmic, 3 Reinhard, 8 extended Reinhard</summary>
    [FieldOffset(0x304)]
    [Source("230ADD0 copies it to ToneMapFilter.ToneMapMode")]
    public int ToneMapMode;

    /// <summary>Contrast of the filmic tone curve</summary>
    [FieldOffset(0x308)]
    [Source("230ADD0 copies it to ToneMapFilter.FilmicContrast")]
    public float FilmicContrast;

    /// <summary>Contrast of the Reinhard tone curve</summary>
    [FieldOffset(0x30C)]
    [Source("230ADD0 copies it to ToneMapFilter.ReinhardContrast")]
    public float ReinhardContrast;

    /// <summary>White balance of the Reinhard tone curve</summary>
    [FieldOffset(0x310)]
    [Source("230ADD0 copies it to ToneMapFilter.ReinhardWhiteBalance")]
    public float ReinhardWhiteBalance;

    /// <summary>1 when the brightness adapts to the scene</summary>
    [FieldOffset(0x314)]
    [Source("230ADD0 copies it to ToneMapFilter.IsAutoExposureEnabled")]
    public int IsAutoExposureEnabled;

    /// <summary>How fast the automatic brightness adapts to a brighter scene</summary>
    [FieldOffset(0x318)]
    [Source("230ADD0 copies it to ToneMapFilter.LightAdaptSpeed")]
    public float LightAdaptSpeed;

    /// <summary>How fast the automatic brightness adapts to a darker scene</summary>
    [FieldOffset(0x31C)]
    [Source("230ADD0 copies it to ToneMapFilter.DarkAdaptSpeed")]
    public float DarkAdaptSpeed;

    /// <summary>Middle grey the automatic brightness aims at</summary>
    [FieldOffset(0x320)]
    [Source("230ADD0 copies it to ToneMapFilter.AutoExposureMiddleGray")]
    public float AutoExposureMiddleGray;

    /// <summary>How much more the middle of the picture counts for the automatic brightness</summary>
    [FieldOffset(0x324)]
    [Source("230ADD0 copies it to ToneMapFilter.CenterWeight")]
    public float CenterWeight;

    /// <summary>The most the automatic brightness may darken the picture, in stops</summary>
    [FieldOffset(0x328)]
    [Source("230ADD0 copies it to ToneMapFilter.AdaptionMax")]
    public float AdaptionMax;

    /// <summary>The most the automatic brightness may brighten the picture, in stops</summary>
    [FieldOffset(0x32C)]
    [Source("230ADD0 copies it to ToneMapFilter.AdaptionMin")]
    public float AdaptionMin;

    /// <summary>1 when colours split towards the edges of the picture (chromatic aberration)</summary>
    [FieldOffset(0x334)]
    [Source("230ADD0 copies it to ToneMapFilter.IsChromaticAberrationEnabled")]
    public int IsColorSplitEnabled;

    /// <summary>Amounts of the colour split</summary>
    [FieldOffset(0x338)]
    [Source("230ADD0 copies them to ToneMapFilter.ToneLateralDispersion")]
    public fixed float ColorSplitAmounts[2];

    /// <summary>Strength of the darkening at the edges</summary>
    [FieldOffset(0x340)]
    [Source("230ADD0 copies it to ToneMapFilter.VignettingPower")]
    public float VignettePower;

    /// <summary>Range of the darkening at the edges</summary>
    [FieldOffset(0x344)]
    [Source("230ADD0 copies it to ToneMapFilter.VignettingRange")]
    public float VignetteRange;

    /// <summary>Shape of the darkening at the edges</summary>
    [FieldOffset(0x348)]
    [Source("230ADD0 copies it to ToneMapFilter.VignettingShape")]
    public float VignetteShape;

    /// <summary>How much the darkening follows the field of view</summary>
    [FieldOffset(0x34C)]
    [Source("230ADD0 copies it to ToneMapFilter.VignettingFovDependence")]
    public float VignetteFovDependence;

    /// <summary>1 when bloom is on</summary>
    [FieldOffset(0x3A0)]
    [Source("A54230 gives the block to the tone map filter (230ACD0)")]
    public int IsBloomEnabled;

    /// <summary>Number of blur levels of the bloom</summary>
    [FieldOffset(0x3A4)]
    [Source("230ACD0 copies it to ToneMapFilter.GlareLevelCount")]
    public int BloomLevelCount;

    /// <summary>Strength of the bloom</summary>
    [FieldOffset(0x3A8)]
    [Source("230ACD0 copies it to ToneMapFilter.GlareLuminance")]
    public float BloomLuminance;

    /// <summary>Only pixels brighter than this bloom</summary>
    [FieldOffset(0x3AC)]
    [Source("230ACD0 copies it to ToneMapFilter.GlareThreshold")]
    public float BloomThreshold;

    /// <summary>Opacity of the bloom</summary>
    [FieldOffset(0x3B0)]
    [Source("230ACD0 copies it to ToneMapFilter.GlareBloomAlpha")]
    public float BloomAlpha;

    /// <summary>Scale of the bloom's blur radius</summary>
    [FieldOffset(0x3B4)]
    [Source("230ACD0 copies it to ToneMapFilter.GlareBloomRadiusScale")]
    public float BloomRadiusScale;

    /// <summary>Colour strength of the bloom</summary>
    [FieldOffset(0x3B8)]
    [Source("230ACD0 copies it to ToneMapFilter.GlareBloomSaturation")]
    public float BloomSaturation;

    /// <summary>Smoothness of the bloom</summary>
    [FieldOffset(0x3BC)]
    [Source("230ACD0 copies it to ToneMapFilter.GlareBloomSmoothness")]
    public float BloomSmoothness;

    /// <summary>How much of the last frame's bloom is kept</summary>
    [FieldOffset(0x3C0)]
    [Source("230ACD0 copies it to ToneMapFilter.GlareBloomFeedbackWeight")]
    public float BloomFeedbackWeight;

    /// <summary>Hue change of the picture</summary>
    [FieldOffset(0x3D0)]
    [Source("A54230 gives the block to the tone map filter (230AD60)")]
    public float ColorHue;

    /// <summary>Colour strength of the picture</summary>
    [FieldOffset(0x3D4)]
    [Source("230AD60 copies it to ToneMapFilter.ColorSaturation")]
    public float ColorSaturation;

    /// <summary>Added to the colour of the picture</summary>
    [FieldOffset(0x3E0)]
    [Source("230AD60 copies it to ToneMapFilter.ColorShift")]
    public Vector4 ColorShift;

    /// <summary>Multiplies the colour of the picture</summary>
    [FieldOffset(0x3F0)]
    [Source("230AD60 copies it to ToneMapFilter.ColorScale")]
    public Vector4 ColorScale;

    /// <summary>Brightness of the picture</summary>
    [FieldOffset(0x400)]
    [Source("230AD60 copies it to ToneMapFilter.ColorBrightness")]
    public float ColorBrightness;

    /// <summary>Contrast of the picture</summary>
    [FieldOffset(0x404)]
    [Source("230AD60 copies it to ToneMapFilter.Contrast")]
    public float Contrast;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt32); tested for 0.</summary>
    [FieldOffset(0x410)]
    public ulong Unk_410;

    /// <summary>Not named yet. Seen: passed as rdx to 5FEAD6C; tested for 0; set to 0.</summary>
    [FieldOffset(0x418)]
    public byte Unk_418;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x419)]
    public byte Unk_419;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x428)]
    public ulong Unk_428;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x430)]
    public ulong Unk_430;
}
