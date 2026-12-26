using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrPhysicsHomingTargetHolder. The points a character's movement can home in on, such as the grappling point or the enemy of a deathblow</summary>
[GameClass("NS_SPRJ::CSChrPhysicsHomingTargetHolder", Vtable = 0x2A87ED8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSChrPhysicsHomingTargetHolder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Memory source of the targets<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor BB7CE0 stores the default allocator; BB6BE0 creates targets with it")]
    public nint Allocator;

    /// <summary>The target the movement homes in on now, null for none</summary>
    [FieldOffset(0x18)]
    [Source("BB8010 puts the active target of the wanted type here, BB8050 returns it to the movement code, BB8000 clears it")]
    public CSChrPhysicsHomingTarget* CurrentTarget;

    /// <summary>Seconds the current target has been used; it is dropped after 10</summary>
    [FieldOffset(0x28)]
    [Source("BB80D0 adds the frame time and drops CurrentTarget at 10")]
    public float CurrentTargetTime;

    /// <summary>Memory source of the Targets list</summary>
    [FieldOffset(0x30)]
    [Source("constructor BB7CE0 stores the allocator in front of the vector")]
    public nint TargetsAllocator;

    /// <summary>First pointer to a target</summary>
    [FieldOffset(0x38)]
    [Source("BB8060 looks here for the active target of a type; BB6BE0 and its sisters add one")]
    public nint TargetsBegin;

    /// <summary>End of the target pointers</summary>
    [FieldOffset(0x40)]
    [Source("BB80D0 lowers it for each target it removes")]
    public nint TargetsEnd;

    /// <summary>End of the memory reserved for the target pointers</summary>
    [FieldOffset(0x48)]
    [Source("BB8260 compares it before growing")]
    public nint TargetsCapacityEnd;
}
