using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4ResCapHashHolder. Hash table of the resources a repository holds, by name</summary>
[GameClass("FD4::FD4ResCapHashHolder", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct FD4ResCapHashHolder
{
    /// <summary>Allocator of the table</summary>
    [FieldOffset(0x8)]
    [Source("constructor 323A870 stores what the seed returns")]
    public nint Allocator;

    /// <summary>The repository the table belongs to</summary>
    [FieldOffset(0x10)]
    [Source("inferred: constructor 323A870 stores what the seed returns, as in Elden Ring, where that is the repository itself")]
    public nint Repository;

    /// <summary>Number of buckets</summary>
    [FieldOffset(0x1C)]
    [Source("constructor 323A870 allocates 8 bytes for each; 323A720 divides the hash of the name by it")]
    public uint BucketCount;

    /// <summary>Array of pointers to the first resource of each bucket</summary>
    [FieldOffset(0x20)]
    [Source("constructor 323A870 allocates and clears it; 323A720 reads the bucket of the hash")]
    public nint Buckets;
}
