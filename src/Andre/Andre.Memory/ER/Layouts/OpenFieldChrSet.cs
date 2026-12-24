using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::OpenFieldChrSet. Its size isn't known: the struct ends at the last field found. Characters of the open world, found by handle and not by map block</summary>
[GameClass("CS::OpenFieldChrSet", Vtable = 0x2A4D620)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBC18)]
public unsafe struct OpenFieldChrSet
{
    [FieldOffset(0x0)]
    public ChrSet Base;

    /// <summary>Number of characters in the list sorted by character handle</summary>
    [FieldOffset(0x5E40)]
    [Source("virtual 18 (4EC930) searches the sorted list at 78 by character handle and returns the pointer beside it")]
    public long ChrByHandleCount;

    /// <summary>Number of entries in the list that gives a character handle its slot number</summary>
    [FieldOffset(0xBC10)]
    [Source("virtual 38 (4EC880) searches the sorted list at 5E48 by character handle and returns the number beside it")]
    public long SlotByHandleCount;
}
