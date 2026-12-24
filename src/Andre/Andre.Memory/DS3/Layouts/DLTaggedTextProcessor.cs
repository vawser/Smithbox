using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLGR::DLTaggedTextProcessor. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLGR::DLTaggedTextProcessor", Vtable = 0x39FEBF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct DLTaggedTextProcessor
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x60)]
    public DLFontContextHolder_DLTaggedContext DLFontContextHolder_DLTaggedContext;

    [FieldOffset(0xD0)]
    public DLFontContextHolder_DL_COLOR_32 DLFontContextHolder_DL_COLOR_32;

    [FieldOffset(0x138)]
    public DLFontContextHolder_unsigned_int DLFontContextHolder_unsigned_int;
}
