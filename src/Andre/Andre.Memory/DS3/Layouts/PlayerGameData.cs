using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::PlayerGameData</summary>
[GameClass("NS_SPRJ::PlayerGameData", Vtable = 0x27C5918, Size = 0x950)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x950)]
public unsafe struct PlayerGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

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

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x44)]
    [Source("base stat, read when the effective stats are computed")]
    public int Vigor;

    [FieldOffset(0x48)]
    [Source("base stat, read when the effective stats are computed")]
    public int Attunement;

    [FieldOffset(0x4C)]
    [Source("base stat, read when the effective stats are computed")]
    public int Endurance;

    [FieldOffset(0x50)]
    [Source("base stat, read when the effective stats are computed")]
    public int Strength;

    [FieldOffset(0x54)]
    [Source("base stat, read when the effective stats are computed")]
    public int Dexterity;

    [FieldOffset(0x58)]
    [Source("base stat, read when the effective stats are computed")]
    public int Intelligence;

    [FieldOffset(0x5C)]
    [Source("base stat, read when the effective stats are computed")]
    public int Faith;

    [FieldOffset(0x60)]
    [Source("base stat, read when the effective stats are computed")]
    public int Luck;

    [FieldOffset(0x64)]
    public uint Unk_64;

    [FieldOffset(0x68)]
    [Source("state machine player stat getter")]
    public int Humanity;

    [FieldOffset(0x6C)]
    [Source("base stat, read when the effective stats are computed")]
    public int Vitality;

    [FieldOffset(0x70)]
    [Source("state machine player stat getter")]
    public int Level;

    [FieldOffset(0x74)]
    [Source("state machine player stat getter")]
    public int Souls;

    [FieldOffset(0x78)]
    [Source("state machine player stat getter")]
    public int TotalSouls;

    [FieldOffset(0xAA)]
    [Source("state machine player stat getter")]
    public byte Gender;

    [FieldOffset(0xAB)]
    public byte Unk_AB;

    [FieldOffset(0xAC)]
    public ushort Unk_AC;

    [FieldOffset(0xAE)]
    public byte Unk_AE;

    [FieldOffset(0xAF)]
    public byte Unk_AF;

    [FieldOffset(0xB0)]
    public byte Unk_B0;

    [FieldOffset(0xB1)]
    public byte Unk_B1;

    [FieldOffset(0xB2)]
    public byte Unk_B2;

    [FieldOffset(0xB3)]
    public byte Unk_B3;

    [FieldOffset(0xB4)]
    public uint Unk_B4;

    [FieldOffset(0xB8)]
    public uint Unk_B8;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    [FieldOffset(0xC4)]
    public uint Unk_C4;

    [FieldOffset(0xC8)]
    public uint Unk_C8;

    [FieldOffset(0xCC)]
    public byte Unk_CC;

    [FieldOffset(0xCD)]
    public byte Unk_CD;

    [FieldOffset(0xCE)]
    public byte Unk_CE;

    [FieldOffset(0xCF)]
    public byte Unk_CF;

    [FieldOffset(0xD0)]
    public byte Unk_D0;

    [FieldOffset(0xD1)]
    public byte Unk_D1;

    [FieldOffset(0xD2)]
    public byte Unk_D2;

    [FieldOffset(0xD3)]
    public byte Unk_D3;

    [FieldOffset(0xD4)]
    public uint Unk_D4;

    [FieldOffset(0xD8)]
    public float Unk_D8;

    [FieldOffset(0xF4)]
    public byte Unk_F4;

    [FieldOffset(0xF7)]
    [Source("state machine player stat getter")]
    public byte Covenant;

    [FieldOffset(0xFB)]
    public byte Unk_FB;

    [FieldOffset(0xFC)]
    public byte Unk_FC;

    [FieldOffset(0xFE)]
    [Source("state machine player stat getter")]
    public short Hollowing;

    [FieldOffset(0x100)]
    public byte Unk_100;

    [FieldOffset(0x102)]
    public byte Unk_102;

    [FieldOffset(0x103)]
    public byte Unk_103;

    [FieldOffset(0x109)]
    public byte Unk_109;

    [FieldOffset(0x10C)]
    public byte Unk_10C;

    [FieldOffset(0x10E)]
    public byte Unk_10E;

    [FieldOffset(0x10F)]
    [Source("state machine player stat getter")]
    public byte YoelLevels;

    [FieldOffset(0x110)]
    public uint Unk_110;

    [FieldOffset(0x114)]
    public byte Unk_114;

    [FieldOffset(0x115)]
    public byte Unk_115;

    [FieldOffset(0x118)]
    public float Unk_118;

    [FieldOffset(0x11C)]
    public ulong Unk_11C;

    [FieldOffset(0x124)]
    public uint Unk_124;

    [FieldOffset(0x128)]
    public uint Unk_128;

    [FieldOffset(0x130)]
    public byte Unk_130;

    [FieldOffset(0x131)]
    public byte Unk_131;

    [FieldOffset(0x132)]
    public byte Unk_132;

    [FieldOffset(0x133)]
    public byte Unk_133;

    [FieldOffset(0x134)]
    public byte Unk_134;

    [FieldOffset(0x135)]
    public byte Unk_135;

    [FieldOffset(0x200)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveVigor;

    [FieldOffset(0x204)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveAttunement;

    [FieldOffset(0x208)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveEndurance;

    [FieldOffset(0x20C)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveVitality;

    [FieldOffset(0x210)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveStrength;

    [FieldOffset(0x214)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveDexterity;

    [FieldOffset(0x218)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveIntelligence;

    [FieldOffset(0x21C)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveFaith;

    [FieldOffset(0x220)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveLuck;

    [FieldOffset(0x228)]
    public EquipGameData EquipGameData;

    [FieldOffset(0x538)]
    public uint Unk_538;

    [FieldOffset(0x54C)]
    public uint Unk_54C;

    /// <summary>vtable of an embedded NS_SPRJ::FaceData, whose own fields aren't traced</summary>
    [FieldOffset(0x698)]
    public nint FaceData;

    [FieldOffset(0x6AC)]
    public Vector4 Unk_6AC;

    [FieldOffset(0x6BC)]
    public Vector4 Unk_6BC;

    [FieldOffset(0x6CC)]
    public Vector4 Unk_6CC;

    [FieldOffset(0x6DC)]
    public Vector4 Unk_6DC;

    [FieldOffset(0x6EC)]
    public Vector4 Unk_6EC;

    [FieldOffset(0x6FC)]
    public Vector4 Unk_6FC;

    [FieldOffset(0x70C)]
    public Vector4 Unk_70C;

    [FieldOffset(0x71C)]
    public Vector4 Unk_71C;

    [FieldOffset(0x72C)]
    public Vector4 Unk_72C;

    [FieldOffset(0x73C)]
    public Vector4 Unk_73C;

    [FieldOffset(0x74C)]
    public Vector4 Unk_74C;

    [FieldOffset(0x75C)]
    public Vector4 Unk_75C;

    [FieldOffset(0x76C)]
    public Vector4 Unk_76C;

    [FieldOffset(0x77C)]
    public Vector4 Unk_77C;

    [FieldOffset(0x78C)]
    public Vector4 Unk_78C;

    [FieldOffset(0x79C)]
    public uint Unk_79C;

    [FieldOffset(0x7B0)]
    public EquipInventoryData* EquipInventoryData;

    [FieldOffset(0x7B8)]
    public GestureGameData* GestureGameData;

    [FieldOffset(0x7C0)]
    public ulong Unk_7C0;

    [FieldOffset(0x7C8)]
    public byte Unk_7C8;

    [FieldOffset(0x7D0)]
    public ulong Unk_7D0;

    [FieldOffset(0x7D8)]
    public ulong Unk_7D8;

    [FieldOffset(0x7FC)]
    public float Unk_7FC;

    [FieldOffset(0x800)]
    public byte Unk_800;

    [FieldOffset(0x804)]
    public float Unk_804;

    [FieldOffset(0x808)]
    public byte Unk_808;

    [FieldOffset(0x80C)]
    public uint Unk_80C;

    [FieldOffset(0x810)]
    public ulong Unk_810;

    [FieldOffset(0x818)]
    public ulong Unk_818;

    [FieldOffset(0x820)]
    public ulong Unk_820;

    [FieldOffset(0x828)]
    public ulong Unk_828;

    [FieldOffset(0x854)]
    public float Unk_854;

    [FieldOffset(0x858)]
    public float Unk_858;

    [FieldOffset(0x89C)]
    public uint Unk_89C;

    [FieldOffset(0x8A0)]
    public uint Unk_8A0;

    [FieldOffset(0x8A4)]
    public uint Unk_8A4;

    [FieldOffset(0x8A8)]
    public uint Unk_8A8;

    [FieldOffset(0x8AC)]
    public uint Unk_8AC;

    [FieldOffset(0x8C0)]
    public float Unk_8C0;

    [FieldOffset(0x8C4)]
    public float Unk_8C4;

    [FieldOffset(0x8C8)]
    public float Unk_8C8;

    [FieldOffset(0x8CC)]
    public float Unk_8CC;

    [FieldOffset(0x8D0)]
    public float Unk_8D0;

    [FieldOffset(0x8D4)]
    public float Unk_8D4;

    [FieldOffset(0x8D8)]
    public float Unk_8D8;

    [FieldOffset(0x8DC)]
    public float Unk_8DC;

    [FieldOffset(0x8E0)]
    public float Unk_8E0;

    [FieldOffset(0x8E4)]
    public float Unk_8E4;

    [FieldOffset(0x8E8)]
    public byte Unk_8E8;

    [FieldOffset(0x8EC)]
    public uint Unk_8EC;

    [FieldOffset(0x8F0)]
    public uint Unk_8F0;

    [FieldOffset(0x8F4)]
    public uint Unk_8F4;

    [FieldOffset(0x8F8)]
    public uint Unk_8F8;

    [FieldOffset(0x8FC)]
    public uint Unk_8FC;

    [FieldOffset(0x904)]
    public uint Unk_904;

    [FieldOffset(0x908)]
    public sbyte Unk_908;

    [FieldOffset(0x909)]
    public sbyte Unk_909;

    [FieldOffset(0x90B)]
    public sbyte Unk_90B;

    [FieldOffset(0x90C)]
    public byte Unk_90C;

    [FieldOffset(0x90D)]
    public byte Unk_90D;

    [FieldOffset(0x90E)]
    public byte Unk_90E;

    [FieldOffset(0x90F)]
    public byte Unk_90F;

    [FieldOffset(0x920)]
    public MenuRefSpecialEffect* MenuRefSpecialEffect;

    [FieldOffset(0x928)]
    public MenuRefSpecialEffect* MenuRefSpecialEffect_928;

    [FieldOffset(0x930)]
    public byte Unk_930;

    [FieldOffset(0x932)]
    public byte Unk_932;

    [FieldOffset(0x934)]
    public float Unk_934;

    [FieldOffset(0x938)]
    public ushort Unk_938;

    [FieldOffset(0x93A)]
    public ushort Unk_93A;

    [FieldOffset(0x93C)]
    public byte Unk_93C;

    [FieldOffset(0x93D)]
    public byte Unk_93D;

    [FieldOffset(0x940)]
    public byte Unk_940;

    [FieldOffset(0x942)]
    public byte Unk_942;

    [FieldOffset(0x945)]
    public byte Unk_945;

    [FieldOffset(0x946)]
    public byte Unk_946;

    [FieldOffset(0x947)]
    public byte Unk_947;

    [FieldOffset(0x948)]
    public byte Unk_948;

    [FieldOffset(0x94A)]
    public ushort Unk_94A;

    [FieldOffset(0x94C)]
    public ushort Unk_94C;

    [FieldOffset(0x94E)]
    public byte Unk_94E;

    [FieldOffset(0x94F)]
    public byte Unk_94F;
}
