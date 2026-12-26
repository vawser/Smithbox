using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDarkSightSpeffectSphere. Area around a character whose SpEffect makes everything in it visible in the dark</summary>
[GameClass("NS_SPRJ::CSDarkSightSpeffectSphere", Vtable = 0x2A94AE0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSDarkSightSpeffectSphere
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x30)]
    [Source("C0E250 measures the distance of a point from it")]
    public Vector3 Center;

    /// <summary>Radius in metres.</summary>
    [FieldOffset(0x3C)]
    [Source("C0E250 compares its square with the distance; SpEffectParam.antiDarkSightRadius")]
    public float Radius;
}
