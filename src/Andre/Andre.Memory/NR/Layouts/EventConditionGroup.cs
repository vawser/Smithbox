using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSEventIns points to at 0x40. It has no vtable, so the game doesn't tell its name. The conditions of one group of an event's current wait.</summary>
[GameClass("CS::CSEventIns+40", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct EventConditionGroup
{
    /// <summary>Group ID from the event script: 0 main, positive AND, negative OR.</summary>
    [FieldOffset(0x0)]
    [Source("5A9C20 needs all conditions for 0 and above, one condition for negative IDs")]
    public sbyte GroupId;

    /// <summary>First condition of the group.</summary>
    [FieldOffset(0x8)]
    [Source("5A9C20 walks it")]
    public CSEmkCondition* ConditionsHead;

    /// <summary>Next older group.</summary>
    [FieldOffset(0x10)]
    [Source("5A9E00")]
    public EventConditionGroup* Next;

    /// <summary>Next newer group.</summary>
    [FieldOffset(0x18)]
    [Source("5A9E00")]
    public EventConditionGroup* Previous;
}
