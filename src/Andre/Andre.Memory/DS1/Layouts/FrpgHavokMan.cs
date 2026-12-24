using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgHavokManImp</summary>
[GameClass("NS_FRPG::FrpgHavokManImp", Vtable = 0xD80528, Size = 0x8C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8C)]
public unsafe struct FrpgHavokMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x84)]
    public uint Unk_84;
}
