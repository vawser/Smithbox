using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXFlverDrawSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXFlverDrawSystem", Vtable = 0x32430D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE70)]
public unsafe struct GXFlverDrawSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>vtable of an embedded GXBS::GXTexture2D, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint GXTexture2D;

    /// <summary>vtable of an embedded GXBS::GXTexture2D, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)]
    public nint GXTexture2D_A0;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x208)]
    public ulong Unk_208;

    [FieldOffset(0x210)]
    public ulong Unk_210;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x220)]
    public nint Unk_220;

    [FieldOffset(0x228)]
    public ulong Unk_228;

    [FieldOffset(0x258)]
    public ulong Unk_258;

    [FieldOffset(0x358)]
    public ulong Unk_358;

    [FieldOffset(0x368)]
    public ulong Unk_368;

    [FieldOffset(0x370)]
    public ulong Unk_370;

    [FieldOffset(0x378)]
    public ulong Unk_378;

    [FieldOffset(0x380)]
    public nint Unk_380;

    [FieldOffset(0x3B0)]
    public nint Unk_3B0;

    [FieldOffset(0x3B8)]
    public nint Unk_3B8;

    [FieldOffset(0x3C0)]
    public ulong Unk_3C0;

    [FieldOffset(0x3C8)]
    public ulong Unk_3C8;

    [FieldOffset(0x3D0)]
    public ulong Unk_3D0;

    [FieldOffset(0x3D8)]
    public ulong Unk_3D8;

    [FieldOffset(0x3E0)]
    public ulong Unk_3E0;

    [FieldOffset(0x438)]
    public ulong Unk_438;

    [FieldOffset(0x490)]
    public ulong Unk_490;

    [FieldOffset(0x4C0)]
    public ulong Unk_4C0;

    [FieldOffset(0x4F0)]
    public ulong Unk_4F0;

    [FieldOffset(0x548)]
    public ulong Unk_548;

    [FieldOffset(0x5A0)]
    public ulong Unk_5A0;

    [FieldOffset(0x5F8)]
    public ulong Unk_5F8;

    [FieldOffset(0x650)]
    public ulong Unk_650;

    [FieldOffset(0x6A8)]
    public ulong Unk_6A8;

    [FieldOffset(0x700)]
    public ulong Unk_700;

    [FieldOffset(0x730)]
    public ulong Unk_730;

    [FieldOffset(0x760)]
    public ulong Unk_760;

    [FieldOffset(0x768)]
    public ulong Unk_768;

    [FieldOffset(0x778)]
    public ulong Unk_778;

    [FieldOffset(0xA10)]
    public ulong Unk_A10;

    [FieldOffset(0xE10)]
    public nint Unk_E10;

    [FieldOffset(0xE18)]
    public ulong Unk_E18;

    [FieldOffset(0xE28)]
    public ulong Unk_E28;

    [FieldOffset(0xE30)]
    public ulong Unk_E30;

    [FieldOffset(0xE38)]
    public ulong Unk_E38;

    [FieldOffset(0xE48)]
    public ulong Unk_E48;

    [FieldOffset(0xE50)]
    public ulong Unk_E50;

    [FieldOffset(0xE58)]
    public ulong Unk_E58;

    [FieldOffset(0xE68)]
    public GXTextureBase* GXTextureBase;
}
