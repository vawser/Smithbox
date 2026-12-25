using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXCloudShadow. Moving cloud shadows on the ground, made from two scrolling textures.</summary>
[GameClass("GXSR::GXCloudShadow", Vtable = 0x3FA1B40, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXCloudShadow
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>When true, the settings below keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x8)]
    [Source("25C88D0 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresSettings;

    /// <summary>Start position of the first texture.</summary>
    [FieldOffset(0xC)]
    [Source("25C88D0; label UV Offset of texture 0 in 25B11B0")]
    public Vector2 UvOffset0;

    [FieldOffset(0x14)]
    [Source("25C88D0; label UV Offset of texture 1")]
    public Vector2 UvOffset1;

    /// <summary>Movement of the first texture in metres per second.</summary>
    [FieldOffset(0x1C)]
    [Source("25C88D0; label UV Scroll Speed of texture 0")]
    public Vector2 ScrollSpeed0;

    /// <summary>Movement of the second texture in metres per second.</summary>
    [FieldOffset(0x24)]
    [Source("25C88D0; label UV Scroll Speed of texture 1")]
    public Vector2 ScrollSpeed1;

    /// <summary>Metres after which the first texture repeats.</summary>
    [FieldOffset(0x2C)]
    [Source("25C88D0; label UV Tiling Size of texture 0")]
    public Vector2 TilingSize0;

    /// <summary>Metres after which the second texture repeats.</summary>
    [FieldOffset(0x34)]
    [Source("25C88D0; label UV Tiling Size of texture 1")]
    public Vector2 TilingSize1;

    [FieldOffset(0x3C)]
    [Source("25C88D0; label Shadow Scale of texture 0")]
    public float ShadowScale0;

    [FieldOffset(0x40)]
    [Source("25C88D0; label Shadow Scale of texture 1")]
    public float ShadowScale1;

    [FieldOffset(0x44)]
    [Source("25C88D0; label Enable")]
    public bool IsEnabled;

    /// <summary>How far the first texture has scrolled, in repeats of the texture.</summary>
    [FieldOffset(0x58)]
    [Source("25C8A30 adds speed * time / tiling and keeps it within 100")]
    public Vector2 Scroll0;

    /// <summary>How far the second texture has scrolled, in repeats of the texture.</summary>
    [FieldOffset(0x60)]
    [Source("25C8A30, same for texture 1")]
    public Vector2 Scroll1;

    [FieldOffset(0x68)]
    [Source("25C88D0; label of the texture 0 ID in 25B11B0")]
    public int TextureId0;

    [FieldOffset(0x6C)]
    [Source("25C88D0; label of the texture 1 ID in 25B11B0")]
    public int TextureId1;
}
