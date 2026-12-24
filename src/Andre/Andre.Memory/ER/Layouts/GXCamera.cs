using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::StageRend points to at 0x18. It has no vtable, so the game doesn't tell its name. Camera as the renderer uses it: matrix, field of view, clip planes and picture size.</summary>
[GameClass("CS::StageRend+18", Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct GXCamera
{
    /// <summary>Position and orientation of the camera.</summary>
    [FieldOffset(0x0)]
    [Source("written from the game camera's matrix")]
    public Matrix4x4 WorldMatrix;

    /// <summary>Sum of the shifts of the world origin so far.</summary>
    [FieldOffset(0x40)]
    [Source("every shift of the world origin is added to it and to the position in the matrix")]
    public Vector4 WorldShift;

    /// <summary>Vertical field of view in radians.</summary>
    [FieldOffset(0x50)]
    [Source("copied from the game camera; the tangent of half of it times the near plane gives half the picture height")]
    public float FieldOfView;

    [FieldOffset(0x54)]
    [Source("used as near plane when the projection is built")]
    public float NearClip;

    [FieldOffset(0x58)]
    [Source("used as far plane when the projection is built")]
    public float FarClip;

    /// <summary>Width of the picture in pixels.</summary>
    [FieldOffset(0x5C)]
    [Source("width part of the aspect ratio when none is set")]
    public uint Width;

    /// <summary>Height of the picture in pixels.</summary>
    [FieldOffset(0x60)]
    [Source("height part of the aspect ratio when none is set")]
    public uint Height;

    [FieldOffset(0x64)]
    [Source("2 divided by it scales x in the orthographic projection")]
    public float OrthographicWidth;

    [FieldOffset(0x68)]
    [Source("2 divided by it scales y in the orthographic projection")]
    public float OrthographicHeight;

    /// <summary>Width divided by height, or 0 to take it from the picture size.</summary>
    [FieldOffset(0x6C)]
    [Source("width divided by height is used when it is 0")]
    public float AspectRatio;

    /// <summary>1 for an orthographic projection, otherwise perspective.</summary>
    [FieldOffset(0x94)]
    [Source("1 builds an orthographic projection, else perspective")]
    public int ProjectionType;
}
