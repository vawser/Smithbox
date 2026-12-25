using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSReportSystemImp. Sends the log messages of the game to a report server or file; for development</summary>
[GameClass("CS::CSReportSystemImp", Vtable = 0x3B6A968, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSReportSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the report system</summary>
    [FieldOffset(0x8)]
    [Source("constructor 1733190 stores the allocator from its settings")]
    public nint Allocator;

    /// <summary>The log destination that collects the messages</summary>
    [FieldOffset(0x18)]
    [Source("constructor 1733190 clears it, 1733280 reads it")]
    public CSLogCollectAppender* LogAppender;

    [FieldOffset(0x20)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    [FieldOffset(0x50)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_50;
}
