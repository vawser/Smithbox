using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::OpenFieldChrSet. Its size isn't known: the struct ends at the last field found. Characters of the open world, found by handle and not by map block</summary>
[GameClass("CS::OpenFieldChrSet", Vtable = 0x2C19B48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC898)]
public unsafe struct OpenFieldChrSet
{
    [FieldOffset(0x0)]
    public ChrSet Base;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Number of characters in the list sorted by character handle</summary>
    [FieldOffset(0x6480)]
    [Source("function 4F85C0 searches the sorted pairs at +78 with 4FA120 and compares the place found with this count")]
    public long ChrByHandleCount;

    /// <summary>Number of entries in the list that gives a character handle its slot number</summary>
    [FieldOffset(0xC890)]
    [Source("function 4F8560 searches the sorted pairs at +6488 with 4FA050 and compares the place found with this count")]
    public long SlotByHandleCount;
}
