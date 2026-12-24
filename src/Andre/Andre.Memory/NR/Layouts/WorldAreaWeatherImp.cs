using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldAreaWeatherImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldAreaWeatherImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x21E)]
public unsafe struct WorldAreaWeatherImp
{
    [FieldOffset(0x0)] public ushort Unk_0;
    [FieldOffset(0x2)] public ushort Unk_2;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x1C)] public short Unk_1C;
    [FieldOffset(0x20)] public float Unk_20;
    [FieldOffset(0x24)] public float Unk_24;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x48)] public uint Unk_48;
    [FieldOffset(0x50)] public byte Unk_50;
    [FieldOffset(0x5A)] public ushort Unk_5A;
    [FieldOffset(0x9C)] public uint Unk_9C;
    [FieldOffset(0xA0)] public float Unk_A0;
    [FieldOffset(0xAD)] public byte Unk_AD;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0xFB)] public byte Unk_FB;
    [FieldOffset(0xFE)] public byte Unk_FE;
    [FieldOffset(0x100)] public byte Unk_100;
    [FieldOffset(0x102)] public byte Unk_102;
    [FieldOffset(0x103)] public byte Unk_103;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x14C)] public uint Unk_14C;
    [FieldOffset(0x150)] public uint Unk_150;
    [FieldOffset(0x158)] public ulong Unk_158;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x174)] public byte Unk_174;
    [FieldOffset(0x178)] public float Unk_178;
    [FieldOffset(0x17C)] public float Unk_17C;
    [FieldOffset(0x18C)] public uint Unk_18C;
    [FieldOffset(0x1A8)] public ulong Unk_1A8;
    [FieldOffset(0x1C0)] public ulong Unk_1C0;
    [FieldOffset(0x1C8)] public ulong Unk_1C8;
    [FieldOffset(0x1F8)] public ulong Unk_1F8;
    [FieldOffset(0x20D)] public byte Unk_20D;
    [FieldOffset(0x21C)] public ushort Unk_21C;
}
