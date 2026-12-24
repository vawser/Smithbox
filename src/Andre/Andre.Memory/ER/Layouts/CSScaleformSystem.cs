using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScaleformSystem</summary>
[GameClass("CS::CSScaleformSystem", Vtable = 0x2BC23E0, Size = 0x1E30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E30)]
public unsafe struct CSScaleformSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public DLAllocator DLAllocator;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x470)]
    public nint DLNonCopyable;

    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    [FieldOffset(0x4B8)]
    public ulong Unk_4B8;

    [FieldOffset(0x4C0)]
    public DLAllocator DLAllocator_4C0;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x910)]
    public nint DLNonCopyable_910;

    /// <summary>Points to a CS::CSScaleformMemory</summary>
    [FieldOffset(0x948)]
    public nint ScaleformMemory;

    [FieldOffset(0x950)]
    public ulong Unk_950;

    [FieldOffset(0x958)]
    public ulong Unk_958;

    [FieldOffset(0x960)]
    public ulong Unk_960;

    [FieldOffset(0x968)]
    public ulong Unk_968;

    [FieldOffset(0x970)]
    public ulong Unk_970;

    [FieldOffset(0x978)]
    public ulong Unk_978;

    [FieldOffset(0x980)]
    public ulong Unk_980;

    [FieldOffset(0x990)]
    public ulong Unk_990;

    [FieldOffset(0x998)]
    public ulong Unk_998;

    [FieldOffset(0x9A8)]
    public ulong Unk_9A8;

    [FieldOffset(0x9B0)]
    public ulong Unk_9B0;

    [FieldOffset(0x9C0)]
    public ulong Unk_9C0;

    [FieldOffset(0x9C8)]
    public ulong Unk_9C8;

    [FieldOffset(0xCF0)]
    public ulong Unk_CF0;

    [FieldOffset(0xCF8)]
    public ulong Unk_CF8;

    [FieldOffset(0xD00)]
    public ulong Unk_D00;

    [FieldOffset(0xD10)]
    public ulong Unk_D10;

    [FieldOffset(0xD58)]
    public ulong Unk_D58;

    [FieldOffset(0xDA0)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0xDD0)]
    public ulong Unk_DD0;

    [FieldOffset(0x1DE0)]
    public ulong Unk_1DE0;

    [FieldOffset(0x1DE8)]
    public ulong Unk_1DE8;

    [FieldOffset(0x1DF0)]
    public ulong Unk_1DF0;

    [FieldOffset(0x1DF8)]
    public ulong Unk_1DF8;

    [FieldOffset(0x1E00)]
    public ulong Unk_1E00;

    [FieldOffset(0x1E08)]
    public ulong Unk_1E08;

    [FieldOffset(0x1E20)]
    public ulong Unk_1E20;

    [FieldOffset(0x1E28)]
    public byte Unk_1E28;
}
