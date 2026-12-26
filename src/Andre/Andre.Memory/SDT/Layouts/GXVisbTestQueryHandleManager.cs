using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXVisbTestQueryHandleManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXVisbTestQueryHandleManager", Vtable = 0x32627C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXVisbTestQueryHandleManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 3713B0 stores its argument; 3715A0 makes the queries with it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("3713B0 stores it at the start of the list FreeQueriesBegin; 371480 frees the list with it")]
    public nint FreeQueriesAllocator;

    /// <summary>Queries that can be used.</summary>
    [FieldOffset(0x18)]
    [Source("3715A0 adds new GXVisibilityQueryHandle objects when the manager is set up")]
    public nint FreeQueriesBegin;

    [FieldOffset(0x20)]
    [Source("3715A0 adds at the end")]
    public nint FreeQueriesEnd;

    [FieldOffset(0x28)]
    [Source("3715A0 grows the vector when the end reaches it")]
    public nint FreeQueriesCapacityEnd;

    [FieldOffset(0x30)]
    [Source("3713B0 stores it at the start of the list PendingQueriesBegin; 371480 frees the list with it")]
    public nint PendingQueriesAllocator;

    /// <summary>Queries that the GPU still works on or whose result is still to be read.</summary>
    [FieldOffset(0x38)]
    [Source("371480 deletes every entry")]
    public nint PendingQueriesBegin;

    [FieldOffset(0x40)]
    [Source("371480 stops there and resets it to the begin")]
    public nint PendingQueriesEnd;

    [FieldOffset(0x48)]
    [Source("third pointer of the same list, cleared by 371480")]
    public nint PendingQueriesCapacityEnd;
}
