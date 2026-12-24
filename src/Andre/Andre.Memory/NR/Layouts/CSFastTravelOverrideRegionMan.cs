using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFastTravelOverrideRegionManImpl. Its size isn't known: the struct ends at the last field found. Map regions that decide by an event flag whether fast travel is allowed</summary>
[GameClass("CS::CSFastTravelOverrideRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct CSFastTravelOverrideRegionMan
{
    /// <summary>Head node of the map of loaded fast travel regions</summary>
    [FieldOffset(0x8)]
    [Source("update B94DC0 walks it for the region the player stands in")]
    public nint RegionMap;

    /// <summary>Fast travel region the player stands in; null for none</summary>
    [FieldOffset(0x18)]
    [Source("B94DC0 stores the region that holds the player and clears it when the player leaves")]
    public nint ActiveRegion;

    /// <summary>Event flag that must be on for fast travel in this region; 0 for none</summary>
    [FieldOffset(0x20)]
    [Source("B94DC0 reads it from the region with B94070; B94910 returns it")]
    public int FastTravelFlagId;
}
