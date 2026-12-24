using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFlverResDelayDeletionImp</summary>
[GameClass("CS::CSFlverResDelayDeletionImp", Vtable = 0x2B74720, Size = 0xF0)]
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
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x80)]
    [Source("list allocator of the list after it")]
    public nint Allocator;

    /// <summary>Overflow list of model resources waiting to be deleted. Usually empty.</summary>
    [FieldOffset(0x88)]
    [Source("B579B0 adds an FD4ResCap pointer here when the fixed pool at 60 is full")]
    public nint PendingBegin;

    [FieldOffset(0x90)]
    [Source("B579B0 adds at the end")]
    public nint PendingEnd;

    [FieldOffset(0x98)]
    [Source("B579B0 grows the list when PendingEnd reaches it")]
    public nint PendingCapacityEnd;

    [FieldOffset(0xA0)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Deletion tasks were started and have not been collected yet. It stays set after they finish, until the game collects them.</summary>
    [FieldOffset(0xE1)]
    [Source("B57CD0 sets it when it hands the deletion tasks to worker threads; B57EB0 waits for them and clears it")]
    public bool IsDeletionStarted;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;
}
