using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainAdaptiveMutex&lt;-1&gt; &gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLUT::DLLifecycleAdapter<DLKR::DLPlainAdaptiveMutex<-1> >", Vtable = 0x294C7A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34)]
public unsafe struct DLLifecycleAdapter_DLPlainAdaptiveMutex_1
{
    [FieldOffset(0x0)]
    public DLPlainAdaptiveMutex_1 Base;
}
