using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldMapPointManImplement. Its size isn't known: the struct ends at the last field found. Holds the world map points placed in the loaded maps</summary>
[GameClass("CS::CSWorldMapPointManImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A0)]
public unsafe struct WorldMapPointMan
{
    /// <summary>Allocator of the point tree.</summary>
    [FieldOffset(0x0)]
    [Source("BAD740 frees the entries of the tree after it with it")]
    public nint MapPointAllocator;

    /// <summary>Tree of each loaded map's world map points, by map ID.</summary>
    [FieldOffset(0x8)]
    [Source("every lookup walks this tree by map ID")]
    public nint MapPoints;

    /// <summary>Number of maps in the tree.</summary>
    [FieldOffset(0x10)]
    [Source("BAE160 clears it with the tree before it")]
    public long MapCount;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to BACF30; address passed as rcx to BACF90.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Number of entered map points in the list after it.</summary>
    [FieldOffset(0x84)]
    [Source("BAD040 adds a point the player enters, 3 at most, and takes it out when the player is out of its range")]
    public int EnteredPointCount;

    /// <summary>Linked list of the map points the player has entered. Entering one also writes an EnterMapPoint play log.</summary>
    [FieldOffset(0x88)]
    [Source("BAD040 walks this list by map point ID, the oldest goes when a fourth is entered")]
    public nint EnteredPoints;

    /// <summary>Number of points in the list after it.</summary>
    [FieldOffset(0x11C)]
    [Source("BAD040 adds and removes the points the player stands in")]
    public int InsidePointCount;

    /// <summary>Linked list of the map points the player is inside now.</summary>
    [FieldOffset(0x120)]
    [Source("BAD040 keeps a point here only while the player is in its area or it is the player's own point")]
    public nint InsidePoints;

    /// <summary>Newest entry of the inside list.</summary>
    [FieldOffset(0x130)]
    [Source("BAD040 takes the ID for the sound engine from the entry this points to")]
    public nint LastInsidePoint;

    /// <summary>Map point the sound engine was last told about; -1 for none.</summary>
    [FieldOffset(0x148)]
    [Source("BAD040 takes the ID from the list of points the player is inside and hands changes to the sound engine")]
    public int SoundMapPointId;

    /// <summary>Place name that replaces the one of the player's location; below 0 for none.</summary>
    [FieldOffset(0x14C)]
    [Source("63D850 uses it before the other sources for the place name kept by FieldArea when it is not negative; what writes it was not found")]
    public int SavePlaceNameId;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x158)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x388)]
    public ulong Unk_388;

    /// <summary>Allocator of the tree after it.</summary>
    [FieldOffset(0x390)]
    [Source("BABD40 frees the tree that starts here")]
    public nint DiscoveryPointAllocator;

    /// <summary>Tree of the discovery points of the loaded maps.</summary>
    [FieldOffset(0x398)]
    [Source("BADEB0 looks the map point ID up here, BABD40 empties it")]
    public nint DiscoveryPoints;
}
