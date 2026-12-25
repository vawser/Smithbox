using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::SummonMsgQueue</summary>
[GameClass("CS::SummonMsgQueue", Vtable = 0x3959AF0, Size = 0x280)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x280)]
public unsafe struct SummonMsgQueue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SummonMsgData SummonMsgData;

    [FieldOffset(0x58)]
    public CSFixedList_SummonMsgData_4 FixedList_SummonMsgData_4;
}
