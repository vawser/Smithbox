using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXViewVolume</summary>
[GameClass("GXBS::GXViewVolume", Vtable = 0x2F1A350, Size = 0x320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x320)]
public unsafe struct GXViewVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as xmm0 to 24FEAE0.</summary>
    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    [FieldOffset(0x70)]
    public Vector4 Unk_70;

    [FieldOffset(0x80)]
    public Vector4 Unk_80;

    [FieldOffset(0x110)]
    [Source("copied from the camera")]
    public uint Width;

    [FieldOffset(0x114)]
    [Source("copied from the camera")]
    public uint Height;

    /// <summary>Plane that gives a point's distance along the view direction.</summary>
    [FieldOffset(0x120)]
    [Source("third column of the view matrix")]
    public Vector4 ViewDepthPlane;

    /// <summary>Same plane, scaled for LOD distances.</summary>
    [FieldOffset(0x130)]
    [Source("ViewDepthPlane times LodDistanceScale")]
    public Vector4 LodDepthPlane;

    [FieldOffset(0x140)]
    [Source("copied from the camera")]
    public float FieldOfView;

    [FieldOffset(0x144)]
    [Source("copied from the camera")]
    public float NearClip;

    [FieldOffset(0x148)]
    [Source("copied from the camera")]
    public float FarClip;

    [FieldOffset(0x14C)]
    [Source("copied from the camera, or width divided by height")]
    public float AspectRatio;

    /// <summary>Multiplies distances for LOD decisions, so that a zoomed or taller picture gets more detail.</summary>
    [FieldOffset(0x150)]
    [Source("tangent of half the field of view divided by that of the detail field of view, and by picture height over detail height; LOD code multiplies the camera distance by it")]
    public float LodDistanceScale;

    /// <summary>Smallest corner of a box around the view volume.</summary>
    [FieldOffset(0x220)]
    [Source("1A62540 (is a point inside) requires the point to be at or above it on every axis before testing the planes")]
    public Vector4 BoundsMin;

    /// <summary>Largest corner of a box around the view volume.</summary>
    [FieldOffset(0x230)]
    [Source("1A62540 requires the point to be at or below it on every axis")]
    public Vector4 BoundsMax;

    /// <summary>Copy of the camera the volume was built from.</summary>
    [FieldOffset(0x240)]
    [Source("same constructor as the renderer camera; the setup copies every member of the camera here")]
    public GXCamera Camera;

    /// <summary>Picture height in pixels that LOD distances are worked out for; 0 uses the real height.</summary>
    [FieldOffset(0x310)]
    [Source("used instead of the picture height when the LOD distance scale at 150h is worked out")]
    public uint DetailHeight;

    /// <summary>Vertical field of view in radians that LOD distances are worked out for; 0 uses the camera's.</summary>
    [FieldOffset(0x314)]
    [Source("used instead of the camera's field of view for the same scale, when above 0")]
    public float DetailFieldOfView;
}
