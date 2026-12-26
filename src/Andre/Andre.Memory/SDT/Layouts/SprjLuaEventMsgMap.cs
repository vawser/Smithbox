using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjLuaEventMsgMap</summary>
[GameClass("NS_SPRJ::SprjLuaEventMsgMap", Vtable = 0x2989658, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SprjLuaEventMsgMap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of script handlers for messages.</summary>
    [FieldOffset(0x10)]
    [Source("6ABB40 adds each handler, 6AC180 looks for the ones with the number of a message")]
    public nint MessagesHead;

    [FieldOffset(0x18)]
    [Source("list size beside its head")]
    public long MessageCount;

    [FieldOffset(0x20)]
    [Source("list allocator, constructor 6AB3A0")]
    public nint FinishedMessagesAllocator;

    /// <summary>Head of the list of script handlers that have already run and won't run again.</summary>
    [FieldOffset(0x28)]
    [Source("6AC180 moves a handler that only runs once from MessagesHead here after its call")]
    public nint FinishedMessagesHead;

    [FieldOffset(0x30)]
    [Source("list size beside its head")]
    public long FinishedMessageCount;

    /// <summary>Reflection data of the class with the script functions.</summary>
    [FieldOffset(0x38)]
    [Source("constructor 6AB3A0 stores it, 6ABB40 hands it to each handler")]
    public nint ScriptClass;
}
