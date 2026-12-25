using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSFD4LocationImp points to at 0x9D0. It has no vtable, so the game doesn't tell its name. Queue of location modifiers, kept in blocks that are used again</summary>
[GameClass("CS::CSFD4LocationImp+9D0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct LocationModifierQueue
{
    /// <summary>Allocator of the blocks.</summary>
    [FieldOffset(0x0)]
    [Source("1306E70 stores it and takes the block memory from it")]
    public nint Allocator;

    /// <summary>The next entry to take out.</summary>
    [FieldOffset(0x8)]
    [Source("13070C0 takes the next entry from here")]
    public nint ReadPosition;

    /// <summary>Last entry of the block that is read.</summary>
    [FieldOffset(0x10)]
    [Source("13070C0 goes to the next block when ReadPosition reaches it")]
    public nint ReadBlockEnd;

    /// <summary>Where the next entry goes; null when a new block is needed.</summary>
    [FieldOffset(0x18)]
    [Source("13071A0 stores an entry here; the queue is empty when ReadPosition is the same, 13070C0")]
    public nint WritePosition;

    /// <summary>Last entry of the block that is written</summary>
    [FieldOffset(0x20)]
    [Source("13071A0 compares it with WritePosition")]
    public nint WriteBlockEnd;

    /// <summary>The block that is read.</summary>
    [FieldOffset(0x28)]
    [Source("13070C0 releases this block when it is used up and goes to its next one")]
    public nint FirstBlock;

    /// <summary>The block that is written.</summary>
    [FieldOffset(0x30)]
    [Source("13071A0 links a new block behind it and stores the new one here")]
    public nint LastBlock;

    /// <summary>Memory of the blocks that were made in advance.</summary>
    [FieldOffset(0x38)]
    [Source("1306E70 asks for all blocks at once, 1306F30 frees it")]
    public nint BlockPool;

    /// <summary>List of unused blocks.</summary>
    [FieldOffset(0x40)]
    [Source("1306E70 links all blocks here, 13070C0 puts used up ones back")]
    public nint FreeBlocks;

    /// <summary>Number of entries in a block.</summary>
    [FieldOffset(0x48)]
    [Source("13070C0 and 13071A0 work out the end of a block with it, 128")]
    public int BlockCapacity;

    /// <summary>Number of blocks made in advance.</summary>
    [FieldOffset(0x4C)]
    [Source("1306E70 makes this many blocks")]
    public int BlockCount;
}
