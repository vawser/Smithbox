using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSG::GXSgLayerFlat. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXSgLayerFlat")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXSgLayerFlat
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    [Source("first member of the list that function 1C90050 adds an entity to")]
    public nint Allocator;

    /// <summary>Entities in the layer.</summary>
    [FieldOffset(0x18)]
    [Source("start of the list that function 1C90050 adds an entity to")]
    public nint EntitiesBegin;

    [FieldOffset(0x20)]
    [Source("function 1C90050 writes the new entity there and moves it by 8")]
    public nint EntitiesEnd;

    [FieldOffset(0x28)]
    [Source("function 1C90050 lets the list grow when the end reaches it")]
    public nint EntitiesCapacityEnd;
}
