using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPlainAdaptiveMutexImp_win32</summary>
[GameClass("NS_SPRJ::CSPlainAdaptiveMutexImp_win32", Vtable = 0x2BCF168, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSPlainAdaptiveMutexImp_win32
{
    [FieldOffset(0x0)]
    public DLPlainLightMutex Base;

    /// <summary>The Win32 critical section</summary>
    [FieldOffset(0x30)]
    [Source("11AC320 clears it and passes it to a Win32 call")]
    public fixed byte CriticalSection[40];

    /// <summary>How often the lock spins before the thread sleeps</summary>
    [FieldOffset(0x58)]
    [Source("11AC320 stores its argument, 4000 for a negative one")]
    public uint SpinCount;
}
