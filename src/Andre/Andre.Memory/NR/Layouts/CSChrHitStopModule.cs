using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrHitStopModule. Short freeze of the animation when an attack connects</summary>
[GameClass("CS::CSChrHitStopModule", Vtable = 0x2C12320, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSChrHitStopModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Time in seconds left of the current phase.</summary>
    [FieldOffset(0x10)]
    [Source("update 444850 counts it down and starts it again for each phase")]
    public float PhaseRemainTime;

    /// <summary>Length of phase 3 in seconds, in which the animation picks up speed again.</summary>
    [FieldOffset(0x14)]
    [Source("function 4444F0 sets it from AtkParam.hitStopTime; update 444850 uses it as the length of phase 3")]
    public float RecoveryTime;

    /// <summary>Frame time after the hit stop slowed it, in seconds.</summary>
    [FieldOffset(0x18)]
    [Source("getter 444480; ChrIns takes it as the frame time of the animation")]
    public float SlowedFrameTime;

    /// <summary>Frame time before the hit stop, in seconds.</summary>
    [FieldOffset(0x1C)]
    [Source("update 444850 stores the real frame time; getter 4444B0")]
    public float FrameTime;

    /// <summary>Part of the hit stop that is running: 0 none, 1 slowing down, 2 stopped, 3 picking up speed again.</summary>
    [FieldOffset(0x20)]
    [Source("update 444850 runs through it")]
    public byte Phase;

    /// <summary>Controller rumble of the hit.</summary>
    [FieldOffset(0x24)]
    [Source("function 4444F0 reads it from AtkParam (98 to A4, by the kind of hit) and hands it to RumbleManImp")]
    public int RumbleId;

    /// <summary>Hit stops are allowed.</summary>
    [FieldOffset(0x29)]
    [Source("function 4444F0 starts nothing when it is clear")]
    public bool IsEnabled;
}
