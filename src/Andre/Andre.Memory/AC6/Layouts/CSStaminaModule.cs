using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSStaminaModule. Stamina of the character, taken from CharaInitParam or the weapon</summary>
[GameClass("CS::CSStaminaModule", Vtable = 0x3817120, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSStaminaModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Maximum stamina before special effects.</summary>
    [FieldOffset(0x10)]
    [Source("88CCD0 copies the character's value; 88D450 works MaxStamina out from it")]
    public float BaseMaxStamina;

    /// <summary>Lowest value of Stamina, -100.</summary>
    [FieldOffset(0x14)]
    [Source("constructor 88C710 and 88CCD0 set -100; the setter keeps Stamina above it")]
    public float MinStamina;

    /// <summary>Maximum stamina.</summary>
    [FieldOffset(0x18)]
    [Source("debug text Stamina : [%04d / %04d] in 82BCA0; 88D450")]
    public float MaxStamina;

    /// <summary>Current stamina.</summary>
    [FieldOffset(0x20)]
    [Source("debug text Stamina : [%04d / %04d] in 82BCA0; 88CE10 adds the recovery, 88D1E0 takes the cost")]
    public float Stamina;

    /// <summary>Time in seconds since stamina was last used, up to RecoveryDelay.</summary>
    [FieldOffset(0x24)]
    [Source("88D1E0 sets it to 0 with each cost; 88CE10 raises it until it reaches RecoveryDelay")]
    public float TimeSinceUse;

    /// <summary>Time in seconds before stamina recovers.</summary>
    [FieldOffset(0x28)]
    [Source("88D2D0 takes it from CharaInitParam.overrideSpRecDelayTime or EquipParamWeapon.recoverStaminaDelayTimeSec; 88CE10 waits for it")]
    public float RecoveryDelay;

    /// <summary>Stamina is filled up at the next update.</summary>
    [FieldOffset(0x2D)]
    [Source("88CE10 sets Stamina to MaxStamina when it is set, then clears it")]
    public bool IsRefillRequested;

    /// <summary>Bit 0: IsNoStaminaConsume. Stamina can't go down (88CAF0 returns it; 88D1E0 and 88D230 leave Stamina alone when it is set)</summary>
    [FieldOffset(0x2E)]
    public byte Flags_2E;
    public readonly bool IsNoStaminaConsume => (Flags_2E >> 0 & 1) != 0;
}
