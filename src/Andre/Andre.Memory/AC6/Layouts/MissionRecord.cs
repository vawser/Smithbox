using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::GameDataMan points to at 0x48. It has no vtable, so the game doesn't tell its name. Counts for the result screen of the running mission.</summary>
[GameClass("CS::GameDataMan+48", Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct MissionRecord
{
    /// <summary>AP the player lost, up to 999999999.</summary>
    [FieldOffset(0x0)]
    [Source("43EE00 adds the AP the player's AC lost (AFDCB0, called from 829720 and 8297C0)")]
    public int LostAp;

    /// <summary>Ammunition cost for each weapon slot, up to 999999999.</summary>
    [FieldOffset(0x4)]
    [Source("43EE20 adds bulletCost for the weapon slot 93AD30 returns; the debug menu 43F050 labels them as ammo costs")]
    public fixed int AmmoCosts[18];

    /// <summary>How often each reward of the mission was earned: first the 8 special rewards, then the 8 rewards for destroyed enemies.</summary>
    [FieldOffset(0x4C)]
    [Source("43EE80 adds to it by index and shows the notice; the debug menu 43F050 labels 0 to 7 as special rewards and 8 to 15 as rewards for destroyed enemies")]
    public fixed int RewardCounts[16];

    /// <summary>True while AP losses and ammunition are counted.</summary>
    [FieldOffset(0x9C)]
    [Source("43EE00 and 43EE20 only count while it is set")]
    public bool IsRecording;
}
