using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldBlockMap</summary>
[GameClass("CS::WorldBlockMap", Vtable = 0x2C37230, Size = 0x1F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F8)]
public unsafe struct WorldBlockMap
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x1C)] public byte Unk_1C;
    [FieldOffset(0x1D)] public byte Unk_1D;
    [FieldOffset(0x1F)] public byte Unk_1F;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x2C)] public uint Unk_2C;
    [FieldOffset(0x30)] public uint Unk_30;
    [FieldOffset(0x34)] public uint Unk_34;
    [FieldOffset(0x38)] public Vector4 Unk_38;
    [FieldOffset(0x48)] public uint Unk_48;
    [FieldOffset(0x4C)] public uint Unk_4C;
    [FieldOffset(0x50)] public uint Unk_50;
    [FieldOffset(0x54)] public uint Unk_54;
    [FieldOffset(0x68)] public uint Unk_68;
    [FieldOffset(0x6C)] public uint Unk_6C;
    [FieldOffset(0x70)] public uint Unk_70;
    [FieldOffset(0x74)] public uint Unk_74;
    [FieldOffset(0x78)] public uint Unk_78;
    [FieldOffset(0x7C)] public uint Unk_7C;
    [FieldOffset(0x80)] public uint Unk_80;
    [FieldOffset(0x84)] public uint Unk_84;
    [FieldOffset(0x88)] public uint Unk_88;
    [FieldOffset(0x8C)] public uint Unk_8C;
    [FieldOffset(0x90)] public uint Unk_90;
    [FieldOffset(0x94)] public uint Unk_94;
    [FieldOffset(0x98)] public uint Unk_98;
    [FieldOffset(0x9C)] public uint Unk_9C;
    [FieldOffset(0xA0)] public uint Unk_A0;
    [FieldOffset(0xA4)] public uint Unk_A4;
    [FieldOffset(0xA8)] public uint Unk_A8;
    [FieldOffset(0xAC)] public uint Unk_AC;
    [FieldOffset(0xB0)] public uint Unk_B0;
    [FieldOffset(0xB4)] public uint Unk_B4;
    [FieldOffset(0xB8)] public uint Unk_B8;
    [FieldOffset(0xBC)] public uint Unk_BC;
    [FieldOffset(0xC0)] public uint Unk_C0;
    [FieldOffset(0xC4)] public uint Unk_C4;
    [FieldOffset(0xC8)] public uint Unk_C8;
    [FieldOffset(0xCC)] public uint Unk_CC;
    [FieldOffset(0xD0)] public uint Unk_D0;
    [FieldOffset(0xD4)] public uint Unk_D4;
    [FieldOffset(0xD8)] public uint Unk_D8;
    [FieldOffset(0xDC)] public uint Unk_DC;
    [FieldOffset(0xE0)] public uint Unk_E0;
    [FieldOffset(0xE4)] public uint Unk_E4;
    [FieldOffset(0xE8)] public int Unk_E8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0xF8)] public int Unk_F8;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x110)] public CSGrowableNodePool_MapIns GrowableNodePool_MapIns;
    [FieldOffset(0x13C)] public uint Unk_13C;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x168)] public uint Unk_168;
    [FieldOffset(0x170)] public ulong Unk_170;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;
    [FieldOffset(0x1B8)] public ulong Unk_1B8;
    [FieldOffset(0x1CB)] public byte Unk_1CB;
}
