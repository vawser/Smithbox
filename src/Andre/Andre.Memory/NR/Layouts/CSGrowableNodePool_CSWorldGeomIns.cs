using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGrowableNodePool&lt;CS::CSWorldGeomIns *&gt;. Its size isn't known: the struct ends at the last field found. Pool of items that can grow, with a list of the slots in use</summary>
[GameClass("CS::CSGrowableNodePool<CS::CSWorldGeomIns *>", Vtable = 0x2C33168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSGrowableNodePool_CSWorldGeomIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the pool</summary>
    [FieldOffset(0x8)]
    [Source("destructor 6E28D0 frees both blocks through it")]
    public nint Allocator;

    /// <summary>Array with one item per slot; aligned block, freed with the pool</summary>
    [FieldOffset(0x18)]
    [Source("inferred: destructor 6E28D0 frees it as an aligned block, the only one of the two; the other holds plain numbers in ER")]
    public nint Items;

    /// <summary>Not named yet. Seen: passed as rdx to 1678FB5; tested for 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;
}
