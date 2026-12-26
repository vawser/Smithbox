using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSGparamRepositoryImp. Holds the loaded graphics parameter files (GPARAM)</summary>
[GameClass("NS_SPRJ::CSGparamRepositoryImp", Vtable = 0x2B54118, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSGparamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Allocator of the map</summary>
    [FieldOffset(0x68)]
    [Source("F449B0 constructs the map header here")]
    public nint MapAllocator;

    /// <summary>Head node of a map kept beside the table of files</summary>
    [FieldOffset(0x70)]
    [Source("F449B0 makes the head node; F44C00 walks the map from it")]
    public nint MapHead;

    /// <summary>Number of entries in the map</summary>
    [FieldOffset(0x78)]
    [Source("F44C00 clears it with the map")]
    public ulong MapCount;

    /// <summary>Number of buckets in the table of files</summary>
    [FieldOffset(0x9C)]
    [Source("F449B0 constructs the table at 80 with 25FA800")]
    public uint ResCapBucketCount;

    /// <summary>Table of the files by name, one list per bucket</summary>
    [FieldOffset(0xA0)]
    [Source("25FA4D0 looks a name up in it")]
    public nint ResCapBuckets;
}
