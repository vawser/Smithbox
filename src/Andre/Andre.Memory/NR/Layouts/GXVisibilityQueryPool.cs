using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXRenderingSystem points to at 0xDA70. It has no vtable, so the game doesn't tell its name. Reuses GPU visibility queries. Queries in use are watched for their result; released ones go back to the free list once the GPU is done with them.</summary>
[GameClass("GXSR::GXRenderingSystem+DA70", Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct GXVisibilityQueryPool
{
    [FieldOffset(0x0)]
    [Source("used for the three lists and for new queries")]
    public nint Allocator;

    /// <summary>Queries ready to be used.</summary>
    [FieldOffset(0x10)]
    [Source("function 1D28CD0 fills it with the first queries; function 1D28DB0 puts released queries back")]
    public nint FreeQueriesBegin;

    [FieldOffset(0x18)]
    [Source("end of the same list")]
    public nint FreeQueriesEnd;

    [FieldOffset(0x20)]
    [Source("the list grows when the end reaches it")]
    public nint FreeQueriesCapacityEnd;

    /// <summary>Queries in use.</summary>
    [FieldOffset(0x30)]
    [Source("function 1D28DB0 walks it and hands those in state 3 to 1D290B0, which reads their result; a query leaves it when it goes back to the free list")]
    public nint ActiveQueriesBegin;

    [FieldOffset(0x38)]
    [Source("end of the same list")]
    public nint ActiveQueriesEnd;

    [FieldOffset(0x40)]
    [Source("third pointer of the same list")]
    public nint ActiveQueriesCapacityEnd;

    /// <summary>Queries to go back to the free list as soon as the GPU no longer works on them.</summary>
    [FieldOffset(0x50)]
    [Source("inferred: function 1D28DB0 takes each query that is not in state 2 or 3 out of this list and the one at 30h, resets it and adds it to the free list")]
    public nint ReleasedQueriesBegin;

    [FieldOffset(0x58)]
    [Source("end of the same list")]
    public nint ReleasedQueriesEnd;

    [FieldOffset(0x60)]
    [Source("third pointer of the same list")]
    public nint ReleasedQueriesCapacityEnd;

    [FieldOffset(0x68)]
    [Source("taken around every list change")]
    public nint Lock;

    [FieldOffset(0x98)]
    [Source("its address is passed to each new query")]
    public nint QueryHeap;
}
