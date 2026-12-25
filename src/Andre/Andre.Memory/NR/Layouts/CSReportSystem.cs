using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSReportSystemImp. Sends the log messages of the game to a report server or file; for development</summary>
[GameClass("CS::CSReportSystemImp", Vtable = 0x2CD8828, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSReportSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the report system</summary>
    [FieldOffset(0x8)]
    [Source("constructor 64B1A6E stores the allocator from its settings")]
    public nint Allocator;

    /// <summary>The log destination that collects the messages</summary>
    [FieldOffset(0x18)]
    [Source("F97250 updates it each frame; destructor F96CA0 frees it")]
    public CSLogCollectAppender* LogAppender;

    [FieldOffset(0x20)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    [FieldOffset(0x50)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_50;
}
