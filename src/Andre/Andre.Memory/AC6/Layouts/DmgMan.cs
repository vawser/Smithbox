using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DmgMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DmgMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCC)]
public unsafe struct DmgMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x1C)]
    public float Unk_1C;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x8A)]
    public byte Unk_8A;

    [FieldOffset(0x8B)]
    public byte Unk_8B;

    [FieldOffset(0x8C)]
    public byte Unk_8C;

    [FieldOffset(0x8D)]
    public byte Unk_8D;

    [FieldOffset(0x8E)]
    public byte Unk_8E;

    [FieldOffset(0x91)]
    public byte Unk_91;

    [FieldOffset(0x92)]
    public byte Unk_92;

    [FieldOffset(0x93)]
    public byte Unk_93;

    [FieldOffset(0x94)]
    public byte Unk_94;

    [FieldOffset(0xB0)]
    public uint Unk_B0;

    [FieldOffset(0xC8)]
    public float Unk_C8;
}
