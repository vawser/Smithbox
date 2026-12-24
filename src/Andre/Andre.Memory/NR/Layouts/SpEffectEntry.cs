using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::SpecialEffect points to at 0x8. It has no vtable, so the game doesn't tell its name. One SpEffect on a character</summary>
[GameClass("CS::SpecialEffect+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7D)]
public unsafe struct SpEffectEntry
{
    /// <summary>SpEffectParam row, null when the ID has none</summary>
    [FieldOffset(0x0)]
    [Source("EA17E0 stores the row it looked up; 50F570, 50F740 and 511B80 read SpEffectParam through it")]
    public nint ParamRow;

    /// <summary>SpEffectParam ID</summary>
    [FieldOffset(0x8)]
    [Source("511450 compares it with the new ID for \"same row\"")]
    public int SpEffectId;

    /// <summary>Accumulator gauges the effect adds to, null for other effects</summary>
    [FieldOffset(0x10)]
    [Source("50D060 fills it for state info 303 to 312 (EA1960)")]
    public SpEffectGauges* Gauges;

    /// <summary>Fires the "over" effect once the gauge reaches this, -1 for none</summary>
    [FieldOffset(0x18)]
    [Source("50DBB0 hands the next field to the gauges when the gauge has reached it")]
    public int AccumulatorOverValue;

    /// <summary>SpEffect applied when the gauge goes over, -1 for none</summary>
    [FieldOffset(0x1C)]
    [Source("50DBB0 hands it to 50E5E0, which queues it in the gauges")]
    public int AccumulatorOverSpEffectId;

    /// <summary>The gauge is over its upper value</summary>
    [FieldOffset(0x20)]
    [Source("50DBB0 sets it while the gauge has reached AccumulatorOverValue, clears it when it has not")]
    public bool IsOverValue;

    /// <summary>Fires the "under" effect while the gauge is lower, -1 for none</summary>
    [FieldOffset(0x24)]
    [Source("50DBB0 hands the next field to the gauges when the gauge is below it")]
    public int AccumulatorUnderValue;

    /// <summary>SpEffect applied when the gauge is below, -1 for none</summary>
    [FieldOffset(0x28)]
    [Source("50DBB0 hands it to the gauges")]
    public int AccumulatorUnderSpEffectId;

    /// <summary>The gauge is under its lower value</summary>
    [FieldOffset(0x2C)]
    [Source("50DBB0 sets it while the gauge is below AccumulatorUnderValue and clears it when it is not")]
    public bool IsUnderValue;

    /// <summary>Which gauge the effect fills: 0 to 9 for state info 303 to 312</summary>
    [FieldOffset(0x30)]
    [Source("50E240 uses it as the index into the gauges, state info 303 plus this")]
    public int GaugeIndex;

    /// <summary>The over and under effects fire once per crossing instead of every update</summary>
    [FieldOffset(0x34)]
    [Source("50DBB0 checks IsOverValue and IsUnderValue only when it is set")]
    public bool FiresAccumulatorOnce;

    /// <summary>Next effect in the list</summary>
    [FieldOffset(0x38)]
    [Source("50D060 and every query follow it")]
    public SpEffectEntry* Next;

    /// <summary>Previous effect in the list</summary>
    [FieldOffset(0x40)]
    [Source("50D060 stores the last entry here when it appends a new one")]
    public SpEffectEntry* Previous;

    /// <summary>Time left at the previous update, in seconds</summary>
    [FieldOffset(0x48)]
    [Source("511B80 copies RemainingTime here before it counts down")]
    public float PreviousRemainingTime;

    /// <summary>Time left, in seconds; -1 is permanent</summary>
    [FieldOffset(0x4C)]
    [Source("511B80 counts it down; -1 or less never runs out")]
    public float RemainingTime;

    /// <summary>Full duration, in seconds</summary>
    [FieldOffset(0x50)]
    [Source("50F570 stores effectEndurance times the application scale")]
    public float Duration;

    /// <summary>Time until the effect triggers again, in seconds</summary>
    [FieldOffset(0x54)]
    [Source("511D20 adds SpEffectParam.motionInterval, 511B80 counts it down")]
    public float IntervalTimer;

    /// <summary>Scaling from Intelligence, 1 when unused</summary>
    [FieldOffset(0x58)]
    [Source("same use as in ER, function 5102A0")]
    public float IntelligenceScale;

    /// <summary>Scaling from Faith, 1 when unused</summary>
    [FieldOffset(0x5C)]
    [Source("same use as in ER, function 5102A0")]
    public float FaithScale;

    /// <summary>Scaling from Strength, 1 when unused</summary>
    [FieldOffset(0x60)]
    [Source("same use as in ER, function 5102A0")]
    public float StrengthScale;

    /// <summary>Scaling from Dexterity, 1 when unused</summary>
    [FieldOffset(0x64)]
    [Source("same use as in ER, function 5102A0")]
    public float DexterityScale;

    /// <summary>
    /// Bit 0: IsConditionFailed. Waiting: a condition such as SpEffectParam.conditionHp isn't met (50F740 sets it when a condition of the row fails)<br/>
    /// Bit 1: IsTriggerPending. The conditions are met but the effect hasn't started yet (50F740 sets it once the conditions hold, 511D20 clears it when it triggers the effect; the time isn't counted down before)<br/>
    /// Bit 2: IsTriggered. The effect triggers this frame, so its per-trigger values (HP change...) count (511D20 sets it when the interval has run out)<br/>
    /// Bit 3: IsBetweenTriggers. The effect runs but doesn't trigger this frame (511B80 sets it instead of IsTriggered while IntervalTimer is above 0)<br/>
    /// Bit 18: IsSuspended. Switched off: another effect with a lower categoryPriority is active, the effect isn't for this character, or it doesn't work while the character is transformed (50B020 sets it on all but the lowest categoryPriority of two categories; 50D060 sets it when the vow type check of 50A4C0 (EA1600) fails; 50B020 also sets it while CSChrMajyuuModule says the character is transformed, for rows with SpEffectParam.isPeriodicEffect on)<br/>
    /// Bit 19: IsSuspendedByCategory. Switched off while an effect of spCategory 1 is active (50D060 sets it on category 10002 effects when a category 1 effect is added (510DE0))<br/>
    /// Bit 31: IsInvalid. The SpEffectParam row wasn't found (50F570 sets it when the row doesn't exist)<br/>
    /// </summary>
    [FieldOffset(0x68)]
    public uint Flags_68;
    public readonly bool IsConditionFailed => (Flags_68 >> 0 & 1) != 0;
    public readonly bool IsTriggerPending => (Flags_68 >> 1 & 1) != 0;
    public readonly bool IsTriggered => (Flags_68 >> 2 & 1) != 0;
    public readonly bool IsBetweenTriggers => (Flags_68 >> 3 & 1) != 0;
    public readonly bool IsSuspended => (Flags_68 >> 18 & 1) != 0;
    public readonly bool IsSuspendedByCategory => (Flags_68 >> 19 & 1) != 0;
    public readonly bool IsInvalid => (Flags_68 >> 31 & 1) != 0;

    /// <summary>Handle of the character that gave the effect, or -1</summary>
    [FieldOffset(0x70)]
    [Source("50A4C0 takes it from the character that gives the effect, -1 when that is the owner itself; 50D060 stores it")]
    public ulong ApplierHandle;

    /// <summary>Weapon slot the effect belongs to, for effects that only work while that weapon is in use</summary>
    [FieldOffset(0x78)]
    [Source("50F740 compares it with the slot of the weapon in use when SpEffectParam.triggerAttachedWeapon is 1 or 2; starts as 16")]
    public int AttachedWeaponSlot;

    /// <summary>
    /// Bit 0: IsEndForced. Ends now because its condition failed and SpEffectParam.isWaitModeDelete is on (50F740 sets it and clears RemainingTime when the conditions fail and SpEffectParam.isWaitModeDelete is on)<br/>
    /// Bit 1: IsExpired. The time has run out or was 0 from the start; the effect is removed at the next update (511B80 sets it when RemainingTime has run out, 50F570 when the duration is 0; 50ACD0 removes the entry once 5113F0 says it is over)<br/>
    /// Bit 6: HasJustTriggered. The effect triggered now and did not in the update before (511D20 sets it when IsTriggered goes on, 511B80 clears it at the start of the update)<br/>
    /// </summary>
    [FieldOffset(0x7C)]
    public byte Flags_7C;
    public readonly bool IsEndForced => (Flags_7C >> 0 & 1) != 0;
    public readonly bool IsExpired => (Flags_7C >> 1 & 1) != 0;
    public readonly bool HasJustTriggered => (Flags_7C >> 6 & 1) != 0;
}
