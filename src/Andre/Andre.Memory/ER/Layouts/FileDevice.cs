using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLCR2D::FileDevice. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLCR2D::FileDevice", Vtable = 0x32A3620)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2AD)]
public unsafe struct FileDevice
{
    [FieldOffset(0x0)] public DLRunnable Base;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)] public nint DLPlainLightMutex;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xD0)] public nint DLPlainLightMutex_D0;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x110)] public ulong Unk_110;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x138)] public ulong Unk_138;
    [FieldOffset(0x140)] public ulong Unk_140;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x170)] public ulong Unk_170;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x198)] public ulong Unk_198;
    [FieldOffset(0x1A0)] public ulong Unk_1A0;
    [FieldOffset(0x1A8)] public ulong Unk_1A8;
    [FieldOffset(0x290)] public uint Unk_290;
    [FieldOffset(0x294)] public uint Unk_294;
    [FieldOffset(0x29C)] public uint Unk_29C;
    [FieldOffset(0x2A0)] public uint Unk_2A0;
    [FieldOffset(0x2A4)] public uint Unk_2A4;
    [FieldOffset(0x2A8)] public byte Unk_2A8;
    [FieldOffset(0x2A9)] public byte Unk_2A9;
    [FieldOffset(0x2AA)] public byte Unk_2AA;
    [FieldOffset(0x2AB)] public byte Unk_2AB;
    [FieldOffset(0x2AC)] public byte Unk_2AC;
}
