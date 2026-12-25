using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLKRD::PlainAdaptiveMutexImpl. Lock on a Win32 critical section that spins before it waits</summary>
[GameClass("DLKRD::PlainAdaptiveMutexImpl", Vtable = 0x4046A58, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct PlainAdaptiveMutexImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The CRITICAL_SECTION of Windows</summary>
    [FieldOffset(0x8)]
    [Source("constructor 2976620 passes it to a Win32 call; assertion DLAdaptiveMutex initialization error")]
    public fixed byte CriticalSection[40];

    /// <summary>How often the lock is tried before the thread waits</summary>
    [FieldOffset(0x30)]
    [Source("constructor 2976620 passes it as the second argument of the same Win32 call; 4000 when the caller gives a negative number")]
    public uint SpinCount;
}
