using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPlaylogSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSPlaylogSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEC)]
public unsafe struct CSPlaylogSystem
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x11)]
    public byte Unk_11;

    [FieldOffset(0x13)]
    public byte Unk_13;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x50)]
    public float Unk_50;

    [FieldOffset(0x60)]
    public float Unk_60;

    [FieldOffset(0x70)]
    public float Unk_70;

    [FieldOffset(0x80)]
    public float Unk_80;

    [FieldOffset(0xC8)]
    public uint Unk_C8;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE8)]
    public byte Unk_E8;

    [FieldOffset(0xEA)]
    public byte Unk_EA;

    [FieldOffset(0xEB)]
    public byte Unk_EB;
}
