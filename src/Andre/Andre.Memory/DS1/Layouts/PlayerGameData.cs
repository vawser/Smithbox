using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::PlayerGameData</summary>
[GameClass("NS_FRPG::PlayerGameData", Vtable = 0xDD5A58, Size = 0x4C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4C0)]
public unsafe struct PlayerGameData
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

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

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x38)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public int Vitality;

    [FieldOffset(0x40)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public int Attunement;

    [FieldOffset(0x48)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public int Endurance;

    [FieldOffset(0x50)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public int Strength;

    [FieldOffset(0x58)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public int Dexterity;

    [FieldOffset(0x60)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public int Intelligence;

    [FieldOffset(0x68)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public int Faith;

    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x7C)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public int Humanity;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x88)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public int Level;

    [FieldOffset(0x8C)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public int Souls;

    [FieldOffset(0x90)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public int TotalSouls;

    [FieldOffset(0x9C)]
    public uint Unk_9C;

    [FieldOffset(0xA0)]
    public ushort Unk_A0;

    [FieldOffset(0xC2)]
    [Source("inferred from DS1R, where it is traced: same order, 8 bytes earlier, same use")]
    public byte Gender;

    [FieldOffset(0xC4)]
    public ushort Unk_C4;

    [FieldOffset(0xC6)]
    public byte Unk_C6;

    [FieldOffset(0xC7)]
    public byte Unk_C7;

    [FieldOffset(0xC8)]
    public byte Unk_C8;

    [FieldOffset(0xCC)]
    public uint Unk_CC;

    [FieldOffset(0xD0)]
    public uint Unk_D0;

    [FieldOffset(0xD4)]
    public uint Unk_D4;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE4)]
    public byte Unk_E4;

    [FieldOffset(0xE5)]
    public byte Unk_E5;

    [FieldOffset(0xE6)]
    public byte Unk_E6;

    [FieldOffset(0xE7)]
    public byte Unk_E7;

    [FieldOffset(0xE8)]
    public byte Unk_E8;

    [FieldOffset(0xE9)]
    public byte Unk_E9;

    [FieldOffset(0xEA)]
    public byte Unk_EA;

    [FieldOffset(0xEB)]
    public byte Unk_EB;

    [FieldOffset(0xEC)]
    public uint Unk_EC;

    [FieldOffset(0xF0)]
    public float Unk_F0;

    [FieldOffset(0x108)]
    public byte Unk_108;

    [FieldOffset(0x109)]
    public byte Unk_109;

    [FieldOffset(0x10A)]
    public byte Unk_10A;

    [FieldOffset(0x10B)]
    public byte Unk_10B;

    [FieldOffset(0x10C)]
    public byte Unk_10C;

    [FieldOffset(0x10D)]
    public byte Unk_10D;

    [FieldOffset(0x10E)]
    public byte Unk_10E;

    [FieldOffset(0x10F)]
    public byte Unk_10F;

    [FieldOffset(0x110)]
    public byte Unk_110;

    /// <summary>vtable of an embedded NS_FRPG::IGameDataElem, whose own fields aren't traced</summary>
    [FieldOffset(0x1B8)]
    public uint IGameDataElem;

    [FieldOffset(0x1D4)]
    public uint Unk_1D4;

    [FieldOffset(0x1D8)]
    public uint Unk_1D8;

    [FieldOffset(0x1DC)]
    public uint Unk_1DC;

    [FieldOffset(0x1E0)]
    public uint Unk_1E0;

    [FieldOffset(0x1E4)]
    public uint Unk_1E4;

    [FieldOffset(0x1E8)]
    public uint Unk_1E8;

    [FieldOffset(0x1EC)]
    public uint Unk_1EC;

    [FieldOffset(0x1F0)]
    public uint Unk_1F0;

    [FieldOffset(0x1F4)]
    public uint Unk_1F4;

    [FieldOffset(0x1F8)]
    public uint Unk_1F8;

    [FieldOffset(0x1FC)]
    public uint Unk_1FC;

    [FieldOffset(0x200)]
    public uint Unk_200;

    [FieldOffset(0x204)]
    public uint Unk_204;

    [FieldOffset(0x208)]
    public uint Unk_208;

    [FieldOffset(0x20C)]
    public uint Unk_20C;

    [FieldOffset(0x230)]
    public uint Unk_230;

    [FieldOffset(0x234)]
    public uint Unk_234;

    [FieldOffset(0x238)]
    public uint Unk_238;

    [FieldOffset(0x23C)]
    public uint Unk_23C;

    [FieldOffset(0x240)]
    public uint Unk_240;

    [FieldOffset(0x244)]
    public uint Unk_244;

    [FieldOffset(0x248)]
    public uint Unk_248;

    [FieldOffset(0x24C)]
    public uint Unk_24C;

    [FieldOffset(0x250)]
    public uint Unk_250;

    [FieldOffset(0x254)]
    public uint Unk_254;

    [FieldOffset(0x258)]
    public uint Unk_258;

    [FieldOffset(0x25C)]
    public uint Unk_25C;

    [FieldOffset(0x260)]
    public uint Unk_260;

    [FieldOffset(0x264)]
    public uint Unk_264;

    [FieldOffset(0x268)]
    public uint Unk_268;

    [FieldOffset(0x26C)]
    public uint Unk_26C;

    [FieldOffset(0x270)]
    public uint Unk_270;

    [FieldOffset(0x274)]
    public uint Unk_274;

    [FieldOffset(0x278)]
    public uint Unk_278;

    [FieldOffset(0x27C)]
    public uint Unk_27C;

    [FieldOffset(0x280)]
    public uint Unk_280;

    [FieldOffset(0x284)]
    public uint Unk_284;

    [FieldOffset(0x2A4)]
    public uint Unk_2A4;

    [FieldOffset(0x2AC)]
    public float Unk_2AC;

    [FieldOffset(0x2C8)]
    public uint Unk_2C8;

    [FieldOffset(0x2CC)]
    public uint Unk_2CC;

    [FieldOffset(0x2D0)]
    public uint Unk_2D0;

    [FieldOffset(0x2D8)]
    public uint Unk_2D8;

    [FieldOffset(0x2DC)]
    public uint Unk_2DC;

    [FieldOffset(0x2EC)]
    public uint Unk_2EC;

    [FieldOffset(0x2F0)]
    public uint Unk_2F0;

    [FieldOffset(0x2F4)]
    public uint Unk_2F4;

    [FieldOffset(0x30C)]
    public uint Unk_30C;

    [FieldOffset(0x330)]
    public uint Unk_330;

    [FieldOffset(0x334)]
    public uint Unk_334;

    [FieldOffset(0x338)]
    public uint Unk_338;

    [FieldOffset(0x344)]
    public uint Unk_344;

    /// <summary>vtable of an embedded NS_FRPG::IGameDataElem, whose own fields aren't traced</summary>
    [FieldOffset(0x370)]
    public uint IGameDataElem_370;

    [FieldOffset(0x380)]
    public float Unk_380;

    [FieldOffset(0x384)]
    public float Unk_384;

    [FieldOffset(0x388)]
    public float Unk_388;

    [FieldOffset(0x390)]
    public float Unk_390;

    [FieldOffset(0x394)]
    public float Unk_394;

    [FieldOffset(0x398)]
    public float Unk_398;

    [FieldOffset(0x410)]
    public uint FgFgEditInsAddress;
    public readonly FrpgFgFgEditIns* FgFgEditIns => (FrpgFgFgEditIns*)FgFgEditInsAddress;

    [FieldOffset(0x420)]
    public uint Unk_420;

    [FieldOffset(0x424)]
    public uint Unk_424;

    [FieldOffset(0x428)]
    public uint Unk_428;

    [FieldOffset(0x42C)]
    public uint Unk_42C;

    [FieldOffset(0x430)]
    public uint Unk_430;

    [FieldOffset(0x434)]
    public uint Unk_434;

    [FieldOffset(0x438)]
    public uint Unk_438;

    [FieldOffset(0x43C)]
    public uint Unk_43C;

    [FieldOffset(0x444)]
    public float Unk_444;

    [FieldOffset(0x448)]
    public float Unk_448;

    [FieldOffset(0x44C)]
    public float Unk_44C;

    [FieldOffset(0x454)]
    public uint Unk_454;

    [FieldOffset(0x458)]
    public uint Unk_458;

    [FieldOffset(0x45C)]
    public uint Unk_45C;

    [FieldOffset(0x460)]
    public uint Unk_460;

    [FieldOffset(0x464)]
    public uint Unk_464;

    [FieldOffset(0x468)]
    public int Unk_468;

    [FieldOffset(0x46C)]
    public int Unk_46C;

    [FieldOffset(0x470)]
    public int Unk_470;

    [FieldOffset(0x474)]
    public int Unk_474;

    [FieldOffset(0x478)]
    public float Unk_478;

    [FieldOffset(0x47C)]
    public float Unk_47C;

    [FieldOffset(0x480)]
    public float Unk_480;

    [FieldOffset(0x484)]
    public float Unk_484;

    [FieldOffset(0x488)]
    public float Unk_488;

    [FieldOffset(0x48C)]
    public float Unk_48C;

    [FieldOffset(0x490)]
    public float Unk_490;

    [FieldOffset(0x494)]
    public float Unk_494;

    [FieldOffset(0x498)]
    public byte Unk_498;

    [FieldOffset(0x49C)]
    public uint Unk_49C;

    [FieldOffset(0x4A0)]
    public uint Unk_4A0;

    [FieldOffset(0x4A4)]
    public uint Unk_4A4;

    [FieldOffset(0x4A8)]
    public uint Unk_4A8;

    [FieldOffset(0x4AC)]
    public uint Unk_4AC;

    [FieldOffset(0x4B0)]
    public uint Unk_4B0;

    [FieldOffset(0x4B4)]
    public uint Unk_4B4;

    [FieldOffset(0x4B8)]
    public uint Unk_4B8;

    [FieldOffset(0x4BC)]
    public uint GameManAddress;
    public readonly GameMan* GameMan => (GameMan*)GameManAddress;
}
