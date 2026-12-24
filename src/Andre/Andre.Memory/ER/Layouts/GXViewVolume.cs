using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXViewVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXViewVolume", Vtable = 0x2F1A350)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x318)]
public unsafe struct GXViewVolume
{
    [FieldOffset(0x0)]
    public GXTestVolume Base;

    [FieldOffset(0x220)]
    public Vector4 Unk_220;

    [FieldOffset(0x230)]
    public Vector4 Unk_230;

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
