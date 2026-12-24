using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::GestureEquipData</summary>
[GameClass("NS_FRPG::GestureEquipData", Vtable = 0x13DC5F8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GestureEquipData
{
    [FieldOffset(0x0)]
    public IGameDataElem Base;
}
