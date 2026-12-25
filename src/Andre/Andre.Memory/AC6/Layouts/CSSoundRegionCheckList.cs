using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSSoundRegionCheckList. Searches a set of sound regions for the one that holds the player, a few regions at a time</summary>
[GameClass("CS::CSSoundRegionCheckList", Vtable = 0x3A4B4E0, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSSoundRegionCheckList
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Set of the regions to test (allocator, head and count)</summary>
    [FieldOffset(0x8)]
    [Source("std::map walked by the search 123B290")]
    public nint Regions;

    /// <summary>Head node of the region set</summary>
    [FieldOffset(0x10)]
    [Source("std::map head of +8 (123B6C0)")]
    public nint RegionsHead;

    /// <summary>Number of regions</summary>
    [FieldOffset(0x18)]
    [Source("std::map count of +8; 123B290 does nothing when it is 0")]
    public long RegionCount;

    /// <summary>Set of regions added during a search (allocator, head and count)</summary>
    [FieldOffset(0x20)]
    [Source("123A980 adds here while a search is running; 123B130 merges it into +8")]
    public nint PendingRegions;

    /// <summary>Head node of the pending set</summary>
    [FieldOffset(0x28)]
    [Source("std::map head of +20 (123B130)")]
    public nint PendingRegionsHead;

    /// <summary>Number of pending regions</summary>
    [FieldOffset(0x30)]
    [Source("std::map count of +20 (123B130)")]
    public long PendingRegionCount;

    /// <summary>Region the player is in; 0 = none</summary>
    [FieldOffset(0x38)]
    [Source("123B580 copies FoundRegion into it; the owner reads the setting from it (123E090)")]
    public nint CurrentRegion;

    /// <summary>Set node the search continues from</summary>
    [FieldOffset(0x40)]
    [Source("123B290 goes on from it in the next step")]
    public nint NextRegionNode;

    /// <summary>Seconds until the first step of a search, 0 = at once</summary>
    [FieldOffset(0x48)]
    [Source("123B6C0 sets +50 to +4C minus this")]
    public float FirstCheckDelay;

    /// <summary>Seconds between two steps of the search</summary>
    [FieldOffset(0x4C)]
    [Source("123B290 compares it with +50; 123C700 passes 0.2")]
    public float CheckInterval;

    /// <summary>Seconds since the last step of the search</summary>
    [FieldOffset(0x50)]
    [Source("123B290 adds the frame time")]
    public float CheckTimer;

    /// <summary>Number of regions tested so far</summary>
    [FieldOffset(0x54)]
    [Source("123B290 counts the regions tested in this search")]
    public int CheckedCount;

    /// <summary>Number of regions tested in one step</summary>
    [FieldOffset(0x58)]
    [Source("123B290 adds it to +54 for the limit of a step; 123C700 passes 4")]
    public int ChecksPerStep;

    /// <summary>Whether a search is running</summary>
    [FieldOffset(0x5C)]
    [Source("123B6C0 sets it when a search starts, 123B580 clears it at the end")]
    public bool IsSearching;

    /// <summary>Whether the closest region wins when several contain the player</summary>
    [FieldOffset(0x5D)]
    [Source("123B5A0 then keeps the closer of two regions")]
    public bool UsesNearestRegion;

    /// <summary>Best region found by the running search</summary>
    [FieldOffset(0x60)]
    [Source("123B5A0 stores the region that contains the player")]
    public nint FoundRegion;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;
}
