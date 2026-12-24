using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::EquipGameData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::EquipGameData", Vtable = 0x27BDD88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x310)]
public unsafe struct EquipGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x88)]
    public ChrAsm ChrAsm;

    [FieldOffset(0x1A8)]
    public EquipInventoryData EquipInventoryData;

    /// <summary>Points to a NS_SPRJ::EquipMagicData</summary>
    [FieldOffset(0x248)]
    public nint EquipMagicData;

    /// <summary>vtable of an embedded NS_SPRJ::EquipItemData, whose own fields aren't traced</summary>
    [FieldOffset(0x250)]
    public nint EquipItemData;

    /// <summary>Points to a NS_SPRJ::GestureEquipData</summary>
    [FieldOffset(0x300)]
    public nint GestureEquipData;

    [FieldOffset(0x308)]
    public EquipGameData_308* Unk_308;
}
