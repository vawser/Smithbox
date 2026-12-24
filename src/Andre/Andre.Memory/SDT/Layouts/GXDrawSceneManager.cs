using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXDrawSceneManager</summary>
[GameClass("GXBS::GXDrawSceneManager", Vtable = 0x325A978, Size = 0x200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct GXDrawSceneManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public GXLinearAllocator GXLinearAllocator;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public GXLinearAllocator* GXLinearAllocator_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public GXLinearAllocator* GXLinearAllocator_68;

    [FieldOffset(0x70)]
    public GXLinearAllocator* GXLinearAllocator_70;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint DLPlainSpinLock;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0x88)]
    public nint DLPlainSpinLock_88;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0x148)]
    public nint DLPlainSpinLock_148;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0x178)]
    public nint DLPlainSpinLock_178;

    [FieldOffset(0x188)]
    public ulong Unk_188;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0x1A8)]
    public nint DLPlainSpinLock_1A8;

    [FieldOffset(0x1B8)]
    public nint Unk_1B8;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;
}
