using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::EquipGameData. The parts and items one player uses and owns. Equipment slots are numbered 0 to 51: 0 left arm, 1 right arm, 2 left back and 3 right back weapon, 6 and 7 attachments, 8 blade, 9 shield, 10 expansion, 11 assault drive, 18 head, 19 core, 20 arms, 21 legs, 23 booster, 24 generator, 25 FCS.</summary>
[GameClass("CS::EquipGameData", Vtable = 0x3745970, Size = 0xD20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD20)]
public unsafe struct EquipGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Inventory entry index of the item in each equipment slot, -1 for empty.</summary>
    [FieldOffset(0x1C)]
    [Source("constructor 46A1D0 sets -1; 46EA50 writes the entry index under the slot number; saved as D0 bytes by 46E8C0")]
    public fixed int SlotItemIndices[52];

    /// <summary>For the first 17 slots: true when the item was swapped.</summary>
    [FieldOffset(0x1BC)]
    [Source("46EA50 sets the byte of slots 0 to 16 when another entry is put in")]
    public fixed bool HasSlotChanged[17];

    /// <summary>Equipped parts as handles and param IDs, as used to build the model.</summary>
    [FieldOffset(0x1D0)]
    [Source("constructor 46A1D0 builds it with 6F5170; 46EA50 and 46C460 read the handle of a slot from it")]
    public ChrAsm ChrAsm;

    /// <summary>The parts and items the player owns: 2048 entries for the local player, 32 for others.</summary>
    [FieldOffset(0x3D0)]
    [Source("constructor 46A1D0")]
    public EquipInventoryData Inventory;

    /// <summary>
    /// Spells of older games.<br/>
    /// Points to a CS::EquipMagicData<br/>
    /// </summary>
    [FieldOffset(0x470)]
    [Source("constructor 46A1D0")]
    public nint Magic;

    /// <summary>Quick item slots.</summary>
    [FieldOffset(0x478)]
    [Source("constructor 46A1D0")]
    public EquipItemData ItemSlots;

    /// <summary>
    /// Gesture slots.<br/>
    /// Points to a CS::GestureEquipData<br/>
    /// </summary>
    [FieldOffset(0x568)]
    [Source("constructor 46A1D0, only for the local player")]
    public nint Gestures;

    /// <summary>Per-item choice of being refilled from the storage box, a leftover of older games.</summary>
    [FieldOffset(0x570)]
    [Source("constructor 46A1D0 creates it with 42DB20, 42DFD0 asks it about an item (autoReplenishType)")]
    public nint AutoReplenishSettings;

    /// <summary>The player this equipment belongs to.</summary>
    [FieldOffset(0xBC0)]
    [Source("constructor 46A1D0 argument")]
    public PlayerGameData* PlayerGameData;

    /// <summary>True for the local player's own data.</summary>
    [FieldOffset(0xBC8)]
    [Source("constructor 46A1D0 argument, tested by 46B1C0 before it counts collected parts")]
    public bool IsLocalPlayer;

    /// <summary>How the last item was added to the inventory: 0 not added, 2 more of an item, 4 done.</summary>
    [FieldOffset(0xBCC)]
    [Source("46B1C0 sets 0 at the start, then 2 or 4")]
    public int LastAddResult;

    /// <summary>Item ID of all slots: 52 equipment slots, 10 quick item slots and 5 more item slots.</summary>
    [FieldOffset(0xBD4)]
    [Source("constructor 472F10 clears 67 numbers; 46C9D0 reads slots below 52 through 472FA0; the quick item slots of 477220 use the same array")]
    public fixed int SlotItemIds[67];

    [FieldOffset(0xD08)]
    public ulong Unk_D08;

    [FieldOffset(0xD10)]
    public ulong Unk_D10;
}
