using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLKR::DLPlainAdaptiveMutex&lt;-1&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLPlainAdaptiveMutex<-1>", Vtable = 0x294C778)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34)]
public unsafe struct DLPlainAdaptiveMutex_1
{
    [FieldOffset(0x0)]
    public PlainAdaptiveMutexImpl Base;
}
