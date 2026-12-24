using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>What NS_FRPG::GameDataMan points to at 0x2C. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::GameDataMan+2C")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct GameDataMan_2C
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x4)]
    public byte Unk_4;

    [FieldOffset(0x5)]
    public byte Unk_5;

    [FieldOffset(0x6)]
    public byte Unk_6;

    [FieldOffset(0x7)]
    public byte Unk_7;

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

    [FieldOffset(0x11)]
    public byte Unk_11;

    [FieldOffset(0x12)]
    public byte Unk_12;

    [FieldOffset(0x13)]
    public byte Unk_13;
}
