using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSActionButtonMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSActionButtonMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7C)]
public unsafe struct CSActionButtonMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public byte Unk_20;

    [FieldOffset(0x21)]
    public byte Unk_21;

    [FieldOffset(0x23)]
    public byte Unk_23;

    [FieldOffset(0x30)]
    public float Unk_30;

    [FieldOffset(0x38)]
    public byte Unk_38;

    [FieldOffset(0x39)]
    public byte Unk_39;

    [FieldOffset(0x3A)]
    public byte Unk_3A;

    [FieldOffset(0x3B)]
    public byte Unk_3B;

    [FieldOffset(0x3C)]
    public byte Unk_3C;

    [FieldOffset(0x3D)]
    public byte Unk_3D;

    [FieldOffset(0x3E)]
    public byte Unk_3E;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x78)]
    public float Unk_78;
}
