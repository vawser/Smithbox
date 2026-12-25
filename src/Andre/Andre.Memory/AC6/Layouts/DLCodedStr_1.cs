using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLTX::DLCodedStr&lt;1&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLTX::DLCodedStr<1>", Vtable = 0x4235BE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLCodedStr_1
{
    [FieldOffset(0x0)]
    public DLTypedStr_wchar_t Base;
}
