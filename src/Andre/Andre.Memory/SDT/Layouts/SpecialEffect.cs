using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SpecialEffect. The SpEffects on one character: a linked list of active effects plus quick lookup data</summary>
[GameClass("NS_SPRJ::SpecialEffect", Vtable = 0x2A93230, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct SpecialEffect
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First SpEffect on the character</summary>
    [FieldOffset(0x8)]
    [Source("C005B0 walks it over +70, C00EF0 appends to its end, constructor BF7450 frees it")]
    public SpEffectEntry* FirstEntry;

    /// <summary>At least one effect still has time left; permanent effects don't count</summary>
    [FieldOffset(0x10)]
    [Source("C005B0 clears it and sets it again when an entry has time left; ChrIns function A04350 tests it")]
    public bool HasLiveEffects;

    /// <summary>The character the effects are on</summary>
    [FieldOffset(0x18)]
    [Source("BF7A20 and C003C0 use it as the character; C005B0 applies follow-up effects to it")]
    public ChrIns* Character;

    /// <summary>Ten 3-bit counters of the effects by state info, checked before the list is searched; each stops at 7</summary>
    [FieldOffset(0x20)]
    [Source("C00C90 adds one at 3 times ((state % 9) + (state != 0)), C03160 counts anew; the queries test it before the list")]
    public uint StateInfoCounts;

    /// <summary>Debug: SpEffectParam ID to apply</summary>
    [FieldOffset(0x24)]
    [Source("debug menu BFF1D0 edits it, labelled as the parameter ID of the special effect to trigger")]
    public int DebugSpEffectId;

    /// <summary>Debug: shows the VFX IDs of the effects</summary>
    [FieldOffset(0x120)]
    [Source("debug menu BFF1D0 labels it as the VFX ID debug display")]
    public bool DebugShowVfxIds;
}
