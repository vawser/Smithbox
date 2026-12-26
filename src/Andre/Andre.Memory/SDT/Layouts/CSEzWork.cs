using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSEzWork. A group of worker threads and the jobs that wait for them.</summary>
[GameClass("NS_SPRJ::CSEzWork", Vtable = 0x2BCE520, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct CSEzWork
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("list allocator")]
    public nint PendingAllocator;

    /// <summary>Head of the list of jobs that wait for a thread.</summary>
    [FieldOffset(0x18)]
    [Source("11A90C0 adds a job")]
    public nint PendingJobsHead;

    [FieldOffset(0x20)]
    [Source("list size beside its head")]
    public long PendingJobCount;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;NS_SPRJ::CSPlainSceAdaptiveMutex&lt;-1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint DLLifecycleAdapter_CSPlainSceAdaptiveMutex_1;

    [FieldOffset(0x88)]
    [Source("list allocator")]
    public nint FinishedAllocator;

    /// <summary>Head of the list of jobs that are done.</summary>
    [FieldOffset(0x90)]
    [Source("11A8EA0 adds a job after a thread ran it")]
    public nint FinishedJobsHead;

    [FieldOffset(0x98)]
    [Source("list size beside its head")]
    public long FinishedJobCount;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;NS_SPRJ::CSPlainSceAdaptiveMutex&lt;-1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)]
    public nint DLLifecycleAdapter_CSPlainSceAdaptiveMutex_1_A0;

    [FieldOffset(0x100)]
    [Source("11A8EA0 starts it when a job is done")]
    public SprjEzUpdateTask_SprjEzRabbitTask_CSEzWork FinishTask;

    [FieldOffset(0x130)]
    [Source("list allocator")]
    public nint ThreadAllocator;

    /// <summary>Head of the list of worker threads.</summary>
    [FieldOffset(0x138)]
    [Source("constructor 11A8100 adds each new thread")]
    public nint ThreadsHead;

    [FieldOffset(0x140)]
    [Source("list size beside its head")]
    public long ThreadCount;
}
