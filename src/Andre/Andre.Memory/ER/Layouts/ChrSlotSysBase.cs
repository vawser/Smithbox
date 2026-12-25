using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4SlotSysBase&lt;CS::CHR_SLOT_UPDATE_ARG&gt;. Holds the effects and helpers attached to a character, such as weapon traces, enchantments and foot effects</summary>
[GameClass("FD4::FD4SlotSysBase<CS::CHR_SLOT_UPDATE_ARG>", Vtable = 0x2A43DE0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct ChrSlotSysBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First attached slot; null for none.</summary>
    [FieldOffset(0x10)]
    [Source("266E470 walks the slots from here through the link at +10 of each and compares their kind and number; the destructor 266E680 frees them the same way")]
    public nint FirstSlot;

    /// <summary>Array with an ID and a slot per entry, for finding a slot by its ID.</summary>
    [FieldOffset(0x20)]
    [Source("266E4D0 looks through the entries of 24 bytes for a slot and empties its entry; the constructor makes room for 8")]
    public nint SlotTable;

    /// <summary>End of the used part of SlotTable.</summary>
    [FieldOffset(0x28)]
    [Source("266E4D0 stops there")]
    public nint SlotTableEnd;
}
