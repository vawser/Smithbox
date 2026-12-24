using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFixedPosTarget. Its size isn't known: the struct ends at the last field found. A place that the AI can use as a target.</summary>
[GameClass("CS::CSFixedPosTarget", Vtable = 0x2BF8D08)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34)]
public unsafe struct CSFixedPosTarget
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("virtual [200] writes an offset into it")]
    public Vector4 Position;

    /// <summary>Angles in radians.</summary>
    [FieldOffset(0x20)]
    [Source("virtual [208] returns it, same use as in ER")]
    public Vector4 Rotation;

    /// <summary>Radius of the target in meters.</summary>
    [FieldOffset(0x30)]
    [Source("virtual [D0], the hit radius of a target, returns it")]
    public float HitRadius;
}
