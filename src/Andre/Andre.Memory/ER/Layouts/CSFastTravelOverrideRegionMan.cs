using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFastTravelOverrideRegionManImpl. Map regions that decide by an event flag whether fast travel is allowed</summary>
[GameClass("CS::CSFastTravelOverrideRegionManImpl", Size = 0x320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x320)]
public unsafe struct CSFastTravelOverrideRegionMan
{
    /// <summary>Memory source of RegionMap</summary>
    [FieldOffset(0x0)]
    [Source("destructor A6EEB0 frees the map head with it")]
    public nint RegionMapAllocator;

    /// <summary>Head node of the map of loaded fast travel regions</summary>
    [FieldOffset(0x8)]
    [Source("function A6F580 walks it for the region the player stands in")]
    public nint RegionMap;

    /// <summary>Number of loaded fast travel regions</summary>
    [FieldOffset(0x10)]
    [Source("tree insert A6E880 and removal A70A30 keep it up to date, A70400 sets it to 0")]
    public long RegionCount;

    /// <summary>Fast travel region the player stands in; 0 when there is none</summary>
    [FieldOffset(0x18)]
    [Source("function A6F580 stores the region that holds the player, clears it when the player leaves")]
    public nint ActiveRegion;

    /// <summary>Event flag that must be on for fast travel in ActiveRegion; 0 keeps the setting of the map</summary>
    [FieldOffset(0x20)]
    [Source("function A6F580 reads it from the region; 62C110 uses it in place of MapDefaultInfoParam.EnableFastTravelEventFlagId when not 0")]
    public int FastTravelFlagId;

    [FieldOffset(0x30)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5573CFF.</summary>
    [FieldOffset(0x260)]
    public ulong Unk_260;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 5573CFF.</summary>
    [FieldOffset(0x268)]
    public ulong Unk_268;
}
