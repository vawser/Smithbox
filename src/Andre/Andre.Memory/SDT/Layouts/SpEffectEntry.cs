using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SpecialEffect points to at 0x8. It has no vtable, so the game doesn't tell its name. One SpEffect on a character</summary>
[GameClass("NS_SPRJ::SpecialEffect+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct SpEffectEntry
{
    /// <summary>Time left, in seconds; -1 is permanent</summary>
    [FieldOffset(0x0)]
    [Source("C06B70 counts it down; C06860 sets -1 for a permanent effect")]
    public float RemainingTime;

    /// <summary>Full duration, in seconds</summary>
    [FieldOffset(0x4)]
    [Source("C03AF0 stores effectEndurance times the application scale")]
    public float Duration;

    /// <summary>Time until the effect triggers again, in seconds</summary>
    [FieldOffset(0x8)]
    [Source("C06C60 adds SpEffectParam.motionInterval, C06B70 counts it down")]
    public float IntervalTimer;

    /// <summary>Scaling from the magic stat, 1 when unused</summary>
    [FieldOffset(0xC)]
    [Source("C06970 stores it when SpEffectParam.bAdjustMagicAblity is set, 1 otherwise")]
    public float MagicScale;

    /// <summary>Scaling from the faith stat, 1 when unused</summary>
    [FieldOffset(0x10)]
    [Source("C06970 stores it when SpEffectParam.bAdjustFaithAblity is set, 1 otherwise")]
    public float FaithScale;

    /// <summary>Scaling from the strength stat, 1 when unused</summary>
    [FieldOffset(0x14)]
    [Source("C06970 stores it when SpEffectParam.bAdjustStrengthAblity is set, 1 otherwise")]
    public float StrengthScale;

    /// <summary>Scaling from the agility stat, 1 when unused</summary>
    [FieldOffset(0x18)]
    [Source("C06970 stores it when SpEffectParam.bAdjustAgilityAblity is set, 1 otherwise")]
    public float AgilityScale;

    /// <summary>
    /// Bit 0: IsConditionFailed. Waiting: a condition such as SpEffectParam.conditionHp isn't met (C04090 sets it when conditionHp or another condition fails)<br/>
    /// Bit 1: IsTriggerPending. The conditions are met but the effect hasn't started yet (C04090 sets it once the conditions hold; C06B70 triggers the effect then)<br/>
    /// Bit 2: IsTriggered. The effect triggers this frame, so its values that count per trigger (HP change...) apply (C06C60 sets it when the interval has run out)<br/>
    /// Bit 3: IsBetweenTriggers. The effect runs but doesn't trigger this frame (C06B70 sets it instead of IsTriggered while IntervalTimer is above 0)<br/>
    /// Bit 18: IsSuspended. Switched off: another effect with a stronger priority is active or the effect isn't meant for this character (C00820 sets it on all but the lowest categoryPriority of the categories 1000 and 1002 and when the vow type (10CEA50) doesn't fit; C02C50 may set it at the start)<br/>
    /// Bit 19: IsSuspendedByCategory. Switched off by another effect (C01250 sets it on the older of two effects that C05C10 finds in conflict; C00820 then leaves it switched off)<br/>
    /// Bit 24: IsNotSynced. The effect belongs to something the other players work out themselves, such as equipment, and isn't sent to them (C02C50 sets it when the caller asks for it, as 9E99A0 does for equipment; C00B00 leaves these effects out of the list that is sent to the other players)<br/>
    /// Bit 31: IsInvalid. The SpEffectParam row wasn't found (C06860 sets it when the row doesn't exist)<br/>
    /// </summary>
    [FieldOffset(0x1C)]
    public uint Flags_1C;
    public readonly bool IsConditionFailed => (Flags_1C >> 0 & 1) != 0;
    public readonly bool IsTriggerPending => (Flags_1C >> 1 & 1) != 0;
    public readonly bool IsTriggered => (Flags_1C >> 2 & 1) != 0;
    public readonly bool IsBetweenTriggers => (Flags_1C >> 3 & 1) != 0;
    public readonly bool IsSuspended => (Flags_1C >> 18 & 1) != 0;
    public readonly bool IsSuspendedByCategory => (Flags_1C >> 19 & 1) != 0;
    public readonly bool IsNotSynced => (Flags_1C >> 24 & 1) != 0;
    public readonly bool IsInvalid => (Flags_1C >> 31 & 1) != 0;

    /// <summary>Handle of the character that gave the effect, or -1</summary>
    [FieldOffset(0x20)]
    [Source("C00130 takes it from the character that gives the effect, FFFFFFFF when that is the owner itself; C02C50 stores it")]
    public uint ApplierHandle;

    /// <summary>Ends now because its condition failed</summary>
    [FieldOffset(0x24)]
    [Source("C04090 sets it with RemainingTime 0 when a condition fails and the row asks for it")]
    public bool IsEndForced;

    /// <summary>The time has run out or was 0 from the start; the effect is removed at the next update</summary>
    [FieldOffset(0x25)]
    [Source("C06B70 sets it when RemainingTime has run out, C06860 when the duration is 0; C005B0 then removes the entry unless IsEndPostponed is set")]
    public bool IsExpired;

    /// <summary>The effect stays for this update even if its time has run out. It has to be set again for each update.</summary>
    [FieldOffset(0x26)]
    [Source("C00340 sets it on every effect with an ID, called again and again by time act events (B56500, B56AF0); C005B0 then skips the removal and the effect that follows, C06B70 clears it")]
    public bool IsEndPostponed;

    /// <summary>What the effect adds to an accumulator gauge</summary>
    [FieldOffset(0x28)]
    [Source("constructor BF71C0 sets it up; C06A00 fills it for states 305 to 314; C06C60 adds SpEffectParam.accumuVal through it")]
    public SpEffectGaugeInput GaugeInput;

    /// <summary>SpEffectParam ID</summary>
    [FieldOffset(0x58)]
    [Source("C064C0 compares it with the new ID; it goes with ParamRow")]
    public int SpEffectId;

    /// <summary>SpEffectParam row, null when the ID has none</summary>
    [FieldOffset(0x60)]
    [Source("the lookup 10CEC30 stores the row it found next to the ID")]
    public nint ParamRow;

    [FieldOffset(0x68)]
    public byte Unk_68;

    /// <summary>Next effect in the list</summary>
    [FieldOffset(0x70)]
    [Source("C005B0 and every query follow it")]
    public SpEffectEntry* Next;

    /// <summary>Previous effect in the list</summary>
    [FieldOffset(0x78)]
    [Source("C01300 relinks it when an entry is removed")]
    public SpEffectEntry* Previous;
}
