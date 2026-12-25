using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::OpenFieldChrSet. Its size isn't known: the struct ends at the last field found. Characters of the open world, found by handle and not by map block</summary>
[GameClass("CS::OpenFieldChrSet", Vtable = 0x2A4D620)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBC18)]
public unsafe struct OpenFieldChrSet
{
    [FieldOffset(0x0)]
    public ChrSet Base;

    /// <summary>First of 1500 pairs of a character handle and the place of its pointer, sorted by handle</summary>
    [FieldOffset(0x78)]
    [Source("4EE500 searches the pairs from here, 16 bytes apart, up to ChrByHandleCount; 4ED070 takes one out with 4EE190")]
    public ulong ChrByHandle;

    /// <summary>Number of characters in the list sorted by character handle</summary>
    [FieldOffset(0x5E40)]
    [Source("virtual 18 (4EC930) searches the sorted list at 78 by character handle and returns the pointer beside it")]
    public long ChrByHandleCount;

    /// <summary>First of 1500 pairs of a character handle and its slot number, sorted by handle</summary>
    [FieldOffset(0x5E48)]
    [Source("4EE480 searches the pairs from here, 16 bytes apart, up to SlotByHandleCount; 4ED070 takes one out with 4EE050")]
    public ulong SlotByHandle;

    /// <summary>Number of entries in the list that gives a character handle its slot number</summary>
    [FieldOffset(0xBC10)]
    [Source("virtual 38 (4EC880) searches the sorted list at 5E48 by character handle and returns the number beside it")]
    public long SlotByHandleCount;
}
