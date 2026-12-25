using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSG::GXSgLayerFlat. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXSgLayerFlat")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GXSgLayerFlat
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of GXSG::GXSgLayerFlat.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    [Source("function 2467F90 grows the entity list with it")]
    public nint Allocator;

    /// <summary>Entities in the layer.</summary>
    [FieldOffset(0x18)]
    [Source("function 2468160 tests and draws every entry; 2467F90 adds one, 24680D0 takes one out")]
    public nint EntitiesBegin;

    [FieldOffset(0x20)]
    [Source("end of the same list (function 2467F90)")]
    public nint EntitiesEnd;

    [FieldOffset(0x28)]
    [Source("function 2467F90 grows the list when the end reaches it")]
    public nint EntitiesCapacityEnd;

    /// <summary>Kinds of drawing the layer takes part in.</summary>
    [FieldOffset(0x30)]
    [Source("function 2468160 skips the layer when it shares no bit with the lower half of the walker's mask")]
    public uint DrawMask;

    [FieldOffset(0x34)]
    [Source("same test in function 2468160 with the upper half of the walker's mask")]
    public uint SecondDrawMask;
}
