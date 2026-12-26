using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEmkConditionGroup. Conditions of an event that are tested together.</summary>
[GameClass("NS_SPRJ::SprjEmkConditionGroup", Vtable = 0x296DD50, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjEmkConditionGroup
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>0 and above: all conditions must be met. Below 0: one is enough.</summary>
    [FieldOffset(0x8)]
    [Source("65CC70 stores it, 65C310 joins the results by its sign")]
    public sbyte GroupId;

    /// <summary>First condition of the group.</summary>
    [FieldOffset(0x10)]
    [Source("65C170 adds each new condition here")]
    public SprjEmkCondition* ConditionsHead;

    [FieldOffset(0x18)]
    [Source("65CC70 links the group in front of the others")]
    public SprjEmkConditionGroup* Next;

    [FieldOffset(0x20)]
    [Source("65CC70 sets it on the group that was first")]
    public SprjEmkConditionGroup* Previous;
}
