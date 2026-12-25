using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMsbPointManImp. Its size isn't known: the struct ends at the last field found. Holds the MSB points (regions) of the loaded maps</summary>
[GameClass("CS::CSMsbPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F0)]
public unsafe struct MsbPointMan
{
    /// <summary>The areas and blocks of the loaded maps.</summary>
    [FieldOffset(0x0)]
    [Source("D0C470 looks a map block up in it by map ID")]
    public WorldInfo* WorldInfo;

    /// <summary>Allocator of Points</summary>
    [FieldOffset(0x8)]
    [Source("D0B9E0 frees the head node through it")]
    public nint PointsAllocator;

    /// <summary>Ordered set of all points, a head node</summary>
    [FieldOffset(0x10)]
    [Source("D0CC10 adds every CSMsbPoint that is set up, D0CCD0 takes it out in its destructor; D0D000 looks a point up in it")]
    public nint Points;

    /// <summary>Number of points in Points</summary>
    [FieldOffset(0x18)]
    [Source("second number of the ordered set at 10")]
    public ulong PointCount;

    /// <summary>Allocator of OwnedPoints</summary>
    [FieldOffset(0x20)]
    [Source("D0B9E0 frees the head node through it")]
    public nint OwnedPointsAllocator;

    /// <summary>Ordered set of the points the manager destroys itself, a head node</summary>
    [FieldOffset(0x28)]
    [Source("D0D000 and D0D3C0 destroy and free the points of a block that they find in it")]
    public nint OwnedPoints;

    /// <summary>Number of points in OwnedPoints</summary>
    [FieldOffset(0x30)]
    [Source("second number of the ordered set at 28")]
    public ulong OwnedPointCount;

    /// <summary>Allocator of PointsByParam</summary>
    [FieldOffset(0x38)]
    [Source("D0B9E0 frees the head node through it")]
    public nint PointsByParamAllocator;

    /// <summary>Ordered map from the region entry of the MSB file to its points, a head node</summary>
    [FieldOffset(0x40)]
    [Source("D0CC10 adds the point under the pointer at 18 of it; D0C880 collects all points with one key")]
    public nint PointsByParam;

    /// <summary>Number of entries in PointsByParam</summary>
    [FieldOffset(0x48)]
    [Source("D0B0E0 counts it up through the map at 38")]
    public ulong PointsByParamCount;

    /// <summary>Allocator of BlockIds</summary>
    [FieldOffset(0x50)]
    [Source("D0B9E0 frees the head node through it")]
    public nint BlockIdsAllocator;

    /// <summary>Ordered set of the map IDs whose points are loaded, a head node</summary>
    [FieldOffset(0x58)]
    [Source("D0CC90 adds the map ID of a block that is loaded and D0CEA0 takes it out; D0C470 looks each up in WorldInfo")]
    public nint BlockIds;

    /// <summary>Number of map IDs in BlockIds</summary>
    [FieldOffset(0x60)]
    [Source("second number of the ordered set at 58")]
    public ulong BlockIdCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to D0ED10.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64); passed as r9 to D0EC30.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 59F20BA.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); passed as r9 to 55775D1.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Allocator of CompositePoints</summary>
    [FieldOffset(0x98)]
    [Source("D0B9E0 frees the head node through it")]
    public nint CompositePointsAllocator;

    /// <summary>Ordered set of the points whose shape is made of other regions, a head node</summary>
    [FieldOffset(0xA0)]
    [Source("D0CCD0 and D0D000 tell each one with CFF240 about a removed region; CFF240 looks at the child regions of shape 6")]
    public nint CompositePoints;

    /// <summary>Number of points in CompositePoints</summary>
    [FieldOffset(0xA8)]
    [Source("second number of the ordered set at A0")]
    public ulong CompositePointCount;

    [FieldOffset(0xB0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Allocator of ChangedTypes</summary>
    [FieldOffset(0x2E0)]
    [Source("D0B9E0 frees the head node through it")]
    public nint ChangedTypesAllocator;

    /// <summary>Ordered set of the region types that changed since the last look, a head node</summary>
    [FieldOffset(0x2E8)]
    [Source("D0CA20 looks a region type up in it and takes it out; the managers of the region types (641B50 with 35) go through their regions when it was there")]
    public nint ChangedTypes;
}
