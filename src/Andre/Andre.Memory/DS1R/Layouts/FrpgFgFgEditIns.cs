using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgFgFgEditIns</summary>
[GameClass("NS_FRPG::FrpgFgFgEditIns", Vtable = 0x13DFE70, Size = 0x3B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3B0)]
public unsafe struct FrpgFgFgEditIns
{
    [FieldOffset(0x0)]
    public FrpgFgFgIns Base;

    [FieldOffset(0xA0)]
    public byte Unk_A0;
}
