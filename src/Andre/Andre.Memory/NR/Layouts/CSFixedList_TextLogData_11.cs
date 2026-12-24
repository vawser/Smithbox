using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFixedList&lt;CS::TextLogData,11&gt;. Its size isn't known: the struct ends at the last field found. List of up to 11 text log lines without allocations; the nodes are inside</summary>
[GameClass("CS::CSFixedList<CS::TextLogData,11>", Vtable = 0x2C47750)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10F0)]
public unsafe struct CSFixedList_TextLogData_11
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of entries</summary>
    [FieldOffset(0x10E4)]
    [Source("destructor 8B66E0 lowers it for each node it takes off and stops at 0")]
    public uint Count;

    /// <summary>First node of the list</summary>
    [FieldOffset(0x10E8)]
    [Source("destructor 8B66E0 takes the nodes off from it")]
    public nint First;
}
