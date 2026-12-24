using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLKR::DLPlainSingleSignal. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLPlainSingleSignal", Vtable = 0x3A20448)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLPlainSingleSignal
{
    [FieldOffset(0x0)]
    public DLSyncObject Base;
}
