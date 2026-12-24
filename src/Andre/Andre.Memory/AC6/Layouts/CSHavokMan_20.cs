using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSHavokMan points to at 0x20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSHavokMan+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x348)]
public unsafe struct CSHavokMan_20
{
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x54)]
    public byte Unk_54;

    [FieldOffset(0x58)]
    public byte Unk_58;

    [FieldOffset(0x64)]
    public int Unk_64;

    [FieldOffset(0x68)]
    public int Unk_68;

    [FieldOffset(0x6C)]
    public int Unk_6C;

    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0x90)]
    public byte Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x144)]
    public uint Unk_144;

    [FieldOffset(0x330)]
    public ulong Unk_330;

    [FieldOffset(0x33C)]
    public uint Unk_33C;

    [FieldOffset(0x340)]
    public ulong Unk_340;
}
