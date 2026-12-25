using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFixedList&lt;CS::SummonMsgData,4&gt;. List of up to four waiting messages</summary>
[GameClass("CS::CSFixedList<CS::SummonMsgData,4>", Vtable = 0x2C476E8, Size = 0x220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x220)]
public unsafe struct CSFixedList_SummonMsgData_4
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of messages in the list</summary>
    [FieldOffset(0x1AC)]
    [Source("tested by the destructor (7336119), lowered by the clear loop until 0 (8B38D0)")]
    public int Count;

    /// <summary>First message of the list</summary>
    [FieldOffset(0x1B0)]
    [Source("start of the list (8B38D0)")]
    public nint First;
}
