using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXVFX::I::GXVfxEffectorManager points to at 0x18. It has no vtable, so the game doesn't tell its name. Memory pool of equal parts, taken from larger blocks (DLFastFixedAllocator)</summary>
[GameClass("GXVFX::I::GXVfxEffectorManager+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct BlockPool
{
    /// <summary>Block that new parts are taken from</summary>
    [FieldOffset(0x0)]
    [Source("1F37F80 takes the next part from it")]
    public nint CurrentBlock;

    /// <summary>Number of blocks</summary>
    [FieldOffset(0x8)]
    [Source("1F37FF4 lowers it when an empty block is freed")]
    public long BlockCount;

    /// <summary>List of blocks that still have free parts</summary>
    [FieldOffset(0x10)]
    [Source("1F37F80 goes on with the next block of this list")]
    public nint FreeBlocks;

    /// <summary>List of blocks without free parts</summary>
    [FieldOffset(0x20)]
    [Source("1F37F80 moves a block here when its last part is taken")]
    public nint FullBlocks;

    /// <summary>Size of the parts of a block in bytes; the block's header follows them</summary>
    [FieldOffset(0x40)]
    [Source("1F37EC0 and 1F37FF4 use it to go between the start of a block and its header behind the parts")]
    public long BlockSize;

    /// <summary>Mask that turns the address of a part into that of its block</summary>
    [FieldOffset(0x48)]
    [Source("1F37FF4 ands it with the address of a part to find its block")]
    public ulong BlockAddressMask;

    /// <summary>Number of parts in a block</summary>
    [FieldOffset(0x50)]
    [Source("1F37FF4 compares the free parts of a block with it to see that it is empty")]
    public long PartsPerBlock;

    /// <summary>Allocator the blocks come from</summary>
    [FieldOffset(0x58)]
    [Source("the blocks are freed with it in 1F37EC0")]
    public nint Allocator;
}
