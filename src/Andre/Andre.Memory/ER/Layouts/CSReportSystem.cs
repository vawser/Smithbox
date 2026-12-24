using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSReportSystemImp</summary>
[GameClass("CS::CSReportSystemImp", Vtable = 0x2BF99B8, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSReportSystem
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public CSLogCollectAppender* LogCollectAppender;
    [FieldOffset(0x20)] public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;
    [FieldOffset(0x50)] public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_50;
}
