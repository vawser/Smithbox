using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldGeomManImp points to at 0x30. It has no vtable, so the game doesn't tell its name. The assets of one map block</summary>
[GameClass("CS::CSWorldGeomManImp+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x63E)]
public unsafe struct WorldBlockGeom
{
    /// <summary>Map ID of the block, one byte per part (m60_42_36_00 = 0x3C2A2400).</summary>
    [FieldOffset(0x0)]
    [Source("677740 takes the area from the top byte and tests it for m60 to m88")]
    public uint MapId;

    /// <summary>The map block these assets belong to.</summary>
    [FieldOffset(0x8)]
    [Source("6E59F0 reads the map ID, 6E6770 and 6E7440 the tile flags of the block from it")]
    public nint BlockInfo;

    /// <summary>The block's assets exist and may be used.</summary>
    [FieldOffset(0x185)]
    [Source("6E6170, 6E59F0 and 6E7040 return at once while it is 0")]
    public bool IsActive;

    /// <summary>The assets of the block have reached their wanted detail level.</summary>
    [FieldOffset(0x186)]
    [Source("6EA810 sets it when LevelPendingCount is 0 and no loaded asset is unfinished")]
    public bool AssetsReady;

    /// <summary>No static collision and no breakable asset of the block is pending.</summary>
    [FieldOffset(0x188)]
    [Source("6EA810 sets it when CollisionPendingCount and BreakablePendingCount are 0")]
    public bool CollisionsReady;

    /// <summary>Assets that have not reached their wanted detail level yet.</summary>
    [FieldOffset(0x240)]
    [Source("6EA810 sets it to 0 each update, 6F0CA0 adds 1 for each asset whose own state function returns 0, 710990 adds it to the manager's count")]
    public int LevelPendingCount;

    /// <summary>Static assets whose collision is not ready yet.</summary>
    [FieldOffset(0x244)]
    [Source("6F0CA0 adds 1 for each static asset whose collision object is not ready, 6EA810 tests it for 0")]
    public int CollisionPendingCount;

    /// <summary>Breakable assets that are not loaded yet.</summary>
    [FieldOffset(0x24C)]
    [Source("6F0CA0 adds 1 for each asset of behaviorType 2 with hp of 0 or more and a detail level below 2, 710990 adds it to the manager's count")]
    public int BreakablePendingCount;

    /// <summary>Assets in the block's update list this frame.</summary>
    [FieldOffset(0x25C)]
    [Source("6EA810 copies the length of the update list (+F8) here, 710990 adds it to the manager's count")]
    public int UpdatedAssetCount;

    /// <summary>Start of the list of pointers to the block's assets, by asset number.</summary>
    [FieldOffset(0x278)]
    [Source("6E6170 indexes it for asset numbers below 20000")]
    public nint AssetPointers;

    /// <summary>End of that list.</summary>
    [FieldOffset(0x280)]
    [Source("6E6170 takes the list's length from it")]
    public nint AssetPointersEnd;

    /// <summary>Number of assets that cannot move or break.</summary>
    [FieldOffset(0x290)]
    [Source("constructor 6E1970 sets it to 0 with the array beside it")]
    public int StaticAssetCount;

    /// <summary>The static assets of the block.</summary>
    [FieldOffset(0x298)]
    [Source("6E9040 makes the static assets here, 0x450 bytes each")]
    public nint StaticAssets;

    /// <summary>Number of assets placed by the map.</summary>
    [FieldOffset(0x2A0)]
    [Source("6E6C30 and 6E8E00 loop over the 0x5C0 byte entries of the array beside it")]
    public int DynamicAssetCount;

    /// <summary>The assets placed by the map.</summary>
    [FieldOffset(0x2A8)]
    [Source("array of CSWorldGeomDynamicIns, 0x5C0 bytes each, functions 6E6C30 and 6E8E00")]
    public nint DynamicAssets;

    /// <summary>Start of the pointers to the assets of the block's second map file.</summary>
    [FieldOffset(0x2B8)]
    [Source("6E7040 calls the given function for these after the first list")]
    public nint SecondAssetPointers;

    /// <summary>End of those pointers.</summary>
    [FieldOffset(0x2C0)]
    [Source("6E7040 stops there")]
    public nint SecondAssetPointersEnd;

    /// <summary>Number of static assets of the second map file.</summary>
    [FieldOffset(0x2D0)]
    [Source("6EFCF0 counts the assets of the second map file whose behaviorType is 1 or that have no param here")]
    public int SecondStaticAssetCount;

    /// <summary>The static assets of the second map file.</summary>
    [FieldOffset(0x2D8)]
    [Source("6EFCF0 makes room for 0x450 bytes per asset")]
    public nint SecondStaticAssets;

    /// <summary>Number of dynamic assets of the second map file.</summary>
    [FieldOffset(0x2E0)]
    [Source("6EFCF0 counts the other assets of the second map file here")]
    public int SecondDynamicAssetCount;

    /// <summary>The dynamic assets of the second map file.</summary>
    [FieldOffset(0x2E8)]
    [Source("6EFCF0 makes room for 0x5C0 bytes per asset, 6E6C30 goes through them after the first dynamic assets")]
    public nint SecondDynamicAssets;

    /// <summary>Allocator of the runtime asset tree.</summary>
    [FieldOffset(0x2F0)]
    [Source("6E8380 frees the entries of the tree after it with it")]
    public nint RuntimeAssetAllocator;

    /// <summary>Head of the tree of assets created at runtime, by number.</summary>
    [FieldOffset(0x2F8)]
    [Source("6E59F0 adds an asset created at runtime by number, 6E6170 looks numbers from 20000 up here")]
    public nint RuntimeAssetTree;

    /// <summary>Number of assets in the runtime asset tree.</summary>
    [FieldOffset(0x300)]
    [Source("6E8380 sets it to 0 when it empties the tree")]
    public long RuntimeAssetCount;

    /// <summary>Number for the next runtime asset.</summary>
    [FieldOffset(0x308)]
    [Source("6E59F0 returns it and moves it on when an asset is created, starts at 30000 again after the last number")]
    public int NextRuntimeIndex;

    /// <summary>The runtime numbers have been used up once.</summary>
    [FieldOffset(0x30C)]
    [Source("6E59F0 sets it when the number reaches the end, free numbers are then searched for")]
    public bool IsRuntimeIndexWrapped;

    /// <summary>Not named yet. Seen: compared with WorldBlockGeom&lt;CS::CSWorldGeomManImp+30&gt;+4A8; points to a table of 8-byte steps (UInt64); used in sub with WorldBlockGeom&lt;CS::CSWorldGeomManImp+30&gt;+4A8.</summary>
    [FieldOffset(0x4A0)]
    public ulong Unk_4A0;

    /// <summary>Not named yet. Seen: compared with WorldBlockGeom&lt;CS::CSWorldGeomManImp+30&gt;+4A0; sub WorldBlockGeom&lt;CS::CSWorldGeomManImp+30&gt;+4A0.</summary>
    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x4C0)]
    public ulong Unk_4C0;

    [FieldOffset(0x4C8)]
    public ulong Unk_4C8;

    /// <summary>Not named yet. Seen: passed as rdx to 703590; tested for 0.</summary>
    [FieldOffset(0x5F0)]
    public ulong Unk_5F0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x63D)]
    public byte Unk_63D;
}
