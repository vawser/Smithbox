using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::DelayDeleteManImp</summary>
[GameClass("NS_SPRJ::DelayDeleteManImp", Vtable = 0x2A139B0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DelayDeleteMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public DelayDeleteMan_8* Unk_8;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLPlainSpinLock;
}
