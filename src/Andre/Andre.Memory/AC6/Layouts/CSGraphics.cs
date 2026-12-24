using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSGraphics. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSGraphics")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEC)]
public unsafe struct CSGraphics
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0xA8)]
    public byte Unk_A8;

    [FieldOffset(0xA9)]
    public byte Unk_A9;

    [FieldOffset(0xD4)]
    public byte Unk_D4;

    [FieldOffset(0xD5)]
    public byte Unk_D5;

    [FieldOffset(0xD6)]
    public byte Unk_D6;

    [FieldOffset(0xD8)]
    public byte Unk_D8;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0xE4)]
    public uint Unk_E4;

    [FieldOffset(0xE8)]
    public byte Unk_E8;

    [FieldOffset(0xEA)]
    public byte Unk_EA;

    [FieldOffset(0xEB)]
    public byte Unk_EB;
}
