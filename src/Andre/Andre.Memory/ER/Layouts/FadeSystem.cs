using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4FadeSystem. Mixes the full screen fade plates into one colour</summary>
[GameClass("CS::CSFD4FadeSystem", Vtable = 0x2B6F5F8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FadeSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Tree of fade plates by ID.</summary>
    [FieldOffset(0x10)]
    [Source("update walks this tree, lookup is by plate ID")]
    public nint Plates;

    /// <summary>Number of fade plates.</summary>
    [FieldOffset(0x18)]
    [Source("grows and shrinks with the tree")]
    public long PlateCount;

    /// <summary>Combined fade colour, RGBA.</summary>
    [FieldOffset(0x20)]
    [Source("update mixes the plates' colours into it, drawn when alpha is above 0")]
    public Vector4 Color;
}
