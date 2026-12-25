using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrGuardModule points to at 0x78. It has no vtable, so the game doesn't tell its name. Guard with one shield; a second one follows at C0</summary>
[GameClass("CS::CSChrGuardModule+78", Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSWeaponGuard
{
    /// <summary>Weapon slot of the shield.</summary>
    [FieldOffset(0x8)]
    [Source("89F770 and 89F6F0 look the weapon up with it")]
    public byte WeaponSlot;

    /// <summary>Above 0 the guard is a physical shield; 0 is the normal guard.</summary>
    [FieldOffset(0x14)]
    [Source("89F770, 89F6F0 and 89DC60 use the physicalShield values of the weapon above 0; the debug text 89E310 prints \"physical shield\" above 0 and \"normal guard\" for 0")]
    public int ShieldKind;

    /// <summary>0 no guard, 1 just guard (the strong start of a guard), 2 normal guard.</summary>
    [FieldOffset(0x2C)]
    [Source("89F770 sets 1 with JustGuardTimer, 89DC60 makes it 2 when that runs out, 89F6F0 sets 0; the debug text 89E450 prints \"not guarding\", \"just guard\" and \"guarding\" for 0, 1 and 2")]
    public int GuardState;

    /// <summary>Time in seconds the just guard still lasts.</summary>
    [FieldOffset(0x30)]
    [Source("89F770 sets it from the weapon, 89DC60 counts it down in state 1 and then goes on to state 2")]
    public float JustGuardTimer;

    /// <summary>Time in seconds until a guard starts with a just guard again. Until then a new guard is a normal one.</summary>
    [FieldOffset(0x34)]
    [Source("89F6F0 sets it at the end of a guard, for a physical shield from EquipParamWeapon.physicalShield_justGuardReloadTimeSec; 89DC60 counts it down; 89F770 starts a guard in state 2 while it is above 0")]
    public float JustGuardReloadTimer;
}
