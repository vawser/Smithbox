using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::EquipGameData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::EquipGameData", Vtable = 0x13DA138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D8)]
public unsafe struct EquipGameData
{
    [FieldOffset(0x0)]
    public IGameDataElem Base;

    /// <summary>vtable of an embedded NS_FRPG::ChrAsm, whose own fields aren't traced</summary>
    [FieldOffset(0x80)]
    public nint ChrAsm;

    [FieldOffset(0x120)]
    public EquipInventoryData EquipInventoryData;

    [FieldOffset(0x198)]
    public EquipGameData_198* Unk_198;

    /// <summary>vtable of an embedded NS_FRPG::EquipItemData, whose own fields aren't traced</summary>
    [FieldOffset(0x1A0)]
    public nint EquipItemData;

    [FieldOffset(0x1D0)]
    public GestureEquipData* GestureEquipData;
}
