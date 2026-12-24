using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFixedPosTarget. Its size isn't known: the struct ends at the last field found. A place that the AI can use as a target.</summary>
[GameClass("CS::CSFixedPosTarget", Vtable = 0x2A04F58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34)]
public unsafe struct CSFixedPosTarget
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("virtual [1F0] adds an offset to it; 2C6490 stores it")]
    public Vector4 Position;

    /// <summary>Angles in radians.</summary>
    [FieldOffset(0x20)]
    [Source("virtual [1F8] returns it")]
    public Vector4 Rotation;

    /// <summary>Radius of the target in meters.</summary>
    [FieldOffset(0x30)]
    [Source("virtual [C8], the hit radius of a target, returns it")]
    public float HitRadius;
}
