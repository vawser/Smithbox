using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXVFX::I::GXVfxEffectorManager points to at 0x18. It has no vtable, so the game doesn't tell its name. Memory pool of equal parts, taken from larger blocks (DLFastFixedAllocator)</summary>
[GameClass("GXVFX::I::GXVfxEffectorManager+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct BlockPool
{
    /// <summary>Block that new parts are taken from</summary>
    [FieldOffset(0x0)]
    [Source("21DD740 takes a part from it")]
    public nint CurrentBlock;

    /// <summary>Number of blocks</summary>
    [FieldOffset(0x8)]
    [Source("21DD740 raises it for a new block, 21DD840 lowers it when an empty block is freed")]
    public long BlockCount;

    /// <summary>List of blocks that still have free parts</summary>
    [FieldOffset(0x10)]
    [Source("list 21DD740 takes the next block from")]
    public nint FreeBlocks;

    /// <summary>Not named yet. Seen: returned by 21DD840; passed as xmm0 to 216BA10; asked for through 21DD840 by 2143A50.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>List of blocks without free parts</summary>
    [FieldOffset(0x20)]
    [Source("21DD740 moves a block here when its last part is taken")]
    public nint FullBlocks;

    /// <summary>Size of a part in bytes</summary>
    [FieldOffset(0x30)]
    [Source("21DD740 cuts a new block into parts of this size")]
    public long PartSize;

    /// <summary>Size of a block in bytes</summary>
    [FieldOffset(0x40)]
    [Source("21DD740 allocates this many bytes plus 20h")]
    public long BlockSize;

    /// <summary>Mask that turns the address of a part into that of its block</summary>
    [FieldOffset(0x48)]
    [Source("21DD840 ands it with the address of a part to find its block")]
    public ulong BlockAddressMask;

    /// <summary>Number of parts in a block</summary>
    [FieldOffset(0x50)]
    [Source("21DD840 compares the free parts of a block with it to see that it is empty")]
    public long PartsPerBlock;

    /// <summary>Allocator the blocks come from</summary>
    [FieldOffset(0x58)]
    [Source("21DD740 and 21DD840 allocate and free the blocks with it")]
    public nint Allocator;
}
