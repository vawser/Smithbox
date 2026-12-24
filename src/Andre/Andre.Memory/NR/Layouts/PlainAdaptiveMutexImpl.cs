using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLKRD::PlainAdaptiveMutexImpl. Lock on a Win32 critical section that spins before it waits</summary>
[GameClass("DLKRD::PlainAdaptiveMutexImpl", Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct PlainAdaptiveMutexImpl
{
    /// <summary>The Win32 critical section</summary>
    [FieldOffset(0x8)]
    [Source("constructor 21888F0 clears 40 bytes and passes them to a Win32 call; assertion DLAdaptiveMutex initialization error")]
    public fixed byte CriticalSection[40];

    /// <summary>How often the lock spins before the thread sleeps</summary>
    [FieldOffset(0x30)]
    [Source("constructor 21888F0 passes it as the second argument of the same Win32 call; 4000 when the caller gives a negative number")]
    public uint SpinCount;
}
