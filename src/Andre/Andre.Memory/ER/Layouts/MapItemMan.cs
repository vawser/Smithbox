using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MapItemManImpl</summary>
[GameClass("CS::MapItemManImpl", Vtable = 0x2A5F490, Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct MapItemMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number given to the next dropped item.</summary>
    [FieldOffset(0x8)]
    [Source("used and raised when a type 1 item is created")]
    public int NextDroppedItemNumber;

    /// <summary>Number given to the next treasure item.</summary>
    [FieldOffset(0xC)]
    [Source("used and raised when a type 3 item is created")]
    public int NextTreasureItemNumber;

    /// <summary>Number given to the next enemy drop.</summary>
    [FieldOffset(0x10)]
    [Source("used and raised when a type 2 item is created")]
    public int NextEnemyDropNumber;

    /// <summary>Number given to the next asset drop.</summary>
    [FieldOffset(0x14)]
    [Source("used and raised when a type 4 item is created")]
    public int NextAssetDropNumber;

    /// <summary>Number given to the next collector item.</summary>
    [FieldOffset(0x18)]
    [Source("used and raised when a type 5 item is created")]
    public int NextCollectorDropNumber;

    /// <summary>Number of items in the dropped item list, up to 8.</summary>
    [FieldOffset(0x1C)]
    [Source("the oldest dropped item is removed when it reaches 8")]
    public int DroppedItemCount;

    /// <summary>Newest item dropped by a player.</summary>
    [FieldOffset(0x20)]
    [Source("list of type 1 items, created by dropping an item and by the drop event; new items go in at the head")]
    public DroppedItemNode* FirstDroppedItem;

    /// <summary>Oldest item dropped by a player.</summary>
    [FieldOffset(0x28)]
    [Source("tail of the same list; removed when the list is full")]
    public DroppedItemNode* LastDroppedItem;

    /// <summary>Newest item placed by a map's Treasure events.</summary>
    [FieldOffset(0x30)]
    [Source("list of type 3 items, created from MSB Treasure events; new items go in at the head")]
    public TreasureItemNode* FirstTreasureItem;

    [FieldOffset(0x38)]
    [Source("tail of the same list")]
    public TreasureItemNode* LastTreasureItem;

    /// <summary>Newest item left by a defeated character.</summary>
    [FieldOffset(0x40)]
    [Source("list of type 2 items, created once per character from its item lot; new items go in at the head")]
    public EnemyDropNode* FirstEnemyDrop;

    [FieldOffset(0x48)]
    [Source("tail of the same list")]
    public EnemyDropNode* LastEnemyDrop;

    /// <summary>Newest item given by an asset, from breaking it or gathering it.</summary>
    [FieldOffset(0x50)]
    [Source("list of type 4 items, created from AssetEnvironmentGeometryParam break and pick-up item lots; new items go in at the head")]
    public AssetDropNode* FirstAssetDrop;

    [FieldOffset(0x58)]
    [Source("tail of the same list")]
    public AssetDropNode* LastAssetDrop;

    /// <summary>Newest item offered on a sleeping character by the sleep collector effect.</summary>
    [FieldOffset(0x60)]
    [Source("list of type 5 items, created where GameSystemCommonParam.sleepCollector fields are read; new items go in at the head")]
    public CollectorDropNode* FirstCollectorDrop;

    [FieldOffset(0x68)]
    [Source("tail of the same list")]
    public CollectorDropNode* LastCollectorDrop;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x70)]
    [Source("first member of the vector at 78")]
    public nint WaitingDropAllocator;

    /// <summary>First item dropped by the player that waits for the save to finish before it appears.</summary>
    [FieldOffset(0x78)]
    [Source("55BF70 adds 108h bytes for each item the local player drops; 55F840 creates the item once SavesCompleted has reached the save number at +100 of the entry")]
    public nint WaitingDropsBegin;

    /// <summary>End of the dropped items waiting for the save.</summary>
    [FieldOffset(0x80)]
    [Source("55BF70, 55F840")]
    public nint WaitingDropsEnd;

    /// <summary>End of the memory of the same list.</summary>
    [FieldOffset(0x88)]
    [Source("set up with the vector at 78")]
    public nint WaitingDropsCapacityEnd;

    /// <summary>Menu job of the item message on the screen.</summary>
    [FieldOffset(0x90)]
    [Source("5618B0 stores the job it hands to the popup menu; 564B00 asks 80EAF0 whether CSPopupMenu still runs it before it shows the next item popups")]
    public nint PopupJob;

    /// <summary>Number of the menu job, used to tell whether it is still the same one.</summary>
    [FieldOffset(0x98)]
    [Source("second half of the value at 90; 80EAF0 compares it with CSPopupMenu MenuSerial")]
    public long PopupJobSerial;

    /// <summary>Item popups waiting to be shown.</summary>
    [FieldOffset(0xA0)]
    [Source("564B00 walks PendingPopupCount entries of 10h bytes here; 5618B0 adds up to 10")]
    public fixed byte PendingPopups[168];

    /// <summary>Item pop-ups waiting to be shown.</summary>
    [FieldOffset(0x148)]
    [Source("number of 16-byte entries sent to the item get menu")]
    public long PendingPopupCount;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x150)]
    [Source("allocator of the list after it")]
    public nint PickupRequestAllocator;

    /// <summary>Linked list of items the player picked up in another player's world and that wait for the host's answer.</summary>
    [FieldOffset(0x158)]
    [Source("an entry (age and item handle) is added when a guest picks up an item and the request is sent to the host; removed by the host's answer, after 60 seconds or without a session")]
    public nint PickupRequests;

    [FieldOffset(0x160)]
    [Source("size of that list")]
    public long PickupRequestCount;

    /// <summary>True while the items in the world are drawn as debug shapes.</summary>
    [FieldOffset(0x168)]
    [Source("55F840 draws all lists (55B200) only when it is set")]
    public bool IsDebugDrawEnabled;

    /// <summary>Handle of the item marked in the debug drawing.</summary>
    [FieldOffset(0x16C)]
    [Source("55F840 hands it to the drawing function 55B200, which compares it with each item handle")]
    public int DebugSelectedItem;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x198)]
    public ulong Unk_198;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); tested for 0.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;
}
