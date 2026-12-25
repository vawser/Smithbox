using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4SlotSysBase&lt;CS::CHR_SLOT_UPDATE_ARG&gt;. Its size isn't known: the struct ends at the last field found. Holds the effects and helpers attached to a character, such as weapon traces, enchantments and foot effects</summary>
[GameClass("FD4::FD4SlotSysBase<CS::CHR_SLOT_UPDATE_ARG>", Vtable = 0x2C15EF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct ChrSlotSysBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First attached slot; null for none.</summary>
    [FieldOffset(0x10)]
    [Source("27F2440 walks the slots from here through the link at +10 of each and compares their kind and number")]
    public nint FirstSlot;

    /// <summary>Array with an ID and a slot per entry, for finding a slot by its ID.</summary>
    [FieldOffset(0x20)]
    [Source("27F24A0 looks through the entries of 24 bytes for a slot and empties its entry")]
    public nint SlotTable;

    /// <summary>End of the used part of SlotTable.</summary>
    [FieldOffset(0x28)]
    [Source("27F24A0 stops there")]
    public nint SlotTableEnd;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;
}
