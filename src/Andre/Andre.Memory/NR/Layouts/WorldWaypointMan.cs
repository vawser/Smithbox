using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldWaypointManagerImp. Holds the waypoints and MSB points of the loaded maps</summary>
[GameClass("CS::CSWorldWaypointManagerImp", Vtable = 0x2C06820, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct WorldWaypointMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Array of 8 waypoint containers, one per kind.</summary>
    [FieldOffset(0x8)]
    [Source("lookup takes the entry from the top 3 bits of the waypoint ID")]
    public nint WaypointsByKind;

    /// <summary>Allocator of the point tree.</summary>
    [FieldOffset(0x10)]
    [Source("3218C0 frees the tree after it with it")]
    public nint MapPointAllocator;

    /// <summary>Tree of each loaded map's MSB points, by map ID.</summary>
    [FieldOffset(0x18)]
    [Source("lookup walks this tree by map ID")]
    public nint MapPoints;

    /// <summary>Number of maps in the point tree.</summary>
    [FieldOffset(0x20)]
    [Source("grows and shrinks with the tree")]
    public long MapCount;

    /// <summary>Allocator of the tree after it.</summary>
    [FieldOffset(0x28)]
    [Source("3218C0 frees the tree after it with it")]
    public nint WaypointPositionAllocator;

    /// <summary>Tree of positions of waypoints that are not in a map file.</summary>
    [FieldOffset(0x30)]
    [Source("3218C0 empties this tree, 323CA0 looks a waypoint up")]
    public nint WaypointPositions;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;
}
