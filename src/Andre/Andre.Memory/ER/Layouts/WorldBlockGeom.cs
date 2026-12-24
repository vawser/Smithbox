using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldGeomManImp points to at 0x30. It has no vtable, so the game doesn't tell its name. The assets of one map block</summary>
[GameClass("CS::CSWorldGeomManImp+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6A6)]
public unsafe struct WorldBlockGeom
{
    /// <summary>The map block these assets belong to.</summary>
    [FieldOffset(0x8)]
    [Source("map ID, origin and the loaded flags of the block are read from it")]
    public nint BlockInfo;

    /// <summary>The block's assets exist and may be used.</summary>
    [FieldOffset(0x185)]
    [Source("every pass skips the block while it is 0")]
    public bool IsActive;

    /// <summary>Number of assets placed by the map.</summary>
    [FieldOffset(0x2B8)]
    [Source("loops over the 0x5B0 byte entries of the array beside it")]
    public int DynamicAssetCount;

    /// <summary>The assets placed by the map.</summary>
    [FieldOffset(0x2C0)]
    [Source("array of CSWorldGeomDynamicIns, 0x5B0 bytes each")]
    public nint DynamicAssets;

    /// <summary>Head of the tree of assets created at runtime, by number.</summary>
    [FieldOffset(0x320)]
    [Source("assets created at runtime are added by number and looked up here")]
    public nint RuntimeAssetTree;

    /// <summary>Number for the next runtime asset.</summary>
    [FieldOffset(0x330)]
    [Source("returned and moved on when an asset is created, starts at 20000 again after the last number")]
    public int NextRuntimeIndex;

    /// <summary>The runtime numbers have been used up once.</summary>
    [FieldOffset(0x334)]
    [Source("set when the number reaches the end, free numbers are then searched for")]
    public bool IsRuntimeIndexWrapped;

    [FieldOffset(0x658)]
    public ulong Unk_658;

    [FieldOffset(0x6A5)]
    public byte Unk_6A5;
}
