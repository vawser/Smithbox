using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODBillboardTexProjectionOperator</summary>
[GameClass("GXSR::GXSLODBillboardTexProjectionOperator", Vtable = 0x32663C8, Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct GXSLODBillboardTexProjectionOperator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXSR::GXSLODItem, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint GXSLODItem;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Lower corner of the model's bounding box.</summary>
    [FieldOffset(0x40)]
    [Source("3C2C80 turns the box from it to BoundsMax into every capture direction; 2ED890 takes the middle of both")]
    public Vector4 BoundsMin;

    /// <summary>Upper corner of the model's bounding box.</summary>
    [FieldOffset(0x50)]
    [Source("3C2C80 and 2ED890 read it with BoundsMin")]
    public Vector4 BoundsMax;

    [FieldOffset(0x68)]
    [Source("first member of the list ViewportsBegin")]
    public nint ViewportsAllocator;

    /// <summary>List of the part of the texture each capture is drawn into.</summary>
    [FieldOffset(0x70)]
    [Source("3C3410 adds one viewport of 18h bytes per capture")]
    public nint ViewportsBegin;

    [FieldOffset(0x78)]
    [Source("3C3410 adds at the end")]
    public nint ViewportsEnd;

    [FieldOffset(0x80)]
    [Source("3C3410 grows the list when ViewportsEnd reaches it")]
    public nint ViewportsCapacityEnd;

    /// <summary>List of the matrix each capture is drawn with.</summary>
    [FieldOffset(0x90)]
    [Source("3C3170 adds one 4x4 matrix per capture angle")]
    public nint MatricesBegin;

    [FieldOffset(0x98)]
    [Source("3C3170 adds at the end")]
    public nint MatricesEnd;

    [FieldOffset(0xA0)]
    [Source("3C3170 grows the list when MatricesEnd reaches it")]
    public nint MatricesCapacityEnd;

    [FieldOffset(0xF0)]
    public GXSLODBillboardResource* GXSLODBillboardResource;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2F0780.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Billboard textures being made.</summary>
    [FieldOffset(0x160)]
    [Source("2ED890 sets it to the maker's BillboardResource0; 3C2ED0 and 3C3170 read it")]
    public GXSLODBillboardResource* TargetResource;

    [FieldOffset(0x168)]
    [Source("2EB3B0 sets it; 3C2B70 draws with it")]
    public GXSLODItemProjector* ItemProjector;

    /// <summary>Half the size of the model as seen in one capture.</summary>
    [FieldOffset(0x188)]
    [Source("3C2C80 takes the largest extent of the turned bounds and stores half of it; it returns this times the tile count")]
    public Vector2 HalfSize;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 376AB0.</summary>
    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;
}
