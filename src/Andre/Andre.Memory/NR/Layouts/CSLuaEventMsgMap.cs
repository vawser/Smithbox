using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSLuaEventMsgMap. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSLuaEventMsgMap", Vtable = 0x2C28978)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSLuaEventMsgMap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("map allocator")]
    public nint Allocator;

    /// <summary>Head of the map from message number to the script handlers for it.</summary>
    [FieldOffset(0x10)]
    [Source("5D3050 adds each handler under its message number")]
    public nint MessagesHead;

    [FieldOffset(0x18)]
    [Source("map size beside its head")]
    public long MessageCount;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
