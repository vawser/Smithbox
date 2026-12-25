using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4SlotSysBase&lt;CS::CHR_SLOT_UPDATE_ARG&gt;. Holds the effects and helpers attached to a character</summary>
[GameClass("FD4::FD4SlotSysBase<CS::CHR_SLOT_UPDATE_ARG>", Vtable = 0x382CB78, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct ChrSlotSysBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First attached slot; null for none.</summary>
    [FieldOffset(0x10)]
    [Source("323BC70 walks from it along the next pointers and frees each slot")]
    public nint FirstSlot;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Array with an ID and a slot per entry, for finding a slot by its ID.</summary>
    [FieldOffset(0x20)]
    [Source("323BC70 frees it and clears it with its end")]
    public nint SlotTable;

    /// <summary>End of the used part of SlotTable.</summary>
    [FieldOffset(0x28)]
    [Source("323BC70 clears it with SlotTable")]
    public nint SlotTableEnd;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;
}
