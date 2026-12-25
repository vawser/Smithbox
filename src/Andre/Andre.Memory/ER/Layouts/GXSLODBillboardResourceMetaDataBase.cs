using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODBillboardResourceMetaDataBase</summary>
[GameClass("GXSR::GXSLODBillboardResourceMetaDataBase", Vtable = 0x305C1B0, Size = 0x110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct GXSLODBillboardResourceMetaDataBase
{
    [FieldOffset(0x0)]
    public GXSLODResourceMetaData Base;

    [FieldOffset(0x10)]
    [Source("constructor argument; every list is created from it")]
    public nint Allocator;

    /// <summary>Degrees between two captured directions.</summary>
    [FieldOffset(0x18)]
    [Source("1C70820 divides 180 and 360 by it; 1C6FE30 steps through the angles with it")]
    public float AngleStep;

    /// <summary>Width and height of one capture in pixels.</summary>
    [FieldOffset(0x1C)]
    [Source("1C70820 multiplies the tile grid by it to get the texture size")]
    public float TileSize;

    /// <summary>Not named yet. Seen: passed as xmm0 to 1C705E0; set to 0.</summary>
    [FieldOffset(0x20)]
    public float Unk_20;

    /// <summary>Captures in one row and one column of the texture.</summary>
    [FieldOffset(0x50)]
    [Source("1C70A60 divides 1 by it for each tile's texture coordinates and places tile i at i mod X, i / X")]
    public Vector2 TileCount;

    [FieldOffset(0x58)]
    [Source("list allocator")]
    public nint AnglesAllocator;

    /// <summary>List of the directions the model is captured from, in degrees.</summary>
    [FieldOffset(0x60)]
    [Source("1C70A60 adds 12 bytes per capture; 1C75B10 turns them into radians and a rotation")]
    public nint AnglesBegin;

    [FieldOffset(0x68)]
    [Source("1C70A60 adds at the end")]
    public nint AnglesEnd;

    [FieldOffset(0x78)]
    [Source("list allocator")]
    public nint TileRectsAllocator;

    /// <summary>List of each capture's place in the texture: size, then offset.</summary>
    [FieldOffset(0x80)]
    [Source("1C70A60 adds scale and offset of the tile; 1C75B10 makes viewports from them")]
    public nint TileRectsBegin;

    [FieldOffset(0x88)]
    [Source("1C70A60 adds at the end")]
    public nint TileRectsEnd;

    [FieldOffset(0x90)]
    [Source("1C70A60 grows the list when TileRectsEnd reaches it")]
    public nint TileRectsCapacityEnd;

    [FieldOffset(0x98)]
    [Source("list allocator")]
    public nint OppositePairsAllocator;

    /// <summary>List of pairs of captures that look at the model from opposite sides.</summary>
    [FieldOffset(0xA0)]
    [Source("1C6FE30 adds the indices of two captures that are 180 degrees apart")]
    public nint OppositePairsBegin;

    [FieldOffset(0xA8)]
    [Source("1C6FE30 adds at the end")]
    public nint OppositePairsEnd;

    [FieldOffset(0xB0)]
    [Source("1C6FE30 grows the list when OppositePairsEnd reaches it")]
    public nint OppositePairsCapacityEnd;

    [FieldOffset(0xB8)]
    [Source("list allocator")]
    public nint MatricesAllocator;

    /// <summary>List of one matrix per capture.</summary>
    [FieldOffset(0xC0)]
    [Source("1C70A60 adds one 4x4 matrix per capture through 1C71780")]
    public nint MatricesBegin;

    [FieldOffset(0xC8)]
    [Source("1C71780 adds at the end")]
    public nint MatricesEnd;

    [FieldOffset(0xD0)]
    [Source("1C71780 grows the list when MatricesEnd reaches it")]
    public nint MatricesCapacityEnd;

    /// <summary>Size of the billboard texture in pixels.</summary>
    [FieldOffset(0xE0)]
    [Source("1C70820 sets it to TileCount times TileSize")]
    public Vector2 TextureSize;

    /// <summary>allocator of the list of texture formats</summary>
    [FieldOffset(0xF0)]
    [Source("1C702B0 copies an empty list here")]
    public nint TextureFormatsAllocator;

    /// <summary>List of the formats of the billboard's textures.</summary>
    [FieldOffset(0xF8)]
    [Source("second member of the list copied by 1B59660; 1C73590 counts such a list in 4-byte steps for its render targets")]
    public nint TextureFormatsBegin;
}
