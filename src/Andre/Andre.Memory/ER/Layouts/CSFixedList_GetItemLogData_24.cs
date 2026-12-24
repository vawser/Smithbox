using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFixedList&lt;CS::GetItemLogData,24&gt;. Its size isn't known: the struct ends at the last field found. List of the item messages, without allocations; the nodes are inside</summary>
[GameClass("CS::CSFixedList<CS::GetItemLogData,24>", Vtable = 0x2AD24B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1BF8)]
public unsafe struct CSFixedList_GetItemLogData_24
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of messages in the list</summary>
    [FieldOffset(0x1BCC)]
    [Source("raised for each node put in")]
    public uint Count;

    /// <summary>Newest message in the list</summary>
    [FieldOffset(0x1BD0)]
    [Source("844B10 puts each message in front of it; a full list drops the entry at the other end")]
    public nint First;

    [FieldOffset(0x1BD8)]
    public MenuViewItem MenuViewItem;
}
