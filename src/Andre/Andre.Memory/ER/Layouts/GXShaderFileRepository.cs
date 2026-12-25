using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBSI::GXShaderFileRepositoryImpl</summary>
[GameClass("GXBSI::GXShaderFileRepositoryImpl", Vtable = 0x2F0C0A8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXShaderFileRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor argument; also frees the repository")]
    public nint Allocator;

    /// <summary>Hash map setting: entries per bucket before it grows.</summary>
    [FieldOffset(0x10)]
    [Source("set to 1, start of a standard hash map")]
    public float MaxLoadFactor;

    [FieldOffset(0x18)]
    [Source("1A01890 makes the list head at FileListHead from it; 19FD8F0 frees the entries with it")]
    public nint FileListAllocator;

    /// <summary>Loaded shader files.</summary>
    [FieldOffset(0x20)]
    [Source("list head of the hash map")]
    public nint FileListHead;

    [FieldOffset(0x28)]
    [Source("element count of the hash map")]
    public ulong FileCount;

    [FieldOffset(0x30)]
    [Source("19FD8F0 frees the bucket array with it")]
    public nint BucketsAllocator;

    [FieldOffset(0x38)]
    [Source("bucket array of the hash map, 8 buckets at first")]
    public nint BucketsBegin;

    [FieldOffset(0x40)]
    [Source("end of the bucket array")]
    public nint BucketsEnd;

    [FieldOffset(0x50)]
    [Source("bucket count minus one")]
    public ulong BucketMask;

    [FieldOffset(0x58)]
    [Source("set to the number of buckets")]
    public ulong BucketCount;
}
