using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGrowableNodePool&lt;CS::CSWorldGeomDynamicIns *&gt;. Its size isn't known: the struct ends at the last field found. Pool of items that can grow, with a list of the slots in use</summary>
[GameClass("CS::CSGrowableNodePool<CS::CSWorldGeomDynamicIns *>", Vtable = 0x2A88A48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSGrowableNodePool_CSWorldGeomDynamicIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the pool</summary>
    [FieldOffset(0x8)]
    [Source("the destructor frees both blocks through it")]
    public nint Allocator;

    /// <summary>Array with one item per slot; aligned block, freed with the pool</summary>
    [FieldOffset(0x18)]
    [Source("inferred: same template and destructor as the pool of map pieces, where the update reads the items from it by index")]
    public nint Items;

    /// <summary>Array of the slot numbers in use</summary>
    [FieldOffset(0x20)]
    [Source("inferred: same template as the pool of map pieces, where the update walks it and uses each entry as an index of Items")]
    public nint ActiveIndices;
}
