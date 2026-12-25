using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXVisbTestQueryHandleManager</summary>
[GameClass("GXSG::GXVisbTestQueryHandleManager", Vtable = 0x303C6A0, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct GXVisbTestQueryHandleManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor argument, used for the queries")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("1B7DE50 stores it at the start of the list FreeQueriesBegin; 1B7DF70 frees the list with it")]
    public nint FreeQueriesAllocator;

    [FieldOffset(0x18)]
    [Source("filled with all queries when created")]
    public nint FreeQueriesBegin;

    [FieldOffset(0x20)]
    [Source("end of the same list")]
    public nint FreeQueriesEnd;

    [FieldOffset(0x28)]
    [Source("the list grows when the end reaches it")]
    public nint FreeQueriesCapacityEnd;

    [FieldOffset(0x30)]
    [Source("1B7DE50 stores it at the start of the list PendingQueriesBegin; 1B7DF70 frees the list with it")]
    public nint PendingQueriesAllocator;

    /// <summary>Queries that the GPU still works on or whose result is still to be read.</summary>
    [FieldOffset(0x38)]
    [Source("1B7DF70 deletes every entry")]
    public nint PendingQueriesBegin;

    [FieldOffset(0x40)]
    [Source("1B7DF70 stops there and resets it to the begin")]
    public nint PendingQueriesEnd;

    [FieldOffset(0x48)]
    [Source("third pointer of the same list, cleared by 1B7DF70")]
    public nint PendingQueriesCapacityEnd;

    [FieldOffset(0x50)]
    [Source("passed to each query")]
    public nint QueryHeap;
}
