using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLKR::DLPlainConditionSignal. Signal that stays set until it is reset</summary>
[GameClass("DLKR::DLPlainConditionSignal", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLPlainConditionSignal
{
    /// <summary>Handle of the Win32 event</summary>
    [FieldOffset(0x8)]
    [Source("constructor 21AFCC0 stores the event it creates with manual reset; assertion Failed Create Event")]
    public nint EventHandle;
}
