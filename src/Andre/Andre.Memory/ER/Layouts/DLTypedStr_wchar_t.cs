using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLTX::DLTypedStr&lt;wchar_t&gt;. Light string of wide characters; no members of its own</summary>
[GameClass("DLTX::DLTypedStr<wchar_t>", Vtable = 0x29D2920, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLTypedStr_wchar_t
{
    [FieldOffset(0x0)]
    public DLRawStr Base;
}
