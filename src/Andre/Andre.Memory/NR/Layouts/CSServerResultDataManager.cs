using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNetManImp points to at 0x60. It has no vtable, so the game doesn't tell its name. Result data from the server and a cache of the last ones</summary>
[GameClass("CS::CSNetManImp+60")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14EE8)]
public unsafe struct CSServerResultDataManager
{
    [FieldOffset(0x0)]
    [Source("first member of the job queue counted at 28")]
    public nint JobQueueAllocator;

    [FieldOffset(0x8)]
    [Source("second member of the same queue (80CAD0)")]
    public nint JobQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0x10)]
    [Source("80C9D0 finds the first job through it")]
    public nint JobQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0x18)]
    [Source("80C9D0 wraps the position with it")]
    public ulong JobQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0x20)]
    [Source("80C9D0 reads the first job at it")]
    public ulong JobQueueStart;

    /// <summary>Jobs waiting.</summary>
    [FieldOffset(0x28)]
    [Source("update B6CE70 starts the next one when it isn't 0")]
    public long QueuedJobs;

    /// <summary>Job that runs now, or null.</summary>
    [FieldOffset(0x38)]
    [Source("update B6CE70 moves the next job of the queue here")]
    public nint RunningJob;

    /// <summary>Not named yet. Seen: compared with 64h.</summary>
    [FieldOffset(0x1454C)]
    public uint Unk_1454C;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (Packed128_Float32); points to an object: reads its +10 (Packed128_Float32).</summary>
    [FieldOffset(0x14880)]
    public ulong Unk_14880;

    /// <summary>Not named yet. Seen: shl 4.</summary>
    [FieldOffset(0x14EE0)]
    public ulong Unk_14EE0;
}
