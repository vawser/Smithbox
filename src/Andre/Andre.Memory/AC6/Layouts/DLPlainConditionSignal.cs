using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLKR::DLPlainConditionSignal. Signal that stays set until it is reset</summary>
[GameClass("DLKR::DLPlainConditionSignal", Vtable = 0x40469C8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLPlainConditionSignal
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of the Windows event</summary>
    [FieldOffset(0x8)]
    [Source("constructor 2975630 stores the result of a Win32 call; assertion Failed Create Event, file DLConditionSignal.cpp")]
    public nint EventHandle;
}
