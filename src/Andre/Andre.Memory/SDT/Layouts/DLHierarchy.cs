using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLLG::DLHierarchy. The tree of log categories, with the outputs and text layouts by name</summary>
[GameClass("DLLG::DLHierarchy", Vtable = 0x2DE1ED8, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct DLHierarchy
{
    [FieldOffset(0x0)]
    public DLCategoryRepository Base;

    /// <summary>Number of entries in Appenders</summary>
    [FieldOffset(0x48)]
    [Source("second number of the ordered map at 40")]
    public ulong AppenderCount;

    /// <summary>Allocator of Layouts</summary>
    [FieldOffset(0x50)]
    [Source("1A9E910 adds to the map it starts")]
    public nint LayoutsAllocator;

    /// <summary>Ordered map from a name to a text layout for messages, a head node</summary>
    [FieldOffset(0x58)]
    [Source("1A9C050 looks a name up in it and adds a new DLSimpleLayout")]
    public nint Layouts;

    /// <summary>Number of entries in Layouts</summary>
    [FieldOffset(0x60)]
    [Source("second number of the ordered map at 58")]
    public ulong LayoutCount;

    /// <summary>Allocator of the category cache</summary>
    [FieldOffset(0x68)]
    [Source("1A9BCB0 passes it as the head of the vector to 1A9F550")]
    public nint CategoryCacheAllocator;

    /// <summary>Sorted pairs of a name pointer and its category, 16 bytes each</summary>
    [FieldOffset(0x70)]
    [Source("1A9BCB0 searches it by halves for the name pointer before it walks the tree")]
    public nint CategoryCacheBegin;

    /// <summary>End of the entries in CategoryCacheBegin</summary>
    [FieldOffset(0x78)]
    [Source("1A9BCB0 stops at it")]
    public nint CategoryCacheEnd;

    /// <summary>End of the memory of CategoryCacheBegin</summary>
    [FieldOffset(0x80)]
    [Source("last pointer of the vector at 68")]
    public nint CategoryCacheCapacityEnd;

    /// <summary>Lock of the tree and its maps</summary>
    [FieldOffset(0x88)]
    [Source("1A9BCB0, 1A9BE80 and 1A9C520 take it with 19FBF60")]
    public DLPlainLightMutex Lock;
}
