using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXRenderingSystem points to at 0x14128. It has no vtable, so the game doesn't tell its name. Switches graphics features off when frames take too long. LoadBalancerParam sets it up; load goes from 0 to 20, and a feature is on while the load is below its Level.</summary>
[GameClass("GXSR::GXRenderingSystem+14128", Size = 0x250)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct GXLoadBalancer
{
    [FieldOffset(0x0)]
    [Source("constructor stores the allocator it is given")]
    public nint Allocator;

    /// <summary>Frames per second of the last frame.</summary>
    [FieldOffset(0x8)]
    [Source("1 divided by FrameTime")]
    public float FrameRate;

    /// <summary>Length of the last frame in seconds.</summary>
    [FieldOffset(0xC)]
    [Source("frame time taken from the graphics device each update; times 1000 it is compared with RaiseFrameMs and LowerFrameMs")]
    public float FrameTime;

    /// <summary>Frames that take longer than this, in milliseconds, raise the load.</summary>
    [FieldOffset(0x10)]
    [Source("1000 divided by LoadBalancerParam.lowerFpsThreshold")]
    public float RaiseFrameMs;

    /// <summary>Frames that take less than this, in milliseconds, lower the load.</summary>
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

    /// <summary>Slow frames in a row before the load goes up.</summary>
    [FieldOffset(0x20)]
    [Source("copied from LoadBalancerParam.lowerFpsContinousCount")]
    public int SlowFramesToRaise;

    /// <summary>Fast frames in a row before the load goes down.</summary>
    [FieldOffset(0x24)]
    [Source("copied from LoadBalancerParam.upperFpsContinousCount")]
    public int FastFramesToLower;

    /// <summary>Frames to wait after the load went down.</summary>
    [FieldOffset(0x28)]
    [Source("copied from LoadBalancerParam.downAfterChangeSleep")]
    public int WaitAfterLower;

    /// <summary>Frames to wait after the load went up.</summary>
    [FieldOffset(0x2C)]
    [Source("copied from LoadBalancerParam.upAfterChangeSleep")]
    public int WaitAfterRaise;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x34)]
    [Source("graphics setup copies it from CSGraphics; function 1CD2950 resets everything when it is off")]
    public bool IsEnabled;

    /// <summary>Current load, 0 to 20.</summary>
    [FieldOffset(0x38)]
    [Source("function 1CD2BF0 compares it with every feature's level")]
    public int Load;

    /// <summary>Frames left before the load may change again.</summary>
    [FieldOffset(0x3C)]
    [Source("counts down by 1 a frame; the load can only change again at 0")]
    public int WaitFramesLeft;

    /// <summary>Slow frames in a row so far.</summary>
    [FieldOffset(0x40)]
    [Source("raised for each frame over RaiseFrameMs, else cleared; compared with SlowFramesToRaise")]
    public int SlowFrameCount;

    /// <summary>Fast frames in a row so far.</summary>
    [FieldOffset(0x44)]
    [Source("raised for each frame under LowerFrameMs, else cleared; compared with FastFramesToLower")]
    public int FastFrameCount;

    /// <summary>Load to hold whatever the frame rate is; below 0 for none.</summary>
    [FieldOffset(0x48)]
    [Source("copied over Load each update when it is not negative")]
    public int ForcedLoad;

    /// <summary>Post-process light shaft is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x50)]
    [Source("copied from LoadBalancerParam.postProcessLightShaft, at most 21; the slot is called \"PostProcess LightShaft\"")]
    public int LightShaftLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x60)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float LightShaftFade;

    [FieldOffset(0x64)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsLightShaftOn;

    /// <summary>Bloom is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x68)]
    [Source("copied from LoadBalancerParam.postProcessBloom, at most 21; the slot is called \"Bloom\"")]
    public int BloomLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x78)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float BloomFade;

    [FieldOffset(0x7C)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsBloomOn;

    /// <summary>Post-process glow is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x80)]
    [Source("copied from LoadBalancerParam.postProcessGlow, at most 21; the slot is called \"PostProcess Glow\"")]
    public int GlowLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x90)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float GlowFade;

    [FieldOffset(0x94)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsGlowOn;

    /// <summary>Anti-aliasing is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x98)]
    [Source("copied from LoadBalancerParam.postProcessAA, at most 21; the slot is called \"AntiAliating\"")]
    public int AntiAliasingLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0xA8)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float AntiAliasingFade;

    [FieldOffset(0xAC)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsAntiAliasingOn;

    /// <summary>Ambient occlusion is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0xB0)]
    [Source("copied from LoadBalancerParam.postProcessSSAO, at most 21; the slot is called \"SSAO\"")]
    public int SsaoLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0xC0)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float SsaoFade;

    [FieldOffset(0xC4)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsSsaoOn;

    /// <summary>Depth of field is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0xC8)]
    [Source("copied from LoadBalancerParam.postProcessDOF, at most 21; the slot is called \"DOF\"")]
    public int DepthOfFieldLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0xD8)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float DepthOfFieldFade;

    [FieldOffset(0xDC)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsDepthOfFieldOn;

    /// <summary>Motion blur is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0xE0)]
    [Source("copied from LoadBalancerParam.postProcessMotionBlur, at most 21; the slot is called \"Motion Blur\"")]
    public int MotionBlurLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0xF0)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float MotionBlurFade;

    [FieldOffset(0xF4)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsMotionBlurOn;

    /// <summary>Full motion blur sampling is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0xF8)]
    [Source("copied from LoadBalancerParam.postProcessMotionBlurIteration, at most 21; the slot is called \"Motion Blur Iteration\"")]
    public int MotionBlurSamplesLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x108)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float MotionBlurSamplesFade;

    [FieldOffset(0x10C)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsMotionBlurSamplesOn;

    /// <summary>Full resolution of the first shadow cascade is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x110)]
    [Source("copied from LoadBalancerParam.shadowCascade0ResolutionHalf, at most 21; the slot is called \"Shadow Cascade0 ResolutionHalf\"")]
    public int ShadowCascade0FullResLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x120)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float ShadowCascade0FullResFade;

    [FieldOffset(0x124)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsShadowCascade0FullResOn;

    /// <summary>Full resolution of the second shadow cascade is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x128)]
    [Source("copied from LoadBalancerParam.shadowCascade1ResolutionHalf, at most 21; the slot is called \"Shadow Cascade1 ResolutionHalf\"")]
    public int ShadowCascade1FullResLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x138)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float ShadowCascade1FullResFade;

    [FieldOffset(0x13C)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsShadowCascade1FullResOn;

    /// <summary>Shadow blur is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x140)]
    [Source("copied from LoadBalancerParam.shadowBlur, at most 21; the slot is called \"Shadow Blur\"")]
    public int ShadowBlurLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x150)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float ShadowBlurFade;

    [FieldOffset(0x154)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsShadowBlurOn;

    /// <summary>From this load on effects emit half as many particles and use half their LOD distances: 0 always, 21 never.</summary>
    [FieldOffset(0x158)]
    [Source("copied from LoadBalancerParam.sfxParticleHalf, at most 21; the slot is called \"Sfx Emittion\"")]
    public int FullParticlesLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x168)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float FullParticlesFade;

    [FieldOffset(0x16C)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsFullParticlesOn;

    /// <summary>From this load on the distance within which effects go to the smaller buffer is doubled: 0 always, 21 never.</summary>
    [FieldOffset(0x170)]
    [Source("copied from LoadBalancerParam.sfxScaleRenderDistanceScale, at most 21; the slot is called \"Sfx ScaleRender\"")]
    public int EffectDistanceLevel;

    /// <summary>1 for the normal distance for the smaller effect buffer, 0 for the doubled one.</summary>
    [FieldOffset(0x180)]
    [Source("the distance for the smaller effect buffer is multiplied by 2 minus this; moved to 1 or 0 at two per second")]
    public float EffectDistanceFade;

    /// <summary>The distance for the smaller effect buffer is not doubled.</summary>
    [FieldOffset(0x184)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsEffectDistanceNormal;

    /// <summary>Drawing effects in reflections is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x188)]
    [Source("copied from LoadBalancerParam.sfxReflection, at most 21; the slot is called \"Reflection Sfx\"")]
    public int EffectReflectionLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x198)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float EffectReflectionFade;

    [FieldOffset(0x19C)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsEffectReflectionOn;

    /// <summary>Effects' interaction with water is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x1A0)]
    [Source("copied from LoadBalancerParam.sfxWaterInteraction, at most 21; the slot is called \"Water Interaction\"")]
    public int EffectWaterLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x1B0)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float EffectWaterFade;

    [FieldOffset(0x1B4)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsEffectWaterOn;

    /// <summary>Effect glow is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x1B8)]
    [Source("copied from LoadBalancerParam.sfxGlow, at most 21; the slot is called \"Glow Sfx\"")]
    public int EffectGlowLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x1C8)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float EffectGlowFade;

    [FieldOffset(0x1CC)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsEffectGlowOn;

    /// <summary>Effect distortion is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x1D0)]
    [Source("copied from LoadBalancerParam.sfxDistortion, at most 21; the slot is called \"Distortion Sfx\"")]
    public int EffectDistortionLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x1E0)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float EffectDistortionFade;

    [FieldOffset(0x1E4)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsEffectDistortionOn;

    /// <summary>Soft sprites are off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x1E8)]
    [Source("copied from LoadBalancerParam.sftSoftSprite, at most 21; the slot is called \"SoftSprite Sfx\"")]
    public int SoftSpriteLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x1F8)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float SoftSpriteFade;

    [FieldOffset(0x1FC)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsSoftSpriteOn;

    /// <summary>Effect light shaft is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x200)]
    [Source("copied from LoadBalancerParam.sfxLightShaft, at most 21; the slot is called \"LightShaft Sfx\"")]
    public int EffectLightShaftLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x210)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float EffectLightShaftFade;

    [FieldOffset(0x214)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsEffectLightShaftOn;

    /// <summary>Load at which the render resolution follows the frame time. Below it the highest resolution is used, above it the lowest.</summary>
    [FieldOffset(0x218)]
    [Source("copied from LoadBalancerParam.dynamicResolution, at most 21; function 1CFB100 compares the load with it; the slot is called \"Dynamic Resolution\"")]
    public int DynamicResolutionLevel;

    /// <summary>Goes to 1 while the load is below DynamicResolutionLevel, where the highest resolution is used, else to 0.</summary>
    [FieldOffset(0x228)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second")]
    public float FullResolutionFade;

    /// <summary>The load is below DynamicResolutionLevel.</summary>
    [FieldOffset(0x22C)]
    [Source("function 1CD2BF0 sets it when the load is below the level; function 1CFB100 uses the highest resolution then")]
    public bool IsFullResolutionOn;

    /// <summary>Lighting in full resolution is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x230)]
    [Source("made as 21; the slot is called \"Half Resolution Lighting\"; no param is copied into it")]
    public int FullResLightingLevel;

    /// <summary>Goes to 1 while lighting is done in full resolution and to 0 while it is not.</summary>
    [FieldOffset(0x240)]
    [Source("function 1CD2BF0 moves it to 1 or 0 at two per second; 1CF50B0 picks the other lighting path when it is 0")]
    public float FullResLightingFade;

    [FieldOffset(0x244)]
    [Source("function 1CD2BF0 sets it when the load is below the level")]
    public bool IsFullResLightingOn;
}
