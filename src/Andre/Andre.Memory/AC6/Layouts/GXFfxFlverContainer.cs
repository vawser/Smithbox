using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXFFX::GXFfxFlverContainer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXFFX::GXFfxFlverContainer", Vtable = 0x3FB79B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXFfxFlverContainer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the hash map's entry list from model ID to model</summary>
    [FieldOffset(0x10)]
    [Source("allocator part of the hash map; +8 is the map's load factor 1.0")]
    public nint ModelMapAllocator;

    /// <summary>List head of the map's entries</summary>
    [FieldOffset(0x18)]
    [Source("end node in the lookup 26936F0")]
    public nint ModelMapHead;

    /// <summary>Number of models in the container</summary>
    [FieldOffset(0x20)]
    [Source("cleared with the list in the destructor")]
    public long ModelCount;

    /// <summary>Bucket table of the map</summary>
    [FieldOffset(0x30)]
    [Source("indexed by twice the masked FNV hash of the ID")]
    public nint ModelBuckets;

    /// <summary>Mask that turns a hash into a bucket</summary>
    [FieldOffset(0x48)]
    [Source("ANDed with the hash in 26936F0")]
    public ulong BucketMask;
}
