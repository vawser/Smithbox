using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::GameMan</summary>
[GameClass("NS_FRPG::GameMan", Vtable = 0xD817C8, Size = 0xC40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC40)]
public unsafe struct GameMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x11)]
    public byte Unk_11;

    [FieldOffset(0x14)]
    public uint Unk_14Address;
    public readonly GameMan* Unk_14 => (GameMan*)Unk_14Address;

    [FieldOffset(0x18)]
    public uint Unk_18Address;
    public readonly GameMan* Unk_18 => (GameMan*)Unk_18Address;

    [FieldOffset(0x1C)]
    public uint Unk_1CAddress;
    public readonly GameMan* Unk_1C => (GameMan*)Unk_1CAddress;

    [FieldOffset(0x20)]
    public uint Unk_20Address;
    public readonly GameMan* Unk_20 => (GameMan*)Unk_20Address;

    [FieldOffset(0x24)]
    public uint Unk_24Address;
    public readonly GameMan* Unk_24 => (GameMan*)Unk_24Address;

    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x9C)]
    public uint Unk_9C;

    [FieldOffset(0xA0)]
    public uint Unk_A0;

    [FieldOffset(0xA8)]
    public uint Unk_A8;

    [FieldOffset(0xA2C)]
    public byte Unk_A2C;

    [FieldOffset(0xA50)]
    public uint Unk_A50;

    [FieldOffset(0xA58)]
    public uint Unk_A58;

    [FieldOffset(0xA60)]
    public uint Unk_A60;

    [FieldOffset(0xA68)]
    public uint Unk_A68;

    [FieldOffset(0xA70)]
    public uint Unk_A70;

    [FieldOffset(0xA74)]
    public byte Unk_A74;

    [FieldOffset(0xAA4)]
    public uint Unk_AA4;

    [FieldOffset(0xAB0)]
    public uint Unk_AB0;

    [FieldOffset(0xAB8)]
    public uint Unk_AB8;

    [FieldOffset(0xAC0)]
    public uint Unk_AC0;

    [FieldOffset(0xAC8)]
    public uint Unk_AC8;

    [FieldOffset(0xAD0)]
    public uint Unk_AD0;

    [FieldOffset(0xAE0)]
    public uint Unk_AE0;

    [FieldOffset(0xAE8)]
    public uint Unk_AE8;

    [FieldOffset(0xAF0)]
    public uint Unk_AF0;

    [FieldOffset(0xAF8)]
    public uint Unk_AF8;

    [FieldOffset(0xB00)]
    public byte Unk_B00;

    [FieldOffset(0xB01)]
    public byte Unk_B01;

    [FieldOffset(0xB02)]
    public byte Unk_B02;

    [FieldOffset(0xB04)]
    public uint Unk_B04;

    [FieldOffset(0xB08)]
    public uint Unk_B08;

    [FieldOffset(0xB0C)]
    public byte Unk_B0C;

    [FieldOffset(0xB0D)]
    public byte Unk_B0D;

    [FieldOffset(0xB0E)]
    public byte Unk_B0E;

    [FieldOffset(0xB0F)]
    public byte Unk_B0F;

    [FieldOffset(0xB10)]
    public byte Unk_B10;

    [FieldOffset(0xB11)]
    public byte Unk_B11;

    [FieldOffset(0xB14)]
    public uint Unk_B14;

    [FieldOffset(0xB18)]
    public byte Unk_B18;

    [FieldOffset(0xB1C)]
    public uint Unk_B1C;

    [FieldOffset(0xB20)]
    public uint Unk_B20;

    [FieldOffset(0xB24)]
    public uint Unk_B24;

    [FieldOffset(0xB28)]
    public uint Unk_B28;

    [FieldOffset(0xB2C)]
    public uint Unk_B2C;

    [FieldOffset(0xB40)]
    public byte Unk_B40;

    [FieldOffset(0xB41)]
    public byte Unk_B41;

    [FieldOffset(0xB44)]
    public uint Unk_B44;

    [FieldOffset(0xB48)]
    public uint Unk_B48;

    [FieldOffset(0xB4C)]
    public byte Unk_B4C;

    [FieldOffset(0xB4D)]
    public byte Unk_B4D;

    [FieldOffset(0xB4E)]
    public byte Unk_B4E;

    [FieldOffset(0xB4F)]
    public byte Unk_B4F;

    [FieldOffset(0xB50)]
    public byte Unk_B50;

    [FieldOffset(0xB54)]
    public uint Unk_B54;

    [FieldOffset(0xB58)]
    public byte Unk_B58;

    [FieldOffset(0xB5C)]
    public uint Unk_B5C;

    [FieldOffset(0xB60)]
    public byte Unk_B60;

    [FieldOffset(0xB70)]
    public uint Unk_B70;

    [FieldOffset(0xB78)]
    public uint Unk_B78;

    [FieldOffset(0xB80)]
    public uint Unk_B80;

    [FieldOffset(0xB88)]
    public uint Unk_B88;

    [FieldOffset(0xBA0)]
    public uint Unk_BA0Address;
    public readonly GameMan* Unk_BA0 => (GameMan*)Unk_BA0Address;

    [FieldOffset(0xBA4)]
    public byte Unk_BA4;

    [FieldOffset(0xBA5)]
    public byte Unk_BA5;

    [FieldOffset(0xBB0)]
    public uint Unk_BB0;

    [FieldOffset(0xBB8)]
    public uint Unk_BB8;

    [FieldOffset(0xBC0)]
    public byte Unk_BC0;

    [FieldOffset(0xBC1)]
    public byte Unk_BC1;

    [FieldOffset(0xBC2)]
    public byte Unk_BC2;

    [FieldOffset(0xBC4)]
    public uint Unk_BC4;

    [FieldOffset(0xBC8)]
    public uint Unk_BC8;

    [FieldOffset(0xBCC)]
    public uint Unk_BCC;

    [FieldOffset(0xBD0)]
    public uint Unk_BD0;

    [FieldOffset(0xBD4)]
    public uint Unk_BD4;

    [FieldOffset(0xBD8)]
    public uint Unk_BD8;

    [FieldOffset(0xBDC)]
    public uint Unk_BDC;

    [FieldOffset(0xBE0)]
    public uint Unk_BE0;

    [FieldOffset(0xBE4)]
    public uint Unk_BE4Address;
    public readonly GameMan* Unk_BE4 => (GameMan*)Unk_BE4Address;

    [FieldOffset(0xBE8)]
    public byte Unk_BE8;

    [FieldOffset(0xBEC)]
    public uint PartyMemberInfoAddress;
    public readonly PartyMemberInfo* PartyMemberInfo => (PartyMemberInfo*)PartyMemberInfoAddress;

    [FieldOffset(0xBF0)]
    public uint Unk_BF0;

    [FieldOffset(0xBF4)]
    public byte Unk_BF4;

    [FieldOffset(0xBF8)]
    public uint Unk_BF8;

    [FieldOffset(0xBFC)]
    public uint Unk_BFC;

    [FieldOffset(0xC00)]
    public uint Unk_C00;

    [FieldOffset(0xC04)]
    public uint Unk_C04;

    [FieldOffset(0xC08)]
    public uint Unk_C08;

    [FieldOffset(0xC0C)]
    public uint Unk_C0C;

    [FieldOffset(0xC10)]
    public uint Unk_C10;

    [FieldOffset(0xC14)]
    public uint Unk_C14;

    [FieldOffset(0xC18)]
    public uint Unk_C18;

    [FieldOffset(0xC1C)]
    public uint Unk_C1C;

    [FieldOffset(0xC20)]
    public float Unk_C20;

    [FieldOffset(0xC24)]
    public float Unk_C24;

    [FieldOffset(0xC28)]
    public byte Unk_C28;

    [FieldOffset(0xC29)]
    public byte Unk_C29;

    [FieldOffset(0xC2A)]
    public byte Unk_C2A;

    [FieldOffset(0xC2B)]
    public byte Unk_C2B;

    [FieldOffset(0xC2C)]
    public byte Unk_C2C;

    [FieldOffset(0xC2D)]
    public byte Unk_C2D;

    [FieldOffset(0xC2E)]
    public byte Unk_C2E;

    [FieldOffset(0xC2F)]
    public byte Unk_C2F;

    [FieldOffset(0xC30)]
    public byte Unk_C30;

    [FieldOffset(0xC31)]
    public byte Unk_C31;

    [FieldOffset(0xC32)]
    public byte Unk_C32;

    [FieldOffset(0xC33)]
    public byte Unk_C33;

    [FieldOffset(0xC36)]
    public byte Unk_C36;

    [FieldOffset(0xC3C)]
    public uint Unk_C3C;
}
