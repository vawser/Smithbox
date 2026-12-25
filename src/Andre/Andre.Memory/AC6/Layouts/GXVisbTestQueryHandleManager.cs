using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSG::GXVisbTestQueryHandleManager</summary>
[GameClass("GXSG::GXVisbTestQueryHandleManager", Vtable = 0x3F93B58, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct GXVisbTestQueryHandleManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 256D2D0 stores its argument; 256D3F0 frees the queries with it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("256D2D0 stores it at the start of the list FreeQueriesBegin; 256D3F0 frees the list with it")]
    public nint FreeQueriesAllocator;

    /// <summary>Queries that can be used for a new test.</summary>
    [FieldOffset(0x18)]
    [Source("256D990, called when the test system is set up, fills it with queries; 256D3F0 deletes every entry")]
    public nint FreeQueriesBegin;

    [FieldOffset(0x20)]
    [Source("256D3F0 stops there and resets it to the begin")]
    public nint FreeQueriesEnd;

    [FieldOffset(0x28)]
    [Source("third pointer of the same list, cleared by 256D3F0")]
    public nint FreeQueriesCapacityEnd;

    [FieldOffset(0x30)]
    [Source("256D2D0 stores it at the start of the list PendingQueriesBegin; 256D3F0 frees the list with it")]
    public nint PendingQueriesAllocator;

    /// <summary>Queries given back while the graphics card still works on them.</summary>
    [FieldOffset(0x38)]
    [Source("256DB90 adds a query that is given back; 256D5D0 keeps those whose result is not there yet and moves the others to the free queries; 256D3F0 deletes every entry")]
    public nint PendingQueriesBegin;

    [FieldOffset(0x40)]
    [Source("256D3F0 stops there and resets it to the begin")]
    public nint PendingQueriesEnd;

    [FieldOffset(0x48)]
    [Source("third pointer of the same list, cleared by 256D3F0")]
    public nint PendingQueriesCapacityEnd;
}
