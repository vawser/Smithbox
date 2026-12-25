using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSOpenChrActivateThresholdRegionManImpl. Its size isn't known: the struct ends at the last field found. Map regions that change the threshold for activating open field characters</summary>
[GameClass("CS::CSOpenChrActivateThresholdRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x252)]
public unsafe struct CSOpenChrActivateThresholdRegionMan
{
    /// <summary>Head node of the map from map block to its regions</summary>
    [FieldOffset(0x8)]
    [Source("B9BE20 walks it for the regions the player is in; B9BA00 adds the regions of point type 47 of a map block")]
    public nint RegionMap;

    /// <summary>Threshold set by the map collision; below 0 for none</summary>
    [FieldOffset(0x18)]
    [Source("63E070 takes it from the map collision (HitInsBase) it gets; B9BE20 uses it when no region gives a threshold")]
    public short CollisionThreshold;

    /// <summary>Threshold in use; below 0 for none</summary>
    [FieldOffset(0x1A)]
    [Source("B9BE20 sets it to the lowest value of the regions the player is in, else CollisionThreshold, else MapDefaultInfoParam.OpenChrActivateThreshold")]
    public short Threshold;

    /// <summary>Region whose threshold is in use; null for none</summary>
    [FieldOffset(0x20)]
    [Source("B9BE20 stores the region with the lowest threshold of those the player is in")]
    public nint ActiveRegion;

    [FieldOffset(0x28)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Threshold that replaces all others; below 0 for none</summary>
    [FieldOffset(0x250)]
    [Source("B9BE20 uses it in place of every other value when it is not below 0")]
    public short ThresholdOverride;
}
