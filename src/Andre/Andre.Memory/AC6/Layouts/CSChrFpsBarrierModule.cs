using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrFpsBarrierModule. Barrier that takes damage before AP does and comes back after a while</summary>
[GameClass("CS::CSChrFpsBarrierModule", Vtable = 0x38198F8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSChrFpsBarrierModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The character has a barrier.</summary>
    [FieldOffset(0x10)]
    [Source("getter 89AE50, asked by the HUD (CFC1C0) before it shows the barrier")]
    public bool IsActive;

    /// <summary>Full strength of the barrier.</summary>
    [FieldOffset(0x14)]
    [Source("getter 89AD00; 89B950 divides Barrier by it; the HUD reads both")]
    public int MaxBarrier;

    /// <summary>What is left of the barrier.</summary>
    [FieldOffset(0x18)]
    [Source("getter 89ACE0; 89B950 divides it by MaxBarrier")]
    public int Barrier;

    /// <summary>Seconds the recovery has been waiting, or since its last step.</summary>
    [FieldOffset(0x1C)]
    [Source("update 89BB60 adds the frame time and compares it with the fpsBarrier params for the wait and the interval, and sets it to 0 with each step; 89AFA0 sets it to 0 while the character guards (89F000, 89F660) or the barrier is full")]
    public float RecoverTimer;

    /// <summary>The barrier is being filled up again.</summary>
    [FieldOffset(0x20)]
    [Source("update 89BB60 sets it once the wait is over and uses the interval param from then on")]
    public bool IsRecovering;
}
