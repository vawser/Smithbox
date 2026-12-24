using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>DLKR::DLPlainSingleSignal. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLPlainSingleSignal", Vtable = 0x14E1D20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLPlainSingleSignal
{
    [FieldOffset(0x0)]
    public DLSyncObject Base;
}
