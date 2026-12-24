using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLGR::DLFontContextHolder&lt;DLMT::DL_COLOR_32&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLGR::DLFontContextHolder<DLMT::DL_COLOR_32>", Vtable = 0x39FEB78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct DLFontContextHolder_DL_COLOR_32
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x60)]
    public ulong Unk_60;
}
