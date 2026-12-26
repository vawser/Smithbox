using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXViewVolume</summary>
[GameClass("GXBS::GXViewVolume", Vtable = 0x3242C60, Size = 0x2E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E0)]
public unsafe struct GXViewVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>From the world to the camera.</summary>
    [FieldOffset(0x10)]
    [Source("1BB6B0 stores the matrix it is given and takes ViewDepthPlane from it")]
    public Matrix4x4 ViewMatrix;

    /// <summary>From the camera to the world; the last row is the place of the camera.</summary>
    [FieldOffset(0x50)]
    [Source("1BB6B0 stores the inverse of ViewMatrix (18CD80)")]
    public Matrix4x4 CameraMatrix;

    [FieldOffset(0x90)]
    [Source("1BB6B0 stores the second matrix it is given")]
    public Matrix4x4 ProjectionMatrix;

    /// <summary>From the world to the screen.</summary>
    [FieldOffset(0xD0)]
    [Source("1BB6B0 stores the product of ViewMatrix and ProjectionMatrix")]
    public Matrix4x4 ViewProjectionMatrix;

    /// <summary>Width of the picture in pixels.</summary>
    [FieldOffset(0x110)]
    [Source("1BB500 copies it from the camera")]
    public uint Width;

    /// <summary>Height of the picture in pixels.</summary>
    [FieldOffset(0x114)]
    [Source("1BB500 copies it from the camera")]
    public uint Height;

    /// <summary>Plane that gives a point's distance along the view direction.</summary>
    [FieldOffset(0x120)]
    [Source("1BB6B0 stores the third column of the view matrix")]
    public Vector4 ViewDepthPlane;

    /// <summary>Same plane, scaled for LOD distances.</summary>
    [FieldOffset(0x130)]
    [Source("1BB6B0 stores ViewDepthPlane times LodDistanceScale")]
    public Vector4 LodDepthPlane;

    /// <summary>Vertical field of view in radians.</summary>
    [FieldOffset(0x140)]
    [Source("1BB500 copies it from the camera; starts at 55 degrees")]
    public float FieldOfView;

    [FieldOffset(0x144)]
    [Source("1BB500 copies it from the camera")]
    public float NearClip;

    [FieldOffset(0x148)]
    [Source("1BB500 copies it from the camera")]
    public float FarClip;

    /// <summary>Width divided by height.</summary>
    [FieldOffset(0x14C)]
    [Source("1BB500 copies it from the camera, or divides Width by Height when that is 0")]
    public float AspectRatio;

    /// <summary>Multiplies distances for LOD decisions, so that a zoomed or taller picture gets more detail.</summary>
    [FieldOffset(0x150)]
    [Source("1BB6B0: tangent of half the field of view divided by that of DetailFieldOfView, and by Height over DetailHeight")]
    public float LodDistanceScale;

    /// <summary>The six sides of the view volume in the world, four numbers each.</summary>
    [FieldOffset(0x160)]
    [Source("1BC230 turns each plane of CameraSpacePlanes into the world (18CD40); 1BBFC0 tests a box and 1BC010 a point with them after the bounds")]
    public fixed float WorldPlanes[24];

    /// <summary>The six sides of the view volume as seen from the camera, four numbers each, in the same order as WorldPlanes.</summary>
    [FieldOffset(0x1C0)]
    [Source("1BB6B0 works them out from ProjectionMatrix alone; 1BC230 makes WorldPlanes from them")]
    public fixed float CameraSpacePlanes[24];

    /// <summary>Smallest corner of a box around the view volume.</summary>
    [FieldOffset(0x220)]
    [Source("1BC010 (is a point inside) requires the point to be at or above it on every axis before testing the planes")]
    public Vector4 BoundsMin;

    /// <summary>Largest corner of a box around the view volume.</summary>
    [FieldOffset(0x230)]
    [Source("1BC010 requires the point to be at or below it on every axis")]
    public Vector4 BoundsMax;

    /// <summary>Copy of the camera the volume was built from.</summary>
    [FieldOffset(0x240)]
    [Source("1BB500 copies the camera it is given and builds the volume from it")]
    public GXCamera Camera;

    /// <summary>Picture height in pixels that LOD distances are worked out for; 0 uses the real one.</summary>
    [FieldOffset(0x2D0)]
    [Source("1BB6B0 uses it instead of the picture height when it works out LodDistanceScale")]
    public uint DetailHeight;

    /// <summary>Vertical field of view in radians that LOD distances are worked out for; 0 uses the camera's.</summary>
    [FieldOffset(0x2D4)]
    [Source("1BB6B0 uses it instead of the camera's field of view when it works out LodDistanceScale, when above 0")]
    public float DetailFieldOfView;
}
