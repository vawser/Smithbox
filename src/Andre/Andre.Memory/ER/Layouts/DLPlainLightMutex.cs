using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKR::DLPlainLightMutex. Lock on a Win32 critical section</summary>
[GameClass("DLKR::DLPlainLightMutex", Vtable = 0x30B7B40, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLPlainLightMutex
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The Win32 critical section</summary>
    [FieldOffset(0x8)]
    [Source("constructor clears 40 bytes and passes them to one Win32 call; lock and unlock pass the same address")]
    public fixed byte CriticalSection[40];
}
