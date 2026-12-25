using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::StageRend points to at 0x18. It has no vtable, so the game doesn't tell its name. Camera as the renderer uses it: matrix, field of view, clip planes and picture size.</summary>
[GameClass("CS::StageRend+18", Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct GXCamera
{
    /// <summary>Position and orientation of the camera.</summary>
    [FieldOffset(0x0)]
    [Source("constructor 1BF6D40 sets the identity matrix; function 1BF7ED0 reads it for the view matrix")]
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
    [Source("function 1BF7930 divides 2 by it for the y scale of the orthographic projection")]
    public float OrthographicHeight;

    /// <summary>Width divided by height, or 0 to take it from the picture size.</summary>
    [FieldOffset(0x6C)]
    [Source("width divided by height is used when it is 0")]
    public float AspectRatio;

    /// <summary>Sideways shift of the picture as a part of its width.</summary>
    [FieldOffset(0x74)]
    [Source("function 1BF7930 moves the finished projection by twice this value, only when its last argument is set")]
    public float PictureOffsetX;

    /// <summary>Upward or downward shift of the picture as a part of its height.</summary>
    [FieldOffset(0x78)]
    [Source("function 1BF7930 moves the finished projection by minus twice this value, only when its last argument is set")]
    public float PictureOffsetY;

    /// <summary>Not named yet. Seen: copied to CS::StageRend+20+7C; copied to GXBS::GXViewVolume+2BC; copied to another object.</summary>
    [FieldOffset(0x7C)]
    public uint Unk_7C;

    /// <summary>Number of tiles across and down when the picture is drawn in parts.</summary>
    [FieldOffset(0x80)]
    [Source("function 1BF8830 divides the picture width and height by it; 0 counts as 1")]
    public int TilesPerSide;

    /// <summary>Tile that is drawn, counted row by row.</summary>
    [FieldOffset(0x84)]
    [Source("function 1BF8830 takes its remainder and quotient by TilesPerSide as column and row")]
    public int TileIndex;

    /// <summary>Extra pixels drawn around the tile.</summary>
    [FieldOffset(0x88)]
    [Source("function 1BF8830 widens the tile on each side by it divided by TileWidth or TileHeight")]
    public uint TileBorder;

    [FieldOffset(0x8C)]
    [Source("function 1BF8830 divides TileBorder by it for the width; 0 adds no border")]
    public uint TileWidth;

    [FieldOffset(0x90)]
    [Source("function 1BF8830 divides TileBorder by it for the height; 0 adds no border")]
    public uint TileHeight;

    /// <summary>1 for an orthographic projection, otherwise perspective.</summary>
    [FieldOffset(0x94)]
    [Source("1 builds an orthographic projection, else perspective")]
    public int ProjectionType;

    /// <summary>Sideways shift of the view, in picture heights.</summary>
    [FieldOffset(0x98)]
    [Source("function 1BF8830 adds it times the picture height at the near plane to the left and right planes")]
    public float FrustumShiftX;

    /// <summary>Upward or downward shift of the view, in picture heights.</summary>
    [FieldOffset(0x9C)]
    [Source("function 1BF8830 adds it times the picture height at the near plane to the top and bottom planes")]
    public float FrustumShiftY;

    /// <summary>Not named yet. Seen: copied to GXBS::GXViewVolume+2E0; copied to CS::StageRend+20+A0; passed as xmm0 to virtual 18 of CS::CSPersCam.</summary>
    [FieldOffset(0xA0)]
    public Vector4 Unk_A0;

    /// <summary>Not named yet. Seen: copied to GXBS::GXViewVolume+2F0; copied to CS::StageRend+20+B0; passed as xmm1 to 1C0547F.</summary>
    [FieldOffset(0xB0)]
    public Vector4 Unk_B0;

    /// <summary>Not named yet. Seen: copied to GXBS::GXViewVolume+300; copied to CS::StageRend+20+C0; returned by 1DF5C80.</summary>
    [FieldOffset(0xC0)]
    public uint Unk_C0;
}
