using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MapItemManImpl</summary>
[GameClass("CS::MapItemManImpl", Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct MapItemMan
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::MapItemManImpl.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Number given to the next dropped item.</summary>
    [FieldOffset(0x8)]
    [Source("A4D260 uses and raises it when a type 1 item is created")]
    public int NextDroppedItemNumber;

    /// <summary>Number given to the next treasure item.</summary>
    [FieldOffset(0xC)]
    [Source("A4D4B0 uses and raises it when a type 3 item is created")]
    public int NextTreasureItemNumber;

    /// <summary>Number given to the next item left by a destroyed enemy.</summary>
    [FieldOffset(0x10)]
    [Source("A4D140 uses and raises it when a type 2 item is created")]
    public int NextEnemyDropNumber;

    /// <summary>Number of items in the dropped item list, up to 30.</summary>
    [FieldOffset(0x14)]
    [Source("A4D260 adds one, and first removes the oldest items while it is 30 or more; A4DAE0 takes one off")]
    public int DroppedItemCount;

    /// <summary>Number given to the next item left by an object.</summary>
    [FieldOffset(0x18)]
    [Source("A4D390 uses and raises it when a type 4 item is created")]
    public int NextAssetDropNumber;

    /// <summary>Newest dropped item.</summary>
    [FieldOffset(0x20)]
    [Source("A4D260 puts new type 1 items in at the head")]
    public DroppedItemNode* FirstDroppedItem;

    /// <summary>Oldest dropped item.</summary>
    [FieldOffset(0x28)]
    [Source("tail of the same list; A4D260 removes it when the list is full")]
    public DroppedItemNode* LastDroppedItem;

    /// <summary>Newest item placed by a map's Treasure events.</summary>
    [FieldOffset(0x30)]
    [Source("A4D4B0 puts new type 3 items in at the head")]
    public TreasureItemNode* FirstTreasureItem;

    [FieldOffset(0x38)]
    [Source("tail of the same list, set by A4D4B0")]
    public TreasureItemNode* LastTreasureItem;

    /// <summary>Newest item left by a destroyed enemy. The items are built like the treasure items.</summary>
    [FieldOffset(0x40)]
    [Source("A4D140 puts new type 2 items in at the head; A48840, run for a character (752780), makes that type")]
    public TreasureItemNode* FirstEnemyDrop;

    /// <summary>Oldest item left by a destroyed enemy.</summary>
    [FieldOffset(0x48)]
    [Source("A4D140 sets it for the first item, A4D720 clears it")]
    public TreasureItemNode* LastEnemyDrop;

    /// <summary>Newest item left by an object.</summary>
    [FieldOffset(0x50)]
    [Source("A4D390 puts new type 4 items in at the head; A48D30, run for an asset (BD6270), makes that type")]
    public TreasureItemNode* FirstAssetDrop;

    /// <summary>Oldest item left by an object.</summary>
    [FieldOffset(0x58)]
    [Source("A4D390 sets it for the first item, A4D720 clears it")]
    public TreasureItemNode* LastAssetDrop;

    /// <summary>First dropped item that waits for the save to finish before it appears.</summary>
    [FieldOffset(0x68)]
    [Source("A4A570 goes through entries of B0 bytes and creates each with A4D030 once B8FA70 says SavesCompleted reached the entry's number, or when other players are in the session")]
    public nint WaitingDropsBegin;

    /// <summary>End of the dropped items waiting for the save.</summary>
    [FieldOffset(0x70)]
    [Source("A4A570")]
    public nint WaitingDropsEnd;

    /// <summary>Item pop-ups waiting to be shown, 12 bytes each, starting with the item ID.</summary>
    [FieldOffset(0x80)]
    [Source("A4E890 hands the first PendingPopupCount entries of 12 bytes to CSItemGetMenuMan D163F0 and removes them")]
    public fixed byte PendingPopups[80];

    /// <summary>Number of item pop-ups waiting to be shown.</summary>
    [FieldOffset(0xD0)]
    [Source("A4E890 uses it as the count of the list at PendingPopups")]
    public long PendingPopupCount;

    /// <summary>Shows the items as debug text.</summary>
    [FieldOffset(0xD8)]
    [Source("A4A570 draws all item lists with debug text when it is set")]
    public bool IsDebugDrawEnabled;

    /// <summary>Item picked in the debug menu.</summary>
    [FieldOffset(0xDC)]
    [Source("A4A570 hands it to the debug drawing")]
    public int DebugSelectedItem;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;
}
