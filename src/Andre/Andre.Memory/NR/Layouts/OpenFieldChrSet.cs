using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::OpenFieldChrSet. Its size isn't known: the struct ends at the last field found. Characters of the open world, found by handle and not by map block</summary>
[GameClass("CS::OpenFieldChrSet", Vtable = 0x2C19B48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC898)]
public unsafe struct OpenFieldChrSet
{
    [FieldOffset(0x0)]
    public ChrSet Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>First of 1600 pairs of a character handle and the place of its pointer, sorted by handle</summary>
    [FieldOffset(0x78)]
    [Source("4F85C0 searches the pairs from here, 16 bytes apart, up to ChrByHandleCount")]
    public ulong ChrByHandle;

    /// <summary>Number of characters in the list sorted by character handle</summary>
    [FieldOffset(0x6480)]
    [Source("function 4F85C0 searches the sorted pairs at +78 with 4FA120 and compares the place found with this count")]
    public long ChrByHandleCount;

    /// <summary>First of 1600 pairs of a character handle and its slot number, sorted by handle</summary>
    [FieldOffset(0x6488)]
    [Source("4F8560 searches the pairs from here, 16 bytes apart, up to SlotByHandleCount")]
    public ulong SlotByHandle;

    /// <summary>Number of entries in the list that gives a character handle its slot number</summary>
    [FieldOffset(0xC890)]
    [Source("function 4F8560 searches the sorted pairs at +6488 with 4FA050 and compares the place found with this count")]
    public long SlotByHandleCount;
}
