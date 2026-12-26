using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PartsbndRepositoryImp. Holds the loaded equipment archives (PARTSBND)</summary>
[GameClass("NS_SPRJ::PartsbndRepositoryImp", Vtable = 0x2B91120, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct PartsbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Number of buckets in the table</summary>
    [FieldOffset(0x84)]
    [Source("1090880 constructs the table at 68 with 25FA800")]
    public uint ResCapBucketCount;

    /// <summary>Table of the archives by name, one list per bucket</summary>
    [FieldOffset(0x88)]
    [Source("25FA4D0 looks a name up in it")]
    public nint ResCapBuckets;

    /// <summary>Allocator of the parts list</summary>
    [FieldOffset(0x90)]
    [Source("1090880 stores the allocator of the map here")]
    public nint PartsListAllocator;

    /// <summary>Head node of the map with the parts list of the game</summary>
    [FieldOffset(0x98)]
    [Source("inferred: 1090880 makes the head node with 1091380 and then reads the file other:/PartsList.bn")]
    public nint PartsListHead;

    /// <summary>Number of entries in the parts list</summary>
    [FieldOffset(0xA0)]
    [Source("1090880 clears it with the map")]
    public ulong PartsListCount;
}
