using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldAreaTimeImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldAreaTimeImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x135)]
public unsafe struct WorldAreaTimeImp
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public float Unk_20;
    [FieldOffset(0x24)] public byte Unk_24;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x2C)] public uint Unk_2C;
    [FieldOffset(0x30)] public uint Unk_30;
    [FieldOffset(0x34)] public float Unk_34;
    [FieldOffset(0x38)] public float Unk_38;
    [FieldOffset(0x3C)] public float Unk_3C;
    [FieldOffset(0x44)] public uint Unk_44;
    [FieldOffset(0x48)] public byte Unk_48;
    [FieldOffset(0x49)] public byte Unk_49;
    [FieldOffset(0x4A)] public byte Unk_4A;
    [FieldOffset(0x4B)] public byte Unk_4B;
    [FieldOffset(0xB8)] public uint Unk_B8;
    [FieldOffset(0xC0)] public uint Unk_C0;
    [FieldOffset(0xC4)] public uint Unk_C4;
    [FieldOffset(0xDC)] public uint Unk_DC;
    [FieldOffset(0xE0)] public uint Unk_E0;
    [FieldOffset(0xE4)] public uint Unk_E4;
    [FieldOffset(0xE8)] public uint Unk_E8;
    [FieldOffset(0xEC)] public uint Unk_EC;
    [FieldOffset(0xF0)] public float Unk_F0;
    [FieldOffset(0xF4)] public float Unk_F4;
    [FieldOffset(0xF8)] public byte Unk_F8;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x110)] public float Unk_110;
    [FieldOffset(0x118)] public ulong Unk_118;
    [FieldOffset(0x134)] public byte Unk_134;
}
