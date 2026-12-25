using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSG::GXSgEntity</summary>
[GameClass("GXSG::GXSgEntity", Vtable = 0x2C8E780, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GXSgEntity
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Lower corner of the bounding box.</summary>
    [FieldOffset(0x40)]
    [Source("constructor C6AC70 starts it at the largest float, the start of an empty box; function C6B080 returns its address")]
    public Vector4 BoundsMin;

    /// <summary>Upper corner of the bounding box.</summary>
    [FieldOffset(0x50)]
    [Source("constructor C6AC70 starts it at the lowest float, the other corner of an empty box")]
    public Vector4 BoundsMax;

    /// <summary>The tester that checks whether the object can be seen.</summary>
    [FieldOffset(0x60)]
    [Source("1C2FD70 takes VisibilityItem out of it with 1BD3BA0, which works on the item list of the tester")]
    public GXVisbTester* VisibilityTester;

    /// <summary>The object's entry in the visibility tester.</summary>
    [FieldOffset(0x68)]
    [Source("1C2FD70 passes it to 1BD3BA0, which removes it from the list and deletes it")]
    public nint VisibilityItem;
}
