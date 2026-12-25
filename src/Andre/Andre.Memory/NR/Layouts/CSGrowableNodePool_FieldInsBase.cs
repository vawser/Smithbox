using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGrowableNodePool&lt;CS::FieldInsBase *&gt;. Its size isn't known: the struct ends at the last field found. Pool of items that can grow, with a list of the slots in use</summary>
[GameClass("CS::CSGrowableNodePool<CS::FieldInsBase *>", Vtable = 0x2C338E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSGrowableNodePool_FieldInsBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the pool</summary>
    [FieldOffset(0x8)]
    [Source("destructor 701540 frees both blocks through it")]
    public nint Allocator;

    /// <summary>Array with one item per slot; aligned block, freed with the pool</summary>
    [FieldOffset(0x18)]
    [Source("inferred: destructor 701540 frees it as an aligned block, the only one of the two; the other holds plain numbers in ER")]
    public nint Items;

    /// <summary>Array of the slot numbers in use</summary>
    [FieldOffset(0x20)]
    [Source("inferred: destructor 701540 frees it as plain memory, the same template and order as the pool of map pieces")]
    public nint ActiveIndices;
}
