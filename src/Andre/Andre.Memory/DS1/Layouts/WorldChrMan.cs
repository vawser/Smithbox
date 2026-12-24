using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::WorldChrManImp</summary>
[GameClass("NS_FRPG::WorldChrManImp", Vtable = 0xD8B074, Size = 0x13A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x13A0)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0xC)]
    public byte Unk_C;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x14)]
    public float Unk_14;

    [FieldOffset(0x18)]
    public sbyte Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x3C)]
    [Source("the one character pointer most functions start from, as in DS1R")]
    public uint MainPlayerAddress;
    public readonly PlayerIns* MainPlayer => (PlayerIns*)MainPlayerAddress;

    [FieldOffset(0x40)]
    public byte Unk_40;

    [FieldOffset(0x41)]
    public byte Unk_41;

    [FieldOffset(0x42)]
    public byte Unk_42;

    [FieldOffset(0x4A)]
    public byte Unk_4A;

    [FieldOffset(0x4C)]
    public byte Unk_4C;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x60)]
    public uint Unk_60;

    [FieldOffset(0x64)]
    public uint Unk_64;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE4)]
    public uint Unk_E4;

    [FieldOffset(0xE8)]
    public uint Unk_E8;

    [FieldOffset(0xEC)]
    public uint Unk_EC;

    [FieldOffset(0x1D4)]
    public uint Unk_1D4;

    [FieldOffset(0x2B4)]
    public uint Unk_2B4;

    [FieldOffset(0x2B8)]
    public uint Unk_2B8;

    [FieldOffset(0x2BC)]
    public uint Unk_2BC;

    [FieldOffset(0x2C0)]
    public uint Unk_2C0;

    [FieldOffset(0x2C4)]
    public uint Unk_2C4;

    [FieldOffset(0x2CC)]
    public uint Unk_2CC;

    [FieldOffset(0x1368)]
    public uint Unk_1368;

    [FieldOffset(0x136C)]
    public uint Unk_136C;

    [FieldOffset(0x1370)]
    public uint Unk_1370;

    [FieldOffset(0x1374)]
    public uint Unk_1374;

    [FieldOffset(0x1380)]
    public uint Unk_1380;

    [FieldOffset(0x1394)]
    public byte Unk_1394;
}
