using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSG::GXSgEntity. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXSgEntity", Vtable = 0x2C8E780)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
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

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
