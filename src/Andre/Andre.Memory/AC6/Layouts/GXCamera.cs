using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::StageRend points to at 0x18. It has no vtable, so the game doesn't tell its name. Camera as the renderer uses it: matrix, field of view, clip planes and picture size.</summary>
[GameClass("CS::StageRend+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXCamera
{
    /// <summary>Position and orientation of the camera.</summary>
    [FieldOffset(0x0)]
    [Source("constructor 23A7090 sets the unit matrix; filled from the game camera by 151E890")]
    public Matrix4x4 WorldMatrix;

    /// <summary>Vertical field of view in radians.</summary>
    [FieldOffset(0x50)]
    [Source("function 23A84B0: the tangent of half of it times the near plane gives half the picture height")]
    public float FieldOfView;

    [FieldOffset(0x54)]
    [Source("functions 23A7790 and 23A84B0 use it as near plane")]
    public float NearClip;

    [FieldOffset(0x58)]
    [Source("functions 23A7790 and 23A84B0 use it as far plane")]
    public float FarClip;

    /// <summary>Width of the picture in pixels.</summary>
    [FieldOffset(0x5C)]
    [Source("function 23A84B0 uses it as the width of the aspect ratio when AspectRatio is 0")]
    public uint Width;

    /// <summary>Height of the picture in pixels.</summary>
    [FieldOffset(0x60)]
    [Source("function 23A84B0 uses it as the height of the aspect ratio when AspectRatio is 0")]
    public uint Height;

    [FieldOffset(0x64)]
    [Source("function 23A7790 divides 2 by it to scale x in the orthographic projection")]
    public float OrthographicWidth;

    [FieldOffset(0x68)]
    [Source("function 23A7790 divides 2 by it to scale y in the orthographic projection")]
    public float OrthographicHeight;

    /// <summary>Width divided by height, or 0 to take it from the picture size.</summary>
    [FieldOffset(0x6C)]
    [Source("function 23A84B0 uses Width divided by Height when it is 0")]
    public float AspectRatio;

    /// <summary>Sideways shift of the picture in pixels.</summary>
    [FieldOffset(0x74)]
    [Source("function 23A7790 moves the finished projection by twice this value divided by Width, only when its last argument is set")]
    public float PictureOffsetX;

    /// <summary>Upward or downward shift of the picture in pixels.</summary>
    [FieldOffset(0x78)]
    [Source("function 23A7790 moves the finished projection by minus twice this value divided by Height, only when its last argument is set")]
    public float PictureOffsetY;

    /// <summary>Number of tiles across and down when the picture is drawn in parts.</summary>
    [FieldOffset(0x80)]
    [Source("function 23A84B0 divides the picture width and height by it; 0 counts as 1")]
    public int TilesPerSide;

    /// <summary>Tile that is drawn, counted row by row.</summary>
    [FieldOffset(0x84)]
    [Source("function 23A84B0 takes its remainder and quotient by TilesPerSide as column and row")]
    public int TileIndex;

    /// <summary>Extra pixels drawn around the tile.</summary>
    [FieldOffset(0x88)]
    [Source("function 23A84B0 widens the tile on each side by it divided by TileWidth or TileHeight")]
    public uint TileBorder;

    [FieldOffset(0x8C)]
    [Source("function 23A84B0 divides TileBorder by it for the width; 0 adds no border")]
    public uint TileWidth;

    [FieldOffset(0x90)]
    [Source("function 23A84B0 divides TileBorder by it for the height; 0 adds no border")]
    public uint TileHeight;

    /// <summary>1 for an orthographic projection, otherwise perspective.</summary>
    [FieldOffset(0x94)]
    [Source("function 23A7790 builds an orthographic projection when it is 1, else a perspective one")]
    public int ProjectionType;

    /// <summary>Sideways shift of the view, in picture heights.</summary>
    [FieldOffset(0x98)]
    [Source("function 23A84B0 adds it times the picture height at the near plane to the left and right planes")]
    public float FrustumShiftX;

    /// <summary>Upward shift of the view, in picture heights.</summary>
    [FieldOffset(0x9C)]
    [Source("function 23A84B0 adds it times the picture height at the near plane to the upper and lower planes")]
    public float FrustumShiftY;
}
