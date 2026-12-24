using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EquipItemData. Its size isn't known: the struct ends at the last field found. Quick items (10 slots), pouch items (6 slots) and the equipped Great Rune of one player. Each slot is two numbers: the item handle and the inventory entry index.</summary>
[GameClass("CS::EquipItemData", Vtable = 0x29E80D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA4)]
public unsafe struct EquipItemData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The 10 quick item slots, each an item handle followed by an inventory entry index (-1 for none).</summary>
    [FieldOffset(0x8)]
    [Source("the slot getters check the slot against 10 and step 8 bytes")]
    public fixed int QuickItems[20];

    /// <summary>The 6 pouch slots, each an item handle followed by an inventory entry index (-1 for none).</summary>
    [FieldOffset(0x58)]
    [Source("the slot getters check the slot against 6 and step 8 bytes")]
    public fixed int PouchItems[12];

    /// <summary>Item handle of the equipped Great Rune, then its inventory entry index (-1 for none).</summary>
    [FieldOffset(0x88)]
    [Source("the slot getter allows one slot only")]
    public fixed int GreatRune[2];

    /// <summary>Item IDs of all equipment, quick item and pouch slots of the same player.</summary>
    [FieldOffset(0x90)]
    [Source("constructor argument, address of EquipGameData SlotItemIds")]
    public nint SlotItemIds;

    /// <summary>Inventory the slots refer to.</summary>
    [FieldOffset(0x98)]
    [Source("constructor argument, address of EquipGameData Inventory")]
    public EquipInventoryData* Inventory;

    /// <summary>Index of the selected quick item slot.</summary>
    [FieldOffset(0xA0)]
    [Source("set to the next filled one of the 10 quick item slots; saved")]
    public int SelectedQuickItemSlot;
}
