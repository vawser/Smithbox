using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzWork. A group of worker threads and the jobs that wait for them.</summary>
[GameClass("CS::CSEzWork", Vtable = 0x2C00F48, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSEzWork
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint PendingAllocator;

    /// <summary>Head of the list of jobs that wait for a thread.</summary>
    [FieldOffset(0x10)]
    [Source("E83FA0 adds a job, the threads take one with E84110")]
    public nint PendingJobsHead;

    [FieldOffset(0x18)]
    [Source("list size beside its head")]
    public long PendingJobCount;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint DLPlainAdaptiveMutex_1;

    [FieldOffset(0x58)]
    [Source("list allocator")]
    public nint FinishedAllocator;

    /// <summary>Head of the list of jobs that are done.</summary>
    [FieldOffset(0x60)]
    [Source("E84190 adds a job after a thread ran it")]
    public nint FinishedJobsHead;

    [FieldOffset(0x68)]
    [Source("list size beside its head")]
    public long FinishedJobCount;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x70)]
    public nint DLPlainAdaptiveMutex_1_70;

    [FieldOffset(0xA8)]
    [Source("vtable of an embedded CS::CSEzUpdateTask<CS::CSEzRabbitTask,CS::CSEzWork>, whose own fields aren't traced")]
    public nint FinishTask;

    /// <summary>Not named yet. Seen: set through E83120 to the result of 1EBD430, by E84CF0; set through E83120 to the result of 1EBD430, by 23C4F0; set through E83120 to the result of 1EBD430, by BFD5D0 sets up or destroys CS::CSHkAiSilhouetteGeneratorHelper.</summary>
    [FieldOffset(0xC8)]
    public CSEzWork* Unk_C8;

    [FieldOffset(0xD8)]
    [Source("list allocator")]
    public nint ThreadAllocator;

    /// <summary>Head of the list of worker threads.</summary>
    [FieldOffset(0xE0)]
    [Source("the constructor adds each numbered thread, E83FA0 wakes them")]
    public nint ThreadsHead;

    [FieldOffset(0xE8)]
    [Source("list size beside its head")]
    public long ThreadCount;
}
