using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMapPlaceNameOverrideRegionManImpl. Its size isn't known: the struct ends at the last field found. Map regions that show another place name</summary>
[GameClass("CS::CSMapPlaceNameOverrideRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSMapPlaceNameOverrideRegionMan
{
    /// <summary>Allocator of RegionMap</summary>
    [FieldOffset(0x0)]
    [Source("A74BD0 frees the nodes of RegionMap through it")]
    public nint RegionMapAllocator;

    /// <summary>Head node of the map from map block to its regions</summary>
    [FieldOffset(0x8)]
    [Source("A757A0 searches it for the region the player stands in; A75610 takes out the regions of a map block")]
    public nint RegionMap;

    /// <summary>Number of nodes in RegionMap</summary>
    [FieldOffset(0x10)]
    [Source("A74BD0 counts it up with a new node, A76370 down with a removed one")]
    public ulong RegionMapCount;

    /// <summary>Region the player stands in; null for none</summary>
    [FieldOffset(0x18)]
    [Source("A757A0 stores the region the player stands in; A75610 clears it when that region goes")]
    public nint ActiveRegion;

    [FieldOffset(0x20)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
