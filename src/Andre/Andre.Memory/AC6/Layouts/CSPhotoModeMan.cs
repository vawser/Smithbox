using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPhotoModeMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSPhotoModeMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x438)]
public unsafe struct CSPhotoModeMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x11)]
    public byte Unk_11;

    [FieldOffset(0x12)]
    public byte Unk_12;

    [FieldOffset(0x14)]
    public float Unk_14;

    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    [FieldOffset(0x200)]
    public float Unk_200;

    [FieldOffset(0x204)]
    public float Unk_204;

    [FieldOffset(0x208)]
    public float Unk_208;

    [FieldOffset(0x20C)]
    public float Unk_20C;

    [FieldOffset(0x214)]
    public byte Unk_214;

    [FieldOffset(0x234)]
    public Vector4 Unk_234;

    [FieldOffset(0x244)]
    public Vector4 Unk_244;

    [FieldOffset(0x254)]
    public Vector4 Unk_254;

    [FieldOffset(0x264)]
    public Vector4 Unk_264;

    [FieldOffset(0x274)]
    public Vector4 Unk_274;

    [FieldOffset(0x284)]
    public Vector4 Unk_284;

    [FieldOffset(0x294)]
    public float Unk_294;

    [FieldOffset(0x298)]
    public float Unk_298;

    [FieldOffset(0x2B0)]
    public float Unk_2B0;

    [FieldOffset(0x410)]
    public ulong Unk_410;

    [FieldOffset(0x418)]
    public byte Unk_418;

    [FieldOffset(0x419)]
    public byte Unk_419;

    [FieldOffset(0x428)]
    public ulong Unk_428;

    [FieldOffset(0x430)]
    public ulong Unk_430;
}
