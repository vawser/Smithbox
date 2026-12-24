using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLTX::DLCodedStr&lt;1&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLTX::DLCodedStr<1>", Vtable = 0x29454D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E)]
public unsafe struct DLCodedStr_1
{
    [FieldOffset(0x0)]
    public DLTypedStr_wchar_t Base;
}
