using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEzWork. A group of worker threads and the jobs that wait for them.</summary>
[GameClass("CS::CSEzWork", Vtable = 0x3B75D80, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct CSEzWork
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("list allocator")]
    public nint PendingAllocator;

    /// <summary>Head of the list of jobs that wait for a thread.</summary>
    [FieldOffset(0x18)]
    [Source("175BA40 adds a CSEzWorkFragment at the end and counts it at 20")]
    public nint PendingJobsHead;

    [FieldOffset(0x20)]
    [Source("list size beside its head")]
    public long PendingJobCount;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint DLPlainAdaptiveMutex_1;

    [FieldOffset(0x60)]
    [Source("list allocator")]
    public nint FinishedAllocator;

    /// <summary>Head of the list of jobs that are done.</summary>
    [FieldOffset(0x68)]
    [Source("175B7A0 adds a job after 175BC90 ran it; 175B850 deletes all of them in a later task")]
    public nint FinishedJobsHead;

    [FieldOffset(0x70)]
    [Source("list size beside its head")]
    public long FinishedJobCount;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint DLPlainAdaptiveMutex_1_78;

    [FieldOffset(0xB0)]
    [Source("175B7A0 starts it when a job is done")]
    public CSEzUpdateTask_CSEzRabbitTask_CSEzWork FinishTask;

    [FieldOffset(0xE0)]
    [Source("list allocator")]
    public nint ThreadAllocator;

    /// <summary>Head of the list of worker threads.</summary>
    [FieldOffset(0xE8)]
    [Source("the constructor adds each numbered thread, 175BA40 wakes them")]
    public nint ThreadsHead;

    [FieldOffset(0xF0)]
    [Source("list size beside its head")]
    public long ThreadCount;
}
