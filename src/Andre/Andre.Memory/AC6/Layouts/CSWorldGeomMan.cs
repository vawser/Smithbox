using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldGeomMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWorldGeomMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C4)]
public unsafe struct CSWorldGeomMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public nint Unk_48;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public byte Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x124)]
    public uint Unk_124;

    [FieldOffset(0x128)]
    public byte Unk_128;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x160)]
    public uint Unk_160;

    [FieldOffset(0x164)]
    public uint Unk_164;

    [FieldOffset(0x168)]
    public uint Unk_168;

    [FieldOffset(0x170)]
    public uint Unk_170;

    [FieldOffset(0x178)]
    public uint Unk_178;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x2A1)]
    public byte Unk_2A1;

    [FieldOffset(0x2A2)]
    public byte Unk_2A2;

    [FieldOffset(0x2A4)]
    public byte Unk_2A4;

    [FieldOffset(0x2A8)]
    public float Unk_2A8;

    [FieldOffset(0x2AC)]
    public byte Unk_2AC;

    [FieldOffset(0x2B0)]
    public float Unk_2B0;

    [FieldOffset(0x2B8)]
    public float Unk_2B8;

    [FieldOffset(0x2BC)]
    public float Unk_2BC;

    [FieldOffset(0x2C0)]
    public float Unk_2C0;
}
