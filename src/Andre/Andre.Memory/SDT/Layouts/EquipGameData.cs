using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EquipGameData. Everything one player carries and wears: equipment slots, inventory, quick items and the equipped ninjutsu, with leftover magic and gesture slots.</summary>
[GameClass("NS_SPRJ::EquipGameData", Vtable = 0x29C4730, Size = 0x4C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4C8)]
public unsafe struct EquipGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Item type the debug menu adds: 0 = weapon, 268435456 = armor, 536870912 = accessory, 1073741824 = goods.</summary>
    [FieldOffset(0x10)]
    [Source("debug menu 79B150, item type of its add entry; list at 29C4A40")]
    public int DebugAddItemType;

    /// <summary>Item ID the debug menu adds.</summary>
    [FieldOffset(0x14)]
    [Source("debug menu 79B150, \"EquipId\"")]
    public int DebugAddItemId;

    /// <summary>Amount the debug menu adds.</summary>
    [FieldOffset(0x18)]
    [Source("debug menu 79B150, \"Quantity\"; starts at 1")]
    public int DebugAddQuantity;

    /// <summary>Where the debug menu puts the item it adds: 1 = what the player carries, 2 = the storage box.</summary>
    [FieldOffset(0x1C)]
    [Source("7A2BD0 adds to the equipment for 1 and to the storage box of PlayerGameData for 2; list of the debug menu at 29C4AD0; starts at 1")]
    public int DebugAddOwner;

    /// <summary>Inventory entry index of the item in each equipment slot, -1 for empty. 0 to 5 are weapons (left and right in turn), 6 to 9 arrows and bolts, 10 and 11 weapon slots that stay empty, 12 to 15 armor, 16 the hair (always -1 here), 17 to 21 the unused ring slots. 22 stands for the ninjutsu, which ThrowSkillSlots keeps. 23 and 24 have no use.</summary>
    [FieldOffset(0x24)]
    [Source("debug menu 79B150 lists 25 entries as \"Equip Inventory Array\"; 7B4700 empties 10 and 11; 9CB3E0 turns armor number 4 into slot 16, which 7B7120 uses for the hair; 79D100 passes slots from 22 on to the ninjutsu code A92270 as slot minus 22")]
    public fixed int SlotItemIndices[25];

    /// <summary>One mark for each weapon and arrow slot whose inventory index changed. The last one is never set.</summary>
    [FieldOffset(0x88)]
    [Source("7A52B0 stores for slots 0 to 10 whether the new entry index differs from the old one, only while ArmStyle isn't 0; A2ACF0 tests slots 0 to 5; debug menu 79B150 \"Changed Wep InvenIdx\"")]
    public fixed bool IsWeaponSlotChanged[12];

    [FieldOffset(0x98)]
    public ChrAsm ChrAsm;

    [FieldOffset(0x138)]
    public DbgMenuChrAsm* DbgMenuChrAsm;

    /// <summary>vtable of an embedded NS_SPRJ::ChrBodyScale, whose own fields aren't traced</summary>
    [FieldOffset(0x140)]
    public nint ChrBodyScale;

    /// <summary>The items the player carries.</summary>
    [FieldOffset(0x168)]
    [Source("constructor 799670 sets it up; 79F8A0 passes it to the inventory code")]
    public EquipInventoryData Inventory;

    /// <summary>Magic slots left over from Dark Souls.</summary>
    [FieldOffset(0x288)]
    [Source("799670 creates it")]
    public EquipMagicData* MagicSlots;

    /// <summary>Quick items and the leftover pouch slots.</summary>
    [FieldOffset(0x290)]
    [Source("constructor 799670 sets it up with the slot item IDs and the inventory")]
    public EquipItemData ItemSlots;

    /// <summary>The equipped ninjutsu.</summary>
    [FieldOffset(0x340)]
    [Source("799670 creates it; A91ED0 stores a goods ID in it, A92270 empties it")]
    public EquipThrowSkillData* ThrowSkillSlots;

    /// <summary>Gestures put into the gesture slots, a leftover. Null for other players.</summary>
    [FieldOffset(0x348)]
    [Source("799670 creates it only when IsLocalPlayer is set")]
    public GestureEquipData* GestureSlots;

    /// <summary>Per-item choice of being refilled from the storage box: up to 2048 entries of 8 bytes (item ID, on or off), sorted by item ID. Null for other players.</summary>
    [FieldOffset(0x350)]
    [Source("799670 creates it only when IsLocalPlayer is set; 7947C0 loads it; 7948A0 adds an item, switched on when autoReplenishType is 2; debug text 7944C0 \"Auto Replenish Data\"")]
    public nint AutoReplenishSettings;

    /// <summary>Item picked in the inventory menu that is used instead of the selected quick item, -1 for none.</summary>
    [FieldOffset(0x358)]
    [Source("79E2A0 returns it in place of the selected quick item; menu action DD49D0 sets it through 79FF90; 79AF80 sets it back to -1")]
    public int UsedItemOverrideId;

    /// <summary>Player this equipment belongs to.</summary>
    [FieldOffset(0x360)]
    [Source("constructor argument")]
    public PlayerGameData* PlayerGameData;

    /// <summary>True for the equipment of the player of this machine.</summary>
    [FieldOffset(0x368)]
    [Source("constructor argument; tested by 79BF90 and 7A0B00")]
    public bool IsLocalPlayer;

    /// <summary>Result of the last added item: 0 = added, 2 = too many, 4 = could not be put into the inventory. 1 (too heavy) and 3 (no item instance) never occur in this game.</summary>
    [FieldOffset(0x36C)]
    [Source("79A710 and 79BF90 store how adding an item went, only 0, 2 or 4; texts in 7A3B20")]
    public int LastAddResult;

    /// <summary>One bit for each equipment slot that is empty. The bit of slot 16 is always set.</summary>
    [FieldOffset(0x370)]
    [Source("7A0660 sets a bit for a slot whose index is -1 or whose amount is 0, 79E5B0 tests it")]
    public uint EmptySlotFlags;

    /// <summary>Item ID in each slot, -1 for empty: 25 equipment slots, 10 quick items, 5 pouch slots, 1 more. The top bits hold the item type.</summary>
    [FieldOffset(0x374)]
    [Source("79F8A0 stores the item ID of the slot; 7A5E20 loads and 79F390 saves 41 entries")]
    public fixed int SlotItemIds[41];

    /// <summary>Digit of the item ID that is changed in the debug menu.</summary>
    [FieldOffset(0x418)]
    [Source("debug menu 7A1EB0 moves it over 8 digits")]
    public int DebugIdCursor;

    /// <summary>Digits of the item ID typed in the debug menu, last digit first.</summary>
    [FieldOffset(0x41C)]
    [Source("debug menu 7A1EB0 counts each from 0 to 9")]
    public fixed int DebugIdDigits[8];

    /// <summary>Item ID typed in the debug menu.</summary>
    [FieldOffset(0x43C)]
    [Source("7A1EB0 puts it together from the 8 digits")]
    public int DebugTypedItemId;
}
