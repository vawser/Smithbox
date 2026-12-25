using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSEventRegionMaterialMan. Its size isn't known: the struct ends at the last field found. Regions of the map that change the ground material inside them</summary>
[GameClass("CSEventRegionMaterialMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct EventRegionMaterialMan
{
    /// <summary>Allocator of the region list.</summary>
    [FieldOffset(0x0)]
    [Source("AF1090 frees the list after it with it")]
    public nint Allocator;

    /// <summary>Start of the pointers to the material regions.</summary>
    [FieldOffset(0x8)]
    [Source("AF1650 gives the material of the first region here that lists the touched object and has the position inside, AF1FA0 removes the regions of a map block")]
    public nint RegionsBegin;

    /// <summary>End of the pointers.</summary>
    [FieldOffset(0x10)]
    [Source("AF1650 stops here, AF1FA0 moves it down for each removed region")]
    public nint RegionsEnd;

    /// <summary>End of the memory of the list.</summary>
    [FieldOffset(0x18)]
    [Source("AF1090 sets it to 0 with the two members before it")]
    public nint RegionsCapacityEnd;

    /// <summary>The collisions and assets of the map have finished loading.</summary>
    [FieldOffset(0x20)]
    [Source("AF2080 stores whether every hit area (C269A0) and every asset block (BEF680) is ready")]
    public bool IsMapLoaded;

    /// <summary>IsMapLoaded of the update before.</summary>
    [FieldOffset(0x21)]
    [Source("AF2080 compares it with IsMapLoaded and then copies it")]
    public bool WasMapLoaded;

    /// <summary>Region whose list of touched objects is worked out in this update, one per update after the map has loaded; -1 when there is nothing to do.</summary>
    [FieldOffset(0x24)]
    [Source("AF2080 sets 0 when IsMapLoaded turns on and -1 when it turns off, works on the region with this number, counts it up and sets -1 after the last region")]
    public int UpdatedRegionIndex;
}
