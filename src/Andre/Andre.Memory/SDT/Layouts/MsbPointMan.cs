using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMsbPointManImp. Its size isn't known: the struct ends at the last field found. Holds the MSB points (regions) of the loaded maps</summary>
[GameClass("NS_SPRJ::CSMsbPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct MsbPointMan
{
    /// <summary>The areas and blocks of the loaded maps</summary>
    [FieldOffset(0x0)]
    [Source("10A27E0 looks a map block up in it by map ID with 82B290")]
    public WorldInfo* WorldInfo;

    /// <summary>Allocator of Points</summary>
    [FieldOffset(0x8)]
    [Source("10A2430 frees the head node of Points through it")]
    public nint PointsAllocator;

    /// <summary>Ordered set of all points, a head node</summary>
    [FieldOffset(0x10)]
    [Source("10A25D0 and 10A2960 look for a region in it by its MSB entry; 10A26F0 passes every point to a function")]
    public nint Points;

    /// <summary>Number of entries in Points</summary>
    [FieldOffset(0x18)]
    [Source("10A1DC0 raises it for each point it puts into the set")]
    public ulong PointCount;

    /// <summary>Allocator of BlockIds</summary>
    [FieldOffset(0x20)]
    [Source("10A2430 frees the head node of BlockIds through it; 10A2AA0 adds through it")]
    public nint BlockIdsAllocator;

    /// <summary>Ordered set of the map IDs whose points are loaded, a head node</summary>
    [FieldOffset(0x28)]
    [Source("10A2AA0 adds the map ID of a block that is loaded and 10A2B10 takes it out; 10A27E0 looks each up in WorldInfo")]
    public nint BlockIds;

    /// <summary>Number of entries in BlockIds</summary>
    [FieldOffset(0x30)]
    [Source("10A2AA0 adds with 8A8600, whose insert 8A7BE0 raises it by one")]
    public ulong BlockIdCount;

    [FieldOffset(0x50)]
    public ulong Unk_50;
}
