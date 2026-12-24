using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::GameMan</summary>
[GameClass("NS_SPRJ::GameMan", Vtable = 0x27D89C8, Size = 0xD10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD10)]
public unsafe struct GameMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0x50)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorSFMT Rand_forDLRandomGenerator_DLRandomGeneratorSFMT;

    [FieldOffset(0xA40)]
    public Vector4 Unk_A40;

    [FieldOffset(0xA50)]
    public Vector4 Unk_A50;

    [FieldOffset(0xA60)]
    public uint Unk_A60;

    [FieldOffset(0xA64)]
    public byte Unk_A64;

    [FieldOffset(0xA68)]
    public uint Unk_A68;

    [FieldOffset(0xA98)]
    public uint Unk_A98;

    [FieldOffset(0xAC0)]
    public uint Unk_AC0;

    [FieldOffset(0xAC4)]
    public byte Unk_AC4;

    [FieldOffset(0xAC5)]
    public byte Unk_AC5;

    [FieldOffset(0xAC6)]
    public byte Unk_AC6;

    [FieldOffset(0xAC7)]
    public byte Unk_AC7;

    [FieldOffset(0xAC9)]
    public byte Unk_AC9;

    [FieldOffset(0xACC)]
    public uint Unk_ACC;

    [FieldOffset(0xAD0)]
    public uint Unk_AD0;

    [FieldOffset(0xAD4)]
    public uint Unk_AD4;

    [FieldOffset(0xAD8)]
    public uint Unk_AD8;

    [FieldOffset(0xADC)]
    public byte Unk_ADC;

    [FieldOffset(0xADD)]
    public byte Unk_ADD;

    [FieldOffset(0xADF)]
    public byte Unk_ADF;

    [FieldOffset(0xAE0)]
    public byte Unk_AE0;

    [FieldOffset(0xAE1)]
    public byte Unk_AE1;

    [FieldOffset(0xAE2)]
    public byte Unk_AE2;

    [FieldOffset(0xAE4)]
    public uint Unk_AE4;

    [FieldOffset(0xAE8)]
    public byte Unk_AE8;

    [FieldOffset(0xAE9)]
    public byte Unk_AE9;

    [FieldOffset(0xAEC)]
    public uint Unk_AEC;

    [FieldOffset(0xB10)]
    public byte Unk_B10;

    [FieldOffset(0xB11)]
    public byte Unk_B11;

    [FieldOffset(0xB14)]
    public uint Unk_B14;

    [FieldOffset(0xB18)]
    public uint Unk_B18;

    [FieldOffset(0xB1C)]
    public uint Unk_B1C;

    [FieldOffset(0xB20)]
    public byte Unk_B20;

    [FieldOffset(0xB24)]
    public uint Unk_B24;

    [FieldOffset(0xB28)]
    public byte Unk_B28;

    [FieldOffset(0xB2C)]
    public uint Unk_B2C;

    [FieldOffset(0xB60)]
    public byte Unk_B60;

    [FieldOffset(0xB74)]
    public byte Unk_B74;

    [FieldOffset(0xB75)]
    public byte Unk_B75;

    [FieldOffset(0xB80)]
    public Vector4 Unk_B80;

    [FieldOffset(0xB90)]
    public byte Unk_B90;

    [FieldOffset(0xB98)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0xBC0)]
    public ushort Unk_BC0;

    [FieldOffset(0xBC3)]
    public byte Unk_BC3;

    [FieldOffset(0xBC4)]
    public uint Unk_BC4;

    [FieldOffset(0xBC8)]
    public ulong Unk_BC8;

    [FieldOffset(0xBD0)]
    public uint Unk_BD0;

    [FieldOffset(0xBD8)]
    public ulong Unk_BD8;

    [FieldOffset(0xBE0)]
    public uint Unk_BE0;

    [FieldOffset(0xBE8)]
    public ulong Unk_BE8;

    [FieldOffset(0xBF0)]
    public uint Unk_BF0;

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

    [FieldOffset(0xC38)]
    public ulong Unk_C38;

    [FieldOffset(0xC40)]
    public uint Unk_C40;

    [FieldOffset(0xC48)]
    public ulong Unk_C48;

    [FieldOffset(0xC50)]
    public byte Unk_C50;

    [FieldOffset(0xC54)]
    public uint Unk_C54;

    [FieldOffset(0xC58)]
    public byte Unk_C58;

    [FieldOffset(0xC59)]
    public byte Unk_C59;

    /// <summary>Points to a NS_SPRJ::PartyMemberInfo</summary>
    [FieldOffset(0xC60)]
    public nint PartyMemberInfo;

    [FieldOffset(0xC68)]
    public uint Unk_C68;

    [FieldOffset(0xC6C)]
    public byte Unk_C6C;

    [FieldOffset(0xCAE)]
    public uint Unk_CAE;

    [FieldOffset(0xCB2)]
    public ushort Unk_CB2;

    [FieldOffset(0xCC0)]
    public byte Unk_CC0;

    [FieldOffset(0xCC1)]
    public byte Unk_CC1;

    [FieldOffset(0xCC2)]
    public byte Unk_CC2;

    [FieldOffset(0xCC3)]
    public byte Unk_CC3;

    [FieldOffset(0xCC4)]
    public ulong Unk_CC4;

    [FieldOffset(0xCD0)]
    public nint Unk_CD0;

    [FieldOffset(0xCE0)]
    public ulong Unk_CE0;

    [FieldOffset(0xCE8)]
    public ulong Unk_CE8;

    [FieldOffset(0xCF8)]
    public ulong Unk_CF8;

    [FieldOffset(0xD01)]
    public byte Unk_D01;
}
