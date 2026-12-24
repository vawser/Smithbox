using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScaleformSystem</summary>
[GameClass("CS::CSScaleformSystem", Vtable = 0x2BC23E0, Size = 0x1E30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E30)]
public unsafe struct CSScaleformSystem
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;

    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x20)] public nint DLAllocator;
    [FieldOffset(0x470)] public DLNonCopyable DLNonCopyable;
    [FieldOffset(0x910)] public DLNonCopyable DLNonCopyable_910;
    [FieldOffset(0xCF8)] public ulong Unk_CF8;
    [FieldOffset(0xD00)] public ulong Unk_D00;
    [FieldOffset(0xD10)] public ulong Unk_D10;
    [FieldOffset(0xD58)] public ulong Unk_D58;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xDA0)] public nint DLPlainLightMutex;
    [FieldOffset(0xDD0)] public ulong Unk_DD0;
    [FieldOffset(0x1DE8)] public ulong Unk_1DE8;
    [FieldOffset(0x1DF0)] public ulong Unk_1DF0;
    [FieldOffset(0x1E00)] public ulong Unk_1E00;
    [FieldOffset(0x1E08)] public ulong Unk_1E08;
}
