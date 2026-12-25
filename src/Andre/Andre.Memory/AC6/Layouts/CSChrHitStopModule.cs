using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrHitStopModule. Short freeze of the animation when an attack connects</summary>
[GameClass("CS::CSChrHitStopModule", Vtable = 0x381C640, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSChrHitStopModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Time in seconds left of the hit stop.</summary>
    [FieldOffset(0x10)]
    [Source("update 8A88C0 counts it down and ends the hit stop at 0")]
    public float PhaseRemainTime;

    /// <summary>Frame time after the hit stop slowed it, in seconds.</summary>
    [FieldOffset(0x18)]
    [Source("update 8A88C0 stores the frame time times GameSystemParam.HardHitStopTimeRatePercent, or the frame time itself without a hit stop")]
    public float SlowedFrameTime;

    /// <summary>Frame time before the hit stop, in seconds.</summary>
    [FieldOffset(0x1C)]
    [Source("update 8A88C0 stores the real frame time")]
    public float FrameTime;

    /// <summary>Part of the hit stop that is running: 0 none, 1 starts with the next update, 2 slowed.</summary>
    [FieldOffset(0x20)]
    [Source("update 8A88C0 moves 1 on to 2, slows the time in 2 and stores 0 when PhaseRemainTime runs out")]
    public byte Phase;

    /// <summary>Controller rumble of the hit; -1 is none.</summary>
    [FieldOffset(0x24)]
    [Source("8A8F00 stores what 8A8CA0 reads from AtkParam, or -1")]
    public int RumbleId;

    /// <summary>Hit stops are allowed.</summary>
    [FieldOffset(0x29)]
    [Source("8A8780 starts nothing when it is clear")]
    public bool IsEnabled;
}
