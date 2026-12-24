using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgMenuDlgButtonGroup</summary>
[GameClass("NS_FRPG::FrpgMenuDlgButtonGroup", Vtable = 0xDBD69C, Size = 0x114)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x114)]
public unsafe struct FrpgMenuDlgButtonGroup
{
    [FieldOffset(0x0)]
    public FrpgMenuDialog Base;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0xF8)]
    public uint Unk_F8;

    [FieldOffset(0x100)]
    public uint Unk_100;

    [FieldOffset(0x104)]
    public uint Unk_104;

    [FieldOffset(0x108)]
    public byte Unk_108;
}
