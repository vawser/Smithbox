using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSNetMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSNetMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSNetMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x11)]
    public byte Unk_11;

    [FieldOffset(0x12)]
    public byte Unk_12;

    [FieldOffset(0x13)]
    public byte Unk_13;

    [FieldOffset(0x15)]
    public byte Unk_15;

    [FieldOffset(0x16)]
    public byte Unk_16;

    [FieldOffset(0x17)]
    public byte Unk_17;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x19)]
    public byte Unk_19;

    [FieldOffset(0x1A)]
    public byte Unk_1A;

    [FieldOffset(0x70)]
    public ulong Unk_70;
}
