using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What global3F3F7C8 points to at 0x18. It has no vtable, so the game doesn't tell its name. Memory pool of equal parts, taken from larger blocks (DLFastFixedAllocator)</summary>
[GameClass("global3F3F7C8+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct BlockPool
{
    /// <summary>Block that new parts are taken from</summary>
    [FieldOffset(0x0)]
    [Source("1A84D10 takes the next part from it")]
    public nint CurrentBlock;

    /// <summary>Number of blocks</summary>
    [FieldOffset(0x8)]
    [Source("1A84A00 raises it, 1A84D80 lowers it")]
    public long BlockCount;

    /// <summary>List of blocks that still have free parts</summary>
    [FieldOffset(0x10)]
    [Source("1A84D10 goes on with the next block of this list; 1A84C50 frees them")]
    public nint FreeBlocks;

    /// <summary>Not named yet. Seen: returned by 401530; returned by 1A84D80; passed as xmm0 to 19FBFD0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>List of blocks without free parts</summary>
    [FieldOffset(0x20)]
    [Source("1A84D10 moves a block here when its last part is taken; 1A84C50 frees them")]
    public nint FullBlocks;

    /// <summary>Size of one part in bytes</summary>
    [FieldOffset(0x30)]
    [Source("1A84A00 steps by it when it links the parts of a new block")]
    public long PartSize;

    /// <summary>Size of the parts of a block in bytes; the block's header follows them</summary>
    [FieldOffset(0x40)]
    [Source("1A84C50 and 1A84D80 use it to go between the start of a block and its header behind the parts")]
    public long BlockSize;

    /// <summary>Mask that turns the address of a part into that of its block</summary>
    [FieldOffset(0x48)]
    [Source("1A84D80 ands it with the address of a part to find its block")]
    public ulong BlockAddressMask;

    /// <summary>Number of parts in a block</summary>
    [FieldOffset(0x50)]
    [Source("1A84A00 links this many parts in a new block")]
    public long PartsPerBlock;

    /// <summary>Allocator the blocks come from</summary>
    [FieldOffset(0x58)]
    [Source("the blocks are freed with it in 1A84C50")]
    public nint Allocator;
}
