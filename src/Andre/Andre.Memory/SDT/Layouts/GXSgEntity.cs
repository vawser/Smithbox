using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXSgEntity</summary>
[GameClass("GXSG::GXSgEntity", Vtable = 0x2B4A8E0, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXSgEntity
{
    [FieldOffset(0x0)]
    public GXSgDrawable Base;

    /// <summary>Layer the entity is in.</summary>
    [FieldOffset(0x18)]
    [Source("208A50 stores the layer when the entity is added to it, 208B70 clears it when it is taken out")]
    public nint Layer;

    /// <summary>Not named yet. Seen: compared with GXSG::GXSgEntity+20; compared with argument rdx; shr 20h.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Lower corner of the bounding box.</summary>
    [FieldOffset(0x40)]
    [Source("16FB00 stores the first vector of the box it is given; constructor 209740 sets an empty box")]
    public Vector4 BoundsMin;

    /// <summary>Upper corner of the bounding box.</summary>
    [FieldOffset(0x50)]
    [Source("16FB00 stores the second vector of the box it is given; constructor 209740 sets an empty box")]
    public Vector4 BoundsMax;

    /// <summary>The tester that checks whether the object can be seen.</summary>
    [FieldOffset(0x60)]
    [Source("16FB60 stores it; destructor 16FA70 takes VisibilityItem out of it with 20A160")]
    public GXVisbTester* VisibilityTester;

    /// <summary>The object's entry in the visibility tester.</summary>
    [FieldOffset(0x68)]
    [Source("16FB60 stores the item 20A070 made for the entity's bounds; 16FA70 passes it to 20A160")]
    public nint VisibilityItem;
}
