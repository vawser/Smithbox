using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrPhysicsHomingWireTarget. Homes in on a grappling point</summary>
[GameClass("NS_SPRJ::CSChrPhysicsHomingWireTarget", Vtable = 0x2A87F10, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSChrPhysicsHomingWireTarget
{
    [FieldOffset(0x0)]
    public CSChrPhysicsHomingTarget Base;

    /// <summary>Where the grappling hook pulls the character</summary>
    [FieldOffset(0x10)]
    [Source("BADFE0 and B32410 hand it over; BB8760 returns it as the place to go to")]
    public Vector4 Position;

    /// <summary>WireVariationParam.chrPhysicsHomingIdOffset, added to the ChrPhysicsHomingParam ID</summary>
    [FieldOffset(0x20)]
    [Source("B32410 reads WireVariationParam.chrPhysicsHomingIdOffset; BB8700 adds it to the ID and falls back to the plain ID when that row is missing")]
    public int HomingIdOffset;
}
