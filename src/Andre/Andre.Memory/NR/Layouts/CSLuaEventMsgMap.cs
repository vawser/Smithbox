using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSLuaEventMsgMap</summary>
[GameClass("CS::CSLuaEventMsgMap", Vtable = 0x2C28978, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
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
    [Source("list allocator, constructor 5D28D0")]
    public nint FinishedMessagesAllocator;

    /// <summary>Head of the list of script handlers that have already run and won't run again.</summary>
    [FieldOffset(0x28)]
    [Source("5D37C0 looks a message up here first and then doesn't call its handler, and moves a handler that only runs once from MessagesHead here")]
    public nint FinishedMessagesHead;

    [FieldOffset(0x30)]
    [Source("list size beside its head")]
    public long FinishedMessageCount;
}
