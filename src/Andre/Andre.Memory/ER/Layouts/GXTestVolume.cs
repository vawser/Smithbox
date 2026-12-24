using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXTestVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXTestVolume", Vtable = 0x2F1A2E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x154)]
public unsafe struct GXTestVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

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
}
