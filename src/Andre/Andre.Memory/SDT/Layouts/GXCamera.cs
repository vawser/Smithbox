using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::StageRend points to at 0x30. It has no vtable, so the game doesn't tell its name. Camera as the renderer uses it: matrix, field of view, clip planes and picture size.</summary>
[GameClass("NS_SPRJ::StageRend+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct GXCamera
{
    /// <summary>Position and orientation of the camera.</summary>
    [FieldOffset(0x0)]
    [Source("107B640 copies it from the game camera")]
    public Matrix4x4 WorldMatrix;

    /// <summary>Sum of the shifts of the world origin so far.</summary>
    [FieldOffset(0x40)]
    [Source("inferred: 18CD80 is given it together with the matrix; 143220 adds every shift of the world origin to the same member of the scene context's camera")]
    public Vector4 WorldShift;

    /// <summary>Vertical field of view in radians.</summary>
    [FieldOffset(0x50)]
    [Source("18B5F0: the tangent of half of it times NearClip gives half the picture height")]
    public float FieldOfView;

    [FieldOffset(0x54)]
    [Source("18B5F0 uses it as near plane of the projection")]
    public float NearClip;

    [FieldOffset(0x58)]
    [Source("18B5F0 uses it as far plane of the projection")]
    public float FarClip;

    /// <summary>Width of the picture in pixels.</summary>
    [FieldOffset(0x5C)]
    [Source("18B5F0: width part of the aspect ratio when none is set")]
    public uint Width;

    /// <summary>Height of the picture in pixels.</summary>
    [FieldOffset(0x60)]
    [Source("18B5F0: height part of the aspect ratio when none is set")]
    public uint Height;

    /// <summary>Width divided by height, or 0 to take it from the picture size.</summary>
    [FieldOffset(0x64)]
    [Source("18B5F0 uses Width divided by Height when it is 0")]
    public float AspectRatio;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x68)]
    public byte Unk_68;

    /// <summary>Sideways shift of the picture in pixels.</summary>
    [FieldOffset(0x6C)]
    [Source("18B5F0 moves the finished projection by twice this value divided by Width")]
    public float PictureOffsetX;

    /// <summary>Upward or downward shift of the picture in pixels.</summary>
    [FieldOffset(0x70)]
    [Source("18B5F0 moves the finished projection by minus twice this value divided by Height")]
    public float PictureOffsetY;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::StageRend+38+74; copied to GXBS::GXViewVolume+2B4.</summary>
    [FieldOffset(0x74)]
    public uint Unk_74;

    /// <summary>Number of tiles across and down when the picture is drawn in parts.</summary>
    [FieldOffset(0x78)]
    [Source("18B5F0 divides the picture width and height by it; 0 draws the picture whole")]
    public int TilesPerSide;

    /// <summary>Tile that is drawn, counted row by row.</summary>
    [FieldOffset(0x7C)]
    [Source("18B5F0 takes its remainder and quotient by TilesPerSide as column and row")]
    public int TileIndex;

    /// <summary>Extra pixels drawn around the tile.</summary>
    [FieldOffset(0x80)]
    [Source("18B5F0 widens the tile on each side by it divided by TileWidth or TileHeight")]
    public uint TileBorder;

    [FieldOffset(0x84)]
    [Source("18B5F0 divides TileBorder by it for the width")]
    public uint TileWidth;

    [FieldOffset(0x88)]
    [Source("18B5F0 divides TileBorder by it for the height")]
    public uint TileHeight;

    /// <summary>1 for an orthographic projection, otherwise perspective.</summary>
    [FieldOffset(0x8C)]
    [Source("18B5F0: 1 builds an orthographic projection from Width and Height, else perspective")]
    public int ProjectionType;
}
