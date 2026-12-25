using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::SpecialEffect points to at 0x8. It has no vtable, so the game doesn't tell its name. One SpEffect on a character</summary>
[GameClass("CS::SpecialEffect+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct SpEffectEntry
{
    /// <summary>SpEffectParam ID</summary>
    [FieldOffset(0x0)]
    [Source("15CA030 stores the ID it looked up, 968020 and 96EA30 compare it")]
    public int SpEffectId;

    /// <summary>SpEffectParam row, or an empty row when the ID has none</summary>
    [FieldOffset(0x8)]
    [Source("15CA030 stores the row it looked up")]
    public nint ParamRow;

    /// <summary>Paramdef version of the SpEffectParam file</summary>
    [FieldOffset(0x10)]
    [Source("15CA030 copies it from byte 8 of the param file's header")]
    public byte ParamdefVersion;

    /// <summary>Accumulator gauges the effect adds to, null for other effects</summary>
    [FieldOffset(0x18)]
    [Source("96B6C0 fills it through 96CD30 when state info is 299 to 308")]
    public SpEffectGauges* Gauges;

    /// <summary>Gauge value at which the "over" effect is applied, -1 for none</summary>
    [FieldOffset(0x20)]
    [Source("96CC10 copies SpEffectParam.accumuOverVal; 96CD50 compares the gauge with it")]
    public int AccumulatorOverValue;

    /// <summary>SpEffect applied when the gauge reaches AccumulatorOverValue, -1 for none</summary>
    [FieldOffset(0x24)]
    [Source("96CC10 copies SpEffectParam.accumuOverFireId; 96CD50 hands it to the gauges once the gauge is at the value or above")]
    public int AccumulatorOverSpEffectId;

    /// <summary>Gauge value under which the "under" effect is applied, -1 for none</summary>
    [FieldOffset(0x28)]
    [Source("96CC10 copies SpEffectParam.accumuUnderVal; 96CD50 compares the gauge with it")]
    public int AccumulatorUnderValue;

    /// <summary>SpEffect applied when the gauge is below, -1 for none</summary>
    [FieldOffset(0x2C)]
    [Source("96CC10 copies SpEffectParam.accumuUnderFireId; 96CD50 hands it to the gauges")]
    public int AccumulatorUnderSpEffectId;

    /// <summary>Which gauge the effect fills: 0 to 9 for state info 299 to 308</summary>
    [FieldOffset(0x30)]
    [Source("96CC10 stores what 15C9B10 makes of the state info; 96CD50 and 96CCD0 use it as the gauge number")]
    public int GaugeIndex;

    /// <summary>Next effect in the list</summary>
    [FieldOffset(0x38)]
    [Source("969420 and 96BD00 walk the list with it")]
    public SpEffectEntry* Next;

    /// <summary>Previous effect in the list</summary>
    [FieldOffset(0x40)]
    [Source("96A180 relinks it when an entry is removed")]
    public SpEffectEntry* Previous;

    /// <summary>Time left, in seconds; -1 is permanent</summary>
    [FieldOffset(0x48)]
    [Source("96F230 counts it down and stops at 0; 96DAA0 sets it from the row's duration")]
    public float RemainingTime;

    /// <summary>Full duration, in seconds</summary>
    [FieldOffset(0x4C)]
    [Source("96DAA0 and 96F010 copy the new RemainingTime here")]
    public float Duration;

    /// <summary>Time until the effect triggers again, in seconds</summary>
    [FieldOffset(0x50)]
    [Source("96F230 triggers at 0, then adds SpEffectParam.motionInterval")]
    public float IntervalTimer;

    /// <summary>Scale on the effect's fixed HP change and attack powers, used when SpEffectParam.bAdjustMagicAblity is on</summary>
    [FieldOffset(0x54)]
    [Source("96F0D0 takes it over when SpEffectParam.bAdjustMagicAblity is on; 96E550 multiplies changeHpPoint by the four, 96E6A0 the attack powers")]
    public float IntelligenceScale;

    /// <summary>Scale on the effect's fixed HP change and attack powers, used when SpEffectParam.bAdjustFaithAblity is on</summary>
    [FieldOffset(0x58)]
    [Source("96F0D0 takes it over when SpEffectParam.bAdjustFaithAblity is on")]
    public float FaithScale;

    /// <summary>Scale on the effect's fixed HP change and attack powers, used when SpEffectParam.bAdjustStrengthAblity is on</summary>
    [FieldOffset(0x5C)]
    [Source("96F0D0 takes it over when SpEffectParam.bAdjustStrengthAblity is on")]
    public float StrengthScale;

    /// <summary>Scale on the effect's fixed HP change and attack powers, used when SpEffectParam.bAdjustAgilityAblity is on</summary>
    [FieldOffset(0x60)]
    [Source("96F0D0 takes it over when SpEffectParam.bAdjustAgilityAblity is on")]
    public float DexterityScale;

    /// <summary>
    /// Bit 0: IsConditionFailed. Waiting: a condition such as SpEffectParam.conditionHp isn't met (96E000 sets it when 96F4A0 or 96F510 finds a condition not met)<br/>
    /// Bit 1: IsTriggerPending. The conditions are met but the effect hasn't started yet (96E000 and 96DAA0 set it when the conditions are met; 96F230 starts the effect on the next update)<br/>
    /// Bit 2: IsTriggered. The effect triggers this frame, so its per-trigger values (HP or EN change) count (96F230 sets it when IntervalTimer has run out, and only then adds to the gauges)<br/>
    /// Bit 3: IsBetweenTriggers. The effect runs but doesn't trigger this frame (96F230 sets it while IntervalTimer still runs)<br/>
    /// Bit 18: IsSuspended. Switched off: the effect is on the list but isn't applied; its time still runs (96B6C0 sets it when its caller asks for it; 96F230 doesn't trigger such effects but still counts their time)<br/>
    /// Bit 19: IsSuspendedByCategory. Switched off by an effect of the same category with a better priority (96A000 sets it on the effects that 96EB20 finds outranked by spCategory and categoryPriority)<br/>
    /// Bit 31: IsInvalid. The SpEffectParam row wasn't found (96DAA0 sets it when the row doesn't exist)<br/>
    /// </summary>
    [FieldOffset(0x64)]
    public uint Flags_64;
    public readonly bool IsConditionFailed => (Flags_64 >> 0 & 1) != 0;
    public readonly bool IsTriggerPending => (Flags_64 >> 1 & 1) != 0;
    public readonly bool IsTriggered => (Flags_64 >> 2 & 1) != 0;
    public readonly bool IsBetweenTriggers => (Flags_64 >> 3 & 1) != 0;
    public readonly bool IsSuspended => (Flags_64 >> 18 & 1) != 0;
    public readonly bool IsSuspendedByCategory => (Flags_64 >> 19 & 1) != 0;
    public readonly bool IsInvalid => (Flags_64 >> 31 & 1) != 0;

    /// <summary>Handle of the character that gave the effect, or -1</summary>
    [FieldOffset(0x68)]
    [Source("96B6C0 stores the handle it was given")]
    public ulong ApplierHandle;

    /// <summary>Ends now because its condition failed and SpEffectParam.isWaitModeDelete is on</summary>
    [FieldOffset(0x70)]
    [Source("96E000 sets it with SpEffectParam.isWaitModeDelete when a condition fails; 96EF60 then lets the entry be removed")]
    public bool IsEndForced;

    /// <summary>The time has run out or was 0 from the start; the effect is removed at the next update</summary>
    [FieldOffset(0x71)]
    [Source("96F230 sets it when RemainingTime has run out, 96DAA0 when the duration is 0; 96EF60 then lets the entry be removed")]
    public bool IsExpired;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x72)]
    public byte Unk_72;

    /// <summary>Not named yet. Seen: used in mulss with SpEffectEntry&lt;CS::SpecialEffect+8&gt;+1BC.</summary>
    [FieldOffset(0x1A0)]
    public float Unk_1A0;

    /// <summary>Not named yet. Seen: mulss SpEffectEntry&lt;CS::SpecialEffect+8&gt;+1A0.</summary>
    [FieldOffset(0x1BC)]
    public float Unk_1BC;
}
