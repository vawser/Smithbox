using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXSgLayerFlat</summary>
[GameClass("GXSG::GXSgLayerFlat", Vtable = 0x32480E0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GXSgLayerFlat
{
    [FieldOffset(0x0)]
    public GXSgObject Base;

    [FieldOffset(0x10)]
    [Source("1FA710 stores it as the head of the vector at +18; 1FA800 frees the vector with it")]
    public nint Allocator;

    /// <summary>Entities in the layer.</summary>
    [FieldOffset(0x18)]
    [Source("1FA990 tests and draws every entry when the layer is walked; 1FA870 adds one")]
    public nint EntitiesBegin;

    [FieldOffset(0x20)]
    [Source("end of the vector at +18 (1FA990)")]
    public nint EntitiesEnd;

    [FieldOffset(0x28)]
    [Source("third pointer of the vector at +18, cleared by 1FA710")]
    public nint EntitiesCapacityEnd;

    /// <summary>Kinds of scene the layer is drawn in, one bit each.</summary>
    [FieldOffset(0x30)]
    [Source("1FA990 skips the layer when it shares no bit with the walker's mask; 1FAA30 sets bits")]
    public uint DrawMask;

    /// <summary>Upper half of the mask.</summary>
    [FieldOffset(0x34)]
    [Source("1FA990 tests it with the upper half of the walker's mask; 1FAA30 sets bits")]
    public uint SecondDrawMask;
}
