using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSoundRegionCheckList</summary>
[GameClass("CS::CSSoundRegionCheckList", Vtable = 0x2B5D460, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSSoundRegionCheckList
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Set of the regions to test (allocator, head and count)</summary>
    [FieldOffset(0x8)]
    [Source("std::map walked by the search")]
    public nint Regions;

    /// <summary>Head node of the region set</summary>
    [FieldOffset(0x10)]
    [Source("std::map head of +8")]
    public nint RegionsHead;

    /// <summary>Number of regions</summary>
    [FieldOffset(0x18)]
    [Source("std::map count of +8; the search is skipped when it is 0")]
    public long RegionCount;

    /// <summary>Set of regions added during a search (allocator, head and count)</summary>
    [FieldOffset(0x20)]
    [Source("AD91C0 adds here while a search is running; merged into +8 afterwards")]
    public nint PendingRegions;

    /// <summary>Head node of the pending set</summary>
    [FieldOffset(0x28)]
    [Source("std::map head of +20")]
    public nint PendingRegionsHead;

    /// <summary>Number of pending regions</summary>
    [FieldOffset(0x30)]
    [Source("std::map count of +20")]
    public long PendingRegionCount;

    /// <summary>Region the player is in; 0 = none</summary>
    [FieldOffset(0x38)]
    [Source("the owner reads the found setting from it")]
    public nint CurrentRegion;

    /// <summary>Set node the search continues from</summary>
    [FieldOffset(0x40)]
    [Source("the search goes on from it in the next frame")]
    public nint NextRegionNode;

    /// <summary>Seconds until the first step of a search, 0 = at once</summary>
    [FieldOffset(0x48)]
    [Source("AD9C20 sets +50 to +4C minus this, and a step runs when +50 reaches +4C; the constructor passes 0")]
    public float FirstCheckDelay;

    /// <summary>Seconds between two steps of the search</summary>
    [FieldOffset(0x4C)]
    [Source("compared with +50")]
    public float CheckInterval;

    /// <summary>Seconds since the last step of the search</summary>
    [FieldOffset(0x50)]
    [Source("adds the frame time")]
    public float CheckTimer;

    /// <summary>Number of regions tested so far</summary>
    [FieldOffset(0x54)]
    [Source("counts the regions tested in this search")]
    public int CheckedCount;

    /// <summary>Number of regions tested in one step</summary>
    [FieldOffset(0x58)]
    [Source("4, added to +54 for the limit of a step")]
    public int ChecksPerStep;

    /// <summary>Whether a search is running</summary>
    [FieldOffset(0x5C)]
    [Source("set when a search starts, cleared at its end")]
    public bool IsSearching;

    /// <summary>Whether the closest region wins when several contain the player</summary>
    [FieldOffset(0x5D)]
    [Source("AD9B00 then keeps the closer of two regions")]
    public bool UsesNearestRegion;

    /// <summary>Best region found by the running search</summary>
    [FieldOffset(0x60)]
    [Source("region that contains the player so far")]
    public nint FoundRegion;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;
}
