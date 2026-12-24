using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EquipItemData. Quick items and pouch items of one player: 18 slots of two numbers each, the item handle and the inventory entry index.</summary>
[GameClass("CS::EquipItemData", Vtable = 0x2BE4A68, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct EquipItemData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The 10 quick item slots, each an item handle followed by an inventory entry index (-1 for none).</summary>
    [FieldOffset(0x8)]
    [Source("1F7440 reads slot 20h and up, 8 bytes each, the first number is an item handle; 1F7AE0 walks 10")]
    public fixed int QuickItems[20];

    /// <summary>The 8 slots after the quick items, each an item handle followed by an inventory entry index.</summary>
    [FieldOffset(0x58)]
    [Source("1F7840 writes slots up to 31h, 8 bytes each; the save block 1F74D0 has 90h bytes")]
    public fixed int OtherItemSlots[16];

    /// <summary>Inventory the slots refer to.</summary>
    [FieldOffset(0x98)]
    [Source("1F7050 constructor argument; 1F7840 looks the entry up in it")]
    public EquipInventoryData* Inventory;

    /// <summary>Index of the selected quick item slot.</summary>
    [FieldOffset(0xA0)]
    [Source("1F7540 and 1F7700 set the previous filled one of the 10 slots; saved")]
    public int SelectedQuickItemSlot;
}
