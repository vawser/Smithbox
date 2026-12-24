using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>DLKR::DLPlainLightMutex. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLPlainLightMutex", Vtable = 0x14A6088)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x31)]
public unsafe struct DLPlainLightMutex
{
    [FieldOffset(0x0)]
    public DLSyncObject Base;

    [FieldOffset(0x30)]
    public byte Unk_30;
}
