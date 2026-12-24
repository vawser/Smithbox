using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MenuMan</summary>
[GameClass("NS_SPRJ::MenuMan", Vtable = 0x29F3AD0, Size = 0x3310)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3310)]
public unsafe struct MenuMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x19)]
    public byte Unk_19;

    [FieldOffset(0x1A)]
    public byte Unk_1A;

    [FieldOffset(0x1B)]
    public byte Unk_1B;

    [FieldOffset(0x1C)]
    public byte Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x64)]
    public uint Unk_64;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0xA0)]
    public uint Unk_A0;

    [FieldOffset(0xAC)]
    public uint Unk_AC;

    [FieldOffset(0xB0)]
    public uint Unk_B0;

    [FieldOffset(0x104)]
    public uint Unk_104;

    [FieldOffset(0x124)]
    public uint Unk_124;

    [FieldOffset(0x19C)]
    public uint Unk_19C;

    [FieldOffset(0x284)]
    public uint Unk_284;

    [FieldOffset(0x2A0)]
    public uint Unk_2A0;

    [FieldOffset(0x2C4)]
    public uint Unk_2C4;

    [FieldOffset(0x2C8)]
    public uint Unk_2C8;

    [FieldOffset(0x2D4)]
    public uint Unk_2D4;

    [FieldOffset(0x2D8)]
    public uint Unk_2D8;

    [FieldOffset(0x2E8)]
    public uint Unk_2E8;

    [FieldOffset(0x35C)]
    public uint Unk_35C;

    [FieldOffset(0x388)]
    public uint Unk_388;

    [FieldOffset(0x3B4)]
    public uint Unk_3B4;

    [FieldOffset(0x3E8)]
    public uint Unk_3E8;

    [FieldOffset(0x408)]
    public uint Unk_408;

    [FieldOffset(0xFC0)]
    public uint Unk_FC0;

    [FieldOffset(0xFC4)]
    public uint Unk_FC4;

    [FieldOffset(0xFC8)]
    public uint Unk_FC8;

    [FieldOffset(0xFCC)]
    public float Unk_FCC;

    [FieldOffset(0x1004)]
    public float Unk_1004;

    [FieldOffset(0x1284)]
    public ushort Unk_1284;

    [FieldOffset(0x1294)]
    public byte Unk_1294;

    [FieldOffset(0x1494)]
    public uint Unk_1494;

    [FieldOffset(0x1FA8)]
    public byte Unk_1FA8;

    [FieldOffset(0x1FA9)]
    public byte Unk_1FA9;

    [FieldOffset(0x1FAA)]
    public byte Unk_1FAA;

    [FieldOffset(0x1FB0)]
    public ulong Unk_1FB0;

    [FieldOffset(0x1FB8)]
    public byte Unk_1FB8;

    [FieldOffset(0x1FC0)]
    public int Unk_1FC0;

    [FieldOffset(0x2108)]
    public uint Unk_2108;

    [FieldOffset(0x2120)]
    public uint Unk_2120;

    [FieldOffset(0x2128)]
    public uint Unk_2128;

    [FieldOffset(0x213C)]
    public byte Unk_213C;

    [FieldOffset(0x2B4C)]
    public uint Unk_2B4C;

    [FieldOffset(0x2B60)]
    public uint Unk_2B60;

    [FieldOffset(0x2C0C)]
    public uint Unk_2C0C;

    [FieldOffset(0x2E14)]
    public uint Unk_2E14;

    [FieldOffset(0x3080)]
    public nint Unk_3080;

    [FieldOffset(0x3088)]
    public nint Unk_3088;

    [FieldOffset(0x3090)]
    public uint Unk_3090;

    [FieldOffset(0x3094)]
    public float Unk_3094;

    [FieldOffset(0x3098)]
    public uint Unk_3098;

    [FieldOffset(0x309C)]
    public byte Unk_309C;

    [FieldOffset(0x30A0)]
    public ulong Unk_30A0;

    [FieldOffset(0x3140)]
    public Vector4 Unk_3140;

    [FieldOffset(0x3150)]
    public uint Unk_3150;

    [FieldOffset(0x3154)]
    public Vector4 Unk_3154;

    [FieldOffset(0x3164)]
    public uint Unk_3164;

    [FieldOffset(0x3168)]
    public Vector4 Unk_3168;

    [FieldOffset(0x3178)]
    public uint Unk_3178;

    [FieldOffset(0x317C)]
    public Vector4 Unk_317C;

    [FieldOffset(0x318C)]
    public uint Unk_318C;

    [FieldOffset(0x3190)]
    public Vector4 Unk_3190;

    [FieldOffset(0x31A0)]
    public uint Unk_31A0;

    [FieldOffset(0x31B8)]
    public byte Unk_31B8;

    [FieldOffset(0x31B9)]
    public byte Unk_31B9;

    [FieldOffset(0x31BA)]
    public byte Unk_31BA;

    [FieldOffset(0x31BB)]
    public byte Unk_31BB;

    [FieldOffset(0x31DA)]
    public byte Unk_31DA;

    [FieldOffset(0x31DB)]
    public byte Unk_31DB;

    [FieldOffset(0x31E0)]
    public CsPlayerMenuCtrl CsPlayerMenuCtrl;

    [FieldOffset(0x3240)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x3268)]
    public MenuMan* Unk_3268;

    [FieldOffset(0x3308)]
    public ulong Unk_3308;
}
