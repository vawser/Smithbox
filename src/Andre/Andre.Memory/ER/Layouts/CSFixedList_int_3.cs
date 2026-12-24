using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFixedList&lt;int,3&gt;. List of up to three numbers without allocations; the nodes are inside</summary>
[GameClass("CS::CSFixedList<int,3>", Vtable = 0x2B4DD08, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSFixedList_int_3
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Size of the nodes, in bytes</summary>
    [FieldOffset(0x68)]
    [Source("set to 60h, the size of three nodes")]
    public uint NodesSize;

    /// <summary>Number of entries</summary>
    [FieldOffset(0x6C)]
    [Source("lowered for each node taken off")]
    public uint Count;

    /// <summary>First node of the list</summary>
    [FieldOffset(0x70)]
    [Source("nodes are taken off from it")]
    public nint First;
}
