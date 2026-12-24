using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>WorldAreaTime. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("WorldAreaTime")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct WorldAreaTime
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x24)]
    public byte Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x40)]
    public float Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x49)]
    public byte Unk_49;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public float Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;
}
