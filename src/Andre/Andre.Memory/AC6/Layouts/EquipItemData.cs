using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::EquipItemData. Quick item slots of one player: 10 slots and 5 more. Each slot is two numbers: the item handle and the inventory entry index.</summary>
[GameClass("CS::EquipItemData", Vtable = 0x3746ED8, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct EquipItemData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The equipment these slots belong to.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 477220 stores its argument, given by 46A1D0")]
    public EquipGameData* EquipGameData;

    /// <summary>The 10 quick item slots, each an item handle followed by an inventory entry index (-1 for none).</summary>
    [FieldOffset(0x10)]
    [Source("constructor 477220 builds 10 slots of 8 bytes; 477ED0 checks the slot against 9")]
    public fixed int QuickItems[20];

    /// <summary>Number of the selected quick item slot.</summary>
    [FieldOffset(0xB0)]
    [Source("477520 looks the item of this slot up, 477D20 sets it by looking for the item in the 10 slots; saved by 477C60")]
    public int SelectedQuickItemSlot;

    /// <summary>5 more item slots, each an item handle followed by an inventory entry index.</summary>
    [FieldOffset(0xB4)]
    [Source("constructor 477220 builds 5 slots of 8 bytes; saved as 28 bytes by 477C60")]
    public fixed int PouchItems[10];

    /// <summary>Item IDs of all equipment and item slots of the same player.</summary>
    [FieldOffset(0xE0)]
    [Source("constructor 477220 argument, address of EquipGameData SlotItemIds")]
    public nint SlotItemIds;

    /// <summary>Inventory the slots refer to.</summary>
    [FieldOffset(0xE8)]
    [Source("constructor 477220 argument, address of EquipGameData Inventory")]
    public EquipInventoryData* Inventory;
}
