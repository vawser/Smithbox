using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLKR::DLPlainSpinLock. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLPlainSpinLock", Vtable = 0x39FE0A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLPlainSpinLock
{
    [FieldOffset(0x0)]
    public DLSyncObject Base;
}
