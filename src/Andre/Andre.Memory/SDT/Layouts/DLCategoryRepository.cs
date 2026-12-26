using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLLG::DLCategoryRepository. The part of the tree of log categories that finds categories and outputs</summary>
[GameClass("DLLG::DLCategoryRepository", Vtable = 0x2DE1E10, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLCategoryRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Top node of the tree of categories; null until the first use</summary>
    [FieldOffset(0x8)]
    [Source("1A9B500 makes it when it is null, with a category in it; 1A9BCB0 looks a category up from it")]
    public nint RootNode;

    /// <summary>Allocator of the categories and nodes</summary>
    [FieldOffset(0x10)]
    [Source("1A9C480 returns it; 1A9B500 makes the root node with it")]
    public nint Allocator;

    /// <summary>Level of the log, set and read from outside; 4 at the start</summary>
    [FieldOffset(0x18)]
    [Source("1A9C520 sets it, 1A9C4D0 returns it, both under Lock; 4 when created")]
    public uint Level;

    /// <summary>Allocator of NodesByCategory</summary>
    [FieldOffset(0x20)]
    [Source("1A9E340 adds to the map it starts")]
    public nint NodesByCategoryAllocator;

    /// <summary>Ordered map from a category to its node in the tree, a head node</summary>
    [FieldOffset(0x28)]
    [Source("1A9B500 adds the root node; 1A9C580 looks the category of a message up in it")]
    public nint NodesByCategory;

    /// <summary>Number of entries in NodesByCategory</summary>
    [FieldOffset(0x30)]
    [Source("second number of the ordered map at 28")]
    public ulong NodesByCategoryCount;

    /// <summary>Allocator of Appenders</summary>
    [FieldOffset(0x38)]
    [Source("1A9E6F0 adds to the map it starts")]
    public nint AppendersAllocator;

    /// <summary>Ordered map from a name to an output for messages, a head node</summary>
    [FieldOffset(0x40)]
    [Source("1A9BE80 looks a name up in it and adds a new DLConsoleAppender")]
    public nint Appenders;
}
