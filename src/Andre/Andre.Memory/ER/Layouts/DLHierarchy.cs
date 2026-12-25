using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLLG::DLHierarchy. The tree of log categories, with the outputs and text layouts by name</summary>
[GameClass("DLLG::DLHierarchy", Vtable = 0x30CCA90, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct DLHierarchy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Top node of the tree of categories; null until the first use</summary>
    [FieldOffset(0x8)]
    [Source("1F5C7E0 makes it when it is null, with a category in it; 1F5CF90 looks a category up from it")]
    public nint RootNode;

    /// <summary>Allocator of the categories and nodes</summary>
    [FieldOffset(0x10)]
    [Source("1F5D760 returns it; 1F5C7E0 makes the root node with it")]
    public nint Allocator;

    /// <summary>Level of the log, set and read from outside; 4 at the start</summary>
    [FieldOffset(0x18)]
    [Source("1F5D800 sets it, 1F5D7B0 returns it, both under Lock; 4 when created")]
    public uint Level;

    /// <summary>Allocator of NodesByCategory</summary>
    [FieldOffset(0x20)]
    [Source("1F5F640 adds to the map it starts")]
    public nint NodesByCategoryAllocator;

    /// <summary>Ordered map from a category to its node in the tree, a head node</summary>
    [FieldOffset(0x28)]
    [Source("1F5C7E0 adds the root node; 1F5D860 looks the category of a message up in it")]
    public nint NodesByCategory;

    /// <summary>Number of entries in NodesByCategory</summary>
    [FieldOffset(0x30)]
    [Source("second number of the ordered map at 28")]
    public ulong NodesByCategoryCount;

    /// <summary>Allocator of Appenders</summary>
    [FieldOffset(0x38)]
    [Source("1F5F9F0 adds to the map it starts")]
    public nint AppendersAllocator;

    /// <summary>Ordered map from a name to an output for messages, a head node</summary>
    [FieldOffset(0x40)]
    [Source("1F5D160 looks a name up in it and adds a new DLConsoleAppender")]
    public nint Appenders;

    /// <summary>Number of entries in Appenders</summary>
    [FieldOffset(0x48)]
    [Source("second number of the ordered map at 40")]
    public ulong AppenderCount;

    /// <summary>Allocator of Layouts</summary>
    [FieldOffset(0x50)]
    [Source("1F5FC10 adds to the map it starts")]
    public nint LayoutsAllocator;

    /// <summary>Ordered map from a name to a text layout for messages, a head node</summary>
    [FieldOffset(0x58)]
    [Source("1F5D330 looks a name up in it and adds a new DLSimpleLayout")]
    public nint Layouts;

    /// <summary>Number of entries in Layouts</summary>
    [FieldOffset(0x60)]
    [Source("second number of the ordered map at 58")]
    public ulong LayoutCount;

    /// <summary>Allocator of the category cache</summary>
    [FieldOffset(0x68)]
    [Source("1F5CF90 passes it as the head of the vector to 1F60850")]
    public nint CategoryCacheAllocator;

    /// <summary>Sorted pairs of a name pointer and its category, 16 bytes each</summary>
    [FieldOffset(0x70)]
    [Source("1F5CF90 searches it by halves for the name pointer before it walks the tree")]
    public nint CategoryCacheBegin;

    /// <summary>End of the entries in CategoryCacheBegin</summary>
    [FieldOffset(0x78)]
    [Source("1F5CF90 stops at it")]
    public nint CategoryCacheEnd;

    /// <summary>End of the memory of CategoryCacheBegin</summary>
    [FieldOffset(0x80)]
    [Source("last pointer of the vector at 68")]
    public nint CategoryCacheCapacityEnd;

    /// <summary>Lock of the tree and its maps</summary>
    [FieldOffset(0x88)]
    [Source("1F5CF90, 1F5D160 and 1F5D800 take it with 1ED9770")]
    public DLPlainLightMutex Lock;
}
