using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXRenderingSystem points to at 0x14130. It has no vtable, so the game doesn't tell its name. Lowers the render resolution when frames take too long. The first 30h bytes are its settings, taken over by function 1BACA60.</summary>
[GameClass("GXSR::GXRenderingSystem+14130", Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXDynamicResolution
{
    [FieldOffset(0x0)]
    [Source("function 1CFB100 leaves the scale alone when it is 0")]
    public bool IsEnabled;

    /// <summary>The scale only moves while the load equals DynamicResolutionLevel; a higher load forces the lowest scale, a lower one the highest.</summary>
    [FieldOffset(0x1)]
    [Source("function 1CFB100 then compares the load with DynamicResolutionLevel")]
    public bool FollowsLoadBalancer;

    /// <summary>Frame time aimed at, in milliseconds.</summary>
    [FieldOffset(0x4)]
    [Source("set to 33.33; LowerScaleRatio and RaiseScaleRatio are multiplied by it")]
    public float TargetFrameMs;

    /// <summary>Share of the target frame time, or 0 to give LowerScaleFrameMs itself.</summary>
    [FieldOffset(0x8)]
    [Source("when above 0, times TargetFrameMs it becomes LowerScaleFrameMs")]
    public float LowerScaleRatio;

    /// <summary>Share of the target frame time, or 0 to give RaiseScaleFrameMs itself.</summary>
    [FieldOffset(0xC)]
    [Source("when above 0, times TargetFrameMs it becomes RaiseScaleFrameMs")]
    public float RaiseScaleRatio;

    /// <summary>Frames longer than this, in milliseconds, lower the resolution.</summary>
    [FieldOffset(0x10)]
    [Source("1000 divided by LoadBalancerParam.lowerFpsThreshold; a frame above it takes 0.01 from the scale")]
    public float LowerScaleFrameMs;

    /// <summary>Frames shorter than this, in milliseconds, raise the resolution.</summary>
    [FieldOffset(0x14)]
    [Source("1000 divided by LoadBalancerParam.upperFpsThreshold; a frame below it adds 0.01 to the scale")]
    public float RaiseScaleFrameMs;

    /// <summary>Frames to wait between two steps of the scale.</summary>
    [FieldOffset(0x18)]
    [Source("FramesSinceStep has to reach it, 8 at first")]
    public uint FramesBetweenSteps;

    /// <summary>Lowest render scale, 1 for full resolution.</summary>
    [FieldOffset(0x1C)]
    [Source("LoadBalancerParam.dynamicResolutionPercentageMin divided by 100")]
    public float MinScale;

    /// <summary>Highest render scale, 1 for full resolution.</summary>
    [FieldOffset(0x20)]
    [Source("LoadBalancerParam.dynamicResolutionPercentageMax divided by 100")]
    public float MaxScale;

    /// <summary>Frames since the scale last changed.</summary>
    [FieldOffset(0x30)]
    [Source("goes up by 1 a frame, 0 after each step")]
    public int FramesSinceStep;

    /// <summary>Render scale in use, 1 for full resolution.</summary>
    [FieldOffset(0x34)]
    [Source("function 1CFB100 stores the new scale and hands it to the graphics device")]
    public float Scale;

    /// <summary>The resolution is still being adapted.</summary>
    [FieldOffset(0x38)]
    [Source("set while the scale can still move the way the frame time asks for, cleared at the limit; the load balancer waits while it is set")]
    public bool CanStep;
}
