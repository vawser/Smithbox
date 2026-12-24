using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::HgManImp</summary>
[GameClass("NS_FRPG::HgManImp", Vtable = 0xD64780, Size = 0x7E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7E8)]
public unsafe struct HgMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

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

    [FieldOffset(0x24)]
    public uint Unk_24;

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
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public byte Unk_4C;

    [FieldOffset(0x50)]
    public uint EzDrawAddress;
    public readonly EzDraw* EzDraw => (EzDraw*)EzDrawAddress;

    [FieldOffset(0x54)]
    public uint EzDraw_54Address;
    public readonly EzDraw* EzDraw_54 => (EzDraw*)EzDraw_54Address;

    [FieldOffset(0x58)]
    public uint EzDraw_58Address;
    public readonly EzDraw* EzDraw_58 => (EzDraw*)EzDraw_58Address;

    [FieldOffset(0x5C)]
    public uint EzDraw_5CAddress;
    public readonly EzDraw* EzDraw_5C => (EzDraw*)EzDraw_5CAddress;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x84)]
    public uint Unk_84;

    [FieldOffset(0x8C)]
    public uint Unk_8C;

    [FieldOffset(0x3A8)]
    public uint Unk_3A8;

    [FieldOffset(0x3AC)]
    public uint Unk_3AC;

    [FieldOffset(0x3B4)]
    public uint Unk_3B4;

    [FieldOffset(0x6C0)]
    public uint MenuRendAddress;
    public readonly MenuRend* MenuRend => (MenuRend*)MenuRendAddress;

    [FieldOffset(0x6C4)]
    public uint MovieAddress;
    public readonly FrpgMovie* Movie => (FrpgMovie*)MovieAddress;

    [FieldOffset(0x6C8)]
    public uint Unk_6C8;

    [FieldOffset(0x6CC)]
    public uint Unk_6CC;

    [FieldOffset(0x6E8)]
    public byte Unk_6E8;

    [FieldOffset(0x6F0)]
    public uint Unk_6F0;

    [FieldOffset(0x6F4)]
    public uint Unk_6F4;

    [FieldOffset(0x6F8)]
    public uint Unk_6F8;

    [FieldOffset(0x6FC)]
    public byte Unk_6FC;

    [FieldOffset(0x6FD)]
    public byte Unk_6FD;

    [FieldOffset(0x6FE)]
    public byte Unk_6FE;

    [FieldOffset(0x704)]
    public float Unk_704;

    [FieldOffset(0x720)]
    public uint Unk_720;

    [FieldOffset(0x724)]
    public byte Unk_724;

    [FieldOffset(0x725)]
    public byte Unk_725;

    [FieldOffset(0x727)]
    public byte Unk_727;

    [FieldOffset(0x728)]
    public sbyte Unk_728;

    [FieldOffset(0x729)]
    public byte Unk_729;

    [FieldOffset(0x72C)]
    public uint Unk_72C;

    [FieldOffset(0x730)]
    public uint Unk_730;

    [FieldOffset(0x73C)]
    public uint Unk_73C;

    [FieldOffset(0x7DC)]
    public uint Unk_7DC;
}
