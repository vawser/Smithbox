using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLTX::DLTypedStr&lt;wchar_t&gt;</summary>
[GameClass("DLTX::DLTypedStr<wchar_t>", Vtable = 0x2945488, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLTypedStr_wchar_t
{
    [FieldOffset(0x0)]
    public DLRawStr Base;
}
