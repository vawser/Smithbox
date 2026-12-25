using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4TaskManager. Global list of the registered tasks: adds and removes them, and runs them once per frame</summary>
[GameClass("FD4TaskManager", Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct FD4TaskManager_2
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of FD4TaskManager.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x8)]
    [Source("32228E0 stores the allocator of the seed")]
    public nint Allocator;

    /// <summary>Commands that are carried out before the tasks of a frame run</summary>
    [FieldOffset(0x10)]
    [Source("32228E0 makes three such queues; 3222670 runs it with 3282350 before the tasks")]
    public nint BeforeTasksCommands;

    /// <summary>Changes asked for while the tasks ran, such as tasks to add; carried out at the end of the frame</summary>
    [FieldOffset(0x18)]
    [Source("3221E70, 3221C30 and 3221DB0 put their change here while IsRunning is set; 3222670 runs it after the tasks")]
    public nint AfterTasksCommands;

    /// <summary>Commands that are carried out between two task groups</summary>
    [FieldOffset(0x20)]
    [Source("the worker function 32AAB20 runs it with 3282350 before it starts the next group")]
    public nint BetweenGroupsCommands;

    /// <summary>Work that each worker thread does once after the list was changed, before or after the tasks of a frame</summary>
    [FieldOffset(0x28)]
    [Source("3221C30 adds a FD4TaskThreadLocalProcess to it, 3221DB0 takes one out; 3222670 calls 3281040 before and after the tasks, which only works while byte C0 of the list is set and clears it")]
    public nint ThreadLocalProcesses;

    /// <summary>True while the tasks of the frame run</summary>
    [FieldOffset(0x38)]
    [Source("3222670 sets it around the call that runs the tasks; 3221E70 puts changes off while it is set")]
    public bool IsRunning;

    /// <summary>The part that runs the tasks on worker threads and knows the groups</summary>
    [FieldOffset(0x40)]
    [Source("32228E0 stores the object of the seed, which CSTaskImp made; 3222670 calls it to run the tasks")]
    public FD4TaskManager* TaskRunner;

    /// <summary>The tasks by task group number, 48h bytes with a map inside</summary>
    [FieldOffset(0x48)]
    [Source("32228E0 makes it with 3280BD0; 3280CB0 adds the queue of a group number, 3280E00 takes it out")]
    public nint TaskQueues;

    /// <summary>Settings of the worker threads</summary>
    [FieldOffset(0x50)]
    [Source("32228E0 makes it with 3281DE0 and sets it up with the worker count and two numbers for each worker")]
    public nint WorkerSetup;
}
