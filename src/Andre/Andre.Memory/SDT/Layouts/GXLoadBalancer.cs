using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXRenderingSystem points to at 0x12628. It has no vtable, so the game doesn't tell its name. Switches graphics features off when the frame rate drops. LoadBalancerParam sets it up; load goes from 0 to 20, and a feature is on while the load is below its Level.</summary>
[GameClass("GXSR::GXRenderingSystem+12628")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1ED)]
public unsafe struct GXLoadBalancer
{
    [FieldOffset(0x0)]
    [Source("the constructor 2E5780 stores the allocator it is given")]
    public nint Allocator;

    /// <summary>Frames per second used to judge the load.</summary>
    [FieldOffset(0x8)]
    [Source("2E59C0 divides 60 by the frame length measured by the graphics core and compares the result with the two thresholds")]
    public float FrameRate;

    /// <summary>Frame rates below this raise the load.</summary>
    [FieldOffset(0xC)]
    [Source("copied from LoadBalancerParam.lowerFpsThreshold")]
    public float RaiseFrameRate;

    /// <summary>Frame rates above this lower the load.</summary>
    [FieldOffset(0x10)]
    [Source("copied from LoadBalancerParam.upperFpsThreshold")]
    public float LowerFrameRate;

    /// <summary>Slow frames in a row before the load goes up; it takes one more than this.</summary>
    [FieldOffset(0x14)]
    [Source("copied from LoadBalancerParam.lowerFpsContinousCount")]
    public int SlowFramesToRaise;

    /// <summary>Fast frames in a row before the load goes down; it takes one more than this.</summary>
    [FieldOffset(0x18)]
    [Source("copied from LoadBalancerParam.upperFpsContinousCount")]
    public int FastFramesToLower;

    /// <summary>Frames to wait after the load went down.</summary>
    [FieldOffset(0x1C)]
    [Source("copied from LoadBalancerParam.downAfterChangeSleep; 2E59C0 starts WaitFramesLeft with it")]
    public int WaitAfterLower;

    /// <summary>Frames to wait after the load went up.</summary>
    [FieldOffset(0x20)]
    [Source("copied from LoadBalancerParam.upAfterChangeSleep; 2E59C0 starts WaitFramesLeft with it")]
    public int WaitAfterRaise;

    [FieldOffset(0x24)]
    [Source("F82240 and F81A70 copy it from SprjGraphicsImp; 2E59C0 sets the load to 0 when it is off")]
    public bool IsEnabled;

    /// <summary>Current load, 0 to 20.</summary>
    [FieldOffset(0x28)]
    [Source("2E60B0 compares it with every feature's level")]
    public int Load;

    /// <summary>Frames left before the load may change again.</summary>
    [FieldOffset(0x2C)]
    [Source("2E59C0 counts it down by 1 a frame; the load can only change again at 0")]
    public int WaitFramesLeft;

    /// <summary>Slow frames in a row so far.</summary>
    [FieldOffset(0x30)]
    [Source("2E59C0 raises it for each frame below RaiseFrameRate, else clears it, and compares it with SlowFramesToRaise")]
    public int SlowFrameCount;

    /// <summary>Fast frames in a row so far.</summary>
    [FieldOffset(0x34)]
    [Source("2E59C0 raises it for each frame above LowerFrameRate, else clears it, and compares it with FastFramesToLower")]
    public int FastFrameCount;

    /// <summary>Load to hold whatever the frame rate is; below 0 for none. Works only while IsEnabled is set.</summary>
    [FieldOffset(0x38)]
    [Source("2E59C0 copies it over Load when IsEnabled is set and it is not negative; the constructor sets -1")]
    public int ForcedLoad;

