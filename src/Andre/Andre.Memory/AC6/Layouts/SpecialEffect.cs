using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::SpecialEffect. The SpEffects on one character: a linked list of active effects plus quick lookup data</summary>
[GameClass("CS::SpecialEffect", Vtable = 0x3839EB8, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct SpecialEffect
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First SpEffect on the character</summary>
    [FieldOffset(0x8)]
    [Source("969420 and 96BD00 walk the list from here, 96A180 relinks it")]
    public SpEffectEntry* FirstEntry;

    /// <summary>The character the effects are on</summary>
    [FieldOffset(0x10)]
    [Source("969420 gives it to 733AA0 as the target of a new SpEffect")]
    public ChrIns* Character;

    /// <summary>Accumulator gauges filled by SpEffectParam.accumuVal</summary>
    [FieldOffset(0x18)]
    [Source("969420 updates them with 96D070, 96B6C0 hands them to the new effect")]
    public SpEffectGauges* AccumulatorGauges;

    /// <summary>At least one effect still has time left; permanent effects don't count</summary>
    [FieldOffset(0x20)]
    [Source("969420 clears it and sets it again when 96EF80 is true for an effect")]
    public bool HasLiveEffects;

    /// <summary>Sixteen 4-bit counters of the effects by state info, checked before the list is searched; each stops at 15</summary>
    [FieldOffset(0x28)]
    [Source("96BD00 and 969420 index it by (state % 15) + (state != 0)")]
    public ulong StateInfoCounts;

    /// <summary>Debug: SpEffectParam ID to apply</summary>
    [FieldOffset(0x30)]
    [Source("968210 shows it as a debug property for an activated SpEffect ID")]
    public int DebugSpEffectId;
}
