using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSG::GXVisbTestQueryHandleManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXVisbTestQueryHandleManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct GXVisbTestQueryHandleManager
{
    [FieldOffset(0x8)]
    [Source("constructor argument, used for the queries")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("filled with all queries when created")]
    public nint FreeQueriesBegin;

    [FieldOffset(0x20)]
    [Source("end of the same list")]
    public nint FreeQueriesEnd;

    [FieldOffset(0x28)]
    [Source("the list grows when the end reaches it")]
    public nint FreeQueriesCapacityEnd;

    /// <summary>Queries that the GPU still works on or whose result is still to be read.</summary>
    [FieldOffset(0x38)]
    [Source("function 1D580F0 walks it: queries in state 2 or 3 stay and are passed on to have their result read, the others are reset and added to the free list")]
    public nint PendingQueriesBegin;

    [FieldOffset(0x40)]
    [Source("end of the same list")]
    public nint PendingQueriesEnd;

    [FieldOffset(0x48)]
    [Source("third pointer of the same list, set by constructor 1D57DE0")]
    public nint PendingQueriesCapacityEnd;

    [FieldOffset(0x50)]
    [Source("passed to each query")]
    public nint QueryHeap;
}
