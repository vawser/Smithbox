using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSTaskImp points to at 0x8. It has no vtable, so the game doesn't tell its name. Runs the registered tasks on six worker threads; the list of tasks is in the global object FD4TaskManager</summary>
[GameClass("CS::CSTaskImp+8", Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct FD4TaskManager
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSTaskImp+8.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Allocator of the base class, for the list of task groups</summary>
    [FieldOffset(0x8)]
    [Source("base constructor 3282800 stores its argument")]
    public nint BaseAllocator;

    /// <summary>Allocator of the list of task groups</summary>
    [FieldOffset(0x10)]
    [Source("base constructor 3282800 starts the vector here")]
    public nint TaskGroupsAllocator;

    /// <summary>The task groups, 88h bytes each: a number, then the name</summary>
    [FieldOffset(0x18)]
    [Source("32826F0 looks a group up by name in it, in steps of 88h")]
    public nint TaskGroupsBegin;

    /// <summary>End of the entries in TaskGroupsBegin</summary>
    [FieldOffset(0x20)]
    [Source("32826F0 takes the number of groups from it")]
    public nint TaskGroupsEnd;

    /// <summary>End of the memory of TaskGroupsBegin</summary>
    [FieldOffset(0x28)]
    [Source("last pointer of the vector at 10")]
    public nint TaskGroupsCapacityEnd;

    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x38)]
    [Source("constructor 326A5C0 stores its argument; 326A440 makes the queues with it")]
    public nint Allocator;

    /// <summary>Hands the task groups out to the worker threads, one group after the other</summary>
    [FieldOffset(0x78)]
    [Source("326A440 makes it with 32AAE90 (110h bytes); 326A2C0 frees it with 32AB3F0")]
    public TaskGroupRunner* GroupRunner;

    /// <summary>Pointers to six jobs, the work of one frame for each worker thread</summary>
    [FieldOffset(0x80)]
    [Source("326A440 makes six objects of 28h bytes; 3269E60 gives each the task queues and GroupRunner for a frame")]
    public fixed ulong WorkerJobs[6];

    /// <summary>Pointers to six queues with a lock each, one for each worker thread</summary>
    [FieldOffset(0xB0)]
    [Source("326A440 makes six queues, each with its own lock; 326A2C0 frees them")]
    public fixed ulong LockedQueues[6];

    /// <summary>True to let the workers sleep between task groups instead of asking again and again</summary>
    [FieldOffset(0xE0)]
    [Source("326A440 stores its argument, 1 from CSTaskImp; 3269E60 copies it to the same member of GroupRunner each frame")]
    public bool AreSignalsUsed;
}
