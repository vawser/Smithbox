using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldWaypointManagerImp. Holds the waypoints and MSB points of the loaded maps</summary>
[GameClass("CS::CSWorldWaypointManagerImp", Vtable = 0x2A26888, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct WorldWaypointMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Array of 8 waypoint containers, one per kind.</summary>
    [FieldOffset(0x8)]
    [Source("lookup takes the entry from the top 3 bits of the waypoint ID")]
    public nint WaypointsByKind;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Tree of each loaded map's MSB points, by map ID.</summary>
    [FieldOffset(0x18)]
    [Source("lookup walks this tree by map ID")]
    public nint MapPoints;

    /// <summary>Number of maps in the point tree.</summary>
    [FieldOffset(0x20)]
    [Source("grows and shrinks with the tree")]
    public long MapCount;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;
}
