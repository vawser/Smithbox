using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSDelayDeleteManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSDelayDeleteManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSDelayDeleteMan
{
    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x0)]
    [Source("E79E50 allocates job nodes with it, E79AB0 frees the queues with it")]
    public nint Allocator;

    /// <summary>Number of nodes in NodePool</summary>
    [FieldOffset(0x8)]
    [Source("E7B150 multiplies it by the node size 20h to know if a finished node lies in NodePool; only others are freed one by one")]
    public uint NodePoolCount;

    /// <summary>Number of delay queues, one per frame of delay</summary>
    [FieldOffset(0xC)]
    [Source("E7B4E0 moves this many queues along each frame; E79E50 limits the delay to one less")]
    public uint QueueCount;

    /// <summary>First and last job for each frame of delay, 16 bytes each; for jobs done on the game thread</summary>
    [FieldOffset(0x10)]
    [Source("E79E50 adds a job by its delay; E7B4E0 takes queue 0 and moves the others one down")]
    public nint DelayQueues;

    /// <summary>Memory of the prepared job nodes, 20h bytes each</summary>
    [FieldOffset(0x18)]
    [Source("E7B150 compares finished nodes with its range; E79AB0 frees it")]
    public nint NodePool;

    /// <summary>First unused job node; null for none</summary>
    [FieldOffset(0x20)]
    [Source("E79E50 takes a node from it before it allocates one")]
    public nint FirstFreeNode;

    /// <summary>Last unused job node</summary>
    [FieldOffset(0x28)]
    [Source("E7B150 puts finished nodes behind it")]
    public nint LastFreeNode;

    /// <summary>First job whose delay is over</summary>
    [FieldOffset(0x30)]
    [Source("E7B4E0 moves queue 0 here; E7B150 runs the jobs from it")]
    public nint FirstReadyJob;

    /// <summary>Last job whose delay is over</summary>
    [FieldOffset(0x38)]
    [Source("E7B4E0 adds the next jobs behind it")]
    public nint LastReadyJob;

    /// <summary>Number of jobs that are not done yet</summary>
    [FieldOffset(0x40)]
    [Source("E79E50 raises it, E7B150 lowers it for each finished job")]
    public uint JobCount;

    /// <summary>Most jobs that waited at one time</summary>
    [FieldOffset(0x44)]
    [Source("E79E50 raises it to JobCount when that is higher")]
    public uint MaxJobCount;

    /// <summary>Number of jobs whose delay is over</summary>
    [FieldOffset(0x48)]
    [Source("E7B4E0 adds the jobs it moves to the ready list, E7B150 lowers it")]
    public uint ReadyJobCount;

    /// <summary>True once the prepared job nodes did not suffice</summary>
    [FieldOffset(0x4C)]
    [Source("E79E50 sets it when no free node is left and one has to be allocated")]
    public bool IsNodeAllocated;

    /// <summary>Longest time to run jobs in a frame, in seconds</summary>
    [FieldOffset(0x50)]
    [Source("E7B150 stops once the seconds since its start are more than this, or 1.5 times this with more than 2000 jobs waiting")]
    public float TimeLimit;

    /// <summary>False to run all jobs that are due, however long it takes</summary>
    [FieldOffset(0x54)]
    [Source("E7B150 only stops at TimeLimit when it is set; InGameStep::STEP_MoveMap_Finish (AED820) clears it until no job is left")]
    public bool IsTimeLimited;

    /// <summary>How long the jobs of the last round took, in seconds</summary>
    [FieldOffset(0x58)]
    [Source("E7B150 stores the seconds from its start to its end")]
    public float LastRunTime;

    /// <summary>Number of jobs run in the last round</summary>
    [FieldOffset(0x5C)]
    [Source("E7B150 clears it at its start and raises it for each job")]
    public uint RunJobCount;

    /// <summary>First and last job for each frame of delay, 16 bytes each; for jobs done on the worker</summary>
    [FieldOffset(0x60)]
    [Source("E79E50 adds jobs here that may run on the worker; E7B4E0 moves it along like DelayQueues")]
    public nint BackgroundDelayQueues;

    /// <summary>First job that waits for the worker threads</summary>
    [FieldOffset(0x68)]
    [Source("E7B4E0 collects the jobs of queue 0 here until the workers are free")]
    public nint FirstBackgroundJob;

    /// <summary>Last job that waits for the worker threads</summary>
    [FieldOffset(0x70)]
    [Source("E7B4E0 adds the next jobs behind it")]
    public nint LastBackgroundJob;

    /// <summary>First job given to the worker threads</summary>
    [FieldOffset(0x78)]
    [Source("E7AF30 moves the waiting jobs here; E7B4E0 moves them on to the ready list when the workers have finished")]
    public nint FirstWorkerJob;

    /// <summary>Last job given to the worker threads</summary>
    [FieldOffset(0x80)]
    [Source("E7B4E0 uses it as the end of that list and clears it with it")]
    public nint LastWorkerJob;

    /// <summary>Next job a worker thread takes; null once all are taken</summary>
    [FieldOffset(0x88)]
    [Source("E7AD60, run by several workers at once, takes the next job from it with a compare and exchange")]
    public nint NextWorkerJob;

    /// <summary>The group of the work given to the worker threads</summary>
    [FieldOffset(0x90)]
    [Source("E7AF30 makes it with E846D0 and gives it to each piece of work; E7B4E0 asks with it if all are done")]
    public nint WorkHandle;

    /// <summary>True while the worker threads handle jobs</summary>
    [FieldOffset(0x98)]
    [Source("E7AF30 sets it with the start of the work, E7B4E0 clears it when all of it is done")]
    public bool IsWorkerBusy;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)]
    public nint DLNonCopyable;
}
