using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSScaleformArabicImp. Files the menus need to lay out Arabic text</summary>
[GameClass("CS::CSScaleformArabicImp", Vtable = 0x2CB30F8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSScaleformArabicImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>File request of the Unicode character table</summary>
    [FieldOffset(0x8)]
    [Source("EB6DA0 asks CSFileImp for font:/UnicodeData-15.0.0.list")]
    public nint UnicodeDataFile;

    /// <summary>File request of the table of bracket pairs</summary>
    [FieldOffset(0x10)]
    [Source("EB6DA0 asks CSFileImp for font:/BidiBrackets-15.0.0.list")]
    public nint BidiBracketsFile;
}
