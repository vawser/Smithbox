using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldAreaWeatherImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldAreaWeatherImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x21E)]
public unsafe struct WorldAreaWeatherImp
{
    [FieldOffset(0x0)] public ushort Unk_0;
    [FieldOffset(0x2)] public ushort Unk_2;
    [FieldOffset(0xC)] public ushort Unk_C;
    [FieldOffset(0xE)] public ushort Unk_E;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x1C)] public short Unk_1C;
    [FieldOffset(0x20)] public float Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x48)] public uint Unk_48;
    [FieldOffset(0x4C)] public float Unk_4C;
    [FieldOffset(0x50)] public byte Unk_50;
    [FieldOffset(0x91)] public byte Unk_91;
    [FieldOffset(0x9C)] public uint Unk_9C;
    [FieldOffset(0xA0)] public float Unk_A0;
    [FieldOffset(0xA8)] public uint Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0xF0)] public byte Unk_F0;
    [FieldOffset(0xF1)] public byte Unk_F1;
    [FieldOffset(0xF2)] public byte Unk_F2;
    [FieldOffset(0xF3)] public byte Unk_F3;
    [FieldOffset(0xF5)] public byte Unk_F5;
    [FieldOffset(0xF6)] public byte Unk_F6;
    [FieldOffset(0xF7)] public byte Unk_F7;
    [FieldOffset(0xF8)] public byte Unk_F8;
    [FieldOffset(0xF9)] public byte Unk_F9;
    [FieldOffset(0xFA)] public byte Unk_FA;
    [FieldOffset(0x108)] public uint Unk_108;
    [FieldOffset(0x118)] public uint Unk_118;
    [FieldOffset(0x130)] public MoWwiseSoundObj* MoWwiseSoundObj;
    [FieldOffset(0x148)] public uint Unk_148;
    [FieldOffset(0x14C)] public uint Unk_14C;
    [FieldOffset(0x150)] public uint Unk_150;
    [FieldOffset(0x158)] public ulong Unk_158;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x170)] public float Unk_170;
    [FieldOffset(0x174)] public byte Unk_174;
    [FieldOffset(0x175)] public byte Unk_175;
    [FieldOffset(0x178)] public float Unk_178;
    [FieldOffset(0x17C)] public float Unk_17C;
    [FieldOffset(0x180)] public float Unk_180;
    [FieldOffset(0x188)] public float Unk_188;
    [FieldOffset(0x18C)] public uint Unk_18C;
    [FieldOffset(0x190)] public uint Unk_190;
    [FieldOffset(0x194)] public byte Unk_194;
    [FieldOffset(0x195)] public byte Unk_195;
    [FieldOffset(0x198)] public float Unk_198;
    [FieldOffset(0x1A0)] public ulong Unk_1A0;
    [FieldOffset(0x1A8)] public ulong Unk_1A8;
    [FieldOffset(0x1B8)] public ulong Unk_1B8;
    [FieldOffset(0x1C0)] public ulong Unk_1C0;
    [FieldOffset(0x1D0)] public float Unk_1D0;
    [FieldOffset(0x1D4)] public float Unk_1D4;
    [FieldOffset(0x1F8)] public ulong Unk_1F8;
    [FieldOffset(0x200)] public float Unk_200;
    [FieldOffset(0x204)] public float Unk_204;
    [FieldOffset(0x208)] public byte Unk_208;
    [FieldOffset(0x20D)] public byte Unk_20D;
    [FieldOffset(0x20E)] public byte Unk_20E;
    [FieldOffset(0x20F)] public byte Unk_20F;
    [FieldOffset(0x218)] public float Unk_218;
    [FieldOffset(0x21C)] public ushort Unk_21C;
}
