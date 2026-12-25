using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::StageRend points to at 0x388. It has no vtable, so the game doesn't tell its name. Leaves models out of ray tracing that are too far away to matter for the traced shadows and ambient occlusion.</summary>
[GameClass("CS::StageRend+388", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSRayTracingCuller
{
    [FieldOffset(0x0)]
    [Source("function C504B0 stores its position argument; C50470 moves it with the world origin")]
    public Vector4 CameraPosition;

    /// <summary>Direction of the sunlight.</summary>
    [FieldOffset(0x10)]
    [Source("function C504B0 stores the direction it gets from the light manager")]
    public Vector4 SunDirection;

    [FieldOffset(0x24)]
    [Source("function C504B0 starts CullDistance with it each frame")]
    public float BaseCullDistance;

    /// <summary>Ray traced sun shadows are drawn.</summary>
    [FieldOffset(0x28)]
    [Source("function C50630 returns 1 without looking at the sun direction when it is 0; cleared with the next byte by C504B0")]
    public bool UsesSunShadow;

    /// <summary>Ray traced ambient occlusion is drawn.</summary>
    [FieldOffset(0x29)]
    [Source("set by function C504B0 beside UsesSunShadow, from the second ray tracing texture and setting (1BFDA50); then adds that range to CullDistance")]
    public bool UsesAo;

    /// <summary>Models farther away than this are left out.</summary>
    [FieldOffset(0x2C)]
    [Source("function C504B0 starts it with BaseCullDistance and raises it")]
    public float CullDistance;
}
