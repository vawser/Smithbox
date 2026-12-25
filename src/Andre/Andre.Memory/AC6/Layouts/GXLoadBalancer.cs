using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXRenderingSystem points to at 0x13CC8. It has no vtable, so the game doesn't tell its name. Switches graphics features off when the GPU takes too long for a frame. LoadBalancerParam sets it up; load goes from 0 to 20, and a feature is on while the load is below its Level.</summary>
[GameClass("GXSR::GXRenderingSystem+13CC8", Size = 0x250)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct GXLoadBalancer
{
    /// <summary>Frames per second the GPU could draw, from FrameTime; 0 when there is no measurement.</summary>
    [FieldOffset(0x8)]
    [Source("1 divided by FrameTime, function 23A6CF0")]
    public float FrameRate;

    /// <summary>Time the GPU needed for a frame, in seconds as long as UsesAverageTime is set.</summary>
    [FieldOffset(0xC)]
    [Source("function 23A6CF0 takes it from the draw system's GPU timers (249E800), either the average (EA68h, in 60ths of a second) or the last frame (ECC4h)")]
    public float FrameTime;

    /// <summary>GPU times longer than this, in milliseconds, raise the load.</summary>
    [FieldOffset(0x10)]
    [Source("1000 divided by LoadBalancerParam.lowerFpsThreshold")]
    public float RaiseFrameMs;

    /// <summary>GPU times shorter than this, in milliseconds, lower the load.</summary>
    [FieldOffset(0x14)]
    [Source("1000 divided by LoadBalancerParam.upperFpsThreshold")]
    public float LowerFrameMs;

    /// <summary>Below this frame rate the load goes up.</summary>
    [FieldOffset(0x18)]
    [Source("1000 divided by RaiseFrameMs")]
    public float RaiseFps;

    /// <summary>Above this frame rate the load goes down.</summary>
    [FieldOffset(0x1C)]
    [Source("1000 divided by LowerFrameMs")]
    public float LowerFps;

    /// <summary>The load goes up once there are more slow frames in a row than this.</summary>
    [FieldOffset(0x20)]
    [Source("copied from LoadBalancerParam.lowerFpsContinousCount")]
    public uint SlowFramesToRaise;

    /// <summary>The load goes down once there are more fast frames in a row than this.</summary>
    [FieldOffset(0x24)]
    [Source("copied from LoadBalancerParam.upperFpsContinousCount")]
    public uint FastFramesToLower;

    /// <summary>Frames to wait after the load went down.</summary>
    [FieldOffset(0x28)]
    [Source("copied from LoadBalancerParam.downAfterChangeSleep")]
    public uint WaitAfterLower;

    /// <summary>Frames to wait after the load went up.</summary>
    [FieldOffset(0x2C)]
    [Source("copied from LoadBalancerParam.upAfterChangeSleep")]
    public uint WaitAfterRaise;

    /// <summary>FrameTime is the average GPU time, not that of the last frame.</summary>
    [FieldOffset(0x30)]
    [Source("function 23A6CF0 then reads the GPU time averaged over about a second instead of the last frame's; constructor 23A6110 sets it")]
    public bool UsesAverageTime;

    [FieldOffset(0x34)]
    [Source("function 1296C10 sets it during the graphics setup, 1297364 together with CSGraphics' IsLoadBalancerEnabled; 23A6CF0 sets the load to 0 when it is off")]
    public bool IsEnabled;

    /// <summary>Current load, 0 to 20.</summary>
    [FieldOffset(0x38)]
    [Source("function 23A6F68 compares it with every feature's level")]
    public int Load;

    /// <summary>Frames left before the load may change again.</summary>
    [FieldOffset(0x3C)]
    [Source("function 23A6CF0 counts it down by 1 a frame; the load can only change again at 0")]
    public uint WaitFramesLeft;

    /// <summary>Slow frames in a row so far.</summary>
    [FieldOffset(0x40)]
    [Source("raised for each frame over RaiseFrameMs, else cleared; compared with SlowFramesToRaise")]
    public uint SlowFrameCount;

    /// <summary>Fast frames in a row so far.</summary>
    [FieldOffset(0x44)]
    [Source("raised for each frame under LowerFrameMs, cleared by a slower one; compared with FastFramesToLower")]
    public uint FastFrameCount;

    /// <summary>Load to hold whatever the frame rate is; below 0 for none.</summary>
    [FieldOffset(0x48)]
    [Source("function 23A6CF0 copies it over Load each update when it is not negative")]
    public int ForcedLoad;

    /// <summary>Post-process light shaft is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x50)]
    [Source("copied from LoadBalancerParam.postProcessLightShaft, at most 21; the game calls the slot \"PostProcess LightShaft\"")]
    public int LightShaftLevel;

    /// <summary>Goes to 1 while the load is below LightShaftLevel and to 0 while it is not.</summary>
    [FieldOffset(0x60)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float LightShaftFade;

    [FieldOffset(0x64)]
    [Source("function 23A6F68 sets it when the load is below LightShaftLevel")]
    public bool IsLightShaftOn;

    /// <summary>Bloom is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x68)]
    [Source("copied from LoadBalancerParam.postProcessBloom, at most 21; the game calls the slot \"Bloom\"")]
    public int BloomLevel;

    /// <summary>Goes to 1 while the load is below BloomLevel and to 0 while it is not.</summary>
    [FieldOffset(0x78)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float BloomFade;

    [FieldOffset(0x7C)]
    [Source("function 23A6F68 sets it when the load is below BloomLevel")]
    public bool IsBloomOn;

    /// <summary>Post-process glow is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x80)]
    [Source("copied from LoadBalancerParam.postProcessGlow, at most 21; the game calls the slot \"PostProcess Glow\"")]
    public int GlowLevel;

    /// <summary>Goes to 1 while the load is below GlowLevel and to 0 while it is not.</summary>
    [FieldOffset(0x90)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float GlowFade;

    [FieldOffset(0x94)]
    [Source("function 23A6F68 sets it when the load is below GlowLevel")]
    public bool IsGlowOn;

    /// <summary>Anti-aliasing is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x98)]
    [Source("copied from LoadBalancerParam.postProcessAA, at most 21; the game calls the slot \"AntiAliating\"")]
    public int AntiAliasingLevel;

    /// <summary>Goes to 1 while the load is below AntiAliasingLevel and to 0 while it is not.</summary>
    [FieldOffset(0xA8)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float AntiAliasingFade;

    [FieldOffset(0xAC)]
    [Source("function 23A6F68 sets it when the load is below AntiAliasingLevel")]
    public bool IsAntiAliasingOn;

    /// <summary>Ambient occlusion is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0xB0)]
    [Source("copied from LoadBalancerParam.postProcessSSAO, at most 21; the game calls the slot \"SSAO\"")]
    public int SsaoLevel;

    /// <summary>Goes to 1 while the load is below SsaoLevel and to 0 while it is not.</summary>
    [FieldOffset(0xC0)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float SsaoFade;

    [FieldOffset(0xC4)]
    [Source("function 23A6F68 sets it when the load is below SsaoLevel")]
    public bool IsSsaoOn;

    /// <summary>Depth of field is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0xC8)]
    [Source("copied from LoadBalancerParam.postProcessDOF, at most 21; the game calls the slot \"DOF\"")]
    public int DepthOfFieldLevel;

    /// <summary>Goes to 1 while the load is below DepthOfFieldLevel and to 0 while it is not.</summary>
    [FieldOffset(0xD8)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float DepthOfFieldFade;

    [FieldOffset(0xDC)]
    [Source("function 23A6F68 sets it when the load is below DepthOfFieldLevel")]
    public bool IsDepthOfFieldOn;

    /// <summary>Motion blur is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0xE0)]
    [Source("copied from LoadBalancerParam.postProcessMotionBlur, at most 21; the game calls the slot \"Motion Blur\"")]
    public int MotionBlurLevel;

    /// <summary>Goes to 1 while the load is below MotionBlurLevel and to 0 while it is not.</summary>
    [FieldOffset(0xF0)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float MotionBlurFade;

    [FieldOffset(0xF4)]
    [Source("function 23A6F68 sets it when the load is below MotionBlurLevel")]
    public bool IsMotionBlurOn;

    /// <summary>Full motion blur sampling is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0xF8)]
    [Source("copied from LoadBalancerParam.postProcessMotionBlurIteration, at most 21; the game calls the slot \"Motion Blur Iteration\"")]
    public int MotionBlurSamplesLevel;

    /// <summary>Goes to 1 while the load is below MotionBlurSamplesLevel and to 0 while it is not.</summary>
    [FieldOffset(0x108)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float MotionBlurSamplesFade;

    [FieldOffset(0x10C)]
    [Source("function 23A6F68 sets it when the load is below MotionBlurSamplesLevel")]
    public bool IsMotionBlurSamplesFull;

    /// <summary>The first shadow cascade has half resolution from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x110)]
    [Source("copied from LoadBalancerParam.shadowCascade0ResolutionHalf, at most 21; the game calls the slot \"Shadow Cascade0 ResolutionHalf\"; no reader of the result was found")]
    public int ShadowCascade0FullResLevel;

    /// <summary>Goes to 1 while the load is below ShadowCascade0FullResLevel and to 0 while it is not.</summary>
    [FieldOffset(0x120)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float ShadowCascade0FullResFade;

    [FieldOffset(0x124)]
    [Source("function 23A6F68 sets it when the load is below ShadowCascade0FullResLevel")]
    public bool IsShadowCascade0FullRes;

    /// <summary>The second shadow cascade has half resolution from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x128)]
    [Source("copied from LoadBalancerParam.shadowCascade1ResolutionHalf, at most 21; the game calls the slot \"Shadow Cascade1 ResolutionHalf\"; no reader of the result was found")]
    public int ShadowCascade1FullResLevel;

    /// <summary>Goes to 1 while the load is below ShadowCascade1FullResLevel and to 0 while it is not.</summary>
    [FieldOffset(0x138)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float ShadowCascade1FullResFade;

    [FieldOffset(0x13C)]
    [Source("function 23A6F68 sets it when the load is below ShadowCascade1FullResLevel")]
    public bool IsShadowCascade1FullRes;

    /// <summary>Shadow blur is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x140)]
    [Source("copied from LoadBalancerParam.shadowBlur, at most 21; the game calls the slot \"Shadow Blur\"")]
    public int ShadowBlurLevel;

    /// <summary>Goes to 1 while the load is below ShadowBlurLevel and to 0 while it is not.</summary>
    [FieldOffset(0x150)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float ShadowBlurFade;

    [FieldOffset(0x154)]
    [Source("function 23A6F68 sets it when the load is below ShadowBlurLevel")]
    public bool IsShadowBlurOn;

    /// <summary>Effects emit half as many particles and use half their LOD distances from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x158)]
    [Source("copied from LoadBalancerParam.sfxParticleHalf, at most 21; the game calls the slot \"Sfx Emittion\"")]
    public int FullParticlesLevel;

    /// <summary>Goes to 1 while the load is below FullParticlesLevel and to 0 while it is not.</summary>
    [FieldOffset(0x168)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float FullParticlesFade;

    [FieldOffset(0x16C)]
    [Source("function 23A6F68 sets it when the load is below FullParticlesLevel")]
    public bool IsFullParticlesOn;

    /// <summary>The distance that sends effects to the smaller buffer is doubled from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x170)]
    [Source("copied from LoadBalancerParam.sfxScaleRenderDistanceScale, at most 21; the game calls the slot \"Sfx ScaleRender\"")]
    public int EffectDistanceLevel;

    /// <summary>Goes to 1 while the load is below EffectDistanceLevel and to 0 while it is not.</summary>
    [FieldOffset(0x180)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float EffectDistanceFade;

    [FieldOffset(0x184)]
    [Source("function 23A6F68 sets it when the load is below EffectDistanceLevel")]
    public bool IsEffectDistanceNormal;

    /// <summary>Drawing effects in reflections is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x188)]
    [Source("copied from LoadBalancerParam.sfxReflection, at most 21; the game calls the slot \"Reflection Sfx\"")]
    public int EffectReflectionLevel;

    /// <summary>Goes to 1 while the load is below EffectReflectionLevel and to 0 while it is not.</summary>
    [FieldOffset(0x198)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float EffectReflectionFade;

    [FieldOffset(0x19C)]
    [Source("function 23A6F68 sets it when the load is below EffectReflectionLevel")]
    public bool IsEffectReflectionOn;

    /// <summary>Effects' interaction with water is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x1A0)]
    [Source("copied from LoadBalancerParam.sfxWaterInteraction, at most 21; the game calls the slot \"Water Interaction\"")]
    public int EffectWaterLevel;

    /// <summary>Goes to 1 while the load is below EffectWaterLevel and to 0 while it is not.</summary>
    [FieldOffset(0x1B0)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float EffectWaterFade;

    [FieldOffset(0x1B4)]
    [Source("function 23A6F68 sets it when the load is below EffectWaterLevel")]
    public bool IsEffectWaterOn;

    /// <summary>Effect glow is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x1B8)]
    [Source("copied from LoadBalancerParam.sfxGlow, at most 21; the game calls the slot \"Glow Sfx\"")]
    public int EffectGlowLevel;

    /// <summary>Goes to 1 while the load is below EffectGlowLevel and to 0 while it is not.</summary>
    [FieldOffset(0x1C8)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float EffectGlowFade;

    [FieldOffset(0x1CC)]
    [Source("function 23A6F68 sets it when the load is below EffectGlowLevel")]
    public bool IsEffectGlowOn;

    /// <summary>Effect distortion is off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x1D0)]
    [Source("copied from LoadBalancerParam.sfxDistortion, at most 21; the game calls the slot \"Distortion Sfx\"")]
    public int EffectDistortionLevel;

    /// <summary>Goes to 1 while the load is below EffectDistortionLevel and to 0 while it is not.</summary>
    [FieldOffset(0x1E0)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float EffectDistortionFade;

    [FieldOffset(0x1E4)]
    [Source("function 23A6F68 sets it when the load is below EffectDistortionLevel")]
    public bool IsEffectDistortionOn;

    /// <summary>Soft sprites are off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x1E8)]
    [Source("copied from LoadBalancerParam.sftSoftSprite, at most 21; the game calls the slot \"SoftSprite Sfx\"")]
    public int SoftSpriteLevel;

    /// <summary>Goes to 1 while the load is below SoftSpriteLevel and to 0 while it is not.</summary>
    [FieldOffset(0x1F8)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float SoftSpriteFade;

    [FieldOffset(0x1FC)]
    [Source("function 23A6F68 sets it when the load is below SoftSpriteLevel")]
    public bool IsSoftSpriteOn;

    /// <summary>Effect light shafts are off from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x200)]
    [Source("copied from LoadBalancerParam.sfxLightShaft, at most 21; the game calls the slot \"LightShaft Sfx\"; no reader of the result was found")]
    public int EffectLightShaftLevel;

    /// <summary>Goes to 1 while the load is below EffectLightShaftLevel and to 0 while it is not.</summary>
    [FieldOffset(0x210)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float EffectLightShaftFade;

    [FieldOffset(0x214)]
    [Source("function 23A6F68 sets it when the load is below EffectLightShaftLevel")]
    public bool IsEffectLightShaftOn;

    /// <summary>Load at which the render resolution follows the frame time. Below it the highest resolution is used, above it the lowest.</summary>
    [FieldOffset(0x218)]
    [Source("copied from LoadBalancerParam.dynamicResolution, at most 21; the game calls the slot \"Dynamic Resolution\"")]
    public int DynamicResolutionLevel;

    /// <summary>Lighting is done in half resolution from this load on: 0 always, 21 never.</summary>
    [FieldOffset(0x230)]
    [Source("the game calls the slot \"Half Resolution Lighting\"; the constructor sets 21 and no param changes it")]
    public int FullResLightingLevel;

    /// <summary>Goes to 1 while the load is below FullResLightingLevel and to 0 while it is not.</summary>
    [FieldOffset(0x240)]
    [Source("function 23A6F68 moves it to 1 or 0 at two per second")]
    public float FullResLightingFade;

    [FieldOffset(0x244)]
    [Source("function 23A6F68 sets it when the load is below FullResLightingLevel")]
    public bool IsFullResLightingOn;
}
