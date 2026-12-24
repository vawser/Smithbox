using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgFgFgEditIns</summary>
[GameClass("NS_FRPG::FrpgFgFgEditIns", Vtable = 0xDD61DC, Size = 0x330)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x330)]
public unsafe struct FrpgFgFgEditIns
{
    [FieldOffset(0x0)]
    public FrpgFgFgIns Base;

    [FieldOffset(0x8C)]
    public uint Unk_8C;
}
