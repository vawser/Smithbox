using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4ResCapHashHolder. Hash table of the resources a repository holds, by name</summary>
[GameClass("FD4::FD4ResCapHashHolder", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct FD4ResCapHashHolder
{
    /// <summary>Allocator of the table</summary>
    [FieldOffset(0x8)]
    [Source("constructor 27D3820 takes it from the seed, where the repository constructor CC6430 puts the global allocator")]
    public nint Allocator;

    /// <summary>The repository the table belongs to; null if that repository did not name itself</summary>
    [FieldOffset(0x10)]
    [Source("constructor 27D3820 takes it from the seed, where the repository constructor CC6430 puts itself; the texture one CC2DD0 puts 0")]
    public nint Repository;

    /// <summary>Number of buckets</summary>
    [FieldOffset(0x1C)]
    [Source("constructor 27D3820 allocates 8 bytes for each; 10A3D0 divides the hash of the name by it")]
    public uint BucketCount;

    /// <summary>Array of pointers to the first resource of each bucket</summary>
    [FieldOffset(0x20)]
    [Source("constructor 27D3820 allocates and clears it; 10A3D0 puts the new resource first in the bucket of its hash")]
    public nint Buckets;
}
