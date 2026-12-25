using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSObjActCtrl. Object actions of one map block that the AI can use</summary>
[GameClass("CS::CSObjActCtrl", Vtable = 0x3888758, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSObjActCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of UsableActsBegin</summary>
    [FieldOffset(0x8)]
    [Source("AC0860 makes the list larger through it")]
    public nint UsableActsAllocator;

    /// <summary>Slot numbers of the object actions that can be used, 4 bytes each</summary>
    [FieldOffset(0x10)]
    [Source("AC0860 fills it with AD0060 from the object actions of the block that are in state 1 or 2")]
    public nint UsableActsBegin;

    /// <summary>End of the entries in UsableActsBegin</summary>
    [FieldOffset(0x18)]
    [Source("AC0860 raises it by 4 for each entry")]
    public nint UsableActsEnd;

    /// <summary>End of the memory of UsableActsBegin</summary>
    [FieldOffset(0x20)]
    [Source("AC0860 makes the list larger when UsableActsEnd reaches it")]
    public nint UsableActsCapacityEnd;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint FD4Time;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x38)]
    public nint FD4Time_38;
}
