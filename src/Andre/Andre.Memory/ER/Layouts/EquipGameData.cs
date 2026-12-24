using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EquipGameData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EquipGameData", Vtable = 0x29E7880)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x348)]
public unsafe struct EquipGameData
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x158)] public EquipInventoryData EquipInventoryData;

    /// <summary>Points to a CS::EquipMagicData</summary>
    [FieldOffset(0x280)] public nint EquipMagicData;

    /// <summary>vtable of an embedded CS::EquipItemData, whose own fields aren't traced</summary>
    [FieldOffset(0x288)] public nint EquipItemData;

    /// <summary>Points to a CS::GestureEquipData</summary>
    [FieldOffset(0x330)] public nint GestureEquipData;
    [FieldOffset(0x338)] public EquipGameData_338* Unk_338;
    [FieldOffset(0x340)] public EquipGameData_340* Unk_340;
}
