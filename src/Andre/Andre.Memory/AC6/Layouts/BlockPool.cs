using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXVFX::I::GXVfxEffectorManager points to at 0x18. It has no vtable, so the game doesn't tell its name. Memory pool of equal parts, taken from larger blocks (DLFastFixedAllocator)</summary>
[GameClass("GXVFX::I::GXVfxEffectorManager+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct BlockPool
{
    /// <summary>Block that new parts are taken from</summary>
    [FieldOffset(0x0)]
    [Source("29AE090 takes the next part from it")]
    public nint CurrentBlock;

    /// <summary>Number of blocks in the pool</summary>
    [FieldOffset(0x8)]
    [Source("29AE100 lowers it when it frees a block")]
    public long BlockCount;

    /// <summary>List of blocks that still have free parts</summary>
    [FieldOffset(0x10)]
    [Source("29AE100 puts a full block back here when one of its parts is freed")]
    public nint FreeBlocks;

    /// <summary>Not named yet. Seen: returned by 29AE100; passed as xmm0 to 29AE100; passed as xmm0 to 293CFF0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>List of blocks without free parts</summary>
    [FieldOffset(0x20)]
    [Source("29AE090 moves a block here when its last part is taken")]
    public nint FullBlocks;

    /// <summary>Not named yet. Seen: is an index into a table.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Size of the parts of a block in bytes; the block's header follows them</summary>
    [FieldOffset(0x40)]
    [Source("29ADFD0 and 29AE100 use it to go between the start of a block and its header behind the parts")]
    public long BlockSize;

    /// <summary>Mask that turns the address of a part into that of its block</summary>
    [FieldOffset(0x48)]
    [Source("29AE100 ands it with the address of a part to find its block")]
    public ulong BlockAddressMask;

    /// <summary>Number of parts in a block</summary>
    [FieldOffset(0x50)]
    [Source("29AE100 compares the free parts of a block with it and frees the block when all are free")]
    public long PartsPerBlock;

    /// <summary>Allocator the blocks come from</summary>
    [FieldOffset(0x58)]
    [Source("the blocks are freed with it in 29ADFD0")]
    public nint Allocator;
}
