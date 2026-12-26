using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXFFX::GXFfxFlverContainer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXFFX::GXFfxFlverContainer", Vtable = 0x326A070)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXFfxFlverContainer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the hash map from model ID to model</summary>
    [FieldOffset(0x10)]
    [Source("allocator part of the hash map; +8 is the map's load factor 1.0")]
    public nint ModelMapAllocator;

    /// <summary>List head of the map's entries</summary>
    [FieldOffset(0x18)]
    [Source("end node in the lookup 3FC020")]
    public nint ModelMapHead;

    /// <summary>Number of models in the container</summary>
    [FieldOffset(0x20)]
    [Source("3FC0E0 clears it with the list")]
    public long ModelCount;

    /// <summary>Allocator of the bucket table</summary>
    [FieldOffset(0x28)]
    [Source("allocator part of the vector at +30")]
    public nint ModelBucketsAllocator;

    /// <summary>Bucket table of the map</summary>
    [FieldOffset(0x30)]
    [Source("3FC020 indexes it by twice the masked FNV hash of the ID")]
    public nint ModelBuckets;

    /// <summary>End of the bucket table</summary>
    [FieldOffset(0x38)]
    [Source("second pointer of the vector; 3FC0E0 clears all three")]
    public nint ModelBucketsEnd;

    /// <summary>End of the bucket table's memory</summary>
    [FieldOffset(0x40)]
    [Source("third pointer of the vector; 3FC0E0 works out the size to free from it")]
    public nint ModelBucketsCapacityEnd;

    /// <summary>Mask that turns a hash into a bucket</summary>
    [FieldOffset(0x48)]
    [Source("ANDed with the hash in 3FC020")]
    public ulong BucketMask;
}
