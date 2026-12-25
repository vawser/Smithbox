using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::SpecialEffect points to at 0x8. It has no vtable, so the game doesn't tell its name. One SpEffect on a character</summary>
[GameClass("CS::SpecialEffect+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x71)]
public unsafe struct SpEffectEntry
{
    /// <summary>SpEffectParam row, null when the ID has none</summary>
    [FieldOffset(0x0)]
    [Source("D53A90 stores the row it looked up")]
    public nint ParamRow;

    /// <summary>SpEffectParam ID</summary>
    [FieldOffset(0x8)]
    [Source("501AF0 compares it with the new ID for \"same row\"")]
    public int SpEffectId;

    /// <summary>Accumulator gauges the effect adds to, null for other effects</summary>
    [FieldOffset(0x10)]
    [Source("4FEE00 fills it for states 303 to 312 and 506")]
    public SpEffectGauges* Gauges;

    /// <summary>SpEffectParam.accumuOverVal: fires the "over" effect once the gauge reaches this, -1 for none</summary>
    [FieldOffset(0x18)]
    [Source("4FEE20 fires +1C when the gauge reaches it")]
    public int AccumulatorOverValue;

    /// <summary>SpEffect applied when the gauge goes over, -1 for none</summary>
    [FieldOffset(0x1C)]
    [Source("4FEE20 hands it to the gauges")]
    public int AccumulatorOverSpEffectId;

    /// <summary>SpEffectParam.accumuUnderVal: fires the "under" effect while the gauge is lower, -1 for none</summary>
    [FieldOffset(0x20)]
    [Source("4FEE20 fires +24 when the gauge is below it")]
    public int AccumulatorUnderValue;

    /// <summary>SpEffect applied when the gauge is below, -1 for none</summary>
    [FieldOffset(0x24)]
    [Source("4FEE20 hands it to the gauges")]
    public int AccumulatorUnderSpEffectId;

    /// <summary>Which gauge the effect fills: 0 to 9 for state info 303 to 312</summary>
    [FieldOffset(0x28)]
    [Source("index into the gauges, state info 303 plus this")]
    public int GaugeIndex;

    /// <summary>Fills the extra gauge of state info 506 instead of a numbered one</summary>
    [FieldOffset(0x2C)]
    [Source("4FEDB0 takes the extra gauge at +78 when set")]
    public bool UsesSpecialGauge;

    /// <summary>Next effect in the list</summary>
    [FieldOffset(0x30)]
    [Source("4FBCF0 and every query follow it")]
    public SpEffectEntry* Next;

    /// <summary>Previous effect in the list</summary>
    [FieldOffset(0x38)]
    [Source("4FC5E0 relinks it when an entry is removed")]
    public SpEffectEntry* Previous;

    /// <summary>Time left at the previous update, in seconds</summary>
    [FieldOffset(0x40)]
    [Source("501ED0 copies +44 here before it counts down")]
    public float PreviousRemainingTime;

    /// <summary>Time left, in seconds; -1 is permanent</summary>
    [FieldOffset(0x44)]
    [Source("501ED0 counts it down; -1 or less never runs out")]
    public float RemainingTime;

    /// <summary>Full duration, in seconds</summary>
    [FieldOffset(0x48)]
    [Source("4FFEC0 stores effectEndurance times the application scale")]
    public float Duration;

    /// <summary>Time until the effect triggers again, in seconds</summary>
    [FieldOffset(0x4C)]
    [Source("502070 adds SpEffectParam.motionInterval, 501ED0 counts it down")]
    public float IntervalTimer;

    /// <summary>Scaling from Intelligence, 1 when unused</summary>
    [FieldOffset(0x50)]
    [Source("501D20 stores it when SpEffectParam.bAdjustMagicAblity is set")]
    public float IntelligenceScale;

    /// <summary>Scaling from Faith, 1 when unused</summary>
    [FieldOffset(0x54)]
    [Source("501D20 stores it when SpEffectParam.bAdjustFaithAblity is set")]
    public float FaithScale;

    /// <summary>Scaling from Strength, 1 when unused</summary>
    [FieldOffset(0x58)]
    [Source("501D20 stores it when SpEffectParam.bAdjustStrengthAblity is set")]
    public float StrengthScale;

    /// <summary>Scaling from Dexterity, 1 when unused</summary>
    [FieldOffset(0x5C)]
    [Source("501D20 stores it when SpEffectParam.bAdjustAgilityAblity is set")]
    public float DexterityScale;

    /// <summary>
    /// Bit 0: IsConditionFailed. Waiting: a condition such as SpEffectParam.conditionHp isn't met (5000B0 sets it when conditionHp or another condition fails)<br/>
    /// Bit 1: IsTriggerPending. The conditions are met but the effect hasn't started yet (5000B0 sets it once the conditions hold, 501ED0 clears it when it triggers the effect; the time isn't counted down before)<br/>
    /// Bit 2: IsTriggered. The effect triggers this frame, so its per-trigger values (HP change...) count (502070 sets it when the interval has run out)<br/>
    /// Bit 3: IsBetweenTriggers. The effect runs but doesn't trigger this frame (501ED0 sets it instead of IsTriggered while IntervalTimer is above 0)<br/>
    /// Bit 18: IsSuspended. Switched off: another effect with a lower categoryPriority is active, or the effect isn't meant for this character (4FBEE0 sets it on all but the lowest categoryPriority of categories 1000 and 1002; the apply code sets it when the vow type (D538C0) or character type (501DC0) doesn't fit)<br/>
    /// Bit 19: IsSuspendedByCategory. Switched off while an effect of spCategory 1 is active (4FC530 sets it on category 10002 effects while a category 1 effect is on)<br/>
    /// Bit 31: IsInvalid. The SpEffectParam row wasn't found (4FFEC0 sets it when the row doesn't exist)<br/>
    /// </summary>
    [FieldOffset(0x60)]
    public uint Flags_60;
    public readonly bool IsConditionFailed => (Flags_60 >> 0 & 1) != 0;
    public readonly bool IsTriggerPending => (Flags_60 >> 1 & 1) != 0;
    public readonly bool IsTriggered => (Flags_60 >> 2 & 1) != 0;
    public readonly bool IsBetweenTriggers => (Flags_60 >> 3 & 1) != 0;
    public readonly bool IsSuspended => (Flags_60 >> 18 & 1) != 0;
    public readonly bool IsSuspendedByCategory => (Flags_60 >> 19 & 1) != 0;
    public readonly bool IsInvalid => (Flags_60 >> 31 & 1) != 0;

    /// <summary>Handle of the character that gave the effect, or -1</summary>
    [FieldOffset(0x68)]
    [Source("4FB790 takes it from the character that gives the effect, -1 when that is the owner itself; 4FDF40 stores it; 4FC7D0 names it as the source of ailment damage")]
    public ulong ApplierHandle;

    /// <summary>
    /// Bit 0: IsEndForced. Ends now because its condition failed and SpEffectParam.isWaitModeDelete is on (5000B0 sets it with isWaitModeDelete when a condition fails)<br/>
    /// Bit 1: IsExpired. The time has run out or was 0 from the start; the effect is removed at the next update (501ED0 sets it when RemainingTime has run out, 4FFEC0 when the duration is 0; 501A90 then removes the entry)<br/>
    /// </summary>
    [FieldOffset(0x70)]
    public byte Flags_70;
    public readonly bool IsEndForced => (Flags_70 >> 0 & 1) != 0;
    public readonly bool IsExpired => (Flags_70 >> 1 & 1) != 0;
}
