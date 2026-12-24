using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLKR::DLPlainSingleSignal. Signal that wakes one thread</summary>
[GameClass("DLKR::DLPlainSingleSignal", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLPlainSingleSignal
{
    /// <summary>Handle of the Win32 event</summary>
    [FieldOffset(0x8)]
    [Source("constructor 21DA640 stores the event it creates without manual reset; assertion Failed Create Event")]
    public nint EventHandle;
}
