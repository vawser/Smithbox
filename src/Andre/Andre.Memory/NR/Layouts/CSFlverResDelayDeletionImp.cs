using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFlverResDelayDeletionImp</summary>
[GameClass("CS::CSFlverResDelayDeletionImp", Vtable = 0x2C91878, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSFlverResDelayDeletionImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x30)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_30;

    [FieldOffset(0x80)]
    [Source("C9AF80 allocates the pending list from it")]
    public nint Allocator;

    /// <summary>Overflow list of model resources waiting to be deleted. Usually empty.</summary>
    [FieldOffset(0x88)]
    [Source("C9AF80 grows the list from it when the fixed pool is full")]
    public nint PendingBegin;

    [FieldOffset(0x90)]
    [Source("C9AF80 adds at the end")]
    public nint PendingEnd;

    [FieldOffset(0x98)]
    [Source("C9AF80 grows the list when PendingEnd reaches it")]
    public nint PendingCapacityEnd;

    /// <summary>Lock that protects the waiting list.</summary>
    [FieldOffset(0xA0)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint PendingLock;

    /// <summary>Number of deletion tasks started and not yet released.</summary>
    [FieldOffset(0xE0)]
    [Source("C9B350 waits, then releases this many tasks of 20h bytes in the array at +D0 and clears it")]
    public byte DeletionTaskCount;

    /// <summary>Deletion tasks were started and have not been collected yet. It stays set after they finish, until the game collects them.</summary>
    [FieldOffset(0xE1)]
    [Source("C9B350 waits for the tasks and clears it")]
    public bool IsDeletionStarted;

    /// <summary>Not named yet. Seen: compared with the result of 214EAB0; points to an object: reads its +20 (UInt64); passed as r8 to 214EAB0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;
}
