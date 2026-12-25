using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSLODBillboardResourceMetaDataBase</summary>
[GameClass("GXSR::GXSLODBillboardResourceMetaDataBase", Vtable = 0x3F90218, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct GXSLODBillboardResourceMetaDataBase
{
    [FieldOffset(0x0)]
    public GXSLODResourceMetaData Base;

    [FieldOffset(0x10)]
    [Source("constructor argument; every list is created from it")]
    public nint Allocator;

    /// <summary>Degrees between two captured directions.</summary>
    [FieldOffset(0x18)]
    [Source("254CA00 divides 180 and 360 by it; 254C0A0 steps through the angles with it")]
    public float AngleStep;

    /// <summary>Width and height of one capture in pixels.</summary>
    [FieldOffset(0x1C)]
    [Source("254CA00 multiplies the tile grid by it to get the texture size")]
    public float TileSize;

    /// <summary>Not named yet. Seen: passed as xmm0 to 254C7C0; set to 0.</summary>
    [FieldOffset(0x20)]
    public float Unk_20;

    /// <summary>Captures in one row and one column of the texture.</summary>
    [FieldOffset(0x50)]
    [Source("254CCD0 divides 1 by it for each tile's texture coordinates and places tile i at i mod X, i / X")]
    public Vector2 TileCount;

    [FieldOffset(0x58)]
    [Source("list allocator")]
    public nint AnglesAllocator;

    /// <summary>List of the directions the model is captured from, in degrees.</summary>
    [FieldOffset(0x60)]
    [Source("254CCD0 adds 12 bytes per capture; 25537A0 turns them into radians and a rotation")]
    public nint AnglesBegin;

    [FieldOffset(0x68)]
    [Source("254CCD0 adds at the end")]
    public nint AnglesEnd;

    [FieldOffset(0x78)]
    [Source("list allocator")]
    public nint TileRectsAllocator;

    /// <summary>List of each capture's place in the texture: size, then offset.</summary>
    [FieldOffset(0x80)]
    [Source("254CCD0 adds scale and offset of the tile; 25537A0 makes viewports from them")]
    public nint TileRectsBegin;

    [FieldOffset(0x88)]
    [Source("254CCD0 adds at the end")]
    public nint TileRectsEnd;

    [FieldOffset(0x90)]
    [Source("254CCD0 grows the list when TileRectsEnd reaches it")]
    public nint TileRectsCapacityEnd;

    [FieldOffset(0x98)]
    [Source("list allocator")]
    public nint OppositePairsAllocator;

    /// <summary>List of pairs of captures that look at the model from opposite sides.</summary>
    [FieldOffset(0xA0)]
    [Source("254C0A0 adds the indices of two captures that are 180 degrees apart")]
    public nint OppositePairsBegin;

    [FieldOffset(0xA8)]
    [Source("254C0A0 adds at the end")]
    public nint OppositePairsEnd;

    [FieldOffset(0xB0)]
    [Source("254C0A0 grows the list when OppositePairsEnd reaches it")]
    public nint OppositePairsCapacityEnd;

    [FieldOffset(0xB8)]
    [Source("list allocator")]
    public nint MatricesAllocator;

    /// <summary>List of one matrix per capture.</summary>
    [FieldOffset(0xC0)]
    [Source("254CCD0 adds one 4x4 matrix per capture through 254DB60")]
    public nint MatricesBegin;

    [FieldOffset(0xC8)]
    [Source("254DB60 adds at the end")]
    public nint MatricesEnd;

    [FieldOffset(0xD0)]
    [Source("254DB60 grows the list when MatricesEnd reaches it")]
    public nint MatricesCapacityEnd;

    /// <summary>Size of the billboard texture in pixels.</summary>
    [FieldOffset(0xE0)]
    [Source("254CA00 sets it to TileCount times TileSize")]
    public Vector2 TextureSize;

    [FieldOffset(0xF0)]
    [Source("22F32A0 copies the first list of the texture layout here")]
    public nint TargetFormatsAllocator;

    /// <summary>List of the formats of the targets the model is drawn into.</summary>
    [FieldOffset(0xF8)]
    [Source("second member of the first list of the texture layout; 2550A30 makes one target per entry of that list")]
    public nint TargetFormatsBegin;

    [FieldOffset(0x110)]
    [Source("22F32A0 copies the second list of the texture layout here")]
    public nint TextureFormatsAllocator;

    /// <summary>List of the formats of the billboard's textures.</summary>
    [FieldOffset(0x118)]
    [Source("second member of the second list of the texture layout; 254F610 makes the billboard's textures from that list")]
    public nint TextureFormatsBegin;
}
