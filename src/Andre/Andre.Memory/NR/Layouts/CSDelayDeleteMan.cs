using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDelayDeleteManImp. Its size isn't known: the struct ends at the last field found. Frees objects some frames later, in part on a worker thread, when nothing can use them any more</summary>
[GameClass("CS::CSDelayDeleteManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSDelayDeleteMan
{
    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x0)]
    [Source("FA7470 allocates job nodes with it, FA6FD0 frees the queues with it")]
    public nint Allocator;

    /// <summary>Number of delay queues, one per frame of delay</summary>
    [FieldOffset(0xC)]
    [Source("FA88A0 moves this many queues along each frame; FA7470 limits the delay to one less")]
    public uint QueueCount;

    /// <summary>First and last job for each frame of delay, 16 bytes each; for jobs done on the game thread</summary>
    [FieldOffset(0x10)]
    [Source("FA7470 adds a job by its delay; FA88A0 takes queue 0 and moves the others one down")]
    public nint DelayQueues;

    /// <summary>Memory of the prepared job nodes</summary>
    [FieldOffset(0x18)]
    [Source("FA6FD0 frees it together with the queues, with the count in front of it")]
    public nint NodePool;

    /// <summary>First unused job node; null for none</summary>
    [FieldOffset(0x20)]
    [Source("FA7470 takes a node from it before it allocates one")]
    public nint FirstFreeNode;

    /// <summary>Last unused job node</summary>
    [FieldOffset(0x28)]
    [Source("FA8670 puts finished nodes behind it")]
    public nint LastFreeNode;

    /// <summary>First job whose delay is over</summary>
    [FieldOffset(0x30)]
    [Source("FA88A0 moves queue 0 here; FA8670 runs the jobs from it")]
    public nint FirstReadyJob;

    /// <summary>Last job whose delay is over</summary>
    [FieldOffset(0x38)]
    [Source("FA88A0 adds the next jobs behind it")]
    public nint LastReadyJob;

    /// <summary>Number of jobs that are not done yet</summary>
    [FieldOffset(0x40)]
    [Source("FA7470 raises it, FA8670 lowers it for each finished job")]
    public uint JobCount;

    /// <summary>Most jobs that waited at one time</summary>
    [FieldOffset(0x44)]
    [Source("FA7470 raises it to JobCount when that is higher")]
    public uint MaxJobCount;

    /// <summary>Number of jobs whose delay is over</summary>
    [FieldOffset(0x48)]
    [Source("FA88A0 adds the jobs it moves to the ready list, FA8670 lowers it")]
    public uint ReadyJobCount;

    /// <summary>True once the prepared job nodes did not suffice</summary>
    [FieldOffset(0x4C)]
    [Source("FA7470 sets it when no free node is left and one has to be allocated")]
    public bool IsNodeAllocated;

    /// <summary>False to run all jobs that are due, however long it takes</summary>
    [FieldOffset(0x54)]
    [Source("same use as in ER: C28060 at the end of a map clears it until no job is left and then sets it")]
    public bool IsTimeLimited;

    /// <summary>Number of jobs run in the last round</summary>
    [FieldOffset(0x5C)]
    [Source("FA8670 clears it at its start and raises it for each job")]
    public uint RunJobCount;

    /// <summary>First and last job for each frame of delay, 16 bytes each; for jobs done on the worker thread</summary>
    [FieldOffset(0x60)]
    [Source("FA7470 adds jobs here that may run on the worker; FA88A0 moves it along like DelayQueues")]
    public nint BackgroundDelayQueues;

    /// <summary>First job that waits for the worker thread</summary>
    [FieldOffset(0x68)]
    [Source("FA88A0 collects the jobs of queue 0 here until the worker is free")]
    public nint FirstBackgroundJob;

    /// <summary>Last job that waits for the worker thread</summary>
    [FieldOffset(0x70)]
    [Source("FA88A0 adds the next jobs behind it")]
    public nint LastBackgroundJob;

    /// <summary>First job given to the worker thread</summary>
    [FieldOffset(0x78)]
    [Source("FA88A0 moves the jobs from here to the ready list when the worker has finished")]
    public nint FirstWorkerJob;

    /// <summary>Last job given to the worker thread</summary>
    [FieldOffset(0x80)]
    [Source("FA88A0 uses it as the end of that list and clears it with it")]
    public nint LastWorkerJob;

    /// <summary>Next job a worker thread takes; null once all are taken</summary>
    [FieldOffset(0x88)]
    [Source("FA8560, run by several workers at once, takes the next job from it with a compare and exchange")]
    public nint NextWorkerJob;

    /// <summary>The group of the work given to the worker threads</summary>
    [FieldOffset(0x90)]
    [Source("FA88A0 gives it to each piece of work and asks with it if all are done; FA6FD0 lets go of it")]
    public nint WorkHandle;

    /// <summary>True while the worker thread handles jobs</summary>
    [FieldOffset(0x98)]
    [Source("FA88A0 asks for the result of the work at 90 only while it is set, then clears it")]
    public bool IsWorkerBusy;

    /// <summary>Lock of the job queues</summary>
    [FieldOffset(0xA0)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint JobsLock;
}
