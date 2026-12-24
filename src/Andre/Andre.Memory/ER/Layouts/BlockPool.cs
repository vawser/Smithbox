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

    /// <summary>List of blocks that still have free parts</summary>
    [FieldOffset(0x10)]
    [Source("1F37F80 goes on with the next block of this list")]
    public nint FreeBlocks;

    /// <summary>List of blocks without free parts</summary>
    [FieldOffset(0x20)]
    [Source("1F37F80 moves a block here when its last part is taken")]
    public nint FullBlocks;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Allocator the blocks come from</summary>
    [FieldOffset(0x58)]
    [Source("the blocks are freed with it in 1F37EC0")]
    public nint Allocator;
}
