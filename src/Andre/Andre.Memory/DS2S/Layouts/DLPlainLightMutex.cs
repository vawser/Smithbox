using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>DLKR::DLPlainLightMutex</summary>
[GameClass("DLKR::DLPlainLightMutex", Vtable = 0x113CAF0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct DLPlainLightMutex
{
    [FieldOffset(0x0)]
    public DLNonCopyable Base;

    [FieldOffset(0x30)]
    public byte Unk_30;
}
