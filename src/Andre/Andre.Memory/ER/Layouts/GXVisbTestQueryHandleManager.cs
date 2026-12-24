using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXVisbTestQueryHandleManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXVisbTestQueryHandleManager", Vtable = 0x303C6A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct GXVisbTestQueryHandleManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor argument, used for the queries")]
    public nint Allocator;

    [FieldOffset(0x10)]
    public ulong Unk_10;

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
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x50)]
    [Source("passed to each query")]
    public nint QueryHeap;
}
