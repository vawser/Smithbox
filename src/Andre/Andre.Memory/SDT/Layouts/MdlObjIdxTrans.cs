using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MdlObjIdxTrans. Translates the node indexes of one model to those of another by name</summary>
[GameClass("NS_SPRJ::MdlObjIdxTrans", Vtable = 0x2B302A8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct MdlObjIdxTrans
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of entries in NodeIndexes</summary>
    [FieldOffset(0x8)]
    [Source("F52970 stores the number of nodes of the second model")]
    public int NodeCount;

    /// <summary>Index of the matching node for each node</summary>
    [FieldOffset(0x10)]
    [Source("F52970 allocates two bytes for each node and stores the index of the node with the same name, -1 without one")]
    public nint NodeIndexes;
}
