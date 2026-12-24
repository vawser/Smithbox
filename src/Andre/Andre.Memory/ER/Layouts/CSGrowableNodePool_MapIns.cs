using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGrowableNodePool&lt;CS::MapIns *&gt;. Its size isn't known: the struct ends at the last field found. Pool of items that can grow, with a list of the slots in use</summary>
[GameClass("CS::CSGrowableNodePool<CS::MapIns *>", Vtable = 0x2A947B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSGrowableNodePool_MapIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the pool</summary>
    [FieldOffset(0x8)]
    [Source("the destructor frees both blocks through it")]
    public nint Allocator;

    /// <summary>Array with one item per slot; aligned block, freed with the pool</summary>
    [FieldOffset(0x18)]
    [Source("the map block keeps this pool at 110 and reads its map pieces from this array by index")]
    public nint Items;

    /// <summary>Array of the slot numbers in use</summary>
    [FieldOffset(0x20)]
    [Source("the update of the map block walks it and uses each entry as an index of Items")]
    public nint ActiveIndices;
}
