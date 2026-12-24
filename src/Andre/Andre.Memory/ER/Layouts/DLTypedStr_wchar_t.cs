using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLTX::DLTypedStr&lt;wchar_t&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLTX::DLTypedStr<wchar_t>", Vtable = 0x29D2920)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E)]
public unsafe struct DLTypedStr_wchar_t
{
    [FieldOffset(0x0)] public DLRawStr Base;
}
