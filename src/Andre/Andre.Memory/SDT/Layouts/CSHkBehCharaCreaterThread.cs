using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkBehCharaCreaterThread</summary>
[GameClass("NS_SPRJ::CSHkBehCharaCreaterThread", Vtable = 0x2B71A38, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSHkBehCharaCreaterThread
{
    [FieldOffset(0x0)]
    public DLRunnable Base;

    /// <summary>Points to a DLKR::DLThread</summary>
    [FieldOffset(0x88)]
    public nint DLThread;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0x90)]
    public nint DLPlainSpinLock;
}
