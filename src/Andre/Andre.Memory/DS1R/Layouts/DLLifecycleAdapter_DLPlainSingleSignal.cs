using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainSingleSignal&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLUT::DLLifecycleAdapter<DLKR::DLPlainSingleSignal>", Vtable = 0x15DA9F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLLifecycleAdapter_DLPlainSingleSignal
{
    [FieldOffset(0x0)]
    public DLPlainSingleSignal Base;
}
