using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldMapPointManImplement. Its size isn't known: the struct ends at the last field found. Holds the world map points placed in the loaded maps</summary>
[GameClass("CS::CSWorldMapPointManImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A0)]
public unsafe struct WorldMapPointMan
{
    /// <summary>Allocator of the point tree.</summary>
    [FieldOffset(0x0)]
    [Source("A83030 frees the entries of the tree after it with it")]
    public nint MapPointAllocator;

    /// <summary>Tree of each loaded map's world map points, by map ID.</summary>
    [FieldOffset(0x8)]
    [Source("every lookup walks this tree by map ID")]
    public nint MapPoints;

    /// <summary>Number of maps in the tree.</summary>
    [FieldOffset(0x10)]
    [Source("grows and shrinks with the tree")]
    public long MapCount;

    /// <summary>Number of entered map points in the list after it.</summary>
    [FieldOffset(0x84)]
    [Source("A84A40 adds a point the player enters, 3 at most, and takes it out when the player is out of its range")]
    public int EnteredPointCount;

    /// <summary>Linked list of the map points the player has entered. Entering one also writes an EnterMapPoint play log.</summary>
    [FieldOffset(0x88)]
    [Source("A84A40 walks this list by map point ID, the oldest goes when a fourth is entered")]
    public nint EnteredPoints;

    /// <summary>Number of points in the list after it.</summary>
    [FieldOffset(0x11C)]
    [Source("A84A40 adds and removes the points the player stands in")]
    public int InsidePointCount;

    /// <summary>Linked list of the map points the player is inside now.</summary>
    [FieldOffset(0x120)]
    [Source("A84A40 keeps a point here only while the player is in its area or it is the player's own point")]
    public nint InsidePoints;

    /// <summary>Newest entry of the inside list.</summary>
    [FieldOffset(0x130)]
    [Source("A84A40 takes the ID for the sound engine from the entry this points to")]
    public nint LastInsidePoint;

    /// <summary>Map point the sound engine was last told about; -1 for none.</summary>
    [FieldOffset(0x148)]
    [Source("A84A40 takes the ID from the list of points the player is inside and hands changes to the sound engine")]
    public int SoundMapPointId;

    /// <summary>Place name that replaces the one of the player's location; below 0 for none.</summary>
    [FieldOffset(0x14C)]
    [Source("A84A40 stores WorldMapPointParam.textId1 of a point the player is inside by its entryFEType, 62B6F0 uses it before the other sources")]
    public int SavePlaceNameId;

    [FieldOffset(0x158)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Allocator of the tree after it.</summary>
    [FieldOffset(0x390)]
    [Source("A837C0 frees the entries of the tree after it with it")]
    public nint DiscoveryPointAllocator;

    /// <summary>Tree of the discovery points of the loaded maps.</summary>
    [FieldOffset(0x398)]
    [Source("A84220 adds the CSWorldMapDiscoveryPointIns it makes for a loaded map")]
    public nint DiscoveryPoints;
}
