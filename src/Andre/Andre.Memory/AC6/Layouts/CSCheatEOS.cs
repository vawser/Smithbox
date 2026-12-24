using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSCheatEOS. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSCheatEOS")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSCheatEOS
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x78)]
    public byte Unk_78;

    [FieldOffset(0x7C)]
    public uint Unk_7C;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x98)]
    public byte Unk_98;

    [FieldOffset(0x9C)]
    public float Unk_9C;

    [FieldOffset(0xA0)]
    public uint Unk_A0;

    [FieldOffset(0xA4)]
    public byte Unk_A4;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;
}
