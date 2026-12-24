using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>EntityThumbnailMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("EntityThumbnailMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct EntityThumbnailMan
{
    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x11)]
    public byte Unk_11;

    [FieldOffset(0x12)]
    public byte Unk_12;

    [FieldOffset(0x13)]
    public byte Unk_13;

    [FieldOffset(0x14)]
    public byte Unk_14;

    [FieldOffset(0x16)]
    public byte Unk_16;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
