using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXRenderingSystem points to at 0x12078. It has no vtable, so the game doesn't tell its name. Reuses GPU visibility queries. Queries in use are read once their result is there; released ones go back to the free list.</summary>
[GameClass("GXSR::GXRenderingSystem+12078")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXVisibilityQueryPool
{
    [FieldOffset(0x0)]
    [Source("2E9B00 makes the queries with it")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("2E99C0 frees the list FreeQueriesBegin with it; 2E9B00 grows it")]
    public nint FreeQueriesAllocator;

    [FieldOffset(0x10)]
    [Source("2E9B00 fills it with new queries; 2E9C20 puts released ones back")]
    public nint FreeQueriesBegin;

    [FieldOffset(0x18)]
    [Source("end of the list at +10, 2E9B00")]
    public nint FreeQueriesEnd;

    [FieldOffset(0x20)]
    [Source("2E9B00 grows the list when the end reaches it")]
    public nint FreeQueriesCapacityEnd;

    [FieldOffset(0x28)]
    [Source("2E99C0 frees the list ActiveQueriesBegin with it; 2E9B00 grows it")]
    public nint ActiveQueriesAllocator;

    /// <summary>Queries in use.</summary>
    [FieldOffset(0x30)]
    [Source("2E9C20 collects those in state 3 so that their result is read")]
    public nint ActiveQueriesBegin;

    [FieldOffset(0x38)]
    [Source("end of the list at +30, 2E9C20")]
    public nint ActiveQueriesEnd;

    [FieldOffset(0x40)]
    [Source("2E9B00 compares it with the wanted count and makes room")]
    public nint ActiveQueriesCapacityEnd;

    [FieldOffset(0x48)]
    [Source("2E99C0 frees the list ReleasedQueriesBegin with it")]
    public nint ReleasedQueriesAllocator;

    /// <summary>Queries that are no longer needed and go back to the free list.</summary>
    [FieldOffset(0x50)]
    [Source("inferred: 2E9C20 takes each query that is not in state 1, 2 or 3 out of this list and the active one, resets it and puts it on the free list")]
    public nint ReleasedQueriesBegin;

    [FieldOffset(0x58)]
    [Source("end of the list at +50, 2E9C20")]
    public nint ReleasedQueriesEnd;

    [FieldOffset(0x60)]
    [Source("2E99C0 clears it with the rest of the list at +50")]
    public nint ReleasedQueriesCapacityEnd;

    [FieldOffset(0x68)]
    [Source("2E9C20 takes it before it changes the lists")]
    public nint Lock;
}
