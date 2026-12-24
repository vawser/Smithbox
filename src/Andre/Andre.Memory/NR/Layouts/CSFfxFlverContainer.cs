using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFfxFlverContainer</summary>
[GameClass("CS::CSFfxFlverContainer", Vtable = 0x2C95AA0, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSFfxFlverContainer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the hash map's entry list from model ID to model</summary>
    [FieldOffset(0x10)]
    [Source("1E87660 frees the map's entries with it")]
    public nint ModelMapAllocator;

    /// <summary>List head of the map's entries</summary>
    [FieldOffset(0x18)]
    [Source("list head walked in 1E87780 and 1E87720")]
    public nint ModelMapHead;

    /// <summary>Number of models in the container</summary>
    [FieldOffset(0x20)]
    [Source("1E87AA6 lowers it for each removed entry")]
    public long ModelCount;

    /// <summary>Bucket table of the map</summary>
    [FieldOffset(0x30)]
    [Source("1E87AAA indexes it by twice the masked hash of the ID")]
    public nint ModelBuckets;

    /// <summary>Mask that turns a hash into a bucket</summary>
    [FieldOffset(0x48)]
    [Source("1E87AFB ands it with the hash of the ID")]
    public ulong BucketMask;
}
