using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSPlainAdaptiveMutexImp_win32. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSPlainAdaptiveMutexImp_win32", Vtable = 0x29B4778)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34)]
public unsafe struct CSPlainAdaptiveMutexImp_win32
{
    [FieldOffset(0x0)]
    public DLSyncObject Base;

    [FieldOffset(0x30)]
    public uint Unk_30;
}
