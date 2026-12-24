using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::GameDataMan</summary>
[GameClass("NS_FRPG::GameDataMan", Vtable = 0x13DBF70, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct GameDataMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public GameDataMan_8* Unk_8;

    [FieldOffset(0x10)]
    [Source("every read of the player's own data goes through it")]
    public PlayerGameData* PlayerGameData;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public nint Unk_40;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public byte Unk_4C;

    [FieldOffset(0x50)]
    public nint Unk_50;

    [FieldOffset(0x58)]
    public GameDataMan_58* Unk_58;

    [FieldOffset(0x60)]
    public ProfileSummary* ProfileSummary;

    [FieldOffset(0x68)]
    public PcOptionData* PcOptionData;

    [FieldOffset(0x70)]
    public QwcData* QwcData;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x7C)]
    public uint Unk_7C;

    [FieldOffset(0x80)]
    public byte Unk_80;

    [FieldOffset(0x88)]
    public uint Unk_88;

    [FieldOffset(0x8C)]
    public uint Unk_8C;

    [FieldOffset(0x94)]
    public uint Unk_94;

    [FieldOffset(0x98)]
    public uint Unk_98;

    [FieldOffset(0x9C)]
    public uint Unk_9C;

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
    public uint Unk_B0;

    [FieldOffset(0xB4)]
    public uint Unk_B4;

    [FieldOffset(0xB8)]
    public byte Unk_B8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;
}
