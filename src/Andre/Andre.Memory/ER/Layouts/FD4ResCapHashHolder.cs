using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4ResCapHashHolder. Hash table of the resources a repository holds, by name</summary>
[GameClass("FD4::FD4ResCapHashHolder", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct FD4ResCapHashHolder
{
    /// <summary>Allocator of the buckets</summary>
    [FieldOffset(0x8)]
    [Source("the buckets are allocated with it")]
    public nint Allocator;

    /// <summary>The repository the table belongs to; null for a table on its own</summary>
    [FieldOffset(0x10)]
    [Source("passed by the constructor of the repository, which is itself")]
    public nint Repository;

    /// <summary>Number of buckets</summary>
    [FieldOffset(0x1C)]
    [Source("hash of the name is divided by it")]
    public uint BucketCount;

    /// <summary>Array of pointers to the first resource of each bucket</summary>
    [FieldOffset(0x20)]
    [Source("indexed by the hash of the name; 8 bytes each")]
    public nint Buckets;
}
