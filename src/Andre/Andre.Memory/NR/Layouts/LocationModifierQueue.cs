using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSFD4LocationImp points to at 0x9A0. It has no vtable, so the game doesn't tell its name. Queue of location modifiers, kept in blocks that are used again</summary>
[GameClass("CS::CSFD4LocationImp+9A0", Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct LocationModifierQueue
{
    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The next entry to take out</summary>
    [FieldOffset(0x8)]
    [Source("C93FC0 takes the next modifier from it")]
    public nint ReadPosition;

    /// <summary>Last entry of the block that is read</summary>
    [FieldOffset(0x10)]
    [Source("C93FC0 goes on to the next block when ReadPosition reaches it")]
    public nint ReadBlockEnd;

    /// <summary>Where the next entry goes; null when a new block is needed</summary>
    [FieldOffset(0x18)]
    [Source("C940C0 stores the new modifier there; the queue is empty when ReadPosition is the same")]
    public nint WritePosition;

    /// <summary>Last entry of the block that is written</summary>
    [FieldOffset(0x20)]
    [Source("C940C0 compares it with WritePosition")]
    public nint WriteBlockEnd;

    /// <summary>The block that is read; each starts with a link to the next</summary>
    [FieldOffset(0x28)]
    [Source("C93FC0 moves it to the next block and frees the old one")]
    public nint FirstBlock;

    /// <summary>The block that is written</summary>
    [FieldOffset(0x30)]
    [Source("C940C0 links a new block to it")]
    public nint LastBlock;

    /// <summary>Memory of the blocks that were made in advance</summary>
    [FieldOffset(0x38)]
    [Source("C93E70 frees it in one piece at the end")]
    public nint BlockPool;

    /// <summary>Blocks of the pool that are not in use, a linked list</summary>
    [FieldOffset(0x40)]
    [Source("C93FC0 puts blocks of the pool back here, C940C0 takes one from it")]
    public nint FreeBlocks;

    /// <summary>Number of entries in a block</summary>
    [FieldOffset(0x48)]
    [Source("C93FC0 and C940C0 work out the end of a block from it")]
    public int BlockCapacity;
}
