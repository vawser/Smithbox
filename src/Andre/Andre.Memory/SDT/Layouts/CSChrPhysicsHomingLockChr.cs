using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrPhysicsHomingLockChr. Homes in on the lock-on target</summary>
[GameClass("NS_SPRJ::CSChrPhysicsHomingLockChr", Vtable = 0x2A87C10, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrPhysicsHomingLockChr
{
    [FieldOffset(0x0)]
    public CSChrPhysicsHomingTarget Base;

    /// <summary>Lock-on point of the target</summary>
    [FieldOffset(0x10)]
    [Source("BB6670 asks 9C31F0 for the owner of this point and takes the owner's position")]
    public LockOnPoint* LockOnPoint;
}
