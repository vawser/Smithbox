using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventTurnCtrl. Characters that an event or a talk script is turning.</summary>
[GameClass("CS::CSEventTurnCtrl", Vtable = 0x3899A28, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventTurnCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of running turns.</summary>
    [FieldOffset(0x10)]
    [Source("B1A200 adds a turn to it")]
    public nint TurnsHead;

    [FieldOffset(0x18)]
    [Source("list size beside its head")]
    public long TurnCount;
}
