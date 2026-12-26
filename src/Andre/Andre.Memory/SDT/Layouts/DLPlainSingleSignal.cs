using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLKR::DLPlainSingleSignal. Signal that wakes one thread</summary>
[GameClass("DLKR::DLPlainSingleSignal", Vtable = 0x2DED158, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLPlainSingleSignal
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of the Win32 event</summary>
    [FieldOffset(0x8)]
    [Source("1AE6850 makes the event, 1AE6A40 closes it")]
    public nint EventHandle;
}
