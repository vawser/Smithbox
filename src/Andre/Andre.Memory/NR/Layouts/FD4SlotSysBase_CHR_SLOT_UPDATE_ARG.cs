using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4SlotSysBase&lt;CS::CHR_SLOT_UPDATE_ARG&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4SlotSysBase<CS::CHR_SLOT_UPDATE_ARG>", Vtable = 0x2C15EF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FD4SlotSysBase_CHR_SLOT_UPDATE_ARG
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x38)]
    public ulong Unk_38;
}
