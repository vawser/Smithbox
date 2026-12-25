using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLLG::DLHierarchy. Its size isn't known: the struct ends at the last field found. The tree of log categories, with the outputs and text layouts by name</summary>
[GameClass("DLLG::DLHierarchy")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct DLHierarchy
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 128 of DLLG::DLHierarchy; passed as rdx to virtual 10 of DLLG::DLHierarchy; passed as rdx to virtual 0 of DLLG::DLHierarchy.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Top node of the tree of categories; null until the first use</summary>
    [FieldOffset(0x8)]
    [Source("2204680 makes it when it is null, with a category in it, and puts it into the map at 20")]
    public nint RootNode;

    /// <summary>Allocator of the categories and nodes</summary>
    [FieldOffset(0x10)]
    [Source("2204680 makes the root node with it")]
    public nint Allocator;

    /// <summary>Level of the log, set from outside</summary>
    [FieldOffset(0x18)]
    [Source("22056C0 sets it under Lock")]
    public uint Level;

    /// <summary>Allocator of the map from category to node</summary>
    [FieldOffset(0x20)]
    [Source("2204680 adds the root node to the map it starts, through 2206880")]
    public nint NodesByCategoryAllocator;

    /// <summary>Allocator of the map from a name to a text layout</summary>
    [FieldOffset(0x50)]
    [Source("2205CB0 adds a text layout by its name to the map it starts, through 2206980")]
    public nint LayoutsAllocator;

    /// <summary>Allocator of the category cache</summary>
    [FieldOffset(0x68)]
    [Source("2204E00 passes it as the head of the vector to 22075A0")]
    public nint CategoryCacheAllocator;

    /// <summary>Sorted pairs of a name pointer and its category, 16 bytes each</summary>
    [FieldOffset(0x70)]
    [Source("2204E00 searches it for the name before it walks the tree")]
    public nint CategoryCacheBegin;

    /// <summary>End of the entries in CategoryCacheBegin</summary>
    [FieldOffset(0x78)]
    [Source("2204E00 stops at it")]
    public nint CategoryCacheEnd;

    /// <summary>Lock of the tree and its maps</summary>
    [FieldOffset(0x88)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint Lock;
}
