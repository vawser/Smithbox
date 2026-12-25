using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SpecialEffect. The SpEffects on one character: a linked list of active effects plus quick lookup data</summary>
[GameClass("CS::SpecialEffect", Vtable = 0x2A4F490, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct SpecialEffect
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First SpEffect on the character</summary>
    [FieldOffset(0x8)]
    [Source("4FBCF0 walks it over +30, 4FC4A0 appends to its end")]
    public SpEffectEntry* FirstEntry;

    /// <summary>The character the effects are on</summary>
    [FieldOffset(0x10)]
    [Source("3E75BC stores the character; 4F4720 and 4FDF40 read the character through it")]
    public ChrIns* Character;

    /// <summary>Accumulator gauges filled by SpEffectParam.accumuVal</summary>
    [FieldOffset(0x18)]
    [Source("debug menu 4FF0D0 calls them gauges; 4FEDB0 adds SpEffectParam.accumuVal to them")]
    public SpEffectGauges* AccumulatorGauges;

    /// <summary>At least one effect still has time left; permanent effects don't count</summary>
    [FieldOffset(0x20)]
    [Source("4FBCF0 sets it when 501AC0 finds an entry with time left")]
    public bool HasLiveEffects;

    /// <summary>Sixteen 4-bit counters of the effects by state info, checked before the list is searched; each stops at 15</summary>
    [FieldOffset(0x28)]
    [Source("4FE4E0 and the queries index it by (state % 15) + (state != 0)")]
    public ulong StateInfoCounts;

    /// <summary>Debug: SpEffectParam ID to apply</summary>
    [FieldOffset(0x30)]
    [Source("debug menu 4FAA10 edits it, labelled as the parameter ID of the special effect to trigger")]
    public int DebugSpEffectId;
}
