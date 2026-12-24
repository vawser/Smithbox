using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::GameDataMan</summary>
[GameClass("NS_FRPG::GameDataMan", Vtable = 0xDD48CC, Size = 0x9C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9C)]
public unsafe struct GameDataMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint TrophyEquipDataAddress;
    public readonly TrophyEquipData* TrophyEquipData => (TrophyEquipData*)TrophyEquipDataAddress;

    [FieldOffset(0x8)]
    [Source("constructor")]
    public uint PlayerGameDataAddress;
    public readonly PlayerGameData* PlayerGameData => (PlayerGameData*)PlayerGameDataAddress;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x25)]
    public byte Unk_25;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2CAddress;
    public readonly GameDataMan_2C* Unk_2C => (GameDataMan_2C*)Unk_2CAddress;

    [FieldOffset(0x30)]
    public uint ProfileSummaryAddress;
    public readonly ProfileSummary* ProfileSummary => (ProfileSummary*)ProfileSummaryAddress;

    [FieldOffset(0x34)]
    public uint PcOptionDataAddress;
    public readonly PcOptionData* PcOptionData => (PcOptionData*)PcOptionDataAddress;

    [FieldOffset(0x38)]
    public uint QwcDataAddress;
    public readonly QwcData* QwcData => (QwcData*)QwcDataAddress;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public byte Unk_44;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    [FieldOffset(0x60)]
    public float Unk_60;

    [FieldOffset(0x64)]
    public byte Unk_64;

    [FieldOffset(0x65)]
    public byte Unk_65;

    [FieldOffset(0x68)]
    public uint Unk_68Address;
    public readonly GameDataMan* Unk_68 => (GameDataMan*)Unk_68Address;

    [FieldOffset(0x6C)]
    public uint Unk_6C;

    [FieldOffset(0x70)]
    public float Unk_70;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x78)]
    public uint Unk_78Address;
    public readonly GameDataMan* Unk_78 => (GameDataMan*)Unk_78Address;

    [FieldOffset(0x7C)]
    public byte Unk_7C;

    [FieldOffset(0x94)]
    public uint Unk_94;
}
