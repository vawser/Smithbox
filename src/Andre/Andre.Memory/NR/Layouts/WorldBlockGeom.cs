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

    /// <summary>Start of the list of pointers to the block's assets, by asset number.</summary>
    [FieldOffset(0x278)]
    [Source("6E6170 indexes it for asset numbers below 20000")]
    public nint AssetPointers;

    /// <summary>End of that list.</summary>
    [FieldOffset(0x280)]
    [Source("6E6170 takes the list's length from it")]
    public nint AssetPointersEnd;

    /// <summary>Number of assets placed by the map.</summary>
    [FieldOffset(0x2A0)]
    [Source("6E6C30 and 6E8E00 loop over the 0x5C0 byte entries of the array beside it")]
    public int DynamicAssetCount;

    /// <summary>The assets placed by the map.</summary>
    [FieldOffset(0x2A8)]
    [Source("array of CSWorldGeomDynamicIns, 0x5C0 bytes each, functions 6E6C30 and 6E8E00")]
    public nint DynamicAssets;

    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    /// <summary>Head of the tree of assets created at runtime, by number.</summary>
    [FieldOffset(0x2F8)]
    [Source("6E59F0 adds an asset created at runtime by number, 6E6170 looks numbers from 20000 up here")]
    public nint RuntimeAssetTree;

    /// <summary>Number for the next runtime asset.</summary>
    [FieldOffset(0x308)]
    [Source("6E59F0 returns it and moves it on when an asset is created, starts at 30000 again after the last number")]
    public int NextRuntimeIndex;

    /// <summary>The runtime numbers have been used up once.</summary>
    [FieldOffset(0x30C)]
    [Source("6E59F0 sets it when the number reaches the end, free numbers are then searched for")]
    public bool IsRuntimeIndexWrapped;

    [FieldOffset(0x4A0)]
    public ulong Unk_4A0;

    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    [FieldOffset(0x4C0)]
    public ulong Unk_4C0;

    [FieldOffset(0x4C8)]
    public ulong Unk_4C8;

    [FieldOffset(0x5F0)]
    public ulong Unk_5F0;

    [FieldOffset(0x63D)]
    public byte Unk_63D;
}
