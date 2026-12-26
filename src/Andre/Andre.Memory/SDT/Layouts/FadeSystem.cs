using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprFD4FadeSystem. Mixes the full screen fade plates into one colour</summary>
[GameClass("NS_SPRJ::SprFD4FadeSystem", Vtable = 0x2B4DF40, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FadeSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the plate list.</summary>
    [FieldOffset(0x8)]
    [Source("F27970 makes the first entry of the tree after it with it")]
    public nint PlateAllocator;

    /// <summary>Tree of fade plates by ID.</summary>
    [FieldOffset(0x10)]
    [Source("F26F00 is called for every plate in it")]
    public nint Plates;

    /// <summary>Number of fade plates.</summary>
    [FieldOffset(0x18)]
    [Source("F272E0 raises it with each plate it adds to the tree")]
    public long PlateCount;
}
