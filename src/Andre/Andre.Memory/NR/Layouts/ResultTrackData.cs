using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ResultTrackData</summary>
[GameClass("CS::ResultTrackData", Vtable = 0x2C81AD0, Size = 0xAFA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAFA0)]
public unsafe struct ResultTrackData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The record this track belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("constructor argument; every function here checks its IsRecording")]
    public ResultGameData* Owner;

    /// <summary>Details of items kept beside the track.</summary>
    [FieldOffset(0x10)]
    [Source("BE7D90 stores ResultGameData+8A8; BEA930 adds the owner names of items to it (BE2900), BEAFD0 empties it")]
    public nint ItemDetails;

    /// <summary>Version of the record.</summary>
    [FieldOffset(0x18)]
    [Source("BEAFD0 writes 9, BE8310 reads older versions differently")]
    public int Version;

    /// <summary>Number of the expedition.</summary>
    [FieldOffset(0x1C)]
    [Source("BEAFD0 gets it from ResultGameData NextRunId")]
    public int RunId;

    /// <summary>Number of entries at PlayAreas.</summary>
    [FieldOffset(0x20)]
    [Source("BEA2A0 counts it up, at most 8")]
    public byte PlayAreaCount;

    /// <summary>First of 8 entries of 18h bytes for the circles of the Night's Tide.</summary>
    [FieldOffset(0x24)]
    [Source("BEA2A0 adds one when the play area manager 691270 starts a new circle")]
    public ResultPlayArea PlayAreas;

    /// <summary>Play mode the map was made for.</summary>
    [FieldOffset(0xE4)]
    [Source("BEAFD0 copies it from GameMan MapPatternPlayMode (6AD850)")]
    public int MapPatternPlayMode;

    /// <summary>Which map picture was shown.</summary>
    [FieldOffset(0xE8)]
    [Source("BEAFD0 copies it from the world map")]
    public byte MapKind;

    /// <summary>Number of entries at Points.</summary>
    [FieldOffset(0xEA)]
    [Source("BEC870 counts it up, at most 256")]
    public ushort PointCount;

    /// <summary>First of 256 entries of 18h bytes for the icons of the map.</summary>
    [FieldOffset(0xEC)]
    [Source("BEC870 adds one when a world map point shows an icon")]
    public ResultMapPoint Points;

    [FieldOffset(0x18F0)]
    [Source("first member of the map at 18F8")]
    public nint PointIndexAllocator;

    /// <summary>Map from a point and its icon kind to the entry in Points.</summary>
    [FieldOffset(0x18F8)]
    [Source("BEC870 looks a point and its icon kind up here first")]
    public nint PointIndex;

    [FieldOffset(0x1900)]
    [Source("element count of the map at PointIndex")]
    public long PointIndexCount;

    /// <summary>Number of entries at MapPieces.</summary>
    [FieldOffset(0x1908)]
    [Source("BEAFD0 stores how many it copied")]
    public ushort MapPieceCount;

    /// <summary>First of 128 entries of 0Ch bytes for the pieces the map is made of.</summary>
    [FieldOffset(0x190C)]
    [Source("vtable of an embedded CS::ResultTrackData+190C, whose own fields aren't traced")]
    public nint MapPieces;

    /// <summary>Path walked by the local player.</summary>
    [FieldOffset(0x1F10)]
    [Source("BEB630 passes 0 and MainPlayer to BEC340; 3 entries of 10h bytes in a row")]
    public ResultPath Path1;

    /// <summary>Path walked by the second player.</summary>
    [FieldOffset(0x1F20)]
    [Source("BEB630 passes 1 and the second player of ResultGameData to BEC340")]
    public ResultPath Path2;

    /// <summary>Path walked by the third player.</summary>
    [FieldOffset(0x1F30)]
    [Source("BEB630 passes 2 and the third player of ResultGameData to BEC340")]
    public ResultPath Path3;

    /// <summary>Number of entries at Events.</summary>
    [FieldOffset(0x1F40)]
    [Source("BEA3F0 counts it up and stops at 999")]
    public ushort EventCount;

    /// <summary>First of 1000 entries of 1Ch bytes for the events of the expedition.</summary>
    [FieldOffset(0x1F44)]
    [Source("BEA3F0 adds one for a message of UserDispLogParam")]
    public ResultEvent Events;

    /// <summary>Number of entries at Items.</summary>
    [FieldOffset(0x8CA4)]
    [Source("BEC1B0 counts it up; BEA3F0 stops at 49")]
    public ushort ItemCount;

    /// <summary>First of 50 entries of 50h bytes for the items named by events.</summary>
    [FieldOffset(0x8CA8)]
    [Source("BEC1B0 copies an item that belongs to an event")]
    public ResultItem Items;

    [FieldOffset(0x9C48)]
    [Source("first member of the set at 9C50")]
    public nint ItemIdsAllocator;

    /// <summary>IDs of the items recorded so far.</summary>
    [FieldOffset(0x9C50)]
    [Source("BEA3F0 skips an event when its item is already in it, BEC1B0 adds the ID")]
    public nint ItemIds;

    [FieldOffset(0x9C58)]
    [Source("element count of the set at ItemIds")]
    public long ItemIdCount;

    /// <summary>Number of entries at OwnedItems.</summary>
    [FieldOffset(0x9C60)]
    [Source("BEA930 counts it up, at most 60")]
    public ushort OwnedItemCount;

    /// <summary>First of 60 entries of 30h bytes for weapons that came from another player.</summary>
    [FieldOffset(0x9C68)]
    [Source("BEA930 fills it from the data of the CSDeathBoxManager")]
    public ResultOwnedItem OwnedItems;

    [FieldOffset(0xA7A8)]
    [Source("first member of the map at A7B0")]
    public nint OwnedItemIndexAllocator;

    /// <summary>Map from the unique ID of an item to the entry in OwnedItems.</summary>
    [FieldOffset(0xA7B0)]
    [Source("BEA930 looks an item's unique ID up here first")]
    public nint OwnedItemIndex;

    [FieldOffset(0xA7B8)]
    [Source("element count of the map at OwnedItemIndex")]
    public long OwnedItemIndexCount;

    /// <summary>Effects and relics of the local player.</summary>
    [FieldOffset(0xA7C0)]
    [Source("BE9940 returns it by the number of the player in ResultGameData, where 0 is the local player (211350); 3 entries of 27Ch bytes in a row")]
    public ResultPlayerEffects Effects1;

    /// <summary>Effects and relics of the second player.</summary>
    [FieldOffset(0xAA3C)]
    [Source("BE9940")]
    public ResultPlayerEffects Effects2;

    /// <summary>Effects and relics of the third player.</summary>
    [FieldOffset(0xACB8)]
    [Source("BE9940")]
    public ResultPlayerEffects Effects3;

    /// <summary>Points to Effects1.</summary>
    [FieldOffset(0xAF38)]
    [Source("BE9FE0, BEA100 and BEAC90 write through it")]
    public ResultPlayerEffects* Effects1Pointer;

    /// <summary>Points to Effects2.</summary>
    [FieldOffset(0xAF40)]
    [Source("same array")]
    public ResultPlayerEffects* Effects2Pointer;

    /// <summary>Points to Effects3.</summary>
    [FieldOffset(0xAF48)]
    [Source("same array")]
    public ResultPlayerEffects* Effects3Pointer;

    [FieldOffset(0xAF50)]
    [Source("first member of the set at AF58")]
    public nint EventIdsAllocator;

    /// <summary>UserDispLogParam rows recorded so far.</summary>
    [FieldOffset(0xAF58)]
    [Source("BEA3F0 skips events that may only be recorded once when their ID is in it")]
    public nint EventIds;

    [FieldOffset(0xAF60)]
    [Source("element count of the set at EventIds")]
    public long EventIdCount;

    /// <summary>Map point at which the next check starts.</summary>
    [FieldOffset(0xAF68)]
    [Source("BEB8D0 looks at 20 map points a frame and stores where it stopped")]
    public int NextPointIndex;

    /// <summary>Seconds since the last step in Path1.</summary>
    [FieldOffset(0xAF6C)]
    [Source("BEB630 adds the frame time, records MainPlayer when it passes GameSystemCommonParam retryPointAreaRadius and takes that value off again")]
    public float OwnPathTimer;

    /// <summary>Seconds since the last step in Path2 and Path3.</summary>
    [FieldOffset(0xAF70)]
    [Source("BEB630 adds the frame time, records the other two players when it passes GameSystemCommonParam unknown_B0 and takes that value off again")]
    public float OtherPathTimer;

    /// <summary>The expedition is longer than the record allows.</summary>
    [FieldOffset(0xAF74)]
    [Source("BEB630 sets it and stops recording once PlayTime passes GameSystemCommonParam sessionTimeLimit in minutes")]
    public bool IsTimeUp;
}
