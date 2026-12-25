using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrMissileLockModule points to at 0x18. It has no vtable, so the game doesn't tell its name. Missile lock of one weapon slot</summary>
[GameClass("CS::CSChrMissileLockModule+18", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSMissileLockSlot
{
    /// <summary>Time in seconds towards the next lock.</summary>
    [FieldOffset(0x0)]
    [Source("update 8EE210 adds the frame time while the target can be locked and compares it with BehaviorParam.lockTimeSec or lockCountUpTimeSec")]
    public float LockTimer;

    /// <summary>Locks gathered so far.</summary>
    [FieldOffset(0x4)]
    [Source("update 8EE210 adds 1 for each lock, up to the limit from 939DD0; 8EDE10 returns it")]
    public int LockCount;

    /// <summary>A target is being locked.</summary>
    [FieldOffset(0xC)]
    [Source("update 8EE210 sets it while the AI has a target; 8EDF10 returns it")]
    public bool IsLocking;

    /// <summary>No new locks until the weapon can shoot again.</summary>
    [FieldOffset(0xD)]
    [Source("8EE170 sets it, called by 907020 when a burst ends; update 8EE210 leaves the slot out while it is set; 8EE0A0 resets it, called by 907DB0 when the reload time or the wait after a burst is over")]
    public bool IsLockStopped;
}
