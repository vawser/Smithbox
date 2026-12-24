using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLUT::DLLifecycleAdapter<DLKR::DLPlainLightMutex>", Vtable = 0x2A06268)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct DLLifecycleAdapter_DLPlainLightMutex
{
    [FieldOffset(0x0)]
    public DLNonCopyable Base;
}
