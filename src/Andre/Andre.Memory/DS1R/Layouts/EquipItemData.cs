using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::EquipItemData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::EquipItemData", Vtable = 0x13DB6A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EquipItemData
{
    [FieldOffset(0x0)]
    public IGameDataElem Base;
}
