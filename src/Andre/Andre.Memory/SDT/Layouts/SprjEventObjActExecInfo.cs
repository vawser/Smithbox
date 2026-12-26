using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventObjActExecInfo. Object actions that an event script started</summary>
[GameClass("NS_SPRJ::SprjEventObjActExecInfo", Vtable = 0x2991FF8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjEventObjActExecInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list.</summary>
    [FieldOffset(0x8)]
    [Source("6DA790 makes the list after it with it, 6DA960 frees the entries")]
    public nint ActionIdAllocator;

    /// <summary>Linked list of the IDs of the started object acts.</summary>
    [FieldOffset(0x10)]
    [Source("6DA9D0 adds an entry, 6DA960 removes them all")]
    public nint ActionIds;

    /// <summary>Number of IDs in the list.</summary>
    [FieldOffset(0x18)]
    [Source("6DA9D0 raises it, 6DA960 sets 0")]
    public long ActionIdCount;
}
