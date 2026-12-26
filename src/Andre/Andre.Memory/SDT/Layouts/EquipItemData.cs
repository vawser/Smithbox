using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EquipItemData. Quick items (10 slots) and leftover pouch slots of one player. Each slot is two numbers: the item handle and the inventory entry index.</summary>
[GameClass("NS_SPRJ::EquipItemData", Vtable = 0x29C6D40, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct EquipItemData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Equipment this belongs to.</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument")]
    public EquipGameData* EquipGameData;

    /// <summary>The 10 quick item slots, each an item handle followed by an inventory entry index (-1 for none).</summary>
    [FieldOffset(0x18)]
    [Source("the slot getters check the slot against 10 and step 8 bytes")]
    public fixed int QuickItems[20];

    /// <summary>Quick item slot that is selected.</summary>
    [FieldOffset(0x68)]
    [Source("debug text \"m_selectedEquipItemSlotIdx\"; read by 7AB510, changed by 7ABD80; saved")]
    public int SelectedQuickItemSlot;

    /// <summary>Five pouch slots, each an item handle followed by an inventory entry index (-1 for none).</summary>
    [FieldOffset(0x6C)]
    [Source("constructor 7AB020 clears 5 slots of 8 bytes")]
    public fixed int PouchItems[10];

    /// <summary>One more slot: item handle, then inventory entry index (-1 for none).</summary>
    [FieldOffset(0x94)]
    [Source("getter 7AB4F0 and setter 7ABFC0 allow one slot only")]
    public fixed int ExtraItemSlot[2];

    /// <summary>Item IDs of all equipment, quick item and pouch slots of the same player.</summary>
    [FieldOffset(0xA0)]
    [Source("constructor argument, address of EquipGameData SlotItemIds")]
    public nint SlotItemIds;

    /// <summary>Inventory the slots refer to.</summary>
    [FieldOffset(0xA8)]
    [Source("constructor argument, address of EquipGameData Inventory")]
    public EquipInventoryData* Inventory;
}
