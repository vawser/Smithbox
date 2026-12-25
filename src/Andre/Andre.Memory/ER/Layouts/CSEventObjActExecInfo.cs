using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventObjActExecInfo. Object actions that an event script started</summary>
[GameClass("CS::CSEventObjActExecInfo", Vtable = 0x2A795F0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventObjActExecInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list.</summary>
    [FieldOffset(0x8)]
    [Source("605530 frees the entries of the list with it")]
    public nint ActionIdAllocator;

    /// <summary>Linked list of the IDs of the actions.</summary>
    [FieldOffset(0x10)]
    [Source("6055A0 adds an entry with the given ID, 0 and -1 are left out")]
    public nint ActionIds;

    /// <summary>Number of entries in the list.</summary>
    [FieldOffset(0x18)]
    [Source("6055A0 adds 1 for each new entry")]
    public long ActionIdCount;
}
