using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrShootModule points to at 0x940. It has no vtable, so the game doesn't tell its name. Shooting state of one weapon slot</summary>
[GameClass("CS::CSChrShootModule+940", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSShootSlotState
{
    /// <summary>Time in seconds the slot keeps shooting; -1 when it was stopped.</summary>
    [FieldOffset(0x0)]
    [Source("update 8EF590 sets it to the duration the behaviour asks for divided by the animation speed and counts it down")]
    public float RemainTime;

    /// <summary>The slot is shooting.</summary>
    [FieldOffset(0x4)]
    [Source("update 8EF590 sets it while RemainTime is above 0")]
    public bool IsShooting;

    /// <summary>The slot stopped shooting in this update.</summary>
    [FieldOffset(0x5)]
    [Source("update 8EF590 sets it when IsShooting was set before and no longer is")]
    public bool HasEnded;

    /// <summary>Behaviour the slot uses instead of the weapon's own; -1 is none.</summary>
    [FieldOffset(0x8)]
    [Source("update 8EF590 takes it from the action flag module and copies it to BehaviorJudgeIds")]
    public int BehaviorJudgeId;

    /// <summary>Shooting direction type; -1 takes the weapon's own.</summary>
    [FieldOffset(0xC)]
    [Source("update 8EF590 takes it from the action flag module and copies it to ShootDirTypes")]
    public int ShootDirType;
}
