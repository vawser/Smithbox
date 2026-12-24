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

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    /// <summary>Number given to the last item handed out directly by a script or drop.</summary>
    [FieldOffset(0x24)]
    [Source("581800 (_RequestRegistGetItem) gives this plus 1 to an item given directly and stores that number; 5769D0 and 575B90 too")]
    public int LastGetItemNumber;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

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

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0x3E0)]
    public ulong Unk_3E0;

    /// <summary>Memory the network messages about items are built in.</summary>
    [FieldOffset(0x3E8)]
    [Source("5785A0, 57F7A0 and 575810 build network messages in it")]
    public nint SendBuffer;

    /// <summary>Size of SendBuffer in bytes.</summary>
    [FieldOffset(0x3F0)]
    [Source("56E5B0 sets 2800h and allocates SendBuffer with it")]
    public int SendBufferSize;

    [FieldOffset(0x3F4)]
    public uint Unk_3F4;

    [FieldOffset(0x3F8)]
    public ulong Unk_3F8;

    [FieldOffset(0x400)]
    public ulong Unk_400;

    [FieldOffset(0x408)]
    public ulong Unk_408;

    [FieldOffset(0x410)]
    public ulong Unk_410;

    [FieldOffset(0x418)]
    public ulong Unk_418;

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

    [FieldOffset(0x43A)]
    public ushort Unk_43A;

    [FieldOffset(0x43C)]
    public byte Unk_43C;

    /// <summary>True while items received from the host are being added.</summary>
    [FieldOffset(0x43D)]
    [Source("57ED00 sets it while it adds the items the host sent, 57B090 checks it")]
    public bool IsApplyingHostItems;

    [FieldOffset(0x440)]
    public ulong Unk_440;

    [FieldOffset(0x448)]
    public ulong Unk_448;

    [FieldOffset(0x450)]
    public ulong Unk_450;

    [FieldOffset(0x458)]
    public ulong Unk_458;

    [FieldOffset(0x460)]
    public ulong Unk_460;

    [FieldOffset(0x468)]
    public ulong Unk_468;

    [FieldOffset(0x470)]
    public ulong Unk_470;

    [FieldOffset(0x478)]
    public ulong Unk_478;

    [FieldOffset(0x480)]
    public ulong Unk_480;

    [FieldOffset(0x488)]
    public ulong Unk_488;

    [FieldOffset(0x490)]
    public ulong Unk_490;

    [FieldOffset(0x498)]
    public ulong Unk_498;

    [FieldOffset(0x4A0)]
    public ulong Unk_4A0;

    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    [FieldOffset(0x4B0)]
    public ulong Unk_4B0;

    [FieldOffset(0x4B8)]
    public ulong Unk_4B8;

    [FieldOffset(0x4C0)]
    public byte Unk_4C0;

    [FieldOffset(0x4C8)]
    public ulong Unk_4C8;

    [FieldOffset(0x4D0)]
    public ulong Unk_4D0;

    [FieldOffset(0x4D8)]
    public ulong Unk_4D8;

    [FieldOffset(0x4E8)]
    public ulong Unk_4E8;

    [FieldOffset(0x4F0)]
    public ulong Unk_4F0;

    [FieldOffset(0x4F8)]
    public ulong Unk_4F8;

    [FieldOffset(0x500)]
    public ulong Unk_500;

    [FieldOffset(0x508)]
    public ulong Unk_508;

    [FieldOffset(0x510)]
    public ulong Unk_510;

    [FieldOffset(0x518)]
    public ulong Unk_518;

    [FieldOffset(0x528)]
    public ulong Unk_528;

    [FieldOffset(0x530)]
    public ulong Unk_530;

    [FieldOffset(0x538)]
    public ulong Unk_538;

    [FieldOffset(0x548)]
    public ulong Unk_548;

    [FieldOffset(0x550)]
    public ulong Unk_550;

    [FieldOffset(0x558)]
    public ulong Unk_558;

    [FieldOffset(0x568)]
    public ulong Unk_568;

    [FieldOffset(0x570)]
    public ulong Unk_570;

    [FieldOffset(0x578)]
    public ulong Unk_578;

    [FieldOffset(0x588)]
    public ulong Unk_588;

    [FieldOffset(0x590)]
    public ulong Unk_590;

    [FieldOffset(0x598)]
    public ulong Unk_598;

    [FieldOffset(0x5A8)]
    public ulong Unk_5A8;

    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;

    [FieldOffset(0x5B8)]
    public ulong Unk_5B8;

    [FieldOffset(0x5C8)]
    public uint Unk_5C8;

    [FieldOffset(0x5CC)]
    public uint Unk_5CC;

    [FieldOffset(0x5D0)]
    public float Unk_5D0;

    [FieldOffset(0x5D4)]
    public byte Unk_5D4;

    [FieldOffset(0x5D8)]
    public uint Unk_5D8;

    [FieldOffset(0x610)]
    public ulong Unk_610;

    [FieldOffset(0x618)]
    public ulong Unk_618;

    [FieldOffset(0x620)]
    public ulong Unk_620;

    [FieldOffset(0x628)]
    public ulong Unk_628;

    [FieldOffset(0x630)]
    public ulong Unk_630;

    [FieldOffset(0x639)]
    public byte Unk_639;

    [FieldOffset(0x63A)]
    public byte Unk_63A;
}
