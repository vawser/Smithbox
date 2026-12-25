using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldGeomManImp points to at 0x30. It has no vtable, so the game doesn't tell its name. The assets of one map block</summary>
[GameClass("CS::CSWorldGeomManImp+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6A6)]
public unsafe struct WorldBlockGeom
{
    /// <summary>Map ID of the block.</summary>
    [FieldOffset(0x0)]
    [Source("63D7C0 returns it, 634BD0 splits it into its bytes")]
    public uint MapId;

    /// <summary>The map block these assets belong to.</summary>
    [FieldOffset(0x8)]
    [Source("map ID, origin and the loaded flags of the block are read from it")]
    public nint BlockInfo;

    /// <summary>The block's assets exist and may be used.</summary>
    [FieldOffset(0x185)]
    [Source("every pass skips the block while it is 0")]
    public bool IsActive;

    /// <summary>The assets of the block have reached their wanted detail level.</summary>
    [FieldOffset(0x186)]
    [Source("6B12F0 sets it when LevelPendingCount is 0 and no loaded asset is unfinished")]
    public bool AssetsReady;

    /// <summary>No static collision and no breakable asset of the block is pending.</summary>
    [FieldOffset(0x188)]
    [Source("6B12F0 sets it when CollisionPendingCount and BreakablePendingCount are 0")]
    public bool CollisionsReady;

    /// <summary>Assets that have not reached their wanted detail level yet.</summary>
    [FieldOffset(0x258)]
    [Source("6A7C40 starts it at the number of asset pointers, 6B13B0 adds 1 for each asset whose detail level (+260) is not the wanted one (+261) or whose static collision is missing")]
    public int LevelPendingCount;

    /// <summary>Static assets whose collision is not ready yet.</summary>
    [FieldOffset(0x25C)]
    [Source("6B13B0 adds 1 for each static asset whose collision object is not ready, 6B12F0 tests it for 0")]
    public int CollisionPendingCount;

    /// <summary>Breakable assets that are not loaded yet.</summary>
    [FieldOffset(0x264)]
    [Source("6B13B0 adds 1 for each asset of behaviorType 2 with hp of 0 or more and a detail level below 2, 6D44F0 adds it to the manager's count")]
    public int BreakablePendingCount;

    /// <summary>Assets in the block's update list this frame.</summary>
    [FieldOffset(0x274)]
    [Source("6B12F0 copies the length of the update list (+F8) here, 6D44F0 adds it to the manager's count")]
    public int UpdatedAssetCount;

    /// <summary>Start of the pointers to all assets of the block.</summary>
    [FieldOffset(0x290)]
    [Source("6A7530 calls the given function for every asset between it and the next member")]
    public nint AssetPointers;

    /// <summary>End of the pointers.</summary>
    [FieldOffset(0x298)]
    [Source("6A7C40 takes the number of assets from it")]
    public nint AssetPointersEnd;

    /// <summary>Number of assets that cannot move or break.</summary>
    [FieldOffset(0x2A8)]
    [Source("6A9CB0 removes this many entries of the array beside it and sets 0")]
    public int StaticAssetCount;

    /// <summary>The static assets of the block.</summary>
    [FieldOffset(0x2B0)]
    [Source("6A8C30 makes the CSWorldGeomStaticIns here, 0x440 bytes each")]
    public nint StaticAssets;

    /// <summary>Number of assets placed by the map.</summary>
    [FieldOffset(0x2B8)]
    [Source("loops over the 0x5B0 byte entries of the array beside it")]
    public int DynamicAssetCount;

    /// <summary>The assets placed by the map.</summary>
    [FieldOffset(0x2C0)]
    [Source("array of CSWorldGeomDynamicIns, 0x5B0 bytes each")]
    public nint DynamicAssets;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x2C8)]
    public uint Unk_2C8;

    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    /// <summary>Start of the pointers to the assets of the block's second map file.</summary>
    [FieldOffset(0x2E0)]
    [Source("6A7530 goes through them after the first list, 6B0E00 empties it")]
    public nint SecondAssetPointers;

    /// <summary>End of those pointers.</summary>
    [FieldOffset(0x2E8)]
    [Source("6A7C40 adds this list's length to the assets waiting for models")]
    public nint SecondAssetPointersEnd;

    /// <summary>Number of static assets of the second map file.</summary>
    [FieldOffset(0x2F8)]
    [Source("6AEF80 counts the static assets of the second map file here")]
    public int SecondStaticAssetCount;

    /// <summary>The static assets of the second map file.</summary>
    [FieldOffset(0x300)]
    [Source("6AEF80 makes room for 0x440 bytes per asset, 6B0E00 removes them")]
    public nint SecondStaticAssets;

    /// <summary>Number of dynamic assets of the second map file.</summary>
    [FieldOffset(0x308)]
    [Source("6AEF80 counts the dynamic assets of the second map file here")]
    public int SecondDynamicAssetCount;

    /// <summary>The dynamic assets of the second map file.</summary>
    [FieldOffset(0x310)]
    [Source("6AEF80 makes room for 0x5B0 bytes per asset, 6B0E00 removes them")]
    public nint SecondDynamicAssets;

    /// <summary>Allocator of the runtime asset tree.</summary>
    [FieldOffset(0x318)]
    [Source("6A18E0 frees the entries of the tree after it with it")]
    public nint RuntimeAssetAllocator;

    /// <summary>Head of the tree of assets created at runtime, by number.</summary>
    [FieldOffset(0x320)]
    [Source("assets created at runtime are added by number and looked up here")]
    public nint RuntimeAssetTree;

    /// <summary>Number of assets in the runtime asset tree.</summary>
    [FieldOffset(0x328)]
    [Source("6A0200 adds 1 for a new entry")]
    public long RuntimeAssetCount;

    /// <summary>Number for the next runtime asset.</summary>
    [FieldOffset(0x330)]
    [Source("returned and moved on when an asset is created, starts at 20000 again after the last number")]
    public int NextRuntimeIndex;

    /// <summary>The runtime numbers have been used up once.</summary>
    [FieldOffset(0x334)]
    [Source("set when the number reaches the end, free numbers are then searched for")]
    public bool IsRuntimeIndexWrapped;

    /// <summary>Not named yet. Seen: passed as rdx to 5A50FF5; tested for 0.</summary>
    [FieldOffset(0x658)]
    public ulong Unk_658;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x6A5)]
    public byte Unk_6A5;
}
