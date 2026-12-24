using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjScaleformSystem</summary>
[GameClass("NS_SPRJ::SprjScaleformSystem", Vtable = 0x29909D8, Size = 0x1508)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1508)]
public unsafe struct SprjScaleformSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint DLAllocator;

    [FieldOffset(0x470)]
    public DLNonCopyable DLNonCopyable;

    [FieldOffset(0x4B0)]
    public ulong Unk_4B0;

    [FieldOffset(0x4C0)]
    public ulong Unk_4C0;

    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x4C8)]
    public nint DLAllocator_4C8;

    [FieldOffset(0x918)]
    public DLNonCopyable DLNonCopyable_918;

    /// <summary>Points to a NS_SPRJ::SprjScaleformMemory</summary>
    [FieldOffset(0x958)]
    public nint ScaleformMemory;

    [FieldOffset(0x960)]
    public ulong Unk_960;

    [FieldOffset(0x968)]
    public ulong Unk_968;

    [FieldOffset(0x978)]
    public ulong Unk_978;

    [FieldOffset(0x980)]
    public ulong Unk_980;

    [FieldOffset(0x988)]
    public ulong Unk_988;

    [FieldOffset(0x990)]
    public ulong Unk_990;

    [FieldOffset(0x9A0)]
    public ulong Unk_9A0;

    [FieldOffset(0x9A8)]
    public ulong Unk_9A8;

    [FieldOffset(0x9B8)]
    public ulong Unk_9B8;

    [FieldOffset(0x9C0)]
    public ulong Unk_9C0;

    [FieldOffset(0x9D0)]
    public ulong Unk_9D0;

    [FieldOffset(0xAE0)]
    public ulong Unk_AE0;

    [FieldOffset(0xBF0)]
    public ulong Unk_BF0;

    [FieldOffset(0xC30)]
    public ulong Unk_C30;

    [FieldOffset(0xC38)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x1478)]
    public ulong Unk_1478;

    [FieldOffset(0x1480)]
    public ulong Unk_1480;

    [FieldOffset(0x1488)]
    public ulong Unk_1488;

    [FieldOffset(0x1490)]
    public ulong Unk_1490;

    [FieldOffset(0x1498)]
    public ulong Unk_1498;

    [FieldOffset(0x14A8)]
    public ulong Unk_14A8;

    [FieldOffset(0x14B0)]
    public byte Unk_14B0;

    [FieldOffset(0x14B8)]
    public ulong Unk_14B8;

    /// <summary>Points to a global4929E28</summary>
    [FieldOffset(0x14C8)]
    public nint Global_4929E28;

    [FieldOffset(0x14D0)]
    public ulong Unk_14D0;

    /// <summary>Points to a global4929E28</summary>
    [FieldOffset(0x14E0)]
    public nint Global_4929E28_14E0;

    [FieldOffset(0x14E8)]
    public ulong Unk_14E8;

    [FieldOffset(0x14F8)]
    public ulong Unk_14F8;
}
