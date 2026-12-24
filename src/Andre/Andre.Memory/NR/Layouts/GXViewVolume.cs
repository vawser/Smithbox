using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXViewVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXViewVolume")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x318)]
public unsafe struct GXViewVolume
{
    /// <summary>Width of the picture in pixels.</summary>
    [FieldOffset(0x110)]
    [Source("function 1C052F0 copies it from the camera")]
    public uint Width;

    /// <summary>Height of the picture in pixels.</summary>
    [FieldOffset(0x114)]
    [Source("function 1C052F0 copies it from the camera")]
    public uint Height;

    /// <summary>Vertical field of view in radians.</summary>
    [FieldOffset(0x140)]
    [Source("function 1C052F0 copies it from the camera")]
    public float FieldOfView;

    [FieldOffset(0x144)]
    [Source("function 1C052F0 copies it from the camera")]
    public float NearClip;

    [FieldOffset(0x148)]
    [Source("function 1C052F0 copies it from the camera")]
    public float FarClip;

    /// <summary>Scale used for LOD distances.</summary>
    [FieldOffset(0x150)]
    [Source("functions 1C05860 and 1C06170 build it from the field of view and DetailHeight, with DetailFieldOfView in place of the camera's when that is above 0")]
    public float LodDistanceScale;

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
    [Source("function 1C06170 uses it instead of the camera's field of view when it is above 0 (1C062B5)")]
    public float DetailFieldOfView;
}
