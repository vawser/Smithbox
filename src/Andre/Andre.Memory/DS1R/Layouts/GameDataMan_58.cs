using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::GameDataMan points to at 0x58. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::GameDataMan+58")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x51)]
public unsafe struct GameDataMan_58
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x9)]
    public byte Unk_9;

    [FieldOffset(0xA)]
    public byte Unk_A;

    [FieldOffset(0xB)]
    public byte Unk_B;

    [FieldOffset(0xC)]
    public byte Unk_C;

    [FieldOffset(0xD)]
    public byte Unk_D;

    [FieldOffset(0xE)]
    public byte Unk_E;

    [FieldOffset(0xF)]
    public byte Unk_F;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x12)]
    public byte Unk_12;

    [FieldOffset(0x13)]
    public byte Unk_13;

    [FieldOffset(0x14)]
    public byte Unk_14;

    [FieldOffset(0x19)]
    public byte Unk_19;

    [FieldOffset(0x3E)]
    public byte Unk_3E;

    [FieldOffset(0x3F)]
    public byte Unk_3F;

    [FieldOffset(0x48)]
    public byte Unk_48;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x50)]
    public byte Unk_50;
}
