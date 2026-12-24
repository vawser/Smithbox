using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgMenuDlgGeneralOwner</summary>
[GameClass("NS_FRPG::FrpgMenuDlgGeneralOwner", Vtable = 0xDC1244, Size = 0xFC)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xFC)]
public unsafe struct FrpgMenuDlgGeneralOwner
{
    [FieldOffset(0x0)]
    public FrpgMenuDialog Base;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0xF8)]
    public uint Unk_F8;
}
