using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLKR::DLPlainConditionSignal. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLPlainConditionSignal", Vtable = 0x3A03460)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLPlainConditionSignal
{
    [FieldOffset(0x0)]
    public DLSyncObject Base;
}
