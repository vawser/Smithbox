using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldAreaTimeImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldAreaTimeImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x115)]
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
    [FieldOffset(0x38)] public float Unk_38;
    [FieldOffset(0x40)] public uint Unk_40;
    [FieldOffset(0x44)] public byte Unk_44;
    [FieldOffset(0x45)] public byte Unk_45;
    [FieldOffset(0x46)] public byte Unk_46;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public uint Unk_B8;
    [FieldOffset(0xBC)] public uint Unk_BC;
    [FieldOffset(0xC0)] public uint Unk_C0;
    [FieldOffset(0xC4)] public uint Unk_C4;
    [FieldOffset(0xC8)] public uint Unk_C8;
    [FieldOffset(0xD4)] public uint Unk_D4;
    [FieldOffset(0xD8)] public uint Unk_D8;
    [FieldOffset(0xDC)] public uint Unk_DC;
    [FieldOffset(0xEC)] public float Unk_EC;
    [FieldOffset(0xF0)] public float Unk_F0;
    [FieldOffset(0xF8)] public ulong Unk_F8;
    [FieldOffset(0x114)] public byte Unk_114;
}
