using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFixedList&lt;int,3&gt;. List of up to three numbers without allocations; the nodes are inside</summary>
[GameClass("CS::CSFixedList<int,3>", Vtable = 0x2C7A488, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSFixedList_int_3
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of entries</summary>
    [FieldOffset(0x6C)]
    [Source("destructor code at BABB10 lowers it for each node it takes off and stops at 0")]
    public uint Count;

    /// <summary>First node of the list</summary>
    [FieldOffset(0x70)]
    [Source("destructor code at BABB10 takes the nodes off from it")]
    public nint First;
}
