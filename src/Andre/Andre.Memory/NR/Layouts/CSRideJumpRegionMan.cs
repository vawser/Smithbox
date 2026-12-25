using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRideJumpRegionManImpl. Its size isn't known: the struct ends at the last field found. Map regions where a jump carries the player high up (spirit springs)</summary>
[GameClass("CS::CSRideJumpRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x290)]
public unsafe struct CSRideJumpRegionMan
{
    /// <summary>Allocator of RegionMap</summary>
    [FieldOffset(0x0)]
    [Source("BA96F0 frees the nodes of RegionMap through it")]
    public nint RegionMapAllocator;

    /// <summary>Head node of the map from map block to its jump regions</summary>
    [FieldOffset(0x8)]
    [Source("BA7080 adds the regions of a map block, BA7850 walks them")]
    public nint RegionMap;

    /// <summary>Number of regions in RegionMap</summary>
    [FieldOffset(0x10)]
    [Source("BA96F0 clears it with the map")]
    public ulong RegionCount;

    /// <summary>Jump region the player stands in; null for none</summary>
    [FieldOffset(0x18)]
    [Source("BA7850 stores the region the player stands in and clears it when the player leaves; BA7000 reads the jump from it")]
    public nint ActiveRegion;

    [FieldOffset(0x20)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Allocator of DlcRegionMap</summary>
    [FieldOffset(0x248)]
    [Source("BA6CA0 and BA73D0 free the nodes of DlcRegionMap through it (BA9670)")]
    public nint DlcRegionMapAllocator;

    /// <summary>Head node of the map from map block to its jump regions of the newer kind</summary>
    [FieldOffset(0x250)]
    [Source("BA7080 adds the regions of point type 60 to it, BA7850 walks them (CSDlcRideJumpRegionIns)")]
    public nint DlcRegionMap;

    /// <summary>Jump region of the newer kind the player stands in; null for none</summary>
    [FieldOffset(0x260)]
    [Source("BA7850 stores the region the player stands in; BA7000 reads the jump from it when ActiveRegion is null")]
    public nint ActiveDlcRegion;

    [FieldOffset(0x268)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_268;
}
