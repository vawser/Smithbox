using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;</summary>
[GameClass("DLUT::DLLifecycleAdapter<DLKR::DLPlainLightMutex>", Vtable = 0x2A06268, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLLifecycleAdapter_DLPlainLightMutex
{
    [FieldOffset(0x0)]
    public DLPlainLightMutex Base;
}
