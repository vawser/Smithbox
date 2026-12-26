using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrAttachSys. Holds the effects and helpers attached to a character, such as weapon traces, enchantments and foot effects</summary>
[GameClass("NS_SPRJ::ChrAttachSys", Vtable = 0x2A1FA00, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct ChrSlotSysBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First attached slot; null for none.</summary>
    [FieldOffset(0x8)]
    [Source("90E210 walks the slots from it (next slot at 10 of a slot) and deletes them")]
    public nint FirstSlot;

    /// <summary>Allocator of SlotTable.</summary>
    [FieldOffset(0x10)]
    [Source("90E100 stores it; 90E210 frees SlotTable with it")]
    public nint SlotTableAllocator;

    /// <summary>Array with an ID and a slot per entry, for finding a slot by its ID.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 9CF280 makes room for 8 entries of 24 bytes")]
    public nint SlotTable;

    /// <summary>End of the used part of SlotTable.</summary>
    [FieldOffset(0x20)]
    [Source("90E210 clears it with SlotTable")]
    public nint SlotTableEnd;

    /// <summary>End of the memory of SlotTable.</summary>
    [FieldOffset(0x28)]
    [Source("9CF280 compares its distance to SlotTable with 8 entries")]
    public nint SlotTableCapacity;
}
