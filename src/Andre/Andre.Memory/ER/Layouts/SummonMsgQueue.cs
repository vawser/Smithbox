using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SummonMsgQueue. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::SummonMsgQueue", Vtable = 0x2AD2708)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x250)]
public unsafe struct SummonMsgQueue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SummonMsgData SummonMsgData;

    [FieldOffset(0x58)]
    public CSFixedList_SummonMsgData_4 FixedList_SummonMsgData_4;
}
