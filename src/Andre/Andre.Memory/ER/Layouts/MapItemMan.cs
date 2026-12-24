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

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Item pop-ups waiting to be shown.</summary>
    [FieldOffset(0x148)]
    [Source("number of 16-byte entries sent to the item get menu")]
    public long PendingPopupCount;

    [FieldOffset(0x150)]
    [Source("allocator of the list after it")]
    public DLAllocator* PickupRequestAllocator;

    /// <summary>Linked list of items the player picked up in another player's world and that wait for the host's answer.</summary>
    [FieldOffset(0x158)]
    [Source("an entry (age and item handle) is added when a guest picks up an item and the request is sent to the host; removed by the host's answer, after 60 seconds or without a session")]
    public nint PickupRequests;

    [FieldOffset(0x160)]
    [Source("size of that list")]
    public long PickupRequestCount;

    [FieldOffset(0x168)]
    public byte Unk_168;

    [FieldOffset(0x16C)]
    public uint Unk_16C;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x198)]
    public ulong Unk_198;

    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;
}
