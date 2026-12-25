using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMsbPointManImp. Its size isn't known: the struct ends at the last field found. Holds the MSB points (regions) of the loaded maps</summary>
[GameClass("CS::CSMsbPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F0)]
public unsafe struct MsbPointMan
{
    /// <summary>The areas and blocks of the loaded maps.</summary>
    [FieldOffset(0x0)]
    [Source("E54030 looks a map block up in it by map ID")]
    public WorldInfo* WorldInfo;

    /// <summary>Allocator of Points</summary>
    [FieldOffset(0x8)]
    [Source("E54C40 takes an entry out of the set that starts here")]
    public nint PointsAllocator;

    /// <summary>Ordered set of all points, a head node</summary>
    [FieldOffset(0x10)]
    [Source("E54C40 looks a point up in it and takes it out")]
    public nint Points;

    /// <summary>Allocator of OwnedPoints</summary>
    [FieldOffset(0x20)]
    [Source("E55040 takes an entry out of the set that starts here")]
    public nint OwnedPointsAllocator;

    /// <summary>Ordered set of the points the manager destroys itself, a head node</summary>
    [FieldOffset(0x28)]
    [Source("E55040 destroys the points of a block that it finds in it")]
    public nint OwnedPoints;

    /// <summary>Allocator of PointsByParam</summary>
    [FieldOffset(0x38)]
    [Source("E56780 frees an entry of the map after it with it")]
    public nint PointsByParamAllocator;

    /// <summary>Ordered map from the region entry of the MSB file to its points, a head node</summary>
    [FieldOffset(0x40)]
    [Source("E54030 looks a region up in it, E56780 takes a point's entry out")]
    public nint PointsByParam;

    /// <summary>Allocator of BlockIds</summary>
    [FieldOffset(0x50)]
    [Source("E54B00 adds to the set that starts here")]
    public nint BlockIdsAllocator;

    /// <summary>Ordered set of the map IDs whose points are loaded, a head node</summary>
    [FieldOffset(0x58)]
    [Source("E54B00 adds the map ID of a block; E53E10 looks each up in WorldInfo")]
    public nint BlockIds;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to E532C0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); passed as rcx to 2A9D21; passed as r8 to 2A9D21.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Allocator of CompositePoints</summary>
    [FieldOffset(0x98)]
    [Source("E548E0 adds to and takes from the set that starts here")]
    public nint CompositePointsAllocator;

    /// <summary>Ordered set of the points whose shape is made of other regions, a head node</summary>
    [FieldOffset(0xA0)]
    [Source("E548E0 tells each one with E44970 about a removed region")]
    public nint CompositePoints;

    [FieldOffset(0xB0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Allocator of ChangedTypes</summary>
    [FieldOffset(0x2E0)]
    [Source("E54530 frees an entry of the set after it with it")]
    public nint ChangedTypesAllocator;

    /// <summary>Ordered set of the region types that changed since the last look, a head node</summary>
    [FieldOffset(0x2E8)]
    [Source("E54530 looks a region type up in it and takes it out; the managers of the region types (BAD040 with 33, 38 and 39) go through their regions when it was there")]
    public nint ChangedTypes;
}
