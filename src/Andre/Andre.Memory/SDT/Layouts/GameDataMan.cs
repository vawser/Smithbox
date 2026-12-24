using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GameDataMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::GameDataMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x162)]
public unsafe struct GameDataMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    [Source("every read of the player's own data goes through it")]
    public PlayerGameData* PlayerGameData;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public uint Unk_40;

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

    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x78)]
    public byte Unk_78;

    [FieldOffset(0x79)]
    public byte Unk_79;

    [FieldOffset(0x7A)]
    public byte Unk_7A;

    [FieldOffset(0x7B)]
    public byte Unk_7B;

    [FieldOffset(0x7C)]
    public uint Unk_7C;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x84)]
    public uint Unk_84;

    [FieldOffset(0x88)]
    public byte Unk_88;

    [FieldOffset(0x89)]
    public byte Unk_89;

    [FieldOffset(0x8C)]
    public uint Unk_8C;

    [FieldOffset(0x90)]
    public uint Unk_90;

    [FieldOffset(0x94)]
    public uint Unk_94;

    [FieldOffset(0x98)]
    public byte Unk_98;

    [FieldOffset(0x99)]
    public byte Unk_99;

    [FieldOffset(0x9C)]
    public uint Unk_9C;

    [FieldOffset(0xA0)]
    public uint Unk_A0;

    [FieldOffset(0xA4)]
    public float Unk_A4;

    [FieldOffset(0xA8)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0xC8)]
    public uint Unk_C8;

    [FieldOffset(0xCC)]
    public byte Unk_CC;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE4)]
    public uint Unk_E4;

    [FieldOffset(0xE8)]
    public byte Unk_E8;

    [FieldOffset(0xF0)]
    public byte Unk_F0;

    [FieldOffset(0xF1)]
    public byte Unk_F1;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x140)]
    public byte Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x150)]
    public float Unk_150;

    [FieldOffset(0x154)]
    public uint Unk_154;

    [FieldOffset(0x158)]
    public uint Unk_158;

    [FieldOffset(0x15C)]
    public uint Unk_15C;

    [FieldOffset(0x160)]
    public byte Unk_160;

    [FieldOffset(0x161)]
    public byte Unk_161;
}
