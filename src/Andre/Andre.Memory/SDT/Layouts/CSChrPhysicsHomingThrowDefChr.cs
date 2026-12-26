using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrPhysicsHomingThrowDefChr. Homes in on the character that is thrown or gets a deathblow</summary>
[GameClass("NS_SPRJ::CSChrPhysicsHomingThrowDefChr", Vtable = 0x2A87EE8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrPhysicsHomingThrowDefChr
{
    [FieldOffset(0x0)]
    public CSChrPhysicsHomingTarget Base;

    /// <summary>The character being thrown</summary>
    [FieldOffset(0x10)]
    [Source("803070 hands over the thrown character; BB8540 takes its position")]
    public ChrIns* Target;

    /// <summary>Added to the ChrPhysicsHomingParam ID</summary>
    [FieldOffset(0x18)]
    [Source("BB84E0 adds it to ChrPhysicsVelocityChangeParam.homingId and falls back to the plain ID when that row is missing")]
    public int HomingIdOffset;
}
