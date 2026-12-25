using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLKR::DLPlainAdaptiveMutex&lt;-1&gt;</summary>
[GameClass("DLKR::DLPlainAdaptiveMutex<-1>", Vtable = 0x3A76D30, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct DLPlainAdaptiveMutex_1
{
    [FieldOffset(0x0)]
    public PlainAdaptiveMutexImpl Base;
}
