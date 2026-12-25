using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRideJumpRegionManImpl. Its size isn't known: the struct ends at the last field found. Map regions where a jump on the mount carries the player high up (spirit springs), and regions to jump off from</summary>
[GameClass("CS::CSRideJumpRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x720)]
public unsafe struct CSRideJumpRegionMan
{
    /// <summary>Allocator of RegionMap</summary>
    [FieldOffset(0x0)]
    [Source("A7CC50 frees the nodes of RegionMap through it")]
    public nint RegionMapAllocator;

    /// <summary>Head node of the map from map block to its jump regions</summary>
    [FieldOffset(0x8)]
    [Source("A7D300 adds the regions of point type 46 of a map block, A7DE20 walks them")]
    public nint RegionMap;

    /// <summary>Number of regions in RegionMap</summary>
    [FieldOffset(0x10)]
    [Source("A7CDD0 clears it with the map")]
    public ulong RegionCount;

    /// <summary>Jump region the player stands in; null for none</summary>
    [FieldOffset(0x18)]
    [Source("A7DE20 stores the region the player stands in and clears it when the player leaves")]
    public nint ActiveRegion;

    [FieldOffset(0x20)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Allocator of JumpoffRegionMap</summary>
    [FieldOffset(0x248)]
    [Source("A7CC50 frees the nodes of JumpoffRegionMap through it")]
    public nint JumpoffRegionMapAllocator;

    /// <summary>Head node of the map from map block to its jump-off regions</summary>
    [FieldOffset(0x250)]
    [Source("A7D300 adds the regions of point type 52 to it, A7DE20 walks them")]
    public nint JumpoffRegionMap;

    /// <summary>Number of regions in JumpoffRegionMap</summary>
    [FieldOffset(0x258)]
    [Source("A7CDD0 clears it with the map")]
    public ulong JumpoffRegionCount;

    /// <summary>Jump-off region the player stands in; null for none</summary>
    [FieldOffset(0x260)]
    [Source("A7DE20 stores the region the player stands in and clears it when the player leaves")]
    public nint ActiveJumpoffRegion;

    [FieldOffset(0x268)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_268;

    /// <summary>Allocator of DlcRegionMap</summary>
    [FieldOffset(0x490)]
    [Source("A7CC50 frees the nodes of DlcRegionMap through it")]
    public nint DlcRegionMapAllocator;

    /// <summary>Head node of the map from map block to its jump regions of the newer kind</summary>
    [FieldOffset(0x498)]
    [Source("A7D300 adds the regions of point type 54 to it (CSDlcRideJumpRegionIns), A7DE20 walks them")]
    public nint DlcRegionMap;

    /// <summary>Number of regions in DlcRegionMap</summary>
    [FieldOffset(0x4A0)]
    [Source("A7CDD0 clears it with the map")]
    public ulong DlcRegionCount;

    /// <summary>Jump region of the newer kind the player stands in; null for none</summary>
    [FieldOffset(0x4A8)]
    [Source("A7DE20 stores the region the player stands in; A7D276 uses it when ActiveRegion is null")]
    public nint ActiveDlcRegion;

    [FieldOffset(0x4B0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_4B0;

    /// <summary>Allocator of DlcJumpoffRegionMap</summary>
    [FieldOffset(0x6D8)]
    [Source("A7CC50 frees the nodes of DlcJumpoffRegionMap through it")]
    public nint DlcJumpoffRegionMapAllocator;

    /// <summary>Head node of the map from map block to its jump-off regions of the newer kind</summary>
    [FieldOffset(0x6E0)]
    [Source("A7D300 adds the regions of point type 55 to it (CSDlcRideJumpoffRegionIns), A7DE20 walks them")]
    public nint DlcJumpoffRegionMap;

    /// <summary>Number of regions in DlcJumpoffRegionMap</summary>
    [FieldOffset(0x6E8)]
    [Source("A7CDD0 clears it with the map")]
    public ulong DlcJumpoffRegionCount;

    /// <summary>Jump-off region of the newer kind the player stands in; null for none</summary>
    [FieldOffset(0x6F0)]
    [Source("A7DE20 stores the region the player stands in; A7D6B0 clears it when its block goes")]
    public nint ActiveDlcJumpoffRegion;

    [FieldOffset(0x6F8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_6F8;
}
