using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLKRD::PlainAdaptiveMutexImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKRD::PlainAdaptiveMutexImpl", Vtable = 0x3A03718)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34)]
public unsafe struct PlainAdaptiveMutexImpl
{
    [FieldOffset(0x0)]
    public DLSyncObject Base;

    [FieldOffset(0x30)]
    public uint Unk_30;
}
