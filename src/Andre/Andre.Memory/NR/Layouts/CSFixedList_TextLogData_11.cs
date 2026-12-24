using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFixedList&lt;CS::TextLogData,11&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFixedList<CS::TextLogData,11>", Vtable = 0x2C47750)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10F0)]
public unsafe struct CSFixedList_TextLogData_11
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10E4)] public uint Unk_10E4;
    [FieldOffset(0x10E8)] public ulong Unk_10E8;
}
