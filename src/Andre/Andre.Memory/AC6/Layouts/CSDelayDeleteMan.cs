using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSDelayDeleteMan. Its size isn't known: the struct ends at the last field found. Frees objects some frames later, when nothing can use them any more</summary>
[GameClass("CSDelayDeleteMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSDelayDeleteMan
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CSDelayDeleteMan.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x8)]
    [Source("174E250 allocates job nodes with it, 174E020 gives them back")]
    public nint Allocator;

    /// <summary>Number of nodes in NodePool</summary>
    [FieldOffset(0x10)]
    [Source("174E020 multiplies it by the node size 20h to know if a finished node lies in NodePool; only others are freed one by one")]
    public uint NodePoolCount;

    /// <summary>Number of delay queues, one per frame of delay</summary>
    [FieldOffset(0x14)]
    [Source("174D260 moves this many queues along; 174E250 limits the delay to one less")]
    public uint QueueCount;

    /// <summary>First and last job for each frame of delay, 16 bytes each</summary>
    [FieldOffset(0x20)]
    [Source("174E250 adds a job by its delay; 174E430 and 174D260 take queue 0 and move the others one down")]
    public nint DelayQueues;

    /// <summary>Memory of the prepared job nodes, 20h bytes each</summary>
    [FieldOffset(0x28)]
    [Source("174E020 compares finished nodes with its range")]
    public nint NodePool;

    /// <summary>First unused job node; null for none</summary>
    [FieldOffset(0x30)]
    [Source("174E250 takes a node from it before it allocates one")]
    public nint FirstFreeNode;

    /// <summary>Last unused job node</summary>
    [FieldOffset(0x38)]
    [Source("174E020 puts finished nodes behind it")]
    public nint LastFreeNode;

    /// <summary>First job whose delay is over</summary>
    [FieldOffset(0x40)]
    [Source("174E430 moves queue 0 here; 174E020 runs the jobs from it")]
    public nint FirstReadyJob;

    /// <summary>Last job whose delay is over</summary>
    [FieldOffset(0x48)]
    [Source("174E430 adds the next jobs behind it")]
    public nint LastReadyJob;

    /// <summary>First entry of the list of jobs that wait for a condition</summary>
    [FieldOffset(0x50)]
    [Source("174D130 fills an empty entry of the list with a test and an action; 174E3B0 runs the action once its test says yes, 174DC80 runs all of them")]
    public nint FirstWaitingJob;

    /// <summary>Number of jobs that wait for a condition</summary>
    [FieldOffset(0x58)]
    [Source("174D130 raises it, 174E3B0 lowers it for each job that was run")]
    public uint WaitingJobCount;

    /// <summary>Most jobs that waited for a condition at one time</summary>
    [FieldOffset(0x5C)]
    [Source("174D130 raises it to WaitingJobCount when that is higher")]
    public uint MaxWaitingJobCount;

    /// <summary>Number of jobs that are not done yet</summary>
    [FieldOffset(0x60)]
    [Source("174E250 raises it, 174E020 lowers it for each finished job")]
    public uint JobCount;

    /// <summary>Most jobs that waited at one time</summary>
    [FieldOffset(0x64)]
    [Source("174E250 raises it to JobCount when that is higher")]
    public uint MaxJobCount;

    /// <summary>Number of jobs whose delay is over</summary>
    [FieldOffset(0x68)]
    [Source("174E430 adds the jobs it moves to the ready list, 174E020 lowers it")]
    public uint ReadyJobCount;

    /// <summary>True once the prepared job nodes did not suffice</summary>
    [FieldOffset(0x6C)]
    [Source("174E250 sets it when no free node is left and one has to be allocated")]
    public bool IsNodeAllocated;

    /// <summary>Longest time to run jobs in a frame, in seconds</summary>
    [FieldOffset(0x70)]
    [Source("174E020 stops once the seconds since its start are more than this, or 1.5 times this with more than 2000 jobs waiting")]
    public float TimeLimit;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0x74)]
    public byte Unk_74;

    /// <summary>How long the jobs of the last round took, in seconds</summary>
    [FieldOffset(0x78)]
    [Source("174E020 stores the seconds from its start to its end")]
    public float LastRunTime;

    /// <summary>Number of jobs run in the last round</summary>
    [FieldOffset(0x7C)]
    [Source("174E020 clears it at its start and raises it for each job")]
    public uint RunJobCount;

    /// <summary>Lock of the job queues</summary>
    [FieldOffset(0x80)]
    [Source("174E250 takes it around the adding of a job")]
    public DLPlainLightMutex JobsLock;
}
