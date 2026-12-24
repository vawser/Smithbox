using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFixedList&lt;CS::SummonMsgData,4&gt;. Its size isn't known: the struct ends at the last field found. List of up to four waiting messages</summary>
[GameClass("CS::CSFixedList<CS::SummonMsgData,4>", Vtable = 0x2AD26F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F8)]
public unsafe struct CSFixedList_SummonMsgData_4
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Number of messages in the list</summary>
    [FieldOffset(0x1AC)]
    [Source("lowered by the clear loop until 0 (8451F0)")]
    public int Count;

    /// <summary>First message of the list</summary>
    [FieldOffset(0x1B0)]
    [Source("start of the list (8451F0)")]
    public nint First;

    [FieldOffset(0x1B8)]
    public SummonMsgData SummonMsgData;
}
