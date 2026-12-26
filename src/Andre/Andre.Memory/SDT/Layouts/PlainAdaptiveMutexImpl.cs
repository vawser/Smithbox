using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLKRD::PlainAdaptiveMutexImpl. Lock on a Win32 critical section that spins before it waits</summary>
[GameClass("DLKRD::PlainAdaptiveMutexImpl", Vtable = 0x30D62C8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct PlainAdaptiveMutexImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The Win32 critical section</summary>
    [FieldOffset(0x8)]
    [Source("24B3380 clears it and passes it to a Win32 call")]
    public fixed byte CriticalSection[40];

    /// <summary>How often the lock spins before the thread sleeps</summary>
    [FieldOffset(0x30)]
    [Source("24B3380 stores its argument, 4000 for a negative one, and passes it to the same Win32 call")]
    public uint SpinCount;
}
