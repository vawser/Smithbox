using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSG::GXSgEntity</summary>
[GameClass("GXSG::GXSgEntity", Vtable = 0x3A73348, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GXSgEntity
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Lower corner of the bounding box.</summary>
    [FieldOffset(0x40)]
    [Source("constructor 23EEF60 copies the first vector of the box it is given, w set to 1")]
    public Vector4 BoundsMin;

    /// <summary>Upper corner of the bounding box.</summary>
    [FieldOffset(0x50)]
    [Source("constructor 23EEF60 copies the second vector of the box it is given, w set to 1")]
    public Vector4 BoundsMax;

    /// <summary>The tester that checks whether the object can be seen.</summary>
    [FieldOffset(0x60)]
    [Source("23EEFE0 takes VisibilityItem out of it with 23885C0, which works on the item list of the tester")]
    public GXVisbTester* VisibilityTester;

    /// <summary>The object's entry in the visibility tester.</summary>
    [FieldOffset(0x68)]
    [Source("destructor 23EEFE0 gives it to 23885C0, which takes it out of the tester")]
    public nint VisibilityItem;
}
