using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::GameMan</summary>
[GameClass("NS_FRPG::GameMan", Vtable = 0x130EE00, Size = 0xD60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD60)]
public unsafe struct GameMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x19)]
    public byte Unk_19;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    [FieldOffset(0x60)]
    public uint Unk_60;

    [FieldOffset(0xA40)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0xA58)]
    public byte Unk_A58;

    [FieldOffset(0xA60)]
    public Vector4 Unk_A60;

    [FieldOffset(0xA70)]
    public Vector4 Unk_A70;

    [FieldOffset(0xA80)]
    public Vector4 Unk_A80;

    [FieldOffset(0xAA0)]
    public uint Unk_AA0;

    [FieldOffset(0xAA4)]
    public byte Unk_AA4;

    [FieldOffset(0xAB0)]
    public Vector4 Unk_AB0;

    [FieldOffset(0xAC0)]
    public Vector4 Unk_AC0;

    [FieldOffset(0xAD0)]
    public uint Unk_AD0;

    [FieldOffset(0xAD4)]
    public uint Unk_AD4;

    [FieldOffset(0xB00)]
    public uint Unk_B00;

    [FieldOffset(0xB30)]
    public byte Unk_B30;

    [FieldOffset(0xB31)]
    public byte Unk_B31;

    [FieldOffset(0xB32)]
    public byte Unk_B32;

    [FieldOffset(0xB34)]
    public uint Unk_B34;

    [FieldOffset(0xB38)]
    public uint Unk_B38;

    [FieldOffset(0xB3C)]
    public byte Unk_B3C;

    [FieldOffset(0xB3D)]
    public byte Unk_B3D;

    [FieldOffset(0xB3E)]
    public byte Unk_B3E;

    [FieldOffset(0xB3F)]
    public byte Unk_B3F;

    [FieldOffset(0xB40)]
    public ushort Unk_B40;

    [FieldOffset(0xB44)]
    public uint Unk_B44;

    [FieldOffset(0xB48)]
    public byte Unk_B48;

    [FieldOffset(0xB4C)]
    public uint Unk_B4C;

    [FieldOffset(0xB50)]
    public ulong Unk_B50;

    [FieldOffset(0xB58)]
    public ulong Unk_B58;

    [FieldOffset(0xB70)]
    public byte Unk_B70;

    [FieldOffset(0xB71)]
    public byte Unk_B71;

    [FieldOffset(0xB74)]
    public uint Unk_B74;

    [FieldOffset(0xB78)]
    public uint Unk_B78;

    [FieldOffset(0xB7C)]
    public byte Unk_B7C;

    [FieldOffset(0xB7D)]
    public byte Unk_B7D;

    [FieldOffset(0xB7F)]
    public byte Unk_B7F;

    [FieldOffset(0xB84)]
    public uint Unk_B84;

    [FieldOffset(0xB88)]
    public byte Unk_B88;

    [FieldOffset(0xB90)]
    public byte Unk_B90;

    [FieldOffset(0xB91)]
    public byte Unk_B91;

    [FieldOffset(0xB92)]
    public byte Unk_B92;

    [FieldOffset(0xB93)]
    public byte Unk_B93;

    [FieldOffset(0xB94)]
    public byte Unk_B94;

    [FieldOffset(0xB95)]
    public byte Unk_B95;

    [FieldOffset(0xB96)]
    public byte Unk_B96;

    [FieldOffset(0xB97)]
    public byte Unk_B97;

    [FieldOffset(0xBC0)]
    public byte Unk_BC0;

    [FieldOffset(0xBD0)]
    public uint Unk_BD0;

    [FieldOffset(0xBD4)]
    public byte Unk_BD4;

    [FieldOffset(0xBD5)]
    public byte Unk_BD5;

    [FieldOffset(0xBE0)]
    public Vector4 Unk_BE0;

    [FieldOffset(0xBF0)]
    public byte Unk_BF0;

    [FieldOffset(0xBF1)]
    public byte Unk_BF1;

    [FieldOffset(0xBF2)]
    public byte Unk_BF2;

    [FieldOffset(0xBF4)]
    public uint Unk_BF4;

    [FieldOffset(0xBF8)]
    public ulong Unk_BF8;

    [FieldOffset(0xC00)]
    public uint Unk_C00;

    [FieldOffset(0xC08)]
    public ulong Unk_C08;

    [FieldOffset(0xC10)]
    public uint Unk_C10;

    [FieldOffset(0xC18)]
    public ulong Unk_C18;

    [FieldOffset(0xC20)]
    public uint Unk_C20;

    [FieldOffset(0xC28)]
    public ulong Unk_C28;

    [FieldOffset(0xC30)]
    public uint Unk_C30;

    [FieldOffset(0xC34)]
    public uint Unk_C34;

    [FieldOffset(0xC38)]
    public uint Unk_C38;

    [FieldOffset(0xC3C)]
    public uint Unk_C3C;

    [FieldOffset(0xC40)]
    public uint Unk_C40;

    [FieldOffset(0xC44)]
    public uint Unk_C44;

    [FieldOffset(0xC48)]
    public uint Unk_C48;

    [FieldOffset(0xC4C)]
    public uint Unk_C4C;

    [FieldOffset(0xC50)]
    public uint Unk_C50;

    [FieldOffset(0xC54)]
    public uint Unk_C54;

    [FieldOffset(0xC58)]
    public uint Unk_C58;

    [FieldOffset(0xC5C)]
    public ulong Unk_C5C;

    [FieldOffset(0xC64)]
    public ulong Unk_C64;

    [FieldOffset(0xC6C)]
    public ulong Unk_C6C;

    [FieldOffset(0xC74)]
    public ulong Unk_C74;

    [FieldOffset(0xC7C)]
    public ulong Unk_C7C;

    [FieldOffset(0xC84)]
    public uint Unk_C84;

    [FieldOffset(0xCB4)]
    public uint Unk_CB4;

    [FieldOffset(0xCBC)]
    public ushort Unk_CBC;

    [FieldOffset(0xCBE)]
    public byte Unk_CBE;

    [FieldOffset(0xCC0)]
    public uint Unk_CC0;

    [FieldOffset(0xCC4)]
    public byte Unk_CC4;

    [FieldOffset(0xCC8)]
    public GameMan_CC8* Unk_CC8;

    [FieldOffset(0xCD0)]
    public uint Unk_CD0;

    [FieldOffset(0xCD4)]
    public byte Unk_CD4;

    [FieldOffset(0xCD8)]
    public ulong Unk_CD8;

    [FieldOffset(0xCE0)]
    public ulong Unk_CE0;

    [FieldOffset(0xCE8)]
    public ulong Unk_CE8;

    [FieldOffset(0xCF0)]
    public ulong Unk_CF0;

    [FieldOffset(0xCF8)]
    public ulong Unk_CF8;

    [FieldOffset(0xD00)]
    public ulong Unk_D00;

    [FieldOffset(0xD08)]
    public ulong Unk_D08;

    [FieldOffset(0xD10)]
    public ulong Unk_D10;

    [FieldOffset(0xD18)]
    public ulong Unk_D18;

    [FieldOffset(0xD20)]
    public ulong Unk_D20;

    [FieldOffset(0xD28)]
    public float Unk_D28;

    [FieldOffset(0xD2C)]
    public float Unk_D2C;

    [FieldOffset(0xD30)]
    public byte Unk_D30;

    [FieldOffset(0xD31)]
    public byte Unk_D31;

    [FieldOffset(0xD32)]
    public byte Unk_D32;

    [FieldOffset(0xD33)]
    public byte Unk_D33;

    [FieldOffset(0xD3F)]
    public byte Unk_D3F;

    [FieldOffset(0xD40)]
    public byte Unk_D40;

    [FieldOffset(0xD41)]
    public byte Unk_D41;

    [FieldOffset(0xD43)]
    public byte Unk_D43;

    [FieldOffset(0xD45)]
    public byte Unk_D45;

    [FieldOffset(0xD46)]
    public byte Unk_D46;

    [FieldOffset(0xD47)]
    public byte Unk_D47;

    [FieldOffset(0xD48)]
    public byte Unk_D48;

    [FieldOffset(0xD49)]
    public byte Unk_D49;

    [FieldOffset(0xD4A)]
    public byte Unk_D4A;

    [FieldOffset(0xD4B)]
    public byte Unk_D4B;

    [FieldOffset(0xD50)]
    public GameMan_D50* Unk_D50;
}
