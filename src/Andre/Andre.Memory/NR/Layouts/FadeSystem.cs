using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4FadeSystem. Mixes the full screen fade plates into one colour</summary>
[GameClass("CS::CSFD4FadeSystem", Vtable = 0x2C8EC70, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FadeSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the plate list.</summary>
    [FieldOffset(0x8)]
    [Source("C77600 frees the entries of the list after it with it")]
    public nint PlateAllocator;

    /// <summary>Tree of fade plates by ID.</summary>
    [FieldOffset(0x10)]
    [Source("update walks this tree, lookup is by plate ID")]
    public nint Plates;

    /// <summary>Number of fade plates.</summary>
    [FieldOffset(0x18)]
    [Source("C77320 sets up the tree with its size here")]
    public long PlateCount;

    /// <summary>Combined fade colour, RGBA.</summary>
    [FieldOffset(0x20)]
    [Source("C77D10 mixes the plates' colours into it by their alpha")]
    public Vector4 Color;
}
