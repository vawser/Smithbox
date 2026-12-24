using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLTX::DLCodedStr&lt;1&gt;. Light string with a fixed encoding; no members of its own</summary>
[GameClass("DLTX::DLCodedStr<1>", Vtable = 0x29D2968, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLCodedStr_1
{
    [FieldOffset(0x0)]
    public DLTypedStr_wchar_t Base;
}
