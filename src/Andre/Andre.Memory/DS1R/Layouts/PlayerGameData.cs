using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::PlayerGameData</summary>
[GameClass("NS_FRPG::PlayerGameData", Vtable = 0x13DD620, Size = 0x660)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x660)]
public unsafe struct PlayerGameData
{
    [FieldOffset(0x0)]
    public IGameDataElem Base;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x40)]
    [Source("state machine player stat getter")]
    public int Vitality;

    [FieldOffset(0x48)]
    [Source("state machine player stat getter")]
    public int Attunement;

    [FieldOffset(0x50)]
    [Source("state machine player stat getter")]
    public int Endurance;

    [FieldOffset(0x58)]
    [Source("state machine player stat getter")]
    public int Strength;

    [FieldOffset(0x60)]
    [Source("state machine player stat getter")]
    public int Dexterity;

    [FieldOffset(0x68)]
    [Source("state machine player stat getter")]
    public int Intelligence;

    [FieldOffset(0x70)]
    [Source("state machine player stat getter")]
    public int Faith;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x84)]
    [Source("state machine player stat getter, which reports at most 99")]
    public int Humanity;

    [FieldOffset(0x88)]
    public uint Unk_88;

    [FieldOffset(0x90)]
    [Source("inferred: the status menu copies it between the stats and Souls")]
    public int Level;

    [FieldOffset(0x94)]
    [Source("state machine player stat getter")]
    public int Souls;

    [FieldOffset(0x98)]
    [Source("state machine player stat getter")]
    public int TotalSouls;

    [FieldOffset(0xA4)]
    public uint Unk_A4;

    [FieldOffset(0xA8)]
    public ushort Unk_A8;

    [FieldOffset(0xCA)]
    [Source("state machine player stat getter")]
    public byte Gender;

    [FieldOffset(0xCC)]
    public ushort Unk_CC;

    [FieldOffset(0xCE)]
    public byte Unk_CE;

    [FieldOffset(0xCF)]
    public byte Unk_CF;

    [FieldOffset(0xD0)]
    public byte Unk_D0;

    [FieldOffset(0xD4)]
    public uint Unk_D4;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE4)]
    public uint Unk_E4;

    [FieldOffset(0xE8)]
    public uint Unk_E8;

    [FieldOffset(0xEC)]
    public byte Unk_EC;

    [FieldOffset(0xED)]
    public byte Unk_ED;

    [FieldOffset(0xEE)]
    public byte Unk_EE;

    [FieldOffset(0xEF)]
    public byte Unk_EF;

    [FieldOffset(0xF0)]
    public byte Unk_F0;

    [FieldOffset(0xF1)]
    public byte Unk_F1;

    [FieldOffset(0xF2)]
    public byte Unk_F2;

    [FieldOffset(0xF3)]
    public byte Unk_F3;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0xF8)]
    public float Unk_F8;

    [FieldOffset(0x100)]
    public uint Unk_100;

    [FieldOffset(0x104)]
    public uint Unk_104;

    [FieldOffset(0x10C)]
    public uint Unk_10C;

    [FieldOffset(0x110)]
    public byte Unk_110;

    [FieldOffset(0x112)]
    public byte Unk_112;

    [FieldOffset(0x113)]
    [Source("state machine player stat getter")]
    public byte Covenant;

    [FieldOffset(0x114)]
    public byte Unk_114;

    [FieldOffset(0x115)]
    public byte Unk_115;

    [FieldOffset(0x116)]
    public byte Unk_116;

    [FieldOffset(0x117)]
    public byte Unk_117;

    [FieldOffset(0x118)]
    public byte Unk_118;

    [FieldOffset(0x119)]
    public byte Unk_119;

    [FieldOffset(0x11A)]
    public byte Unk_11A;

    [FieldOffset(0x11B)]
    public byte Unk_11B;

    [FieldOffset(0x11C)]
    public uint Unk_11C;

    [FieldOffset(0x120)]
    public uint Unk_120;

    [FieldOffset(0x124)]
    public ulong Unk_124;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x1B8)]
    public uint Unk_1B8;

    [FieldOffset(0x1BC)]
    public byte Unk_1BC;

    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    [FieldOffset(0x280)]
    public EquipGameData EquipGameData;

    [FieldOffset(0x45C)]
    public uint Unk_45C;

    [FieldOffset(0x46C)]
    public uint Unk_46C;

    [FieldOffset(0x494)]
    public uint Unk_494;

    [FieldOffset(0x4A0)]
    public ulong Unk_4A0;

    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    [FieldOffset(0x4B0)]
    public uint Unk_4B0;

    [FieldOffset(0x4C0)]
    public Vector4 Unk_4C0;

    [FieldOffset(0x4D0)]
    public Vector4 Unk_4D0;

    [FieldOffset(0x4E0)]
    public Vector4 Unk_4E0;

    [FieldOffset(0x4F0)]
    public Vector4 Unk_4F0;

    [FieldOffset(0x500)]
    public Vector4 Unk_500;

    [FieldOffset(0x510)]
    public Vector4 Unk_510;

    [FieldOffset(0x520)]
    public Vector4 Unk_520;

    [FieldOffset(0x530)]
    public Vector4 Unk_530;

    [FieldOffset(0x540)]
    public Vector4 Unk_540;

    [FieldOffset(0x550)]
    public ulong Unk_550;

    [FieldOffset(0x560)]
    public RepositoryData* RepositoryData;

    [FieldOffset(0x568)]
    public GestureGameData* GestureGameData;

    [FieldOffset(0x570)]
    public uint Unk_570;

    [FieldOffset(0x574)]
    public uint Unk_574;

    [FieldOffset(0x578)]
    public uint Unk_578;

    [FieldOffset(0x57C)]
    public uint Unk_57C;

    [FieldOffset(0x580)]
    public uint Unk_580;

    [FieldOffset(0x584)]
    public uint Unk_584;

    [FieldOffset(0x58C)]
    public float Unk_58C;

    [FieldOffset(0x590)]
    public float Unk_590;

    [FieldOffset(0x594)]
    public float Unk_594;

    [FieldOffset(0x59C)]
    public uint Unk_59C;

    [FieldOffset(0x5A0)]
    public uint Unk_5A0;

    [FieldOffset(0x5A4)]
    public uint Unk_5A4;

    [FieldOffset(0x5A8)]
    public uint Unk_5A8;

    [FieldOffset(0x5AC)]
    public uint Unk_5AC;

    [FieldOffset(0x5B0)]
    public uint Unk_5B0;

    [FieldOffset(0x5B4)]
    public uint Unk_5B4;

    [FieldOffset(0x5B8)]
    public uint Unk_5B8;

    [FieldOffset(0x5BC)]
    public uint Unk_5BC;

    [FieldOffset(0x5C0)]
    public Vector4 Unk_5C0;

    [FieldOffset(0x5D0)]
    public Vector4 Unk_5D0;

    [FieldOffset(0x5E0)]
    public byte Unk_5E0;

    [FieldOffset(0x5E4)]
    public uint Unk_5E4;

    [FieldOffset(0x5E8)]
    public uint Unk_5E8;

    [FieldOffset(0x5EC)]
    public uint Unk_5EC;

    [FieldOffset(0x5F0)]
    public uint Unk_5F0;

    [FieldOffset(0x5F4)]
    public uint Unk_5F4;

    [FieldOffset(0x5F8)]
    public uint Unk_5F8;

    [FieldOffset(0x5FC)]
    public uint Unk_5FC;

    [FieldOffset(0x600)]
    public MenuRefSpecialEffect* MenuRefSpecialEffect;

    [FieldOffset(0x608)]
    public MenuRefSpecialEffect* MenuRefSpecialEffect_608;

    [FieldOffset(0x610)]
    public byte Unk_610;

    [FieldOffset(0x618)]
    public ulong Unk_618;

    [FieldOffset(0x620)]
    public ulong Unk_620;

    [FieldOffset(0x628)]
    public ulong Unk_628;
}
