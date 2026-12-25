using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4FadeSystem. Mixes the full screen fade plates into one colour</summary>
[GameClass("CS::CSFD4FadeSystem", Vtable = 0x3A75BE8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FadeSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the plate tree.</summary>
    [FieldOffset(0x8)]
    [Source("12D5940 takes new entries of the tree after it from it")]
    public nint PlateAllocator;

    /// <summary>Tree of fade plates by ID.</summary>
    [FieldOffset(0x10)]
    [Source("12D5940 looks a plate up in this tree by its ID and replaces it")]
    public nint Plates;

    /// <summary>Number of fade plates.</summary>
    [FieldOffset(0x18)]
    [Source("12D4F00 counts it up for a new entry of the tree")]
    public long PlateCount;

    /// <summary>Combined fade colour, RGBA.</summary>
    [FieldOffset(0x20)]
    [Source("12D5C80 draws it over the screen when its alpha is above 0")]
    public Vector4 Color;
}
