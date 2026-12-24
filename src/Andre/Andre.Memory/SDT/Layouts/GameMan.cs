using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GameMan</summary>
[GameClass("NS_SPRJ::GameMan", Vtable = 0x29DDA78, Size = 0xEA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEA0)]
public unsafe struct GameMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public byte Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public float Unk_40;

    [FieldOffset(0x44)]
    public float Unk_44;

    [FieldOffset(0x48)]
    public float Unk_48;

    [FieldOffset(0x4C)]
    public float Unk_4C;

    [FieldOffset(0x50)]
    public float Unk_50;

    [FieldOffset(0x54)]
    public float Unk_54;

    [FieldOffset(0x58)]
    public float Unk_58;

    [FieldOffset(0x5C)]
    public byte Unk_5C;

    [FieldOffset(0x60)]
    public uint Unk_60;

    [FieldOffset(0x64)]
    public float Unk_64;

    [FieldOffset(0x68)]
    public float Unk_68;

    [FieldOffset(0x6C)]
    public float Unk_6C;

    [FieldOffset(0x70)]
    public float Unk_70;

    [FieldOffset(0x74)]
    public float Unk_74;

    [FieldOffset(0x78)]
    public float Unk_78;

    [FieldOffset(0x7C)]
    public float Unk_7C;

    [FieldOffset(0x80)]
    public float Unk_80;

    [FieldOffset(0x84)]
    public byte Unk_84;

    [FieldOffset(0x85)]
    public byte Unk_85;

    [FieldOffset(0x88)]
    public float Unk_88;

    [FieldOffset(0x8C)]
    public float Unk_8C;

    [FieldOffset(0x90)]
    public uint Unk_90;

    [FieldOffset(0x94)]
    public float Unk_94;

    [FieldOffset(0x98)]
    public byte Unk_98;

    [FieldOffset(0x99)]
    public byte Unk_99;

    [FieldOffset(0x9A)]
    public byte Unk_9A;

    [FieldOffset(0x9B)]
    public byte Unk_9B;

    [FieldOffset(0xA0)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0xC0)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorSFMT Rand_forDLRandomGenerator_DLRandomGeneratorSFMT;

    [FieldOffset(0xAC0)]
    public Vector4 Unk_AC0;

    [FieldOffset(0xAD0)]
    public Vector4 Unk_AD0;

    [FieldOffset(0xAE0)]
    public uint Unk_AE0;

    [FieldOffset(0xAE4)]
    public uint Unk_AE4;

    [FieldOffset(0xAE8)]
    public byte Unk_AE8;

    [FieldOffset(0xAEC)]
    public uint Unk_AEC;

    [FieldOffset(0xB14)]
    public uint Unk_B14;

    [FieldOffset(0xB18)]
    public uint Unk_B18;

    [FieldOffset(0xB44)]
    public byte Unk_B44;

    [FieldOffset(0xB45)]
    public byte Unk_B45;

    [FieldOffset(0xB46)]
    public byte Unk_B46;

    [FieldOffset(0xB47)]
    public byte Unk_B47;

    [FieldOffset(0xB48)]
    public byte Unk_B48;

    [FieldOffset(0xB4A)]
    public byte Unk_B4A;

    [FieldOffset(0xB4C)]
    public uint Unk_B4C;

    [FieldOffset(0xB50)]
    public uint Unk_B50;

    [FieldOffset(0xB54)]
    public uint Unk_B54;

    [FieldOffset(0xB58)]
    public uint Unk_B58;

    [FieldOffset(0xB5C)]
    public byte Unk_B5C;

    [FieldOffset(0xB5D)]
    public byte Unk_B5D;

    [FieldOffset(0xB5F)]
    public byte Unk_B5F;

    [FieldOffset(0xB60)]
    public byte Unk_B60;

    [FieldOffset(0xB61)]
    public byte Unk_B61;

    [FieldOffset(0xB62)]
    public byte Unk_B62;

    [FieldOffset(0xB63)]
    public byte Unk_B63;

    [FieldOffset(0xB64)]
    public byte Unk_B64;

    [FieldOffset(0xB68)]
    public uint Unk_B68;

    [FieldOffset(0xB6C)]
    public byte Unk_B6C;

    [FieldOffset(0xB6D)]
    public byte Unk_B6D;

    [FieldOffset(0xB6E)]
    public byte Unk_B6E;

    [FieldOffset(0xB70)]
    public uint Unk_B70;

    [FieldOffset(0xB98)]
    public byte Unk_B98;

    [FieldOffset(0xB99)]
    public byte Unk_B99;

    [FieldOffset(0xB9C)]
    public uint Unk_B9C;

    [FieldOffset(0xBA0)]
    public uint Unk_BA0;

    [FieldOffset(0xBA4)]
    public byte Unk_BA4;

    [FieldOffset(0xBA5)]
    public byte Unk_BA5;

    [FieldOffset(0xBA6)]
    public byte Unk_BA6;

    [FieldOffset(0xBA7)]
    public byte Unk_BA7;

    [FieldOffset(0xBA8)]
    public byte Unk_BA8;

    [FieldOffset(0xBAC)]
    public uint Unk_BAC;

    [FieldOffset(0xBB0)]
    public byte Unk_BB0;

    [FieldOffset(0xBB4)]
    public uint Unk_BB4;

    [FieldOffset(0xBC0)]
    public Vector4 Unk_BC0;

    [FieldOffset(0xBD0)]
    public Vector4 Unk_BD0;

    [FieldOffset(0xBF0)]
    public uint Unk_BF0;

    [FieldOffset(0xBF4)]
    public uint Unk_BF4;

    [FieldOffset(0xC00)]
    public Vector4 Unk_C00;

    [FieldOffset(0xC10)]
    public Vector4 Unk_C10;

    [FieldOffset(0xC20)]
    public ulong Unk_C20;

    [FieldOffset(0xC30)]
    public uint Unk_C30;

    [FieldOffset(0xC34)]
    public uint Unk_C34;

    [FieldOffset(0xC38)]
    public uint Unk_C38;

    [FieldOffset(0xC3C)]
    public uint Unk_C3C;

    [FieldOffset(0xC40)]
    public byte Unk_C40;

    [FieldOffset(0xC41)]
    public byte Unk_C41;

    [FieldOffset(0xC50)]
    public Vector4 Unk_C50;

    [FieldOffset(0xC60)]
    public byte Unk_C60;

    [FieldOffset(0xC68)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0xC92)]
    public byte Unk_C92;

    [FieldOffset(0xC93)]
    public byte Unk_C93;

    [FieldOffset(0xC94)]
    public uint Unk_C94;

    [FieldOffset(0xC98)]
    public ulong Unk_C98;

    [FieldOffset(0xCA0)]
    public uint Unk_CA0;

    [FieldOffset(0xCA8)]
    public ulong Unk_CA8;

    [FieldOffset(0xCB0)]
    public uint Unk_CB0;

    [FieldOffset(0xCB8)]
    public ulong Unk_CB8;

    [FieldOffset(0xCC0)]
    public uint Unk_CC0;

    [FieldOffset(0xCC8)]
    public ulong Unk_CC8;

    [FieldOffset(0xCD0)]
    public uint Unk_CD0;

    [FieldOffset(0xCD8)]
    public ulong Unk_CD8;

    [FieldOffset(0xCE0)]
    public uint Unk_CE0;

    [FieldOffset(0xCE8)]
    public ulong Unk_CE8;

    [FieldOffset(0xCF0)]
    public uint Unk_CF0;

    [FieldOffset(0xCF8)]
    public ulong Unk_CF8;

    [FieldOffset(0xD00)]
    public uint Unk_D00;

    [FieldOffset(0xD08)]
    public ulong Unk_D08;

    [FieldOffset(0xD18)]
    public ulong Unk_D18;

    [FieldOffset(0xD24)]
    public uint Unk_D24;

    [FieldOffset(0xD28)]
    public byte Unk_D28;

    [FieldOffset(0xD29)]
    public byte Unk_D29;

    /// <summary>Points to a NS_SPRJ::PartyMemberInfo</summary>
    [FieldOffset(0xD30)]
    public nint PartyMemberInfo;

    [FieldOffset(0xD38)]
    public uint Unk_D38;

    [FieldOffset(0xD3C)]
    public byte Unk_D3C;

    [FieldOffset(0xD7E)]
    public ushort Unk_D7E;

    [FieldOffset(0xD80)]
    public ushort Unk_D80;

    [FieldOffset(0xD82)]
    public ushort Unk_D82;

    [FieldOffset(0xD8C)]
    public byte Unk_D8C;

    [FieldOffset(0xD90)]
    public byte Unk_D90;

    [FieldOffset(0xD91)]
    public byte Unk_D91;

    [FieldOffset(0xD92)]
    public byte Unk_D92;

    [FieldOffset(0xD93)]
    public byte Unk_D93;

    [FieldOffset(0xD94)]
    public byte Unk_D94;

    [FieldOffset(0xD95)]
    public byte Unk_D95;

    [FieldOffset(0xD96)]
    public byte Unk_D96;

    [FieldOffset(0xD97)]
    public byte Unk_D97;

    [FieldOffset(0xD9A)]
    public byte Unk_D9A;

    [FieldOffset(0xDA0)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0xDC0)]
    public CSResourceItemLotterySim* ResourceItemLotterySim;

    [FieldOffset(0xDD0)]
    public FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING;

    [FieldOffset(0xE08)]
    public byte Unk_E08;

    [FieldOffset(0xE30)]
    public ulong Unk_E30;

    [FieldOffset(0xE38)]
    public ulong Unk_E38;

    [FieldOffset(0xE70)]
    public ulong Unk_E70;

    [FieldOffset(0xE78)]
    public ulong Unk_E78;

    [FieldOffset(0xE90)]
    public uint Unk_E90;

    [FieldOffset(0xE94)]
    public uint Unk_E94;
}
