using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKRD::PlainAdaptiveMutexImpl. Lock on a Win32 critical section that spins before it waits</summary>
[GameClass("DLKRD::PlainAdaptiveMutexImpl", Vtable = 0x30B9740, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct PlainAdaptiveMutexImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The Win32 critical section</summary>
    [FieldOffset(0x8)]
    [Source("constructor passes it to a Win32 call; assertion DLAdaptiveMutex initialization error")]
    public fixed byte CriticalSection[40];

    /// <summary>How often the lock spins before the thread sleeps</summary>
    [FieldOffset(0x30)]
    [Source("second argument of the same Win32 call; 4000 when the caller gives a negative number")]
    public uint SpinCount;
}
