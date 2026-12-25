using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SpecialEffect. The SpEffects on one character: a linked list of active effects plus quick lookup data</summary>
[GameClass("CS::SpecialEffect", Vtable = 0x2C1B5D8, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct SpecialEffect
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First SpEffect on the character</summary>
    [FieldOffset(0x8)]
    [Source("same use as in ER, function 499D40")]
    public SpEffectEntry* FirstEntry;

    /// <summary>The character the effects are on</summary>
    [FieldOffset(0x10)]
    [Source("50D060 reads the character through it when it adds an effect")]
    public ChrIns* Character;

    /// <summary>Accumulator gauges filled by SpEffectParam.accumuVal</summary>
    [FieldOffset(0x18)]
    [Source("same use as in ER, function 5014E0")]
    public SpEffectGauges* AccumulatorGauges;

    /// <summary>At least one effect still has time left; permanent effects don't count</summary>
    [FieldOffset(0x20)]
    [Source("50ACD0 sets it when 511420 finds an entry with time left")]
    public bool HasLiveEffects;

    /// <summary>Bit 0: HasAilmentEnded. An ailment of the player has just ended (50ACD0 and 50A1E0 set it when a player's effect with an ailment state info ends; 50ACD0 then gives the player PlayerCommonParam.tenacityEffectId and tenacityRelicAddEffectId and clears it)</summary>
    [FieldOffset(0x21)]
    public byte Flags_21;
    public readonly bool HasAilmentEnded => (Flags_21 >> 0 & 1) != 0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x22)]
    public byte Unk_22;

    /// <summary>Sixteen 4-bit counters of the effects by state info, checked before the list is searched; each stops at 15</summary>
    [FieldOffset(0x28)]
    [Source("50D790 and the queries index it by (state % 15) + (state != 0)")]
    public ulong StateInfoCounts;

    /// <summary>Debug: SpEffectParam ID to apply</summary>
    [FieldOffset(0x30)]
    [Source("debug menu 509310 edits it, labelled as the parameter ID of the special effect to trigger")]
    public int DebugSpEffectId;
}
