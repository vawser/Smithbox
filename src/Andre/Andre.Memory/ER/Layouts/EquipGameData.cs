using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EquipGameData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EquipGameData", Vtable = 0x29E7880)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3F9)]
public unsafe struct EquipGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Inventory entry index of the item in each equipment slot, -1 for empty: 12 for weapons and ammunition, 5 for armor, 5 for talismans.</summary>
    [FieldOffset(0x8)]
    [Source("filled with -1 and saved; the equip code writes the inventory index of the item under the slot number")]
    public fixed int SlotItemIndices[22];

    /// <summary>The items the player carries.</summary>
    [FieldOffset(0x158)]
    [Source("constructor and save code of the class")]
    public EquipInventoryData Inventory;

    /// <summary>Points to a CS::EquipMagicData</summary>
    [FieldOffset(0x280)]
    public nint EquipMagicData;

    /// <summary>Quick items, pouch items and the equipped Great Rune.</summary>
    [FieldOffset(0x288)]
    [Source("constructor and save code of the class")]
    public EquipItemData ItemSlots;

    /// <summary>Points to a CS::GestureEquipData</summary>
    [FieldOffset(0x330)]
    public nint GestureEquipData;

    /// <summary>Per-item choice of being refilled from the storage box.</summary>
    [FieldOffset(0x338)]
    [Source("EquipParamGoods and EquipParamWeapon autoReplenishType are read when it is asked about an item")]
    public AutoReplenishSettings* AutoReplenishSettings;

    /// <summary>Items to give back, with the count to restore.</summary>
    [FieldOffset(0x340)]
    [Source("read by the code that gives back the recorded count minus the current one, then cleared")]
    public UsedItemRecord* UsedItemRecord;

    /// <summary>Item ID of every equipment, quick item and pouch slot, with the item category in the top four bits; -1 for empty.</summary>
    [FieldOffset(0x348)]
    [Source("saved after the replenish settings; 24BB00 and 24BB20 store what 24C7F0 looks up from the handle, and 24F810 tests it for the goods category (40000000) before reading EquipParamGoods")]
    public fixed int SlotItemIds[39];

    /// <summary>The player this equipment belongs to.</summary>
    [FieldOffset(0x3F0)]
    [Source("constructor argument; read back for ExtraTalismanSlots")]
    public PlayerGameData* PlayerGameData;

    /// <summary>True for the local player's own data.</summary>
    [FieldOffset(0x3F8)]
    [Source("constructor argument, also passed to the inventory, which then updates the local player's counts")]
    public bool IsLocalPlayer;
}
