using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXViewVolume</summary>
[GameClass("GXBS::GXViewVolume", Vtable = 0x3E54338, Size = 0x320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x320)]
public unsafe struct GXViewVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Turns world positions into camera space.</summary>
    [FieldOffset(0x10)]
    [Source("function 23B4AE0 copies its first matrix argument, whose third column becomes the depth plane")]
    public Matrix4x4 ViewMatrix;

    /// <summary>Position and orientation of the camera.</summary>
    [FieldOffset(0x50)]
    [Source("function 23B4AE0 stores the inverse of ViewMatrix")]
    public Matrix4x4 CameraMatrix;

    /// <summary>Turns camera space into screen space.</summary>
    [FieldOffset(0x90)]
    [Source("function 23B4AE0 copies its second matrix argument")]
    public Matrix4x4 ProjectionMatrix;

    /// <summary>Turns world positions into screen space.</summary>
    [FieldOffset(0xD0)]
    [Source("function 23B4AE0 stores the product of ViewMatrix and ProjectionMatrix (2A00C0)")]
    public Matrix4x4 ViewProjectionMatrix;

    [FieldOffset(0x110)]
    [Source("function 23B4250 copies it from the camera")]
    public uint Width;

    [FieldOffset(0x114)]
    [Source("function 23B4250 copies it from the camera")]
    public uint Height;

    /// <summary>Plane that gives a point's distance along the view direction.</summary>
    [FieldOffset(0x120)]
    [Source("function 23B4AE0 stores the third column of the view matrix")]
    public Vector4 ViewDepthPlane;

    /// <summary>Same plane, scaled for LOD distances.</summary>
    [FieldOffset(0x130)]
    [Source("function 23B4AE0 stores ViewDepthPlane times LodDistanceScale")]
    public Vector4 LodDepthPlane;

    [FieldOffset(0x140)]
    [Source("function 23B4250 copies it from the camera")]
    public float FieldOfView;

    [FieldOffset(0x144)]
    [Source("function 23B4250 copies it from the camera")]
    public float NearClip;

    [FieldOffset(0x148)]
    [Source("function 23B4250 copies it from the camera")]
    public float FarClip;

    [FieldOffset(0x14C)]
    [Source("function 23B4250 copies it from the camera, or divides width by height")]
    public float AspectRatio;

    /// <summary>Multiplies distances for LOD decisions, so that a zoomed or taller picture gets more detail.</summary>
    [FieldOffset(0x150)]
    [Source("function 23B4AE0: tangent of half the field of view divided by that of the detail field of view, and by picture height over detail height")]
    public float LodDistanceScale;

    /// <summary>Smallest corner of a box around the view volume.</summary>
    [FieldOffset(0x220)]
    [Source("23B4020 (is a point inside) requires the point to be at or above it on every axis before testing the planes")]
    public Vector4 BoundsMin;

    /// <summary>Largest corner of a box around the view volume.</summary>
    [FieldOffset(0x230)]
    [Source("23B4020 requires the point to be at or below it on every axis")]
    public Vector4 BoundsMax;

    /// <summary>Copy of the camera the volume was built from.</summary>
    [FieldOffset(0x240)]
    [Source("constructor 23B3C30 builds it in place; 23B4250 copies the camera it is given here")]
    public GXCamera Camera;

    /// <summary>Picture height in pixels that LOD distances are worked out for; 0 uses the real height.</summary>
    [FieldOffset(0x310)]
    [Source("function 23B4AE0 uses it instead of the picture height for LodDistanceScale")]
    public uint DetailHeight;

    /// <summary>Vertical field of view in radians that LOD distances are worked out for; 0 uses the camera's.</summary>
    [FieldOffset(0x314)]
    [Source("function 23B4AE0 uses it instead of the camera's field of view for LodDistanceScale when above 0")]
    public float DetailFieldOfView;
}
