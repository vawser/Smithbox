using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSOpenChrActivateThresholdRegionManImpl. Its size isn't known: the struct ends at the last field found. Map regions that change the threshold for activating open field characters</summary>
[GameClass("CS::CSOpenChrActivateThresholdRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x252)]
public unsafe struct CSOpenChrActivateThresholdRegionMan
{
    /// <summary>Allocator of RegionMap</summary>
    [FieldOffset(0x0)]
    [Source("A794A0 frees the nodes of RegionMap through it")]
    public nint RegionMapAllocator;

    /// <summary>Head node of the map from map block to its regions</summary>
    [FieldOffset(0x8)]
    [Source("A7A020 searches it for the region the player stands in; A79E90 takes out the regions of a map block")]
    public nint RegionMap;

    /// <summary>Number of nodes in RegionMap</summary>
    [FieldOffset(0x10)]
    [Source("A794A0 counts it up with a new node, A7AC70 down with a removed one")]
    public ulong RegionMapCount;

    /// <summary>Threshold set by the map collision; below 0 for none</summary>
    [FieldOffset(0x18)]
    [Source("62C110 takes it from the map collision (HitInsBase) it gets; A7A020 uses it when no region gives a threshold")]
    public short CollisionThreshold;

    /// <summary>Threshold in use; below 0 for none</summary>
    [FieldOffset(0x1A)]
    [Source("A7A020 sets it to the lowest value of the regions the player is in, else CollisionThreshold, else MapDefaultInfoParam.OpenChrActivateThreshold; 3FBF00 reads it (A79CC0)")]
    public short Threshold;

    /// <summary>Region whose threshold is in use; null for none</summary>
    [FieldOffset(0x20)]
    [Source("A7A020 stores the region with the lowest threshold of those the player is in; A79E90 clears it when that region goes")]
    public nint ActiveRegion;

    [FieldOffset(0x28)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Threshold that replaces all others; below 0 for none</summary>
    [FieldOffset(0x250)]
    [Source("A7A020 uses it in place of every other value when it is not below 0")]
    public short ThresholdOverride;
}
