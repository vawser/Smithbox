using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLKR::DLPlainLightMutex. Lock on a Win32 critical section</summary>
[GameClass("DLKR::DLPlainLightMutex", Vtable = 0x2DCADA8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLPlainLightMutex
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The Win32 critical section</summary>
    [FieldOffset(0x8)]
    [Source("19FBEA0 clears 28h bytes and passes them to one Win32 call; 19FBF60 locks and 19FBFD0 unlocks it")]
    public fixed byte CriticalSection[40];
}
