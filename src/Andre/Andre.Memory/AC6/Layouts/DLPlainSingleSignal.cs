using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLKR::DLPlainSingleSignal. Signal that wakes one thread</summary>
[GameClass("DLKR::DLPlainSingleSignal", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLPlainSingleSignal
{
    /// <summary>Handle of the Windows event</summary>
    [FieldOffset(0x8)]
    [Source("constructor 297A2E0 stores the result of a Win32 call; 297A3E0 waits on it with a time in milliseconds, file DLSingleSignal.cpp")]
    public nint EventHandle;
}
