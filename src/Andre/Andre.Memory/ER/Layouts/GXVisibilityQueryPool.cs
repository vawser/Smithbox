using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem points to at 0xD428. It has no vtable, so the game doesn't tell its name. Reuses GPU visibility queries. A query goes from free to waiting to being read, then back to free.</summary>
[GameClass("GXSR::GXRenderingSystem+D428", Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct GXVisibilityQueryPool
{
    [FieldOffset(0x0)] [Source("used for the three lists and for new queries")] public nint Allocator;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] [Source("queries are taken from here and returned after reading")] public nint FreeQueriesBegin;
    [FieldOffset(0x18)] [Source("end of the same list")] public nint FreeQueriesEnd;
    [FieldOffset(0x20)] [Source("the list grows when the end reaches it")] public nint FreeQueriesCapacityEnd;
    [FieldOffset(0x28)] public ulong Unk_28;

    /// <summary>Queries whose result is not known yet.</summary>
    [FieldOffset(0x30)] [Source("those in state 3 are passed on so that their result is read; a query leaves the list once it is done")] public nint WaitingQueriesBegin;
    [FieldOffset(0x38)] [Source("end of the same list")] public nint WaitingQueriesEnd;
    [FieldOffset(0x40)] [Source("the list grows when the end reaches it")] public nint WaitingQueriesCapacityEnd;
    [FieldOffset(0x48)] public ulong Unk_48;

    /// <summary>Queries whose result is being read.</summary>
    [FieldOffset(0x50)] [Source("their result is read, then they return to the free list")] public nint ReadingQueriesBegin;
    [FieldOffset(0x58)] [Source("end of the same list")] public nint ReadingQueriesEnd;
    [FieldOffset(0x60)] [Source("the list grows when the end reaches it")] public nint ReadingQueriesCapacityEnd;
    [FieldOffset(0x68)] [Source("taken around every list change")] public nint Lock;
    [FieldOffset(0x78)] [Source("passed to each new query")] public nint QueryHeap;
}
