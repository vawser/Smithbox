using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::WorldSoundManImp points to at 0x1208. It has no vtable, so the game doesn't tell its name. Keeps the map's sound regions and finds which of them the player is in</summary>
[GameClass("NS_SPRJ::WorldSoundManImp+1208")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct SoundRegionMan
{
    /// <summary>Map of all the sound regions (allocator, head and count)</summary>
    [FieldOffset(0x0)]
    [Source("std::multimap by map block; EE6740 merges the new regions into it")]
    public nint Regions;

    /// <summary>Head node of the region map</summary>
    [FieldOffset(0x8)]
    [Source("std::map head of +0")]
    public nint RegionsHead;

    /// <summary>Number of sound regions</summary>
    [FieldOffset(0x10)]
    [Source("std::map count of +0")]
    public long RegionCount;

    /// <summary>Map of the sound regions waiting to be added (allocator, head and count)</summary>
    [FieldOffset(0x18)]
    [Source("EE5810 adds the regions of a loaded block; EE6740 merges them into +0 between two searches and empties it")]
    public nint PendingRegions;

    /// <summary>Head node of the map of waiting regions</summary>
    [FieldOffset(0x20)]
    [Source("std::map head of +18")]
    public nint PendingRegionsHead;

    /// <summary>Number of waiting regions</summary>
    [FieldOffset(0x28)]
    [Source("std::map count of +18")]
    public long PendingRegionCount;

    /// <summary>Position the regions are tested against</summary>
    [FieldOffset(0x30)]
    [Source("EE6740 takes it from the player at the start of a search")]
    public fixed float PlayerPosition[3];

    /// <summary>Sound region the player is in, 0 = none</summary>
    [FieldOffset(0x40)]
    [Source("EE6740 stores the result of a search; EE63F0 and EE6400 read its sound space types")]
    public nint CurrentRegion;

    /// <summary>Sound region the running search has found so far</summary>
    [FieldOffset(0x48)]
    [Source("EE6740 stores the best region of the running search")]
    public nint FoundRegion;

    /// <summary>Map node the search goes on with</summary>
    [FieldOffset(0x50)]
    [Source("EE6740 goes on from it in the next step")]
    public nint NextRegionNode;

    /// <summary>Frames counted for the search</summary>
    [FieldOffset(0x58)]
    [Source("EE6740 raises it and searches in every 4th frame")]
    public int FrameCounter;

    /// <summary>Number of regions the running search has tested</summary>
    [FieldOffset(0x64)]
    [Source("EE6740 raises it for each tested region")]
    public int CheckedCount;

    /// <summary>Number of regions tested in one step</summary>
    [FieldOffset(0x68)]
    [Source("4 from constructor EE53D0; EE6740 tests this many in one step")]
    public int RegionsPerStep;

    /// <summary>Whether a search is running</summary>
    [FieldOffset(0x6C)]
    [Source("EE6740 sets it when a search begins and clears it at the end")]
    public bool IsSearching;

    /// <summary>Debug: menu of the sound regions</summary>
    [FieldOffset(0x70)]
    [Source("the menu SoundRegion")]
    public nint DebugMenu;

    [FieldOffset(0x78)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask;
}
