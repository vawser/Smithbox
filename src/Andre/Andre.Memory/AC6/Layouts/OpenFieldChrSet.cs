using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::OpenFieldChrSet. Characters found by handle and not by map block</summary>
[GameClass("CS::OpenFieldChrSet", Vtable = 0x3837A18, Size = 0x3F18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3F18)]
public unsafe struct OpenFieldChrSet
{
    [FieldOffset(0x0)]
    public ChrSet Base;

    /// <summary>First of 500 pairs of a character handle and a pointer to its entry, sorted by handle</summary>
    [FieldOffset(0x78)]
    [Source("virtual 30 (958B40) searches it by character handle and takes the entry of the character beside it")]
    public ulong ChrByHandle;

    /// <summary>Number of characters in the list sorted by character handle</summary>
    [FieldOffset(0x1FC0)]
    [Source("virtual 30 (958B40) searches ChrByHandle up to it, virtual 50 (959670) shortens the list")]
    public long ChrByHandleCount;

    /// <summary>First of 500 pairs of a character handle and its slot number, sorted by handle</summary>
    [FieldOffset(0x1FC8)]
    [Source("virtual 50 (959670) looks the removed handle up with 95AD70 and takes it out with 95A860")]
    public ulong SlotByHandle;

    /// <summary>Number of entries in the list that gives a character handle its slot number</summary>
    [FieldOffset(0x3F10)]
    [Source("virtual 50 (959670) and 95AD70 search SlotByHandle up to it")]
    public long SlotByHandleCount;
}
