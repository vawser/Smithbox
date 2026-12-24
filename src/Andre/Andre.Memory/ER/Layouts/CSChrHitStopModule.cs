using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrHitStopModule. Short freeze of the animation when an attack connects</summary>
[GameClass("CS::CSChrHitStopModule", Vtable = 0x2A3CBB0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSChrHitStopModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Time in seconds left of the current phase.</summary>
    [FieldOffset(0x10)]
    [Source("update 44FF40 counts it down and starts it again for each phase")]
    public float PhaseRemainTime;

    /// <summary>Length of phase 3 in seconds, in which the animation picks up speed again.</summary>
    [FieldOffset(0x14)]
    [Source("function 450490 sets it from AtkParam.hitStopTime; update 44FF40 uses it as the length of phase 3")]
    public float RecoveryTime;

    /// <summary>Frame time after the hit stop slowed it, in seconds.</summary>
    [FieldOffset(0x18)]
    [Source("getter 44FDB0; ChrIns takes it as the frame time of the animation")]
    public float SlowedFrameTime;

    /// <summary>Frame time before the hit stop, in seconds.</summary>
    [FieldOffset(0x1C)]
    [Source("the update stores the real frame time")]
    public float FrameTime;

    /// <summary>Part of the hit stop that is running: 0 none, 1 slowing down, 2 stopped, 3 picking up speed again.</summary>
    [FieldOffset(0x20)]
    [Source("update 44FF40 runs through it")]
    public byte Phase;

    /// <summary>Controller rumble of the hit.</summary>
    [FieldOffset(0x24)]
    [Source("function 450200 reads it from AtkParam.HitRumbleId and its variants")]
    public int RumbleId;

    /// <summary>Hit stops are allowed.</summary>
    [FieldOffset(0x29)]
    [Source("function 44FE20 starts nothing when it is clear")]
    public bool IsEnabled;
}
