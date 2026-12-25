using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLKR::DLPlainLightMutex. Lock on a Win32 critical section</summary>
[GameClass("DLKR::DLPlainLightMutex", Vtable = 0x40439E0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLPlainLightMutex
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The CRITICAL_SECTION of Windows</summary>
    [FieldOffset(0x8)]
    [Source("constructor 293CEC0 clears 40 bytes and passes them to one Win32 call; 293CF80 and 293CFF0, the lock and the unlock, pass the same address")]
    public fixed byte CriticalSection[40];
}
