using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFixedList&lt;int,3&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFixedList<int,3>", Vtable = 0x2B4DD08)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSFixedList_int_3
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x6C)] public uint Unk_6C;
    [FieldOffset(0x70)] public ulong Unk_70;
}