    /// <summary>Post-process light shaft is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x40)]
    [Source("copied from LoadBalancerParam.postProcessLightShaft, at most 21")]
    public int LightShaftLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x50)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float LightShaftFade;

    [FieldOffset(0x54)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsLightShaftOn;

    /// <summary>Bloom is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x58)]
    [Source("copied from LoadBalancerParam.postProcessBloom, at most 21")]
    public int BloomLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x68)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float BloomFade;

    [FieldOffset(0x6C)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsBloomOn;

    /// <summary>Post-process glow is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x70)]
    [Source("copied from LoadBalancerParam.postProcessGlow, at most 21")]
    public int GlowLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x80)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float GlowFade;

    [FieldOffset(0x84)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsGlowOn;

    /// <summary>Anti-aliasing is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x88)]
    [Source("copied from LoadBalancerParam.postProcessAA, at most 21")]
    public int AntiAliasingLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x98)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float AntiAliasingFade;

    [FieldOffset(0x9C)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsAntiAliasingOn;

    /// <summary>Ambient occlusion is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0xA0)]
    [Source("copied from LoadBalancerParam.postProcessSSAO, at most 21")]
    public int SsaoLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0xB0)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float SsaoFade;

    [FieldOffset(0xB4)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsSsaoOn;

    /// <summary>Depth of field is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0xB8)]
    [Source("copied from LoadBalancerParam.postProcessDOF, at most 21")]
    public int DepthOfFieldLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0xC8)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float DepthOfFieldFade;

    [FieldOffset(0xCC)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsDepthOfFieldOn;

    /// <summary>Motion blur is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0xD0)]
    [Source("copied from LoadBalancerParam.postProcessMotionBlur, at most 21")]
    public int MotionBlurLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0xE0)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float MotionBlurFade;

    [FieldOffset(0xE4)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsMotionBlurOn;

    /// <summary>Full motion blur sampling is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0xE8)]
    [Source("copied from LoadBalancerParam.postProcessMotionBlurIteration, at most 21")]
    public int MotionBlurSamplesLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off. Nothing was found that reads it.</summary>
    [FieldOffset(0xF8)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float MotionBlurSamplesFade;

    [FieldOffset(0xFC)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsMotionBlurSamplesOn;

    /// <summary>Full resolution of the shadows is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x100)]
    [Source("copied from LoadBalancerParam.shadowResolutionHalf, at most 21")]
    public int ShadowFullResLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off. Nothing was found that reads it.</summary>
    [FieldOffset(0x110)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float ShadowFullResFade;

    [FieldOffset(0x114)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsShadowFullResOn;

    /// <summary>Shadow blur is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x118)]
    [Source("copied from LoadBalancerParam.shadowBlur, at most 21")]
    public int ShadowBlurLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x128)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float ShadowBlurFade;

    [FieldOffset(0x12C)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsShadowBlurOn;

    /// <summary>From this load on effects emit half as many particles and use half their LOD distances: 0 always, 21 never.</summary>
    [FieldOffset(0x130)]
    [Source("copied from LoadBalancerParam.sfxParticleHalf, at most 21")]
    public int FullParticlesLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x140)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float FullParticlesFade;

    [FieldOffset(0x144)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsFullParticlesOn;

    /// <summary>From this load on the distance within which effects go to the smaller buffer is doubled: 0 always, 21 never.</summary>
    [FieldOffset(0x148)]
    [Source("copied from LoadBalancerParam.sfxScaleRenderDistanceScale, at most 21")]
    public int EffectDistanceLevel;

    /// <summary>1 for the normal distance for the smaller effect buffer, 0 for the doubled one.</summary>
    [FieldOffset(0x158)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float EffectDistanceFade;

    /// <summary>The distance for the smaller effect buffer is not doubled.</summary>
    [FieldOffset(0x15C)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsEffectDistanceNormal;

    /// <summary>Drawing effects in reflections is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x160)]
    [Source("copied from LoadBalancerParam.sfxReflection, at most 21")]
    public int EffectReflectionLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x170)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float EffectReflectionFade;

    [FieldOffset(0x174)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsEffectReflectionOn;

    /// <summary>Effects' interaction with water is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x178)]
    [Source("copied from LoadBalancerParam.sfxWaterInteraction, at most 21")]
    public int EffectWaterLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x188)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float EffectWaterFade;

    [FieldOffset(0x18C)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsEffectWaterOn;

    /// <summary>Effect glow is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x190)]
    [Source("copied from LoadBalancerParam.sfxGlow, at most 21")]
    public int EffectGlowLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x1A0)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float EffectGlowFade;

    [FieldOffset(0x1A4)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsEffectGlowOn;

    /// <summary>Effect distortion is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x1A8)]
    [Source("copied from LoadBalancerParam.sfxDistortion, at most 21")]
    public int EffectDistortionLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x1B8)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float EffectDistortionFade;

    [FieldOffset(0x1BC)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsEffectDistortionOn;

    /// <summary>Soft sprites are off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x1C0)]
    [Source("copied from LoadBalancerParam.sftSoftSprite, at most 21")]
    public int SoftSpriteLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x1D0)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float SoftSpriteFade;

    [FieldOffset(0x1D4)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsSoftSpriteOn;

    /// <summary>Effect light shaft is off from this load on: 0 always off, 21 never.</summary>
    [FieldOffset(0x1D8)]
    [Source("copied from LoadBalancerParam.sfxLightShaft, at most 21")]
    public int EffectLightShaftLevel;

    /// <summary>Goes to 1 while the feature is on and to 0 while it is off.</summary>
    [FieldOffset(0x1E8)]
    [Source("function 2E60B0 moves it to 1 or 0 at two per second")]
    public float EffectLightShaftFade;

    [FieldOffset(0x1EC)]
    [Source("function 2E60B0 sets it when the load is below the level")]
    public bool IsEffectLightShaftOn;
}
