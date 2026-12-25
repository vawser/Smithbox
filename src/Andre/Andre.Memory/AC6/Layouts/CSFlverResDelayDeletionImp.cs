using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFlverResDelayDeletionImp</summary>
[GameClass("CS::CSFlverResDelayDeletionImp", Vtable = 0x3A81DD8, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSFlverResDelayDeletionImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x30)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_30;

    [FieldOffset(0x58)]
    [Source("1318790 frees PendingPool with it")]
    public nint PoolAllocator;

    /// <summary>Fixed places for model resources waiting to be deleted.</summary>
    [FieldOffset(0x60)]
    [Source("1318D00 stores the FD4ResCap pointer in a free entry of 10h bytes")]
    public nint PendingPool;

    [FieldOffset(0x68)]
    [Source("1318D00 takes the free entry of PendingPool from it, -1 when there is none")]
    public int FirstFreeEntry;

    [FieldOffset(0x80)]
    [Source("list allocator of the list after it")]
    public nint Allocator;

    /// <summary>Overflow list of model resources waiting to be deleted. Usually empty.</summary>
    [FieldOffset(0x88)]
    [Source("1318D00 adds an FD4ResCap pointer here when the fixed pool at 60 is full")]
    public nint PendingBegin;

    [FieldOffset(0x90)]
    [Source("1318D00 adds at the end")]
    public nint PendingEnd;

    [FieldOffset(0x98)]
    [Source("1318D00 grows the list when PendingEnd reaches it")]
    public nint PendingCapacityEnd;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)]
    public nint DLNonCopyable;

    /// <summary>The deletion tasks handed to worker threads.</summary>
    [FieldOffset(0xD0)]
    [Source("1319030 builds one task of 20h bytes per thread in it; 13192B0 destroys them")]
    public nint DeletionFragments;

    [FieldOffset(0xD8)]
    [Source("1319030 starts the tasks with it; 13192B0 waits on it")]
    public nint WorkHandle;

    /// <summary>Number of deletion tasks.</summary>
    [FieldOffset(0xE0)]
    [Source("1319030 stores the number of worker threads, or a fixed limit when that is lower; 13192B0 goes through that many")]
    public byte FragmentCount;

    /// <summary>Deletion tasks were started and have not been collected yet. It stays set after they finish, until the game collects them.</summary>
    [FieldOffset(0xE1)]
    [Source("1319030 sets it when it hands the deletion tasks to worker threads; 13192B0 waits for them and clears it")]
    public bool IsDeletionStarted;

    /// <summary>List of resources that can be freed now.</summary>
    [FieldOffset(0xE8)]
    [Source("1318BF0 takes the entries out one by one and frees each")]
    public nint FinishedHead;
}
