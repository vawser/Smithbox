using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSMenuMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSMenuMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x74F)]
public unsafe struct CSMenuMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x11)]
    public byte Unk_11;

    [FieldOffset(0x12)]
    public byte Unk_12;

    [FieldOffset(0x14)]
    public byte Unk_14;

    [FieldOffset(0x18)]
    public CSMenuMan_18* Unk_18;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xB8)]
    public uint Unk_B8;

    [FieldOffset(0xBC)]
    public uint Unk_BC;

    [FieldOffset(0xC8)]
    public uint Unk_C8;

    [FieldOffset(0xD0)]
    public uint Unk_D0;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE4)]
    public uint Unk_E4;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0xF8)]
    public uint Unk_F8;

    [FieldOffset(0xFC)]
    public uint Unk_FC;

    [FieldOffset(0x108)]
    public uint Unk_108;

    [FieldOffset(0x10C)]
    public uint Unk_10C;

    [FieldOffset(0x114)]
    public uint Unk_114;

    [FieldOffset(0x11C)]
    public uint Unk_11C;

    [FieldOffset(0x12C)]
    public uint Unk_12C;

    [FieldOffset(0x130)]
    public uint Unk_130;

    [FieldOffset(0x134)]
    public uint Unk_134;

    [FieldOffset(0x13C)]
    public uint Unk_13C;

    [FieldOffset(0x140)]
    public uint Unk_140;

    [FieldOffset(0x144)]
    public uint Unk_144;

    [FieldOffset(0x158)]
    public uint Unk_158;

    [FieldOffset(0x17C)]
    public uint Unk_17C;

    [FieldOffset(0x188)]
    public uint Unk_188;

    [FieldOffset(0x194)]
    public uint Unk_194;

    [FieldOffset(0x19C)]
    public uint Unk_19C;

    [FieldOffset(0x1AC)]
    public uint Unk_1AC;

    [FieldOffset(0x1B4)]
    public uint Unk_1B4;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x204)]
    public uint Unk_204;

    [FieldOffset(0x2CC)]
    public uint Unk_2CC;

    [FieldOffset(0x34C)]
    public uint Unk_34C;

    [FieldOffset(0x358)]
    public uint Unk_358;

    [FieldOffset(0x35C)]
    public uint Unk_35C;

    [FieldOffset(0x364)]
    public uint Unk_364;

    [FieldOffset(0x368)]
    public uint Unk_368;

    [FieldOffset(0x36C)]
    public uint Unk_36C;

    [FieldOffset(0x374)]
    public uint Unk_374;

    [FieldOffset(0x3E8)]
    public uint Unk_3E8;

    [FieldOffset(0x3EC)]
    public uint Unk_3EC;

    [FieldOffset(0x3F0)]
    public uint Unk_3F0;

    [FieldOffset(0x478)]
    public uint Unk_478;

    [FieldOffset(0x510)]
    public ulong Unk_510;

    [FieldOffset(0x518)]
    public ulong Unk_518;

    [FieldOffset(0x590)]
    public byte Unk_590;

    [FieldOffset(0x6C8)]
    public ulong Unk_6C8;

    [FieldOffset(0x6D0)]
    public byte Unk_6D0;

    [FieldOffset(0x6D8)]
    public CSMenuMan_6D8* Unk_6D8;

    [FieldOffset(0x6E0)]
    public ulong Unk_6E0;

    [FieldOffset(0x6E8)]
    public byte Unk_6E8;

    [FieldOffset(0x6F0)]
    public ulong Unk_6F0;

    [FieldOffset(0x6F8)]
    public ulong Unk_6F8;

    [FieldOffset(0x700)]
    public CSMenuMan_700* Unk_700;

    [FieldOffset(0x708)]
    public CSMenuMan_708* Unk_708;

    [FieldOffset(0x710)]
    public uint Unk_710;

    [FieldOffset(0x714)]
    public byte Unk_714;

    [FieldOffset(0x740)]
    public ulong Unk_740;

    [FieldOffset(0x748)]
    public byte Unk_748;

    [FieldOffset(0x74B)]
    public byte Unk_74B;

    [FieldOffset(0x74D)]
    public byte Unk_74D;

    [FieldOffset(0x74E)]
    public byte Unk_74E;
}
