using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrGaitemModule points to at 0x18. It has no vtable, so the game doesn't tell its name. Cooldown of one item in the map of cooldowns</summary>
[GameClass("CS::CSChrGaitemModule+18", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSItemCooldown
{
    /// <summary>The item is still being used.</summary>
    [FieldOffset(0x20)]
    [Source("825FE0 sets it, 826210 clears it; update 8262E0 doesn't count TimeLeft down while it is set")]
    public bool IsInUse;

    /// <summary>Time in seconds until the item can be used again.</summary>
    [FieldOffset(0x24)]
    [Source("update 8262E0 counts it down")]
    public float TimeLeft;

    /// <summary>Full length of the cooldown in seconds.</summary>
    [FieldOffset(0x28)]
    [Source("825FE0 stores the cooldown from the EquipParamGoods row")]
    public float Duration;
}
