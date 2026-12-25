using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::StageRend points to at 0x388. It has no vtable, so the game doesn't tell its name. Leaves models out of ray tracing that are too far away to matter for the traced shadows and ambient occlusion.</summary>
[GameClass("CS::StageRend+388", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSRayTracingCuller
{
    [FieldOffset(0x0)]
    [Source("function B14090 stores the position of the scene's camera; B14050 moves it with the world origin")]
    public Vector4 CameraPosition;

    /// <summary>Direction of the sunlight.</summary>
    [FieldOffset(0x10)]
    [Source("function B14090 reads it from the light manager; B14230 multiplies it with the direction to a model")]
    public Vector4 SunDirection;

    /// <summary>Lowest value the distance of a model is multiplied by when it lies along the sunlight.</summary>
    [FieldOffset(0x20)]
    [Source("lower limit of the angle factor in function B14230")]
    public float MinSunFactor;

    [FieldOffset(0x24)]
    [Source("function B14090 starts CullDistance with it each frame")]
    public float BaseCullDistance;

    /// <summary>Ray traced sun shadows are drawn.</summary>
    [FieldOffset(0x28)]
    [Source("function B14090: ray tracing is on and 1A5B940 finds a sun shadow texture and setting")]
    public bool UsesSunShadow;

    /// <summary>Ray traced ambient occlusion is drawn.</summary>
    [FieldOffset(0x29)]
    [Source("function B14090: ray tracing is on and 1A5B900 finds an ambient occlusion texture and setting")]
    public bool UsesAo;

    /// <summary>Models farther away than this are left out.</summary>
    [FieldOffset(0x2C)]
    [Source("largest of BaseCullDistance and the ranges of the shadow and ambient occlusion settings, function B14090")]
    public float CullDistance;

    [FieldOffset(0x30)]
    [Source("function B13FD0 lets every model through when it is 0")]
    public bool IsEnabled;
}
