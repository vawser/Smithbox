using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSWorldGeomManImp points to at 0x48. It has no vtable, so the game doesn't tell its name. The assets of one map block</summary>
[GameClass("CS::CSWorldGeomManImp+48", Size = 0x3C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C0)]
public unsafe struct WorldBlockGeom
{
    /// <summary>Map ID of the block.</summary>
    [FieldOffset(0x0)]
    [Source("constructor BBB2F0 stores it, it is the key in the manager's tree")]
    public uint MapId;

    /// <summary>The map block these assets belong to.</summary>
    [FieldOffset(0x8)]
    [Source("constructor BBB2F0 stores it; map ID, origin and map file are read through it (BC06C0, BF2A60)")]
    public nint BlockInfo;

    /// <summary>Display groups shown now, one bit each.</summary>
    [FieldOffset(0x10)]
    [Source("BC0690 stores the block's shown groups here and keeps the old ones in the next member")]
    public fixed uint DisplayGroups[8];

    /// <summary>Display groups before the last change.</summary>
    [FieldOffset(0x30)]
    [Source("BC0690 copies DisplayGroups here before it changes them")]
    public fixed uint PreviousDisplayGroups[8];

    /// <summary>The block's assets exist and may be used.</summary>
    [FieldOffset(0x1A0)]
    [Source("BC06C0 sets it when the assets were made; BBF560 and BBE380 return at once without it")]
    public bool IsActive;

    /// <summary>Assets that have not reached their wanted detail level yet.</summary>
    [FieldOffset(0x1A8)]
    [Source("BC06C0 starts it at the number of assets, BC1D40 clears it, BC6670 adds 1 for each asset that is not loaded as wanted")]
    public int LevelPendingCount;

    /// <summary>Static assets whose collision is not ready yet.</summary>
    [FieldOffset(0x1AC)]
    [Source("BC6670 adds 1 for each static asset whose collision (+580) is missing or not ready")]
    public int CollisionPendingCount;

    /// <summary>Breakable assets that are not loaded yet.</summary>
    [FieldOffset(0x1B0)]
    [Source("BC6670 adds 1 for each unloaded asset of behaviorType 2 with hp of 0 or more")]
    public int BreakablePendingCount;

    /// <summary>Next asset whose distance and detail level are checked.</summary>
    [FieldOffset(0x1C8)]
    [Source("BC3330 updates the detail level (BE5CD0) of some assets from here on each frame and starts over at the end")]
    public int NextLevelAssetIndex;

    /// <summary>Next asset whose display state is checked.</summary>
    [FieldOffset(0x1CC)]
    [Source("BC1D40 checks the display groups (BE5510) of some assets from here on each frame and starts over at the end")]
    public int NextDisplayAssetIndex;

    /// <summary>Allocator of the asset pointers.</summary>
    [FieldOffset(0x1E0)]
    [Source("destructor BBC1F0 frees the list after it with it")]
    public nint AssetPointersAllocator;

    /// <summary>Start of the pointers to all assets of the block.</summary>
    [FieldOffset(0x1E8)]
    [Source("BBF560 calls the given function for every asset between it and the next member; index is the number of the MSB part")]
    public nint AssetPointers;

    /// <summary>End of the pointers.</summary>
    [FieldOffset(0x1F0)]
    [Source("BC06C0 takes the number of assets from it")]
    public nint AssetPointersEnd;

    /// <summary>Number of assets that can move, break or be used.</summary>
    [FieldOffset(0x210)]
    [Source("BC61D0 goes through this many entries of the array beside it")]
    public int DynamicAssetCount;

    /// <summary>The dynamic assets of the block.</summary>
    [FieldOffset(0x218)]
    [Source("BC61D0 walks it in steps of 0x810 bytes, the size of CSWorldGeomDynamicIns")]
    public nint DynamicAssets;

    /// <summary>Allocator of the tree of runtime assets.</summary>
    [FieldOffset(0x220)]
    [Source("destructor BBC1F0 frees the tree after it with it")]
    public nint RuntimeAssetAllocator;

    /// <summary>Head of the tree of assets created at runtime, by number.</summary>
    [FieldOffset(0x228)]
    [Source("BBE380 looks numbers of 20000 and above up here")]
    public nint RuntimeAssetTree;

    /// <summary>Number of assets created at runtime.</summary>
    [FieldOffset(0x230)]
    [Source("constructor BBB2F0 sets 0 beside the tree head")]
    public long RuntimeAssetCount;

    /// <summary>Number for the next runtime asset.</summary>
    [FieldOffset(0x238)]
    [Source("BC4F70 returns it and moves it on, starts at 20000 again after the last number")]
    public int NextRuntimeIndex;

    /// <summary>The runtime numbers have been used up once.</summary>
    [FieldOffset(0x23C)]
    [Source("BC4F70 sets it when the number reaches the end and then searches for a free one")]
    public bool IsRuntimeIndexWrapped;

    /// <summary>Next asset to break in the break geometry capture. Only used by the developers.</summary>
    [FieldOffset(0x31C)]
    [Source("BC2C30 breaks the asset with this index (BD2A20) and counts it up, at most 40 ahead of the next member")]
    public int CaptureBreakIndex;

    /// <summary>Asset the break geometry capture waits for.</summary>
    [FieldOffset(0x320)]
    [Source("BC2C30 waits for the asset with this index to settle and counts it up")]
    public int CaptureSettleIndex;

    /// <summary>Seconds until the capture breaks the next asset.</summary>
    [FieldOffset(0x324)]
    [Source("BC2C30 counts it down and sets 0.1 when it breaks an asset")]
    public float CaptureBreakTimer;

    /// <summary>Seconds the capture has waited for the current asset.</summary>
    [FieldOffset(0x328)]
    [Source("BC2C30 adds the frame time and stops the asset by force after 4 seconds (BD2B10)")]
    public float CaptureSettleTime;

    /// <summary>The break geometry of the block has been captured.</summary>
    [FieldOffset(0x32C)]
    [Source("BC2C30 sets it when the file of the block is written (BC70F0) and returns it")]
    public bool IsCaptureDone;

    /// <summary>Allocator of the list of sky assets.</summary>
    [FieldOffset(0x388)]
    [Source("destructor BBC1F0 frees the list after it with it")]
    public nint SkydomeAssetAllocator;

    /// <summary>Start of the list of sky assets of the block.</summary>
    [FieldOffset(0x390)]
    [Source("BC69C0 empties the list and fills it with the assets named in SkydomeAssetParam")]
    public nint SkydomeAssets;

    /// <summary>End of that list.</summary>
    [FieldOffset(0x398)]
    [Source("BC69C0 sets it back to the start before it makes new ones")]
    public nint SkydomeAssetsEnd;

    /// <summary>End of the memory of that list.</summary>
    [FieldOffset(0x3A0)]
    [Source("destructor BBC1F0 clears it with the list")]
    public nint SkydomeAssetsCapacityEnd;

    /// <summary>SkydomeAssetParam row whose sky is shown.</summary>
    [FieldOffset(0x3A8)]
    [Source("BC69C0 compares it with MapAreaParam.SkydomeParam of the time zone and makes new sky assets when it differs")]
    public int SkydomeParamId;
}
