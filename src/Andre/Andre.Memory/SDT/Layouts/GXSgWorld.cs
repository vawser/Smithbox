using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXSgWorld. Holds the layers of the scene.</summary>
[GameClass("GXSG::GXSgWorld", Vtable = 0x323FDA0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXSgWorld
{
    [FieldOffset(0x0)]
    public GXSgObject Base;

    [FieldOffset(0x10)]
    [Source("the destructor 1FA0D0 frees the list LayersBegin with it")]
    public nint LayersAllocator;

    /// <summary>Layers of the scene.</summary>
    [FieldOffset(0x18)]
    [Source("1FA2B0 makes a GXLayerTraverseTask for each entry")]
    public nint LayersBegin;

    [FieldOffset(0x20)]
    [Source("end of the vector at +18 (1FA2B0)")]
    public nint LayersEnd;

    [FieldOffset(0x28)]
    [Source("third pointer of the vector at +18, cleared by 1FA0D0")]
    public nint LayersCapacityEnd;
}
