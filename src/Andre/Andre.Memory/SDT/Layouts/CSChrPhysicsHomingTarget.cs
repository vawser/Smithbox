using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrPhysicsHomingTarget. Its size isn't known: the struct ends at the last field found. One point a character's movement can home in on</summary>
[GameClass("NS_SPRJ::CSChrPhysicsHomingTarget", Vtable = 0x2A87C38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB)]
public unsafe struct CSChrPhysicsHomingTarget
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Kind of target: 1 lock-on target, 2 the AI's target, 3 the victim of a throw, 4 grappling point, 5 ledge</summary>
    [FieldOffset(0x8)]
    [Source("the constructors set it; BB8060 compares it with ChrPhysicsVelocityChangeParam.homingTargetType")]
    public byte Type;

    /// <summary>The target is still valid; one that isn't given again each frame ends and is deleted once it isn't in use</summary>
    [FieldOffset(0x9)]
    [Source("BB6760 sets it; BB6BC0 clears it at the second update and BB6BE0 on the older target of the same type, BB80D0 then deletes the target")]
    public bool IsActive;

    /// <summary>The target has been through one update already</summary>
    [FieldOffset(0xA)]
    [Source("BB6760 clears it; BB6BC0 sets it at the first update and ends the target at the next")]
    public bool WasUpdated;
}
