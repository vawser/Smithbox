using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjFD4LocationImp points to at 0x9E8. It has no vtable, so the game doesn't tell its name. Queue of location modifiers, kept in blocks that are used again. The only ones seen going in draw poses for debugging</summary>
[GameClass("NS_SPRJ::SprjFD4LocationImp+9E8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct LocationModifierQueue
{
    /// <summary>Allocator of the queue.</summary>
    [FieldOffset(0x0)]
    [Source("F36F00 asks it for the blocks")]
    public nint Allocator;

    /// <summary>Next entry to read.</summary>
    [FieldOffset(0x8)]
    [Source("F370F0 takes the next entry here; the queue is empty when it equals WritePosition")]
    public nint ReadPosition;

    /// <summary>End of the block that is read.</summary>
    [FieldOffset(0x10)]
    [Source("F370F0 goes to the next block when ReadPosition reaches it")]
    public nint ReadBlockEnd;

    /// <summary>Next free place.</summary>
    [FieldOffset(0x18)]
    [Source("F370F0 compares ReadPosition with it")]
    public nint WritePosition;

    /// <summary>Not named yet. Seen: compared with LocationModifierQueue&lt;NS_SPRJ::SprjFD4LocationImp+9E8&gt;+18 WritePosition; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>The block that is read.</summary>
    [FieldOffset(0x28)]
    [Source("F370F0 releases this block when it is used up and goes to its next one")]
    public nint FirstBlock;

    /// <summary>The block that is written.</summary>
    [FieldOffset(0x30)]
    [Source("F370F0 clears it when the block that was read is also this one")]
    public nint LastBlock;

    /// <summary>Memory of the blocks that were made in advance.</summary>
    [FieldOffset(0x38)]
    [Source("F36F00 asks for all blocks at once, F36FE0 frees it")]
    public nint BlockPool;

    /// <summary>List of unused blocks.</summary>
    [FieldOffset(0x40)]
    [Source("F36F00 links all blocks here, F370F0 puts used up ones back")]
    public nint FreeBlocks;

    /// <summary>Number of entries in a block.</summary>
    [FieldOffset(0x48)]
    [Source("F36F00 stores its argument")]
    public int BlockCapacity;

    /// <summary>Number of blocks made in advance.</summary>
    [FieldOffset(0x4C)]
    [Source("F36F00 stores its argument")]
    public int BlockCount;
}
