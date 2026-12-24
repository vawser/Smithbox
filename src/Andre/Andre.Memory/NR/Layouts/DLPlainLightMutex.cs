using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLKR::DLPlainLightMutex. Lock on a Win32 critical section</summary>
[GameClass("DLKR::DLPlainLightMutex", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLPlainLightMutex
{
    /// <summary>The Win32 critical section</summary>
    [FieldOffset(0x8)]
    [Source("constructor 216B8F0 clears 40 bytes and passes them to one Win32 call")]
    public fixed byte CriticalSection[40];
}
