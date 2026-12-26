using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MapItemManImpl. Items lying in the world: dropped items, treasures, items on corpses, resource items and sen.</summary>
[GameClass("NS_SPRJ::MapItemManImpl", Vtable = 0x2A005B8, Size = 0x198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x198)]
public unsafe struct MapItemMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number given to the next dropped item.</summary>
    [FieldOffset(0x8)]
    [Source("used and raised in 91E3A0 for a type 1 item")]
    public int NextDroppedItemNumber;

    /// <summary>Number given to the next treasure item.</summary>
    [FieldOffset(0xC)]
    [Source("used and raised in 91E950 for a type 3 item")]
    public int NextTreasureItemNumber;

    /// <summary>Number given to the next item on a corpse.</summary>
    [FieldOffset(0x10)]
    [Source("used and raised in 91E1B0 for a type 2 item")]
    public int NextEnemyDropNumber;

    /// <summary>Number given to the next resource item.</summary>
    [FieldOffset(0x14)]
    [Source("used and raised in 91E740 for a type 4 item")]
    public int NextResourceItemNumber;

    /// <summary>Number given to the next sen drop.</summary>
    [FieldOffset(0x18)]
    [Source("used and raised in 91E560 for a type 5 item")]
    public int NextMoneyNumber;

    /// <summary>Number of items in the dropped item list, up to 30.</summary>
    [FieldOffset(0x1C)]
    [Source("91E3A0 removes the oldest dropped item when it reaches 30")]
    public int DroppedItemCount;

    /// <summary>Newest dropped item.</summary>
    [FieldOffset(0x20)]
    [Source("91E3A0 puts new items in at the head; debug menu 916CF0 \"Drop Items\"")]
    public DroppedItemNode* FirstDroppedItem;

    /// <summary>Oldest dropped item.</summary>
    [FieldOffset(0x28)]
    [Source("tail of the same list; 91E3A0 removes it when the list is full")]
    public DroppedItemNode* LastDroppedItem;

    /// <summary>Newest item placed by a map's Treasure events.</summary>
    [FieldOffset(0x30)]
    [Source("91E950 puts new items in at the head; debug menu 916CF0 \"Treasure Items\"")]
    public TreasureItemNode* FirstTreasureItem;

    /// <summary>Oldest item placed by a map's Treasure events.</summary>
    [FieldOffset(0x38)]
    [Source("tail of the same list, 91E950")]
    public TreasureItemNode* LastTreasureItem;

    /// <summary>Newest item left by a defeated character.</summary>
    [FieldOffset(0x40)]
    [Source("91E1B0 puts new items in at the head; debug menu 916CF0 \"Corpse Items\"")]
    public EnemyDropNode* FirstEnemyDrop;

    /// <summary>Oldest item left by a defeated character.</summary>
    [FieldOffset(0x48)]
    [Source("tail of the same list, 91E1B0")]
    public EnemyDropNode* LastEnemyDrop;

    /// <summary>Newest resource item, a small pick-up that flies to the player.</summary>
    [FieldOffset(0x50)]
    [Source("91E740 puts new items in at the head; 918D40 makes them from ResourceItemParam; debug menu 916CF0 \"ResourceItem\"")]
    public ResourceItemNode* FirstResourceItem;

    /// <summary>Oldest resource item.</summary>
    [FieldOffset(0x58)]
    [Source("tail of the same list, 91E740")]
    public ResourceItemNode* LastResourceItem;

    /// <summary>Items on corpses that are being drawn in by the player.</summary>
    [FieldOffset(0x60)]
    [Source("91DE50 adds a copy of a corpse item; 920D20 walks the list and moves their effects")]
    public AbsorbedItemNode* FirstAbsorbedItem;

    /// <summary>Newest sen drop.</summary>
    [FieldOffset(0x68)]
    [Source("91E560 puts new items in at the head; debug menu 916CF0 \"Money\"")]
    public MoneyDropNode* FirstMoneyDrop;

    /// <summary>Oldest sen drop.</summary>
    [FieldOffset(0x70)]
    [Source("tail of the same list, 91E560")]
    public MoneyDropNode* LastMoneyDrop;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x78)]
    [Source("first member of the vector at 78")]
    public nint WaitingDropAllocator;

    /// <summary>First item dropped by the player that waits for the save to finish before it appears.</summary>
    [FieldOffset(0x80)]
    [Source("91A440 walks entries of 240 bytes and creates the item once its save is finished")]
    public nint WaitingDropsBegin;

    /// <summary>End of the dropped items waiting for the save.</summary>
    [FieldOffset(0x88)]
    [Source("end of the vector that 91A440 walks")]
    public nint WaitingDropsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x90)]
    [Source("set up with the vector at 78")]
    public nint WaitingDropsCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x98)]
    [Source("first member of the vector at 98")]
    public nint WaitingMoneyAllocator;

    /// <summary>First sen payment that waits for the save to finish before the other players are told.</summary>
    [FieldOffset(0xA0)]
    [Source("916A20 adds entries of 64 bytes; 91A440 sends the answer and removes one once its save is finished")]
    public nint WaitingMoneyBegin;

    /// <summary>End of the sen payments waiting for the save.</summary>
    [FieldOffset(0xA8)]
    [Source("916A20 and 91A440 use it as the end of the vector")]
    public nint WaitingMoneyEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0xB0)]
    [Source("set up with the vector at 98")]
    public nint WaitingMoneyCapacityEnd;

    /// <summary>Exchanges an item the player drops for another one.</summary>
    [FieldOffset(0xB8)]
    [Source("created by constructor 9157D0")]
    public CSMapItemDropChanger* DropChanger;

    [FieldOffset(0xC0)]
    public MenuHandle MenuHandle;

    /// <summary>Pick-up messages waiting to be shown, 12 bytes each: item ID, amount, how it is shown, and a mark for sen.</summary>
    [FieldOffset(0xD8)]
    [Source("91FB70 and 91FC40 add entries of 12 bytes, 923D60 walks them")]
    public fixed byte PickUpMessages[72];

    /// <summary>Number of entries in PickUpMessages, up to 6.</summary>
    [FieldOffset(0x128)]
    [Source("91FB70 and 91FC40 raise it up to 6, 923D60 hands the entries to the item get menu")]
    public long PickUpMessageCount;

    /// <summary>True while the player shows the effect of drawing items in.</summary>
    [FieldOffset(0x130)]
    [Source("91C490 starts and ends the effect on the player and stores it")]
    public bool IsAbsorbEffectActive;

    /// <summary>Kinds of action the player's items unlock at this moment.</summary>
    [FieldOffset(0x134)]
    [Source("91AA60 sets a bit for each kind of action unlock found in the inventory")]
    public uint ActionUnlockFlags;

    /// <summary>ActionUnlockFlags of the frame before.</summary>
    [FieldOffset(0x138)]
    [Source("91AA60 copies ActionUnlockFlags into it; 923C90 runs when the two differ")]
    public uint PreviousActionUnlockFlags;

    /// <summary>
    /// Allocator used for PendingMoneyMessages.<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x140)]
    [Source("allocator of the list after it, 915E40; 922668 frees an entry with it")]
    public nint PendingMoneyMessagesAllocator;

    /// <summary>List of the pick-up messages for sen on its way to the player. An entry holds the group number, the sum of the sen and the amount the player really got.</summary>
    [FieldOffset(0x148)]
    [Source("921F70 adds an entry when a group of sen drops starts to fly and shows its message through 91FC40 when the first one arrives")]
    public nint PendingMoneyMessages;

    /// <summary>Number of entries in PendingMoneyMessages.</summary>
    [FieldOffset(0x150)]
    [Source("921F70 raises it for a new entry and lowers it when it removes one")]
    public long PendingMoneyMessageCount;

    /// <summary>Number given to the next group of sen drops that flies to the player.</summary>
    [FieldOffset(0x158)]
    [Source("starts at 1 in constructor 9157D0; 921F70 gives it to every sen drop of a new group and raises it")]
    public int NextMoneyGroupNumber;

    /// <summary>True while the items in the world are drawn as debug shapes.</summary>
    [FieldOffset(0x15C)]
    [Source("debug menu 916CF0 \"DbgDispDropItem\"; 91A440 draws the lists only while it is set")]
    public bool IsDebugDrawEnabled;

    /// <summary>Handle of the item marked in the debug drawing.</summary>
    [FieldOffset(0x160)]
    [Source("91A440 hands it to the drawing function 915FB0, which compares it with each item handle")]
    public int DebugSelectedItem;

    /// <summary>Debug menu page of the dropped items.</summary>
    [FieldOffset(0x168)]
    [Source("916CF0 creates the page \"Drop Items\"")]
    public nint DroppedItemsDebugMenu;

    /// <summary>Debug menu page of the treasure items.</summary>
    [FieldOffset(0x170)]
    [Source("916CF0 creates the page \"Treasure Items\"")]
    public nint TreasureItemsDebugMenu;

    /// <summary>Debug menu page of the items on corpses.</summary>
    [FieldOffset(0x178)]
    [Source("916CF0 creates the page \"Corpse Items\"")]
    public nint EnemyDropsDebugMenu;

    /// <summary>Debug menu page of the resource items.</summary>
    [FieldOffset(0x180)]
    [Source("916CF0 creates the page \"ResourceItem\"")]
    public nint ResourceItemsDebugMenu;

    /// <summary>Debug menu page of the sen drops.</summary>
    [FieldOffset(0x188)]
    [Source("916CF0 creates the page \"Money\"")]
    public nint MoneyDropsDebugMenu;

    /// <summary>True while the reach check of resource items is drawn.</summary>
    [FieldOffset(0x191)]
    [Source("debug menu 916CF0 \"ResourceItemDispActivationCheck\"; 91A440 passes it to 923190")]
    public bool IsResourceItemDrawEnabled;
}
