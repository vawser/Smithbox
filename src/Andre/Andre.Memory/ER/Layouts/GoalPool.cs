using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x7A40. It has no vtable, so the game doesn't tell its name. Pool of AI goals, in blocks of 32 goals of 0x3D0 bytes.</summary>
[GameClass("CS::CSWorldAiManagerImp+7A40", Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct GoalPool
{
    [FieldOffset(0x8)]
    [Source("constructor allocates all blocks at once")]
    public nint Objects;

    /// <summary>Slot records: in use, index, block, next free slot.</summary>
    [FieldOffset(0x10)]
    [Source("constructor allocates one 0x18 byte record for each block")]
    public nint Slots;

    /// <summary>First record of the list of free slots.</summary>
    [FieldOffset(0x18)]
    [Source("taking a block unlinks the first one, giving it back links it again")]
    public nint FreeSlots;

    [FieldOffset(0x28)]
    [Source("list allocator of the hash map, 2CB250 frees with it")]
    public nint UsedSlotAllocator;

    /// <summary>Head of the list behind the hash map from block to slot.</summary>
    [FieldOffset(0x30)]
    [Source("giving a block back finds its slot here")]
    public nint UsedSlotsHead;

    [FieldOffset(0x38)]
    [Source("list size beside its head")]
    public long UsedSlotCount;

    [FieldOffset(0x40)]
    [Source("2CB250 frees the bucket array with it")]
    public nint UsedSlotBucketsAllocator;

    /// <summary>Bucket array of the hash map, two list entries per bucket.</summary>
    [FieldOffset(0x48)]
    [Source("2CAC90 indexes it with the hash and the mask")]
    public nint UsedSlotBucketsBegin;

    [FieldOffset(0x50)]
    [Source("2CB250 clears it with the begin pointer")]
    public nint UsedSlotBucketsEnd;

    [FieldOffset(0x58)]
    [Source("2CB250 clears it with the begin pointer")]
    public nint UsedSlotBucketsCapacityEnd;

    /// <summary>Bucket count minus one.</summary>
    [FieldOffset(0x60)]
    [Source("2CAC90 ands the hash with it")]
    public ulong UsedSlotBucketMask;

    /// <summary>List of extra blocks made while the pool was empty.</summary>
    [FieldOffset(0x70)]
    [Source("blocks taken from the heap when no slot is free")]
    public nint OverflowObjects;
}
