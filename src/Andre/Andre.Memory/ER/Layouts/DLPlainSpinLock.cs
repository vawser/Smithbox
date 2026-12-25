using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKR::DLPlainSpinLock. Lock that spins until it is free, without a Win32 object</summary>
[GameClass("DLKR::DLPlainSpinLock", Vtable = 0x30B9958, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLPlainSpinLock
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Bit 0 is set while the lock is held</summary>
    [FieldOffset(0x8)]
    [Source("1F0C800 sets bit 0 of it in a loop until it was clear; 1F0C840 clears it")]
    public int IsLocked;
}
