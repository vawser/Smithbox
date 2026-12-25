using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSTaskImp+8 points to at 0x78. It has no vtable, so the game doesn't tell its name. Hands the task groups of a frame out to the worker threads, one group after the other</summary>
[GameClass("CS::CSTaskImp+8+78", Size = 0x110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct TaskGroupRunner
{
    /// <summary>Allocator of the runner</summary>
    [FieldOffset(0x0)]
    [Source("constructor 32AAE90 stores its argument and makes Groups with it")]
    public nint Allocator;

    /// <summary>Number of entries in Groups</summary>
    [FieldOffset(0x8)]
    [Source("constructor 32AAE90 makes room for as many groups; 32AAB20 ends the frame when CurrentGroup reaches it")]
    public int GroupCapacity;

    /// <summary>Entries of 30h bytes, one for each step of the frame: for each of the six workers the number of the task group and how the worker takes part</summary>
    [FieldOffset(0x10)]
    [Source("constructor 32AAE90 allocates it with 30h bytes for each entry; 32AB4E0 reads the pair of its worker")]
    public nint Groups;

    /// <summary>Index of the group that runs now; -1 between frames</summary>
    [FieldOffset(0x18)]
    [Source("32AAB20 raises it when a group is done and sets -1 at the end; constructor sets -1")]
    public int CurrentGroup;

    /// <summary>What the runner does: 0 new frame, 1 the tasks of the group run, 2 waits for the other workers to be done, 3 ready for the next group, 4 all groups are done</summary>
    [FieldOffset(0x1C)]
    [Source("32AAB20 branches on it: 0 becomes 1 for a new frame, 1 lasts until 32AA900 finds BusyWorkers at 0, 2 until 32AA8B0 finds the bits at 24 at 0, 3 takes the next group, 4 once no group is left")]
    public int State;

    /// <summary>Bit for each worker thread that still works on the current group</summary>
    [FieldOffset(0x20)]
    [Source("32AA710 sets the bit of each worker that takes part in the group; 32AA9F0 clears it when the worker is done; 32AA900 waits for 0")]
    public uint BusyWorkers;

    /// <summary>Bit for each worker thread that has left the work of this frame</summary>
    [FieldOffset(0x28)]
    [Source("32AB4E0 leaves its loop when the bit of its worker is set; 32AAC46 wakes only workers whose bit is clear")]
    public uint StoppedWorkers;

    /// <summary>Lock of the state</summary>
    [FieldOffset(0x30)]
    [Source("constructor 32AAE90 makes it with 293CEC0; 32AAB20 holds it around the change of group")]
    public DLPlainLightMutex Lock;

    /// <summary>A second lock of the runner</summary>
    [FieldOffset(0x60)]
    [Source("constructor 32AAE90 makes it with 293CEC0")]
    public DLPlainLightMutex SecondLock;

    /// <summary>Six signals of 10h bytes, one for each worker, on which the workers wait for the next group</summary>
    [FieldOffset(0x90)]
    [Source("constructor 32AAE90 makes six parts of 10h bytes; 32AAB20 waits on the one of its worker and wakes the others through 2975770")]
    public fixed byte WorkerSignals[96];

    /// <summary>True to let the workers sleep on WorkerSignals between groups</summary>
    [FieldOffset(0xF0)]
    [Source("32AAB20 only waits on and sets WorkerSignals when it is set")]
    public bool AreSignalsUsed;

    /// <summary>How often each worker has asked for work</summary>
    [FieldOffset(0xF4)]
    [Source("32AAB20 raises the one of its worker each time it asks for a group")]
    public fixed uint WorkerRunCounts[6];
}
