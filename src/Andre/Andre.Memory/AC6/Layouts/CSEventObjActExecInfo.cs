using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventObjActExecInfo. Object actions that an event script started</summary>
[GameClass("CS::CSEventObjActExecInfo", Vtable = 0x3896FA8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventObjActExecInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list.</summary>
    [FieldOffset(0x8)]
    [Source("B0E990 takes new entries of the list from it")]
    public nint ActionIdAllocator;

    /// <summary>Linked list of the IDs of the actions.</summary>
    [FieldOffset(0x10)]
    [Source("B0EC40 adds an entry with the given ID, 0 and -1 are left out")]
    public nint ActionIds;

    /// <summary>Number of entries in the list.</summary>
    [FieldOffset(0x18)]
    [Source("B0EC40 adds 1 for each new entry")]
    public long ActionIdCount;
}
