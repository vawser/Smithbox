using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MapItemManImpl. All items lying in the world: dropped by players, from treasures, enemies and assets, and those held by a collector.</summary>
[GameClass("CS::MapItemManImpl", Vtable = 0x2C234C0, Size = 0x640)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x640)]
public unsafe struct MapItemMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number given to the last dropped item.</summary>
    [FieldOffset(0x8)]
    [Source("5808A0 gives this plus 1 to a new dropped item and stores that number")]
    public int LastDroppedItemNumber;

    /// <summary>Number given to the last treasure item.</summary>
    [FieldOffset(0xC)]
    [Source("5803C0 gives this plus 1 to a new treasure item and stores that number")]
    public int LastTreasureItemNumber;

    /// <summary>Number given to the last enemy drop.</summary>
    [FieldOffset(0x10)]
    [Source("5803C0 gives this plus 1 to a new enemy drop and stores that number")]
    public int LastEnemyDropNumber;

    /// <summary>Number given to the last asset drop.</summary>
    [FieldOffset(0x14)]
    [Source("5803C0 gives this plus 1 to a new asset drop and stores that number")]
    public int LastAssetDropNumber;

    /// <summary>Number given to the last collector item.</summary>
    [FieldOffset(0x18)]
    [Source("5803C0 gives this plus 1 to a new collector item and stores that number")]
    public int LastCollectorDropNumber;

    /// <summary>Number given to the last item dropped by this player.</summary>
    [FieldOffset(0x1C)]
    [Source("574B50 gives this plus 1 and the player number to an item the local player drops")]
    public int LastOwnDroppedItemNumber;

    /// <summary>Number given to the last treasure item created by this player.</summary>
    [FieldOffset(0x20)]
    [Source("576F00 and 581B20 give this plus 1 and the player number to an item of kind 3")]
    public int LastOwnTreasureNumber;

    /// <summary>Number given to the last item handed out directly by a script or drop.</summary>
    [FieldOffset(0x24)]
    [Source("581800 (_RequestRegistGetItem) gives this plus 1 to an item given directly and stores that number; 5769D0 and 575B90 too")]
    public int LastGetItemNumber;

    /// <summary>Number given to the last asset drop created by this player.</summary>
    [FieldOffset(0x28)]
    [Source("576470 gives this plus 1 and the player number to an item of kind 4")]
    public int LastOwnAssetDropNumber;

    /// <summary>Number given to the last collector item created by this player.</summary>
    [FieldOffset(0x2C)]
    [Source("576110 gives this plus 1 and the player number to an item of kind 6")]
    public int LastOwnCollectorDropNumber;

    /// <summary>Number of items in the dropped item list, at most 30.</summary>
    [FieldOffset(0x30)]
    [Source("5808A0 removes the oldest dropped item when it reaches 30")]
    public int DroppedItemCount;

    /// <summary>Newest item dropped by a player.</summary>
    [FieldOffset(0x38)]
    [Source("5808A0 puts new items in at the head")]
    public DroppedItemNode* FirstDroppedItem;

    /// <summary>Oldest item dropped by a player.</summary>
    [FieldOffset(0x40)]
    [Source("5808A0 removes this one when the list is full")]
    public DroppedItemNode* LastDroppedItem;

    /// <summary>Newest item placed by a map's Treasure events.</summary>
    [FieldOffset(0x48)]
    [Source("5803C0 puts items of kind 3 in at the head")]
    public TreasureItemNode* FirstTreasureItem;

    /// <summary>Oldest item placed by a map's Treasure events.</summary>
    [FieldOffset(0x50)]
    [Source("5803C0; 5785A0 sends the list from here")]
    public TreasureItemNode* LastTreasureItem;

    /// <summary>Newest item left by a defeated character.</summary>
    [FieldOffset(0x58)]
    [Source("5803C0 puts items of kind 2 in at the head")]
    public EnemyDropNode* FirstEnemyDrop;

    /// <summary>Oldest item left by a defeated character.</summary>
    [FieldOffset(0x60)]
    [Source("5803C0; 5785A0 sends the list from here")]
    public EnemyDropNode* LastEnemyDrop;

    /// <summary>Newest item given by an asset, from breaking it or gathering it.</summary>
    [FieldOffset(0x68)]
    [Source("5803C0 puts items of kind 4 in at the head")]
    public AssetDropNode* FirstAssetDrop;

    /// <summary>Oldest item given by an asset.</summary>
    [FieldOffset(0x70)]
    [Source("5803C0; 5785A0 sends the list from here")]
    public AssetDropNode* LastAssetDrop;

    /// <summary>Newest item of the collector list.</summary>
    [FieldOffset(0x78)]
    [Source("5803C0 puts items of the last kind in at the head")]
    public CollectorDropNode* FirstCollectorDrop;

    /// <summary>Oldest item of the collector list.</summary>
    [FieldOffset(0x80)]
    [Source("5803C0; 5785A0 sends the list from here")]
    public CollectorDropNode* LastCollectorDrop;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x88)]
    [Source("first member of the vector at 90")]
    public nint WaitingDropAllocator;

    /// <summary>First item dropped by the player that waits for the save to finish before it appears.</summary>
    [FieldOffset(0x90)]
    [Source("574B50 adds C8h bytes for each item the local player drops; 578B80 creates the item once the save with the number at +C0 of the entry is finished")]
    public nint WaitingDropsBegin;

    /// <summary>End of the dropped items waiting for the save.</summary>
    [FieldOffset(0x98)]
    [Source("574B50, 578B80")]
    public nint WaitingDropsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0xA0)]
    [Source("574B50 compares WaitingDropsEnd with it")]
    public nint WaitingDropsCapacityEnd;

    /// <summary>Menu job of the item message on the screen.</summary>
    [FieldOffset(0xA8)]
    [Source("583660 asks 867550 whether the popup menu still runs it before it shows the next item popups")]
    public nint PopupJob;

    /// <summary>Number of the menu job, used to tell whether it is still the same one.</summary>
    [FieldOffset(0xB0)]
    [Source("second half of the value at A8, cleared with it in 583660")]
    public long PopupJobSerial;

    /// <summary>Item popups waiting to be shown.</summary>
    [FieldOffset(0xB8)]
    [Source("583660 walks PendingPopupCount entries of 50h bytes here")]
    public fixed byte PendingPopups[808];

    /// <summary>Item popups waiting to be shown.</summary>
    [FieldOffset(0x3E0)]
    [Source("583660 shows and removes the entries, 5816C0 adds one")]
    public long PendingPopupCount;

    /// <summary>Memory the network messages about items are built in.</summary>
    [FieldOffset(0x3E8)]
    [Source("5785A0, 57F7A0 and 575810 build network messages in it")]
    public nint SendBuffer;

    /// <summary>Size of SendBuffer in bytes.</summary>
    [FieldOffset(0x3F0)]
    [Source("56E5B0 sets 2800h and allocates SendBuffer with it")]
    public int SendBufferSize;

    /// <summary>Bytes one message with the list of items may hold.</summary>
    [FieldOffset(0x3F4)]
    [Source("56E5B0 copies SendBufferSize; 57F7A0 starts a new message when the item list reaches it")]
    public int MaxItemListMessageSize;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x3F8)]
    [Source("first member of the vector at 400")]
    public nint AutoPickupAllocator;

    /// <summary>First handle of the items picked up without pressing a button.</summary>
    [FieldOffset(0x400)]
    [Source("571C50 adds the handle of a goods item in reach that the player already carries and can hold more of; 5724A0 picks all of them up (575490)")]
    public nint AutoPickupItemsBegin;

    /// <summary>End of the handles of the items picked up without pressing a button.</summary>
    [FieldOffset(0x408)]
    [Source("571C50, 5724A0")]
    public nint AutoPickupItemsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x410)]
    [Source("571C50")]
    public nint AutoPickupItemsCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x418)]
    [Source("first member of the vector at 420")]
    public nint OwnDroppedItemsAllocator;

    /// <summary>First handle of the items this player dropped.</summary>
    [FieldOffset(0x420)]
    [Source("5808A0 adds the handle of each item the local player drops")]
    public nint OwnDroppedItemsBegin;

    /// <summary>End of the handles of the items this player dropped.</summary>
    [FieldOffset(0x428)]
    [Source("5808A0; at most 30 handles")]
    public nint OwnDroppedItemsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x430)]
    [Source("5808A0")]
    public nint OwnDroppedItemsCapacityEnd;

    /// <summary>Number given to the next request sent to the host.</summary>
    [FieldOffset(0x438)]
    [Source("575490 and 575810 put it in a pick-up request sent to the host and count up")]
    public ushort NextRequestNumber;

    /// <summary>Number of the last message about items covered by the list from the host, FFFFh for none.</summary>
    [FieldOffset(0x43A)]
    [Source("5747A0 takes it from the message that ends the item list, 57D640 skips messages up to it; 5738A0 and 573D80 set FFFFh")]
    public ushort LastHostMessageNumber;

    /// <summary>True once the full list of items has come from the host.</summary>
    [FieldOffset(0x43C)]
    [Source("5747A0 sets it when the host's item list is complete; the join step DCECD0 waits for it for 30 seconds (5730F0)")]
    public bool HasReceivedHostItems;

    /// <summary>True while items received from the host are being added.</summary>
    [FieldOffset(0x43D)]
    [Source("57ED00 sets it while it adds the items the host sent, 57B090 checks it")]
    public bool IsApplyingHostItems;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x440)]
    [Source("first member of the vector at 448")]
    public nint DropRequestAllocator;

    /// <summary>First new item sent to the host and not confirmed yet.</summary>
    [FieldOffset(0x448)]
    [Source("57FDE0 sends an item to the host and keeps C8h bytes of it here; sent again by 582610 when the host changes")]
    public nint DropRequestsBegin;

    /// <summary>End of the new items not confirmed by the host yet.</summary>
    [FieldOffset(0x450)]
    [Source("57FDE0; 57D640 removes entries that got too old")]
    public nint DropRequestsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x458)]
    [Source("57FDE0")]
    public nint DropRequestsCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x460)]
    [Source("first member of the vector at 468")]
    public nint PickupRequestAllocator;

    /// <summary>First pick-up asked from the host and not answered yet.</summary>
    [FieldOffset(0x468)]
    [Source("575490 sends message 6 to the host and keeps the item handle, amount and age here (0Ch bytes); 57E8F0 removes the entry on the answer")]
    public nint PickupRequestsBegin;

    /// <summary>End of the pick-ups not answered by the host yet.</summary>
    [FieldOffset(0x470)]
    [Source("575490, 57E8F0; 57D640 removes entries that got too old")]
    public nint PickupRequestsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x478)]
    [Source("575490")]
    public nint PickupRequestsCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x480)]
    [Source("first member of the vector at 488")]
    public nint VisibilityRequestAllocator;

    /// <summary>First request to show or hide items not confirmed yet.</summary>
    [FieldOffset(0x488)]
    [Source("577630 (one item) and 57FC50 (all items of an owner) ask the host to show or hide items and keep 18h bytes here")]
    public nint VisibilityRequestsBegin;

    /// <summary>End of the requests to show or hide items.</summary>
    [FieldOffset(0x490)]
    [Source("577630, 57FC50; 57D640 removes entries that got too old")]
    public nint VisibilityRequestsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x498)]
    [Source("577630, 57FC50")]
    public nint VisibilityRequestsCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x4A0)]
    [Source("first member of the vector at 4A8")]
    public nint ShareRequestAllocator;

    /// <summary>First request to open a player's own item to everyone, not confirmed yet.</summary>
    [FieldOffset(0x4A8)]
    [Source("575810 asks the host to clear the player number of an item (flags 180h, 57CF30) and keeps 8 bytes here")]
    public nint ShareRequestsBegin;

    /// <summary>End of the requests to open an item to everyone.</summary>
    [FieldOffset(0x4B0)]
    [Source("575810; 57D640 removes entries that got too old")]
    public nint ShareRequestsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x4B8)]
    [Source("575810")]
    public nint ShareRequestsCapacityEnd;

    /// <summary>True while open requests are sent again after the host changed.</summary>
    [FieldOffset(0x4C0)]
    [Source("5738A0 and 573D80 set it while they send the open requests again; 575490, 575810, 577630 and 57FDE0 then don't add them a second time")]
    public bool IsResendingRequests;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x4C8)]
    [Source("first member of the vector at 4D0")]
    public nint EarlyAddedItemAllocator;

    /// <summary>First new item announced by a player who isn't known as the host yet.</summary>
    [FieldOffset(0x4D0)]
    [Source("57EF30 keeps a new item (D0h bytes with the sender's ID) when the sender isn't the known host; 5738A0 applies the entries of the new host")]
    public nint EarlyAddedItemsBegin;

    /// <summary>End of the items announced early.</summary>
    [FieldOffset(0x4D8)]
    [Source("57EF30, 5738A0; 57D640 removes entries that got too old")]
    public nint EarlyAddedItemsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x4E0)]
    [Source("57EF30")]
    public nint EarlyAddedItemsCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x4E8)]
    [Source("first member of the vector at 4F0")]
    public nint EarlyRemovedItemAllocator;

    /// <summary>First removed item announced by a player who isn't known as the host yet.</summary>
    [FieldOffset(0x4F0)]
    [Source("57D640 keeps the sender's ID, item handle and age (10h bytes) when the sender isn't the known host; 5738A0 applies them")]
    public nint EarlyRemovedItemsBegin;

    /// <summary>End of the removed items announced early.</summary>
    [FieldOffset(0x4F8)]
    [Source("57D640, 5738A0")]
    public nint EarlyRemovedItemsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x500)]
    [Source("57D640")]
    public nint EarlyRemovedItemsCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x508)]
    [Source("first member of the vector at 510")]
    public nint EarlyVisibilityChangeAllocator;

    /// <summary>First change of shown items announced by a player who isn't known as the host yet.</summary>
    [FieldOffset(0x510)]
    [Source("57EB00 keeps 20h bytes when the sender isn't the known host; 5738A0 shows or hides the items (57CDD0)")]
    public nint EarlyVisibilityChangesBegin;

    /// <summary>End of the early changes of shown items.</summary>
    [FieldOffset(0x518)]
    [Source("57EB00, 5738A0")]
    public nint EarlyVisibilityChangesEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x520)]
    [Source("57EB00")]
    public nint EarlyVisibilityChangesCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x528)]
    [Source("first member of the vector at 530")]
    public nint EarlySharedItemAllocator;

    /// <summary>First item opened to everyone by a player who isn't known as the host yet.</summary>
    [FieldOffset(0x530)]
    [Source("57D640 keeps the sender's ID, item handle and age (10h bytes) when the sender isn't the known host; 5738A0 opens the items to everyone (57CF30)")]
    public nint EarlySharedItemsBegin;

    /// <summary>End of the items opened to everyone early.</summary>
    [FieldOffset(0x538)]
    [Source("57D640, 5738A0")]
    public nint EarlySharedItemsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x540)]
    [Source("57D640")]
    public nint EarlySharedItemsCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x548)]
    [Source("first member of the vector at 550")]
    public nint EarlyDropRequestAllocator;

    /// <summary>First new item sent by a guest before this player became the host.</summary>
    [FieldOffset(0x550)]
    [Source("57F360 keeps a guest's new item (D0h bytes) while this player isn't the host; 573D80 creates them when the player becomes the host")]
    public nint EarlyDropRequestsBegin;

    /// <summary>End of the new items sent early by guests.</summary>
    [FieldOffset(0x558)]
    [Source("57F360, 573D80")]
    public nint EarlyDropRequestsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x560)]
    [Source("57F360")]
    public nint EarlyDropRequestsCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x568)]
    [Source("first member of the vector at 570")]
    public nint EarlyPickupRequestAllocator;

    /// <summary>First pick-up asked by a guest before this player became the host.</summary>
    [FieldOffset(0x570)]
    [Source("57D640 keeps the sender's ID, item handle and age (10h bytes) while this player isn't the host; 573D80 answers them")]
    public nint EarlyPickupRequestsBegin;

    /// <summary>End of the pick-ups asked early by guests.</summary>
    [FieldOffset(0x578)]
    [Source("57D640, 573D80")]
    public nint EarlyPickupRequestsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x580)]
    [Source("57D640")]
    public nint EarlyPickupRequestsCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x588)]
    [Source("first member of the vector at 590")]
    public nint EarlyVisibilityRequestAllocator;

    /// <summary>First request of a guest to show or hide items before this player became the host.</summary>
    [FieldOffset(0x590)]
    [Source("57D640 and 57F160 keep 20h bytes while this player isn't the host; 573D80 applies them")]
    public nint EarlyVisibilityRequestsBegin;

    /// <summary>End of the early requests to show or hide items.</summary>
    [FieldOffset(0x598)]
    [Source("57D640, 57F160, 573D80")]
    public nint EarlyVisibilityRequestsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x5A0)]
    [Source("57F160")]
    public nint EarlyVisibilityRequestsCapacityEnd;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x5A8)]
    [Source("first member of the vector at 5B0")]
    public nint EarlyShareRequestAllocator;

    /// <summary>First request of a guest to open an item to everyone before this player became the host.</summary>
    [FieldOffset(0x5B0)]
    [Source("57D640 keeps the sender's ID, item handle and age (10h bytes) while this player isn't the host; 573D80 applies them (57CF30)")]
    public nint EarlyShareRequestsBegin;

    /// <summary>End of the early requests to open an item to everyone.</summary>
    [FieldOffset(0x5B8)]
    [Source("57D640, 573D80")]
    public nint EarlyShareRequestsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x5C0)]
    [Source("57D640")]
    public nint EarlyShareRequestsCapacityEnd;

    /// <summary>Item list whose items are being put on the ground, -1 while waiting.</summary>
    [FieldOffset(0x5C8)]
    [Source("582E20 counts through the five item lists with it, -1 between two rounds")]
    public int GroundCheckList;

    /// <summary>Item of the list the ground check goes on with.</summary>
    [FieldOffset(0x5CC)]
    [Source("582E20 goes on at this item of the list")]
    public int GroundCheckIndex;

    /// <summary>Time until the items near the player are put on the ground again, in seconds.</summary>
    [FieldOffset(0x5D0)]
    [Source("582E20 counts it down and starts a new round at 0, then sets it to 3")]
    public float GroundCheckTimer;

    /// <summary>True while the items in the world are drawn as debug shapes.</summary>
    [FieldOffset(0x5D4)]
    [Source("578B80 draws all lists (5706C0) only when it is set")]
    public bool IsDebugDrawEnabled;

    /// <summary>Handle of the item marked in the debug drawing.</summary>
    [FieldOffset(0x5D8)]
    [Source("578B80 hands it to the drawing function 5706C0 with the item lists")]
    public int DebugSelectedItem;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x610)]
    public ulong Unk_610;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x618)]
    public ulong Unk_618;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x620)]
    public ulong Unk_620;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x628)]
    public ulong Unk_628;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x630)]
    public ulong Unk_630;

    /// <summary>True while the item lot of each item is written in the world.</summary>
    [FieldOffset(0x639)]
    [Source("578B80 and 57BC60 write the item lot at each item only when it is set")]
    public bool IsItemLotTextShown;

    /// <summary>True while the handle of each item is written in the world.</summary>
    [FieldOffset(0x63A)]
    [Source("57BC60 and 578B80 write the text of the item handle (6A1A10) only when it is set")]
    public bool IsItemHandleTextShown;
}
