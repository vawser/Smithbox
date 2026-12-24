using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::GameDataMan</summary>
[GameClass("NS_SPRJ::GameDataMan", Vtable = 0x27C3158, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct GameDataMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public TrophyEquipData* TrophyEquipData;

    [FieldOffset(0x10)]
    [Source("every read of the player's own data goes through it")]
    public PlayerGameData* PlayerGameData;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public byte Unk_38;

    [FieldOffset(0x40)]
    public nint Unk_40;

    [FieldOffset(0x50)]
    public nint Unk_50;

    [FieldOffset(0x58)]
    public GameDataMan_58* Unk_58;

    [FieldOffset(0x60)]
    public CSMenuSystemSaveLoad* MenuSystemSaveLoad;

    /// <summary>Points to a NS_SPRJ::ProfileSummary</summary>
    [FieldOffset(0x68)]
    public nint ProfileSummary;

    [FieldOffset(0x70)]
    public PcOptionData* PcOptionData;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x7C)]
    public uint Unk_7C;

    [FieldOffset(0x80)]
    public byte Unk_80;

    [FieldOffset(0x81)]
    public byte Unk_81;

    [FieldOffset(0x82)]
    public byte Unk_82;

    [FieldOffset(0x88)]
    public uint Unk_88;

    [FieldOffset(0x8C)]
    public uint Unk_8C;

    [FieldOffset(0x98)]
    public uint Unk_98;

    [FieldOffset(0xA0)]
    public byte Unk_A0;

    [FieldOffset(0xA1)]
    public byte Unk_A1;

    [FieldOffset(0xA4)]
    public uint Unk_A4;

    [FieldOffset(0xA8)]
    public uint Unk_A8;

    [FieldOffset(0xAC)]
    public float Unk_AC;

    [FieldOffset(0xB0)]
    public FD4Time FD4Time;

    [FieldOffset(0xC0)]
    public byte Unk_C0;

    [FieldOffset(0xC4)]
    public uint Unk_C4;

    [FieldOffset(0xC8)]
    public uint Unk_C8;

    [FieldOffset(0xCC)]
    public uint Unk_CC;

    [FieldOffset(0xE8)]
    public uint Unk_E8;

    [FieldOffset(0xEC)]
    public uint Unk_EC;

    [FieldOffset(0xF0)]
    public byte Unk_F0;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0xF8)]
    public byte Unk_F8;

    [FieldOffset(0xF9)]
    public byte Unk_F9;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x129)]
    public byte Unk_129;
}
