using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLLG::Strategy::DLBackgroundStrategy::LogTask. Writes the log records of other threads in the background</summary>
[GameClass("DLLG::Strategy::DLBackgroundStrategy::LogTask", Vtable = 0x30CBC60, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct LogTask
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Object that writes the records</summary>
    [FieldOffset(0x8)]
    [Source("1F5A6B0 passes each record to its virtual 90")]
    public nint RecordWriter;

    /// <summary>Allocator of the queue of records</summary>
    [FieldOffset(0x10)]
    [Source("destructor 1F5A630 frees the queue through it")]
    public nint QueueAllocator;

    /// <summary>Small helper object of the queue</summary>
    [FieldOffset(0x18)]
    [Source("constructor 1F5A580 makes it with 1F5B870; the position objects of the queue start from it")]
    public nint QueueProxy;

    /// <summary>Position of the first waiting record</summary>
    [FieldOffset(0x30)]
    [Source("1F5A6B0 raises it by one for each record it takes")]
    public ulong QueueStart;

    /// <summary>Number of records that wait</summary>
    [FieldOffset(0x38)]
    [Source("1F5A6B0 waits while it is 0 and lowers it by one for each record")]
    public ulong QueuedRecords;

    /// <summary>True once the task is to end</summary>
    [FieldOffset(0x48)]
    [Source("1F5A6B0 runs until it is set, then empties the queue")]
    public bool IsStopRequested;

    [FieldOffset(0x50)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x80)]
    public DLPlainSingleSignal DLPlainSingleSignal;
}
