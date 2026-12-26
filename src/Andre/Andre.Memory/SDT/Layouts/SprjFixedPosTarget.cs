using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFixedPosTarget. A place that the AI can use as a target.</summary>
[GameClass("NS_SPRJ::SprjFixedPosTarget", Vtable = 0x2948578, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SprjFixedPosTarget
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("608300 stores the place of SetEventMoveTarget, 6045E0 callers read it through virtual 70h")]
    public Vector4 Position;

    /// <summary>Angles in radians.</summary>
    [FieldOffset(0x20)]
    [Source("608300 stores its second argument")]
    public Vector4 Rotation;

    /// <summary>Radius of the target in meters.</summary>
    [FieldOffset(0x30)]
    [Source("608300 stores its third argument, 0 for a point")]
    public float HitRadius;
}
