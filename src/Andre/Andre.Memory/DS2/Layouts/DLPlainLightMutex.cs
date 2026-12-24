using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>DLKR::DLPlainLightMutex. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLPlainLightMutex", Vtable = 0xEEEC9C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D)]
public unsafe struct DLPlainLightMutex
{
    [FieldOffset(0x0)]
    public DLNonCopyable Base;

    [FieldOffset(0x1C)]
    public byte Unk_1C;
}
