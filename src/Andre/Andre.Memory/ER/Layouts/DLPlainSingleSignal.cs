using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKR::DLPlainSingleSignal. Signal that wakes one thread</summary>
[GameClass("DLKR::DLPlainSingleSignal", Vtable = 0x30C08E8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLPlainSingleSignal
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of the Win32 event</summary>
    [FieldOffset(0x8)]
    [Source("waited on with a time in milliseconds; file DLSingleSignal.cpp")]
    public nint EventHandle;
}
