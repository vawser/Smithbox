using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXSgEntity</summary>
[GameClass("GXSG::GXSgEntity", Vtable = 0x2B6E140, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GXSgEntity
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Lower corner of the bounding box.</summary>
    [FieldOffset(0x40)]
    [Source("first vector of the box given to the constructor, w set to 1")]
    public Vector4 BoundsMin;

    /// <summary>Upper corner of the bounding box.</summary>
    [FieldOffset(0x50)]
    [Source("second vector of the box given to the constructor, w set to 1")]
    public Vector4 BoundsMax;

    /// <summary>The tester that checks whether the object can be seen.</summary>
    [FieldOffset(0x60)]
    [Source("1A86780 takes VisibilityItem out of it with 1A48B70, which works on the item list of the tester")]
    public GXVisbTester* VisibilityTester;

    /// <summary>The object's entry in the visibility tester.</summary>
    [FieldOffset(0x68)]
    [Source("1A86780 passes it to 1A48B70; 1A86800 copies the bounds of the entity into it (1BF56B0)")]
    public nint VisibilityItem;
}
