using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXSgEntity</summary>
[GameClass("GXSG::GXSgEntity", Vtable = 0x2B6E140, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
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

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
