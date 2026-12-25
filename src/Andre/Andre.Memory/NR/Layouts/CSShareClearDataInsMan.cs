using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSShareClearDataInsManImp. Clear data of other players as it stands in the world</summary>
[GameClass("CS::CSShareClearDataInsManImp", Vtable = 0x2C82450, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSShareClearDataInsMan
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSShareClearDataInsMan Base;

    [FieldOffset(0xA8)]
    [Source("first member of the vector at B0")]
    public nint PlacedDataAllocator;

    /// <summary>The placed clear data objects.</summary>
    [FieldOffset(0xB0)]
    [Source("BF6FF0 goes through it and frees each entry with BF4D30")]
    public nint PlacedDataBegin;

    [FieldOffset(0xB8)]
    [Source("end of the vector that starts at PlacedDataBegin")]
    public nint PlacedDataEnd;

    [FieldOffset(0xC0)]
    [Source("vector end of storage")]
    public nint PlacedDataCapacityEnd;

    [FieldOffset(0xC8)]
    [Source("first member of the job queue counted at F0")]
    public nint JobQueueAllocator;

    [FieldOffset(0xD0)]
    [Source("second member of the same queue (80CAD0)")]
    public nint JobQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0xD8)]
    [Source("80C9D0 finds the first job through it")]
    public nint JobQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0xE0)]
    [Source("80C9D0 wraps the position with it")]
    public ulong JobQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0xE8)]
    [Source("80C9D0 reads the first job at it")]
    public ulong JobQueueStart;

    /// <summary>Jobs waiting.</summary>
    [FieldOffset(0xF0)]
    [Source("element count of the queue that starts at C8")]
    public ulong QueuedJobCount;

    /// <summary>The job that runs now.</summary>
    [FieldOffset(0x100)]
    [Source("BF70C0 runs it")]
    public nint RunningJob;

    /// <summary>The figure shown for the placed clear data.</summary>
    [FieldOffset(0x108)]
    [Source("BF5A50 makes it with 4E1400")]
    public CSDisplayGhost* DisplayGhost;
}
