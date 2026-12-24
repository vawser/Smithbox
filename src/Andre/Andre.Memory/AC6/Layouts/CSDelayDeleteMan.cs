using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSDelayDeleteMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSDelayDeleteMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x75)]
public unsafe struct CSDelayDeleteMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    [FieldOffset(0x60)]
    public uint Unk_60;

    [FieldOffset(0x64)]
    public uint Unk_64;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x6C)]
    public byte Unk_6C;

    [FieldOffset(0x70)]
    public float Unk_70;

    [FieldOffset(0x74)]
    public byte Unk_74;
}
