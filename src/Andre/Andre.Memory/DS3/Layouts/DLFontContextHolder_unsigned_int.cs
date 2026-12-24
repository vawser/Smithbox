using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLGR::DLFontContextHolder&lt;unsigned int&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLGR::DLFontContextHolder<unsigned int>", Vtable = 0x39FEBB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct DLFontContextHolder_unsigned_int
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
