using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x3910. It has no vtable, so the game doesn't tell its name. Pool of AI goals, in blocks of 32 goals of 0x3D0 bytes.</summary>
[GameClass("CS::CSWorldAiManagerImp+3910", Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct GoalPool
{
    /// <summary>The blocks of 32 goals.</summary>
    [FieldOffset(0x8)]
    [Source("27B5D0 allocates all blocks at once, 0x7A00 bytes each")]
    public nint Objects;

    /// <summary>Slot records: in use, index, block, next free slot.</summary>
    [FieldOffset(0x10)]
    [Source("27B940 frees and clears it beside Objects")]
    public nint Slots;

    /// <summary>First record of the list of free slots.</summary>
    [FieldOffset(0x18)]
    [Source("27B5D0 links the slot records in a list")]
    public nint FreeSlots;

    /// <summary>Head of the list behind the hash map from block to slot.</summary>
    [FieldOffset(0x30)]
    [Source("giving a block back finds its slot here")]
    public nint UsedSlotsHead;

    /// <summary>List size beside its head.</summary>
    [FieldOffset(0x38)]
    [Source("27B290 compares it with the greatest list size before it adds a slot")]
    public long UsedSlotCount;

    /// <summary>Bucket array of the hash map, two list entries per bucket.</summary>
    [FieldOffset(0x48)]
    [Source("27B290 indexes it with the hash and the mask")]
    public nint UsedSlotBucketsBegin;

    /// <summary>Bucket count minus one.</summary>
    [FieldOffset(0x60)]
    [Source("27B290 ands the hash with it")]
    public ulong UsedSlotBucketMask;

    /// <summary>List of extra blocks made while the pool was empty.</summary>
    [FieldOffset(0x70)]
    [Source("27BA40 adds a block here when it had to take it from the heap")]
    public nint OverflowObjects;
}
