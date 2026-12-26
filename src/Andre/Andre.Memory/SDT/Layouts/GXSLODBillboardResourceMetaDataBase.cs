using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODBillboardResourceMetaDataBase</summary>
[GameClass("GXSR::GXSLODBillboardResourceMetaDataBase", Vtable = 0x32661E0, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct GXSLODBillboardResourceMetaDataBase
{
    [FieldOffset(0x0)]
    public GXSLODResourceMetaData Base;

    [FieldOffset(0x10)]
    [Source("constructor argument; every list is created from it")]
    public nint Allocator;

    /// <summary>Degrees between two captured directions.</summary>
    [FieldOffset(0x18)]
    [Source("3BACF0 divides 180 and 360 by it; 3BAF00 steps through the angles with it")]
    public float AngleStep;

    /// <summary>Width and height of one capture in pixels.</summary>
    [FieldOffset(0x1C)]
    [Source("2EDE80 multiplies TileCount by it to get the texture size")]
    public float TileSize;

    /// <summary>In degrees.</summary>
    [FieldOffset(0x20)]
    [Source("2EDE80 stores the panel's \"Fade Start Angle\" (3C5660)")]
    public float FadeStartAngle;

    /// <summary>Captures in one row and one column of the texture.</summary>
    [FieldOffset(0x24)]
    [Source("3BB6D0 divides 1 by it for each tile's texture coordinates and places tile i at i mod X, i / X")]
    public Vector2 TileCount;

    [FieldOffset(0x30)]
    [Source("first member of the list AnglesBegin")]
    public nint AnglesAllocator;

    /// <summary>List of the directions the model is captured from, in degrees.</summary>
    [FieldOffset(0x38)]
    [Source("3BB6D0 adds 12 bytes per capture through 3BBF80; 3C3170 turns them into radians and a rotation")]
    public nint AnglesBegin;

    [FieldOffset(0x40)]
    [Source("3BBF80 adds at the end")]
    public nint AnglesEnd;

    [FieldOffset(0x48)]
    [Source("3BBF80 grows the list when AnglesEnd reaches it")]
    public nint AnglesCapacityEnd;

    [FieldOffset(0x50)]
    [Source("first member of the list TileRectsBegin")]
    public nint TileRectsAllocator;

    /// <summary>List of each capture's place in the texture: size, then offset.</summary>
    [FieldOffset(0x58)]
    [Source("3BB6D0 adds scale and offset of the tile; 3C3410 makes viewports from them")]
    public nint TileRectsBegin;

    [FieldOffset(0x60)]
    [Source("3BB6D0 adds at the end")]
    public nint TileRectsEnd;

    [FieldOffset(0x68)]
    [Source("3BB6D0 grows the list when TileRectsEnd reaches it")]
    public nint TileRectsCapacityEnd;

    [FieldOffset(0x70)]
    [Source("first member of the list OppositePairsBegin")]
    public nint OppositePairsAllocator;

    /// <summary>List of pairs of captures that look at the model from opposite sides.</summary>
    [FieldOffset(0x78)]
    [Source("3BAF00 adds the indices of two captures that are 180 degrees apart")]
    public nint OppositePairsBegin;

    [FieldOffset(0x80)]
    [Source("3BAF00 adds at the end")]
    public nint OppositePairsEnd;

    [FieldOffset(0x88)]
    [Source("3BAF00 grows the list when OppositePairsEnd reaches it")]
    public nint OppositePairsCapacityEnd;

    [FieldOffset(0x90)]
    [Source("first member of the list MatricesBegin")]
    public nint MatricesAllocator;

    /// <summary>List of one matrix per capture.</summary>
    [FieldOffset(0x98)]
    [Source("3BB6D0 adds one 4x4 matrix per capture through 3BC040")]
    public nint MatricesBegin;

    [FieldOffset(0xA0)]
    [Source("3BC040 adds at the end")]
    public nint MatricesEnd;

    [FieldOffset(0xA8)]
    [Source("3BC040 grows the list when MatricesEnd reaches it")]
    public nint MatricesCapacityEnd;
}
