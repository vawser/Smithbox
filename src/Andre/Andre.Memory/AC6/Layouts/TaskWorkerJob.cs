using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSTaskImp+8 points to at 0x80. It has no vtable, so the game doesn't tell its name. The work of one worker thread in a frame: takes group after group and runs its share of the tasks</summary>
[GameClass("CS::CSTaskImp+8+80", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct TaskWorkerJob
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSTaskImp+8+80.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The tasks by task group number, the same as TaskQueues of the global FD4TaskManager</summary>
    [FieldOffset(0x8)]
    [Source("3269E60 stores the queues that FD4TaskManager passes to it; 32AB4E0 runs with them")]
    public nint TaskQueues;

    /// <summary>The runner that hands out the task groups</summary>
    [FieldOffset(0x10)]
    [Source("3269E60 stores the runner here; 32AB4E0 asks it for the next group")]
    public TaskGroupRunner* GroupRunner;

    /// <summary>Index of the last group this job runs; -1 for all</summary>
    [FieldOffset(0x18)]
    [Source("32AB4E0 returns when the group of the runner is past it, and takes -1 as no limit; 326A440 sets -1")]
    public int LastGroup;

    /// <summary>Pointer to the name of the task group the worker is at, UTF-16</summary>
    [FieldOffset(0x20)]
    [Source("32AB4E0 stores the name of the running task group from 3282DA0, or an empty text")]
    public nint GroupName;
}
