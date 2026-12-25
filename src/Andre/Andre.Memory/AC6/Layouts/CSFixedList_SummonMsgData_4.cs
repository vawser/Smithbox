using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFixedList&lt;CS::SummonMsgData,4&gt;. List of up to four waiting messages</summary>
[GameClass("CS::CSFixedList<CS::SummonMsgData,4>", Vtable = 0x3959AE8, Size = 0x220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x220)]
public unsafe struct CSFixedList_SummonMsgData_4
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 247320.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Number of messages in the list</summary>
    [FieldOffset(0x1AC)]
    [Source("lowered by the clear loop until 0 (E7C610)")]
    public int Count;

    /// <summary>First message of the list</summary>
    [FieldOffset(0x1B0)]
    [Source("start of the list (E7C610)")]
    public nint First;

    [FieldOffset(0x1B8)]
    public SummonMsgData SummonMsgData;
}
