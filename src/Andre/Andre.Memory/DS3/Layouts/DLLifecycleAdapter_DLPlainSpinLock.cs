using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainSpinLock&gt;</summary>
[GameClass("DLUT::DLLifecycleAdapter<DLKR::DLPlainSpinLock>", Vtable = 0x27E7040, Size = 0x4C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4C8)]
public unsafe struct DLLifecycleAdapter_DLPlainSpinLock
{
    [FieldOffset(0x0)]
    public DLPlainSpinLock Base;

    [FieldOffset(0x18)]
    public nint Unk_18;

    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x38)]
    public nint DLAllocator;

    [FieldOffset(0x488)]
    public DLNonCopyable DLNonCopyable;

    /// <summary>Points to a FD4::FD4FailoverAllocator</summary>
    [FieldOffset(0x4B8)]
    public nint FD4FailoverAllocator;

    [FieldOffset(0x4C0)]
    public nint Unk_4C0;
}
