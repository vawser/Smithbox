using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFixedList&lt;CS::SummonMsgData,4&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFixedList<CS::SummonMsgData,4>", Vtable = 0x2AD26F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F8)]
public unsafe struct CSFixedList_SummonMsgData_4
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x1AC)] public uint Unk_1AC;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;
    [FieldOffset(0x1B8)] public SummonMsgData SummonMsgData;
}
