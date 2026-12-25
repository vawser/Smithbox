using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXRenderingSystem points to at 0x13CD0. It has no vtable, so the game doesn't tell its name. Lowers the render resolution when the GPU takes too long for a frame. The first 2Ch bytes are its settings, taken over by function 22EB740.</summary>
[GameClass("GXSR::GXRenderingSystem+13CD0", Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GXDynamicResolution
{
    [FieldOffset(0x0)]
    [Source("function 24D8880 leaves the scale alone when it is 0")]
    public bool IsEnabled;

    /// <summary>The scale only moves while the load equals DynamicResolutionLevel; a higher load gives MinScale, a lower one MaxScale. Without it the frame time alone decides.</summary>
    [FieldOffset(0x1)]
    [Source("function 24D8880 then compares the load with DynamicResolutionLevel")]
    public bool FollowsLoadBalancer;

    /// <summary>GPU time aimed at, in milliseconds.</summary>
    [FieldOffset(0x4)]
    [Source("set to 33.33 by constructor 24D8130; function 22EB740 multiplies LowerScaleRatio and RaiseScaleRatio by it")]
    public float TargetFrameMs;

    /// <summary>Share of the target frame time, or 0 to give LowerScaleFrameMs itself.</summary>
    [FieldOffset(0x8)]
    [Source("function 22EB740: when above 0, times TargetFrameMs it becomes LowerScaleFrameMs")]
    public float LowerScaleRatio;

    /// <summary>Share of the target frame time, or 0 to give RaiseScaleFrameMs itself.</summary>
    [FieldOffset(0xC)]
    [Source("function 22EB740: when above 0, times TargetFrameMs it becomes RaiseScaleFrameMs")]
    public float RaiseScaleRatio;

    /// <summary>GPU times longer than this, in milliseconds, lower the resolution.</summary>
    [FieldOffset(0x10)]
    [Source("1000 divided by LoadBalancerParam.lowerFpsThreshold; a GPU time above it (ECC4h of the draw system's timers) takes 0.01 from the scale (24D8880)")]
    public float LowerScaleFrameMs;

    /// <summary>GPU times shorter than this, in milliseconds, raise the resolution.</summary>
    [FieldOffset(0x14)]
    [Source("1000 divided by LoadBalancerParam.upperFpsThreshold; a frame below it adds 0.01 to the scale (24D8880)")]
    public float RaiseScaleFrameMs;

    /// <summary>Frames to wait between two steps of the scale.</summary>
    [FieldOffset(0x18)]
    [Source("copied from LoadBalancerParam.dynamicResolutionMinChangePeriod; FramesSinceStep has to reach it")]
    public uint FramesBetweenSteps;

    /// <summary>Lowest render scale, 1 for full resolution.</summary>
    [FieldOffset(0x1C)]
    [Source("LoadBalancerParam.dynamicResolutionPercentageMin divided by 100")]
    public float MinScale;

    /// <summary>Highest render scale, 1 for full resolution.</summary>
    [FieldOffset(0x20)]
    [Source("LoadBalancerParam.dynamicResolutionPercentageMax divided by 100")]
    public float MaxScale;

    /// <summary>Lowest scale that is ever passed to the graphics device.</summary>
    [FieldOffset(0x24)]
    [Source("set to 0.01 by constructor 24D8130; function 24D8880 keeps the scale it hands on at or above it")]
    public float ScaleFloor;

    /// <summary>Highest scale that is ever passed to the graphics device.</summary>
    [FieldOffset(0x28)]
    [Source("set to 1 by constructor 24D8130; function 24D8880 keeps the scale it hands on at or below it")]
    public float ScaleCeiling;

    /// <summary>Frames since the scale last changed.</summary>
    [FieldOffset(0x2C)]
    [Source("function 24D8880 raises it by 1 a frame, 0 after each step")]
    public uint FramesSinceStep;

    /// <summary>Render scale in use, 1 for full resolution.</summary>
    [FieldOffset(0x30)]
    [Source("function 24D8880 stores the new scale and hands it to the graphics device")]
    public float Scale;

    /// <summary>The resolution is still being adapted.</summary>
    [FieldOffset(0x34)]
    [Source("function 24D8880 sets it while the scale can still move the way the frame time asks for and clears it at the limit; the load balancer waits while it is set")]
    public bool CanStep;
}
