using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXSgLayerFlat</summary>
[GameClass("GXSG::GXSgLayerFlat", Vtable = 0x2F26D18, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GXSgLayerFlat
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("used by the entity list")]
    public nint Allocator;

    /// <summary>Entities in the layer.</summary>
    [FieldOffset(0x18)]
    [Source("every entry is tested and drawn when the layer is walked")]
    public nint EntitiesBegin;

    [FieldOffset(0x20)]
    [Source("end of the same list")]
    public nint EntitiesEnd;

    [FieldOffset(0x28)]
    [Source("the list grows when the end reaches it")]
    public nint EntitiesCapacityEnd;

    [FieldOffset(0x30)]
    [Source("the layer is skipped when it shares no bit with the walker's mask")]
    public uint DrawMask;

    [FieldOffset(0x34)]
    [Source("same test with the upper half of the walker's mask")]
    public uint SecondDrawMask;
}
