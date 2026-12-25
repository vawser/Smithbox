using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem points to at 0xD428. It has no vtable, so the game doesn't tell its name. Reuses GPU visibility queries. Queries in use are read once their result is there; released ones go back to the free list.</summary>
[GameClass("GXSR::GXRenderingSystem+D428", Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct GXVisibilityQueryPool
{
    [FieldOffset(0x0)]
    [Source("used for the three lists and for new queries")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("1B4EB40 frees the list FreeQueriesBegin with it; 1B4EC90 grows it")]
    public nint FreeQueriesAllocator;

    [FieldOffset(0x10)]
    [Source("queries are taken from here; function 1B4EDF0 puts released ones back")]
    public nint FreeQueriesBegin;

    [FieldOffset(0x18)]
    [Source("end of the same list")]
    public nint FreeQueriesEnd;

    [FieldOffset(0x20)]
    [Source("the list grows when the end reaches it")]
    public nint FreeQueriesCapacityEnd;

    [FieldOffset(0x28)]
    [Source("1B4EB40 frees the list ActiveQueriesBegin with it; 1B4EC90 grows it")]
    public nint ActiveQueriesAllocator;

    /// <summary>Queries in use.</summary>
    [FieldOffset(0x30)]
    [Source("function 1B4EDF0 collects those in state 3 so that their result is read")]
    public nint ActiveQueriesBegin;

    [FieldOffset(0x38)]
    [Source("end of the same list")]
    public nint ActiveQueriesEnd;

    [FieldOffset(0x40)]
    [Source("the list grows when the end reaches it")]
    public nint ActiveQueriesCapacityEnd;

    [FieldOffset(0x48)]
    [Source("1B4EB40 frees the list ReleasedQueriesBegin with it")]
    public nint ReleasedQueriesAllocator;

    /// <summary>Queries that are no longer needed and go back to the free list.</summary>
    [FieldOffset(0x50)]
    [Source("inferred: function 1B4EDF0 takes each query that is not in state 2 or 3 out of this list and the active one, resets it and puts it on the free list")]
    public nint ReleasedQueriesBegin;

    [FieldOffset(0x58)]
    [Source("end of the same list")]
    public nint ReleasedQueriesEnd;

    [FieldOffset(0x60)]
    [Source("the list grows when the end reaches it")]
    public nint ReleasedQueriesCapacityEnd;

    [FieldOffset(0x68)]
    [Source("taken around every list change")]
    public nint Lock;

    [FieldOffset(0x78)]
    [Source("passed to each new query")]
    public nint QueryHeap;
}
