using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLKR::DLPlainLightMutex</summary>
[GameClass("DLKR::DLPlainLightMutex", Vtable = 0x39F76B0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct DLPlainLightMutex
{
    [FieldOffset(0x0)]
    public DLSyncObject Base;

    [FieldOffset(0x30)]
    public byte Unk_30;
}
