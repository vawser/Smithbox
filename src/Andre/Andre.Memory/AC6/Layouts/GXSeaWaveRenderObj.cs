using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSeaWaveRenderObj</summary>
[GameClass("GXSR::GXSeaWaveRenderObj", Vtable = 0x3F98EF0, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GXSeaWaveRenderObj
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>When true, the settings keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x8)]
    [Source("label IgnoreParamFromOutside in 25968A0")]
    public bool IgnoresSettings;

    [FieldOffset(0x10)]
    [Source("2595F60 stores its argument and allocates the terrain and the renderer with it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    public GXSeaWaveRenderer* GXSeaWaveRenderer;

    [FieldOffset(0x20)]
    public GXWaveTerrain* GXWaveTerrain;

    /// <summary>Time in seconds.</summary>
    [FieldOffset(0x70)]
    [Source("259A270 keeps the time of the chosen clock here for the next frame")]
    public float LastTime;

    /// <summary>Seconds the waves advance this frame.</summary>
    [FieldOffset(0x74)]
    [Source("259A270 stores the time passed since LastTime, or 1 / FixedFps")]
    public float FrameTime;

    /// <summary>Uses the real clock in place of the game's own time.</summary>
    [FieldOffset(0x78)]
    [Source("2598FD0 copies it; label Use Inner Simulation Time in 25968A0; 259A270")]
    public bool UseInnerSimulationTime;

    /// <summary>Uses the smoothed real clock. Only has an effect together with UseInnerSimulationTime.</summary>
    [FieldOffset(0x79)]
    [Source("2598FD0 copies it; label Enable Average Inner Simulation Time in 25968A0; 259A270")]
    public bool UseAverageSimulationTime;

    /// <summary>Uses 1 / FixedFps for every frame. Overrides the two switches before it.</summary>
    [FieldOffset(0x7A)]
    [Source("2598FD0 copies it; label Enable Fixed Inner Simulation Time in 25968A0; 259A270")]
    public bool UseFixedSimulationTime;

    /// <summary>Frames per second assumed while UseFixedSimulationTime is on.</summary>
    [FieldOffset(0x7C)]
    [Source("2598FD0 copies it; label Fix Fps in 25968A0; 259A270 divides 1 by it")]
    public float FixedFps;
}
