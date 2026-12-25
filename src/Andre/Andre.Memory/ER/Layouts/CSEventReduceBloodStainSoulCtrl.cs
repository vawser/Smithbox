using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSEventManImp points to at 0xD8. It has no vtable, so the game doesn't tell its name. Rune amounts of bloodstains and drops that EMEVD 2003[72] and 2003[73] changed.</summary>
[GameClass("CS::CSEventManImp+D8", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEventReduceBloodStainSoulCtrl
{
    [FieldOffset(0x0)]
    [Source("2003[72] sets it, 608110 clears it")]
    public bool IsActive;

    /// <summary>Share of the runes that the next bloodstain loses, 0 to 1; cleared after one use.</summary>
    [FieldOffset(0x4)]
    [Source("2003[72] stores its first value clamped to 0 to 1; 608050 multiplies the runes by it and 5FD3C0 takes the result off the bloodstain")]
    public float DecreaseRate;

    /// <summary>Slot that keeps the lost runes for a later instruction; only slot 0 works, -1 for none.</summary>
    [FieldOffset(0x8)]
    [Source("second value of 2003[72], 608050 adds the runes taken off to this slot")]
    public int SaveSlot;

    [FieldOffset(0x10)]
    [Source("list allocator, 607FA0 frees with it")]
    public nint EntriesAllocator;

    /// <summary>Head of the list of rune amounts that events added.</summary>
    [FieldOffset(0x18)]
    [Source("2003[73] adds an ID, an amount and a save slot, 607FA0 sums and removes those of an ID")]
    public nint EntriesHead;

    [FieldOffset(0x20)]
    [Source("list size beside its head")]
    public long EntryCount;
}
