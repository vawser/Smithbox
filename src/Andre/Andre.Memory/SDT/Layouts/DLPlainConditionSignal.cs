using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLKR::DLPlainConditionSignal. Signal that stays set until it is reset</summary>
[GameClass("DLKR::DLPlainConditionSignal", Vtable = 0x2DD52B0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLPlainConditionSignal
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of the Win32 event</summary>
    [FieldOffset(0x8)]
    [Source("1A5BAD0 makes the event, 1A5BDB0 closes it")]
    public nint EventHandle;
}
