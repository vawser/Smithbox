using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::MenuMan</summary>
[GameClass("NS_FRPG::MenuMan", Vtable = 0xDCEF40, Size = 0x1028)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1028)]
public unsafe struct MenuMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public float Unk_4;

    [FieldOffset(0x8)]
    public float Unk_8;

    [FieldOffset(0xC)]
    public uint DbgMenuLabelNodeAddress;
    public readonly DbgMenuLabelNode* DbgMenuLabelNode => (DbgMenuLabelNode*)DbgMenuLabelNodeAddress;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14Address;
    public readonly MenuMan* Unk_14 => (MenuMan*)Unk_14Address;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public float Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    [FieldOffset(0x60)]
    public uint Unk_60;

    [FieldOffset(0x64)]
    public uint Unk_64;

    [FieldOffset(0x68)]
    public float Unk_68;

    [FieldOffset(0x6C)]
    public uint Unk_6C;

    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x84)]
    public uint Unk_84;

    [FieldOffset(0x88)]
    public uint Unk_88;

    [FieldOffset(0x8C)]
    public uint Unk_8C;

    [FieldOffset(0x90)]
    public uint Unk_90;

    [FieldOffset(0x94)]
    public uint Unk_94;

    [FieldOffset(0x98)]
    public uint Unk_98;

    [FieldOffset(0x9C)]
    public uint Unk_9C;

    [FieldOffset(0xA0)]
    public uint Unk_A0;

    [FieldOffset(0xA8)]
    public uint Unk_A8;

    [FieldOffset(0xAC)]
    public uint Unk_AC;

    [FieldOffset(0xB0)]
    public uint Unk_B0;

    [FieldOffset(0xB8)]
    public uint Unk_B8;

    [FieldOffset(0xBC)]
    public uint Unk_BC;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    [FieldOffset(0xC4)]
    public uint Unk_C4;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xE8)]
    public uint Unk_E8;

    [FieldOffset(0xEC)]
    public uint Unk_EC;

    [FieldOffset(0xF0)]
    public uint Unk_F0;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0xF8)]
    public int Unk_F8;

    [FieldOffset(0xFC)]
    public uint Unk_FC;

    [FieldOffset(0x100)]
    public uint Unk_100;

    [FieldOffset(0x104)]
    public uint Unk_104;

    [FieldOffset(0x108)]
    public uint Unk_108;

    [FieldOffset(0x10C)]
    public uint Unk_10C;

    [FieldOffset(0x114)]
    public uint Unk_114;

    [FieldOffset(0x118)]
    public uint Unk_118;

    [FieldOffset(0x11C)]
    public uint Unk_11C;

    [FieldOffset(0x120)]
    public uint Unk_120;

    [FieldOffset(0x124)]
    public uint Unk_124;

    [FieldOffset(0x128)]
    public uint Unk_128;

    [FieldOffset(0x12C)]
    public uint Unk_12C;

    [FieldOffset(0x130)]
    public uint Unk_130;

    [FieldOffset(0x134)]
    public uint Unk_134;

    [FieldOffset(0x138)]
    public uint Unk_138;

    [FieldOffset(0x13C)]
    public uint Unk_13C;

    [FieldOffset(0x144)]
    public uint Unk_144;

    [FieldOffset(0x148)]
    public uint Unk_148;

    [FieldOffset(0x154)]
    public uint Unk_154;

    [FieldOffset(0x158)]
    public uint Unk_158;

    [FieldOffset(0x160)]
    public uint Unk_160;

    [FieldOffset(0x168)]
    public uint Unk_168;

    [FieldOffset(0x16C)]
    public uint Unk_16CAddress;
    public readonly MenuMan* Unk_16C => (MenuMan*)Unk_16CAddress;

    [FieldOffset(0x170)]
    public uint Unk_170;

    [FieldOffset(0x174)]
    public uint Unk_174;

    [FieldOffset(0x180)]
    public uint Unk_180;

    [FieldOffset(0x188)]
    public uint Unk_188;

    [FieldOffset(0x18C)]
    public uint Unk_18C;

    [FieldOffset(0x198)]
    public uint Unk_198;

    [FieldOffset(0x1A4)]
    public uint Unk_1A4;

    [FieldOffset(0x1A8)]
    public uint Unk_1A8;

    [FieldOffset(0x1D0)]
    public uint Unk_1D0;

    [FieldOffset(0x1D4)]
    public uint Unk_1D4;

    [FieldOffset(0x1DC)]
    public uint Unk_1DC;

    [FieldOffset(0x1E4)]
    public uint Unk_1E4;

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
    public uint Unk_20CAddress;
    public readonly MenuMan* Unk_20C => (MenuMan*)Unk_20CAddress;

    [FieldOffset(0x210)]
    public uint Unk_210;

    [FieldOffset(0x21C)]
    public uint Unk_21C;

    [FieldOffset(0x228)]
    public uint Unk_228;

    [FieldOffset(0x238)]
    public uint Unk_238;

    [FieldOffset(0x23C)]
    public uint Unk_23C;

    [FieldOffset(0x240)]
    public uint Unk_240;

    [FieldOffset(0x248)]
    public uint Unk_248;

    [FieldOffset(0x258)]
    public uint Unk_258;

    [FieldOffset(0x25C)]
    public uint Unk_25CAddress;
    public readonly MenuMan* Unk_25C => (MenuMan*)Unk_25CAddress;

    [FieldOffset(0x260)]
    public uint Unk_260Address;
    public readonly MenuMan* Unk_260 => (MenuMan*)Unk_260Address;

    [FieldOffset(0x268)]
    public uint Unk_268;

    [FieldOffset(0x274)]
    public uint Unk_274;

    [FieldOffset(0x280)]
    public uint Unk_280;

    [FieldOffset(0x284)]
    public uint Unk_284;

    [FieldOffset(0x29C)]
    public uint Unk_29CAddress;
    public readonly MenuMan* Unk_29C => (MenuMan*)Unk_29CAddress;

    [FieldOffset(0x2A4)]
    public uint Unk_2A4;

    [FieldOffset(0x2A8)]
    public uint Unk_2A8;

    [FieldOffset(0x2AC)]
    public uint Unk_2AC;

    [FieldOffset(0x2B0)]
    public uint Unk_2B0;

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

    [FieldOffset(0x2C8)]
    public uint Unk_2C8;

    [FieldOffset(0x2CC)]
    public uint Unk_2CC;

    [FieldOffset(0x2D0)]
    public uint Unk_2D0;

    [FieldOffset(0x2D4)]
    public uint Unk_2D4;

    [FieldOffset(0x2D8)]
    public uint Unk_2D8;

    [FieldOffset(0x2DC)]
    public uint Unk_2DC;

    [FieldOffset(0x2E0)]
    public uint Unk_2E0;

    [FieldOffset(0x33C)]
    public uint Unk_33C;

    [FieldOffset(0x340)]
    public uint Unk_340;

    [FieldOffset(0x344)]
    public uint Unk_344;

    [FieldOffset(0x354)]
    public uint Unk_354;

    [FieldOffset(0x358)]
    public uint Unk_358;

    [FieldOffset(0x35C)]
    public uint Unk_35C;

    [FieldOffset(0x364)]
    public uint Unk_364Address;
    public readonly MenuMan* Unk_364 => (MenuMan*)Unk_364Address;

    [FieldOffset(0x36C)]
    public uint Unk_36C;

    [FieldOffset(0x370)]
    public uint Unk_370;

    [FieldOffset(0x378)]
    public uint Unk_378;

    [FieldOffset(0x380)]
    public uint Unk_380;

    [FieldOffset(0x384)]
    public uint Unk_384;

    [FieldOffset(0x388)]
    public uint Unk_388;

    [FieldOffset(0x390)]
    public uint Unk_390;

    [FieldOffset(0x394)]
    public uint Unk_394;

    [FieldOffset(0x398)]
    public uint Unk_398;

    [FieldOffset(0x39C)]
    public uint Unk_39C;

    [FieldOffset(0x3A0)]
    public uint Unk_3A0;

    [FieldOffset(0x3A4)]
    public uint Unk_3A4;

    [FieldOffset(0x3A8)]
    public uint Unk_3A8;

    [FieldOffset(0x3AC)]
    public uint Unk_3AC;

    [FieldOffset(0x40C)]
    public uint Unk_40C;

    [FieldOffset(0x430)]
    public uint Unk_430;

    [FieldOffset(0x434)]
    public uint Unk_434;

    [FieldOffset(0x438)]
    public uint Unk_438;

    [FieldOffset(0x43C)]
    public uint Unk_43C;

    [FieldOffset(0x440)]
    public uint Unk_440;

    [FieldOffset(0x444)]
    public uint Unk_444Address;
    public readonly MenuMan* Unk_444 => (MenuMan*)Unk_444Address;

    [FieldOffset(0x448)]
    public uint Unk_448;

    [FieldOffset(0x44C)]
    public uint Unk_44C;

    [FieldOffset(0x450)]
    public uint Unk_450;

    [FieldOffset(0x454)]
    public uint Unk_454;

    [FieldOffset(0x7EC)]
    public uint Unk_7ECAddress;
    public readonly MenuMan* Unk_7EC => (MenuMan*)Unk_7ECAddress;

    [FieldOffset(0x7F0)]
    public uint Unk_7F0Address;
    public readonly MenuMan* Unk_7F0 => (MenuMan*)Unk_7F0Address;

    [FieldOffset(0x7F4)]
    public uint Unk_7F4;

    [FieldOffset(0x7F8)]
    public byte Unk_7F8;

    [FieldOffset(0x808)]
    public uint Unk_808;

    [FieldOffset(0x80C)]
    public uint Unk_80C;

    [FieldOffset(0x810)]
    public byte Unk_810;

    [FieldOffset(0x814)]
    public uint Unk_814Address;
    public readonly MenuMan* Unk_814 => (MenuMan*)Unk_814Address;

    [FieldOffset(0x824)]
    public float Unk_824;

    [FieldOffset(0x828)]
    public uint Unk_828;

    [FieldOffset(0x82C)]
    public uint Unk_82C;

    [FieldOffset(0x830)]
    public uint Unk_830;

    [FieldOffset(0x834)]
    public uint Unk_834;

    [FieldOffset(0x84C)]
    public short Unk_84C;

    [FieldOffset(0x84E)]
    public short Unk_84E;

    [FieldOffset(0x850)]
    public uint Unk_850;

    [FieldOffset(0x854)]
    public uint Unk_854;

    [FieldOffset(0x858)]
    public uint Unk_858;

    [FieldOffset(0x85C)]
    public byte Unk_85C;

    [FieldOffset(0x868)]
    public uint Unk_868;

    [FieldOffset(0x86C)]
    public ushort Unk_86C;

    [FieldOffset(0x86E)]
    public ushort Unk_86E;

    [FieldOffset(0x870)]
    public ushort Unk_870;

    [FieldOffset(0x872)]
    public ushort Unk_872;

    [FieldOffset(0x874)]
    public ushort Unk_874;

    [FieldOffset(0x876)]
    public ushort Unk_876;

    [FieldOffset(0x89A)]
    public byte Unk_89A;

    [FieldOffset(0x89B)]
    public byte Unk_89B;

    [FieldOffset(0x89C)]
    public byte Unk_89C;

    [FieldOffset(0x8A0)]
    public ushort Unk_8A0;

    [FieldOffset(0x8A4)]
    public uint Unk_8A4;

    [FieldOffset(0x9D4)]
    public uint Unk_9D4;

    [FieldOffset(0x9D8)]
    public float Unk_9D8;

    [FieldOffset(0x9DC)]
    public uint Unk_9DC;

    [FieldOffset(0x9E4)]
    public uint Unk_9E4;

    [FieldOffset(0x9E8)]
    public uint Unk_9E8;

    [FieldOffset(0x9F0)]
    public uint Unk_9F0;

    [FieldOffset(0x9F8)]
    public uint Unk_9F8;

    [FieldOffset(0x9FC)]
    public uint Unk_9FC;

    [FieldOffset(0xA00)]
    public uint Unk_A00;

    [FieldOffset(0xA04)]
    public uint Unk_A04;

    [FieldOffset(0xA08)]
    public float Unk_A08;

    [FieldOffset(0xA0C)]
    public uint Unk_A0C;

    [FieldOffset(0xA10)]
    public uint Unk_A10;

    [FieldOffset(0xA14)]
    public uint Unk_A14;

    [FieldOffset(0xA18)]
    public byte Unk_A18;

    [FieldOffset(0xAF8)]
    public uint Unk_AF8;

    [FieldOffset(0xB00)]
    public uint Unk_B00;

    [FieldOffset(0xB04)]
    public uint Unk_B04;

    [FieldOffset(0xB1C)]
    public byte Unk_B1C;

    [FieldOffset(0xD28)]
    public uint Unk_D28;

    [FieldOffset(0xD2C)]
    public uint Unk_D2C;

    [FieldOffset(0xD30)]
    public byte Unk_D30;

    [FieldOffset(0xE54)]
    public uint Unk_E54;

    [FieldOffset(0xE60)]
    public uint Unk_E60;

    [FieldOffset(0xEA4)]
    public uint Unk_EA4;

    [FieldOffset(0xEA8)]
    public uint Unk_EA8;

    [FieldOffset(0xEAC)]
    public float Unk_EAC;

    [FieldOffset(0xEB0)]
    public float Unk_EB0;

    [FieldOffset(0xEB4)]
    public uint Unk_EB4;

    [FieldOffset(0xEB8)]
    public uint Unk_EB8;

    [FieldOffset(0xEBC)]
    public uint Unk_EBC;

    [FieldOffset(0xEDC)]
    public uint Unk_EDC;

    [FieldOffset(0xEE0)]
    public uint Unk_EE0;

    [FieldOffset(0xF60)]
    public uint Unk_F60;

    [FieldOffset(0xF64)]
    public uint Unk_F64;

    [FieldOffset(0xF88)]
    public uint Unk_F88;

    [FieldOffset(0xF90)]
    public uint Unk_F90;

    [FieldOffset(0xF94)]
    public uint Unk_F94;

    [FieldOffset(0xF98)]
    public uint Unk_F98;

    [FieldOffset(0xF9C)]
    public uint Unk_F9C;

    [FieldOffset(0xFA0)]
    public uint Unk_FA0;

    [FieldOffset(0xFD0)]
    public uint Unk_FD0;

    [FieldOffset(0xFD4)]
    public uint Unk_FD4;

    [FieldOffset(0xFD8)]
    public uint Unk_FD8;

    [FieldOffset(0xFDC)]
    public byte Unk_FDC;

    [FieldOffset(0xFE0)]
    public uint Unk_FE0;

    [FieldOffset(0xFE4)]
    public uint Unk_FE4;

    [FieldOffset(0xFE8)]
    public uint Unk_FE8;

    [FieldOffset(0xFEC)]
    public byte Unk_FEC;

    [FieldOffset(0xFF4)]
    public float Unk_FF4;

    [FieldOffset(0xFF8)]
    public byte Unk_FF8;

    [FieldOffset(0xFFC)]
    public uint Unk_FFC;

    [FieldOffset(0x1000)]
    public uint Unk_1000Address;
    public readonly MenuMan_1000* Unk_1000 => (MenuMan_1000*)Unk_1000Address;

    [FieldOffset(0x1004)]
    public uint Unk_1004Address;
    public readonly MenuMan* Unk_1004 => (MenuMan*)Unk_1004Address;

    [FieldOffset(0x1008)]
    public byte Unk_1008;

    [FieldOffset(0x1009)]
    public byte Unk_1009;

    [FieldOffset(0x100C)]
    public uint Unk_100C;

    [FieldOffset(0x1010)]
    public uint Unk_1010;

    [FieldOffset(0x1014)]
    public byte Unk_1014;

    [FieldOffset(0x1018)]
    public uint Unk_1018;

    [FieldOffset(0x101C)]
    public uint Unk_101C;

    [FieldOffset(0x1020)]
    public uint Unk_1020;

    [FieldOffset(0x1024)]
    public ushort Unk_1024;
}
