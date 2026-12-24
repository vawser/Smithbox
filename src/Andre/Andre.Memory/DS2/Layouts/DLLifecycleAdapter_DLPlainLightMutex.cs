using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;</summary>
[GameClass("DLUT::DLLifecycleAdapter<DLKR::DLPlainLightMutex>", Vtable = 0xECBA44, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLLifecycleAdapter_DLPlainLightMutex
{
    [FieldOffset(0x0)]
    public DLPlainLightMutex Base;
}
