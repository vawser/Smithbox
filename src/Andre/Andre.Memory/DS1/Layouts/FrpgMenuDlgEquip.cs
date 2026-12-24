using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgMenuDlgEquip</summary>
[GameClass("NS_FRPG::FrpgMenuDlgEquip", Vtable = 0xDB9054, Size = 0x124)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x124)]
public unsafe struct FrpgMenuDlgEquip
{
    [FieldOffset(0x0)]
    public FrpgMenuDlgButtonGroup Base;

    [FieldOffset(0x118)]
    public uint Unk_118;

    [FieldOffset(0x11C)]
    public byte Unk_11C;

    [FieldOffset(0x11E)]
    public byte Unk_11E;

    [FieldOffset(0x11F)]
    public byte Unk_11F;

    [FieldOffset(0x120)]
    public uint Unk_120;
}
