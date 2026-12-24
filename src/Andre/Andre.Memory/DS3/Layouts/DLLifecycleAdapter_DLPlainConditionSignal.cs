using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainConditionSignal&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLUT::DLLifecycleAdapter<DLKR::DLPlainConditionSignal>", Vtable = 0x2911F38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLLifecycleAdapter_DLPlainConditionSignal
{
    [FieldOffset(0x0)]
    public DLPlainConditionSignal Base;
}
