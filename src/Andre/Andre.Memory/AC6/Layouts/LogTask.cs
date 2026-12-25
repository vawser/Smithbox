using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLLG::Strategy::DLBackgroundStrategy::LogTask. Writes the log records of other threads in the background</summary>
[GameClass("DLLG::Strategy::DLBackgroundStrategy::LogTask", Vtable = 0x405C9C0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct LogTask
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Object that writes the records</summary>
    [FieldOffset(0x8)]
    [Source("29D5B20 passes each record to its virtual 90")]
    public nint RecordWriter;

    /// <summary>Allocator of the queue of records</summary>
    [FieldOffset(0x10)]
    [Source("destructor 29D5AA0 frees the queue through it")]
    public nint QueueAllocator;

    /// <summary>Small helper object of the queue</summary>
    [FieldOffset(0x18)]
    [Source("constructor 29D59F0 makes it with 29D6C60; the position objects of the queue start from it")]
    public nint QueueProxy;

    /// <summary>Table of the memory blocks of the queue; each holds two records</summary>
    [FieldOffset(0x20)]
    [Source("29D5B20 takes the block of a position from it")]
    public nint QueueBlocks;

    /// <summary>Number of entries in QueueBlocks, a power of two</summary>
    [FieldOffset(0x28)]
    [Source("29D5B20 uses it less one as the mask of the block number")]
    public ulong QueueBlockCount;

    /// <summary>Position of the first waiting record</summary>
    [FieldOffset(0x30)]
    [Source("29D5B20 raises it by one for each record it takes, and sets it to 0 when the queue is empty")]
    public ulong QueueStart;

    /// <summary>Number of records that wait</summary>
    [FieldOffset(0x38)]
    [Source("29D5B20 waits while it is 0 and lowers it by one for each record")]
    public ulong QueuedRecords;

    /// <summary>True once the task is to end</summary>
    [FieldOffset(0x48)]
    [Source("29D5B20 runs until it is set, then empties the queue")]
    public bool IsStopRequested;

    /// <summary>Lock of the queue</summary>
    [FieldOffset(0x50)]
    [Source("constructor 29D59F0 builds it; 29D5B20 takes it around the queue")]
    public DLPlainLightMutex Lock;

    /// <summary>Signal that a record was added</summary>
    [FieldOffset(0x80)]
    [Source("vtable of an embedded DLKR::DLPlainSingleSignal, whose own fields aren't traced")]
    public nint RecordSignal;
}
