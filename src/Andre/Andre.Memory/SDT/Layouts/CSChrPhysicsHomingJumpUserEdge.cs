using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrPhysicsHomingJumpUserEdge. Homes in on a ledge</summary>
[GameClass("NS_SPRJ::CSChrPhysicsHomingJumpUserEdge", Vtable = 0x2A87AF8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrPhysicsHomingJumpUserEdge
{
    [FieldOffset(0x0)]
    public CSChrPhysicsHomingTarget Base;

    /// <summary>The place on the ledge</summary>
    [FieldOffset(0x10)]
    [Source("B32410 takes it from the ledge that was found; BB6450 returns it as the place to go to")]
    public Vector4 Position;
}
