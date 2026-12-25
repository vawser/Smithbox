using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBSI::GXShaderFileRepositoryImpl</summary>
[GameClass("GXBSI::GXShaderFileRepositoryImpl", Vtable = 0x3E33C20, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXShaderFileRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 22BB110 stores its argument; 22BB830 frees the repository with it")]
    public nint Allocator;

    /// <summary>Hash map setting: entries per bucket before it grows.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 22BB110 sets it to 1, start of a standard hash map")]
    public float MaxLoadFactor;

    [FieldOffset(0x18)]
    [Source("22C0870 makes the list head at FileListHead from it; 22BB890 frees the entries with it")]
    public nint FileListAllocator;

    /// <summary>Loaded shader files.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 22BB110 makes the list head of the hash map")]
    public nint FileListHead;

    [FieldOffset(0x28)]
    [Source("constructor 22BB110 clears it, element count of the hash map")]
    public ulong FileCount;

    [FieldOffset(0x30)]
    [Source("constructor 22BB110 stores it at the start of the bucket array; 22BB890 frees the array with it")]
    public nint BucketsAllocator;

    [FieldOffset(0x38)]
    [Source("bucket array of the hash map, constructor 22BB110 makes it with 8 buckets")]
    public nint BucketsBegin;

    [FieldOffset(0x40)]
    [Source("end of the bucket array (constructor 22BB110)")]
    public nint BucketsEnd;

    /// <summary>Bucket count minus one.</summary>
    [FieldOffset(0x50)]
    [Source("function 22BEF00 cuts the hash of a name with it")]
    public ulong BucketMask;
}
