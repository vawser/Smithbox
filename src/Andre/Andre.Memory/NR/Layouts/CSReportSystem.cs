using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSReportSystemImp</summary>
[GameClass("CS::CSReportSystemImp", Vtable = 0x2CD8828, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSReportSystem
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;
}
