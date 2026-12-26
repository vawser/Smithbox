using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXEnvMapRegionManager points to at 0x80. It has no vtable, so the game doesn't tell its name. One box shaped region with its environment map, as the debug menu shows it.</summary>
[GameClass("GXSR::GXEnvMapRegionManager+80", Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct EnvMapRegion
{
    /// <summary>Half sizes of the box the region is drawn in.</summary>
    [FieldOffset(0x10)]
    [Source("1AB370 copies it to the value the menu 1B5050 shows as \"Extents\" under \"Draw Area\"; 1B32E0 tests a point against it with Transform (1A3E410)")]
    public Vector4 Extents;

    /// <summary>Place and turn of the box.</summary>
    [FieldOffset(0x20)]
    [Source("1AB370 copies it to the shader values; 1A3E410 takes the point to box space with it")]
    public Matrix4x4 Transform;

    /// <summary>Size of the box the reflections are corrected for, as Extents.</summary>
    [FieldOffset(0x60)]
    [Source("1AB370 copies it to the value the menu 1B5050 shows as \"Extents\" under \"Parallax Corrected Area\"")]
    public Vector4 ParallaxExtents;

    /// <summary>Place and turn of the box the reflections are corrected for.</summary>
    [FieldOffset(0x70)]
    [Source("1AB370 copies its last row to the value the menu 1B5050 shows as \"Center\" under \"Parallax Corrected Area\"")]
    public Matrix4x4 ParallaxTransform;

    /// <summary>Point the reflections are corrected around.</summary>
    [FieldOffset(0x10C)]
    [Source("label \"Origin\" under \"Parallax Corrected Area\" in 1B5050")]
    public Vector3 ParallaxOrigin;

    /// <summary>Distance in metres up to which the region is drawn.</summary>
    [FieldOffset(0x118)]
    [Source("label \"Draw Distance\" in 1B5050; 1AB370 works one out from the size when it is negative")]
    public float DrawDistance;

    [FieldOffset(0x11C)]
    [Source("label \"Fade Distance\" in 1B5050")]
    public float FadeDistance;

    /// <summary>Where regions overlap, the one with the higher priority is used.</summary>
    [FieldOffset(0x120)]
    [Source("label \"Priority\" in 1B5050; 1B3510 sorts the regions by it; 1B32E0 goes from the highest down and takes the first that holds the point")]
    public uint Priority;

    [FieldOffset(0x124)]
    [Source("label \"Enable\" under \"Parallax Corrected Area\" in 1B5050")]
    public bool IsParallaxEnabled;

    [FieldOffset(0x128)]
    [Source("label \"Draw DistanceMargin\" in 1B5050; 1AB370 uses a part of DrawDistance when it is negative")]
    public float DrawDistanceMargin;

    [FieldOffset(0x12C)]
    [Source("label \"Specular Color Scale\" in 1B5050")]
    public float SpecularScale;

    [FieldOffset(0x130)]
    [Source("label \"Diffuse Color Scale\" in 1B5050")]
    public float DiffuseScale;

    /// <summary>Blend from Texture to TargetTexture, 0 to 1.</summary>
    [FieldOffset(0x134)]
    [Source("label \"Interp Ratio\" in 1B5050")]
    public float InterpRatio;

    /// <summary>The environment map.</summary>
    [FieldOffset(0x138)]
    [Source("1B5050 shows its parts as \"REM Texture(Source)\" and \"IEM Texture(Source)\"")]
    public nint Texture;

    /// <summary>The environment map that is being faded in; can be empty.</summary>
    [FieldOffset(0x140)]
    [Source("1B5050 shows its parts as \"REM Texture(Target)\" and \"IEM Texture(Target)\"")]
    public nint TargetTexture;

    [FieldOffset(0x14A)]
    [Source("label \"Enable Specular\" in 1B5050")]
    public bool IsSpecularEnabled;

    [FieldOffset(0x14B)]
    [Source("label \"Enable Diffuse\" in 1B5050")]
    public bool IsDiffuseEnabled;

    [FieldOffset(0x14C)]
    [Source("label \"EmphasisHighlight\" in 1B5050")]
    public bool EmphasizesHighlights;
}
