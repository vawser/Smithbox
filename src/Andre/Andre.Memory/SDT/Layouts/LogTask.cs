using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLLG::Strategy::DLBackgroundStrategy::LogTask. Writes the log records of other threads in the background</summary>
[GameClass("DLLG::Strategy::DLBackgroundStrategy::LogTask", Vtable = 0x2DE10B0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct LogTask
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Object that writes the records</summary>
    [FieldOffset(0x8)]
    [Source("1A99380 passes each record to its virtual 90")]
    public nint RecordWriter;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of 1A9A540; copied to another object; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Position of the first waiting record</summary>
    [FieldOffset(0x30)]
    [Source("1A99380 raises it by one for each record it takes")]
    public ulong QueueStart;

    /// <summary>Number of records that wait</summary>
    [FieldOffset(0x38)]
    [Source("1A99380 waits while it is 0 and lowers it by one for each record")]
    public ulong QueuedRecords;

    /// <summary>True once the task is to end</summary>
    [FieldOffset(0x48)]
    [Source("1A99380 runs until it is set, then empties the queue")]
    public bool IsStopRequested;

    /// <summary>Lock of the queue</summary>
    [FieldOffset(0x50)]
    [Source("1A99380 takes it around every use of the queue")]
    public DLPlainLightMutex Lock;

    /// <summary>Signal that a record was added</summary>
    [FieldOffset(0x80)]
    [Source("1A99380 waits for it while no record is queued")]
    public DLPlainSingleSignal RecordSignal;
}
