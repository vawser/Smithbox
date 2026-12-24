using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgMenuDlgButtonGroup</summary>
[GameClass("NS_FRPG::FrpgMenuDlgButtonGroup", Vtable = 0x13A9FE0, Size = 0x230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x230)]
public unsafe struct FrpgMenuDlgButtonGroup
{
    [FieldOffset(0x0)]
    public FrpgMenuDialog Base;

    [FieldOffset(0x218)]
    public uint Unk_218;

    [FieldOffset(0x21C)]
    public byte Unk_21C;
}
