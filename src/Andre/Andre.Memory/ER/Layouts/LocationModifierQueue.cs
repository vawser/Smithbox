using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFD4LocationImp points to at 0x9F0. It has no vtable, so the game doesn't tell its name. Queue of location modifiers, kept in blocks that are used again. The only ones seen going in draw poses for debugging</summary>
[GameClass("CS::CSFD4LocationImp+9F0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct LocationModifierQueue
{
    /// <summary>Allocator of the blocks.</summary>
    [FieldOffset(0x0)]
    [Source("B52810 stores it and takes the block memory from it")]
    public nint Allocator;

    /// <summary>The next entry to take out.</summary>
    [FieldOffset(0x8)]
    [Source("B529E0 takes the next entry from here")]
    public nint ReadPosition;

    /// <summary>Last entry of the block that is read.</summary>
    [FieldOffset(0x10)]
    [Source("B529E0 goes to the next block when ReadPosition reaches it")]
    public nint ReadBlockEnd;

    /// <summary>Where the next entry goes; null when a new block is needed.</summary>
    [FieldOffset(0x18)]
    [Source("B52AE0 stores an entry here; the queue is empty when ReadPosition is the same, B529E0")]
    public nint WritePosition;

    /// <summary>Last entry of the block that is written.</summary>
    [FieldOffset(0x20)]
    [Source("B52AE0 sets it to the last place of a new block and clears both when WritePosition reaches it")]
    public nint WriteBlockEnd;

    /// <summary>The block that is read.</summary>
    [FieldOffset(0x28)]
    [Source("B529E0 releases this block when it is used up and goes to its next one")]
    public nint FirstBlock;

    /// <summary>The block that is written.</summary>
    [FieldOffset(0x30)]
    [Source("B52AE0 links a new block behind it and stores the new one here")]
    public nint LastBlock;

    /// <summary>Memory of the blocks that were made in advance.</summary>
    [FieldOffset(0x38)]
    [Source("B52810 asks for all blocks at once, B528D0 frees it")]
    public nint BlockPool;

    /// <summary>List of unused blocks.</summary>
    [FieldOffset(0x40)]
    [Source("B52810 links all blocks here, B529E0 puts used up ones back")]
    public nint FreeBlocks;

    /// <summary>Number of entries in a block.</summary>
    [FieldOffset(0x48)]
    [Source("B529E0 and B52AE0 work out the end of a block with it, 128")]
    public int BlockCapacity;

    /// <summary>Number of blocks made at the start.</summary>
    [FieldOffset(0x4C)]
    [Source("B52810 makes this many blocks, 8")]
    public int BlockCount;
}
