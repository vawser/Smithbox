using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x7A38. It has no vtable, so the game doesn't tell its name. Pool of the CSAiThink objects of characters, 0xF0D0 bytes each.</summary>
[GameClass("CS::CSWorldAiManagerImp+7A38", Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct AiThinkPool
{
    [FieldOffset(0x8)]
    [Source("constructor allocates all objects in one block")]
    public nint Objects;

    /// <summary>Slot records: in use, index, object, next free slot.</summary>
    [FieldOffset(0x10)]
    [Source("constructor allocates one 0x18 byte record for each object")]
    public nint Slots;

    /// <summary>First record of the list of free slots.</summary>
    [FieldOffset(0x18)]
    [Source("taking an object unlinks the first one, giving it back links it again")]
    public nint FreeSlots;

    [FieldOffset(0x28)]
    [Source("list allocator of the hash map, 2CF2F0 frees with it")]
    public nint UsedSlotAllocator;

    /// <summary>Head of the list behind the hash map from object to slot.</summary>
    [FieldOffset(0x30)]
    [Source("giving an object back finds its slot here")]
    public nint UsedSlotsHead;

    [FieldOffset(0x38)]
    [Source("list size beside its head")]
    public long UsedSlotCount;

    [FieldOffset(0x40)]
    [Source("2CF2F0 frees the bucket array with it")]
    public nint UsedSlotBucketsAllocator;

    /// <summary>Bucket array of the hash map, two list entries per bucket.</summary>
    [FieldOffset(0x48)]
    [Source("2CED30 indexes it with the hash and the mask")]
    public nint UsedSlotBucketsBegin;

    [FieldOffset(0x50)]
    [Source("2CF2F0 clears it with the begin pointer")]
    public nint UsedSlotBucketsEnd;

    [FieldOffset(0x58)]
    [Source("2CF2F0 clears it with the begin pointer")]
    public nint UsedSlotBucketsCapacityEnd;

    /// <summary>Bucket count minus one.</summary>
    [FieldOffset(0x60)]
    [Source("2CED30 ands the hash with it")]
    public ulong UsedSlotBucketMask;

    /// <summary>List of extra objects made while the pool was empty.</summary>
    [FieldOffset(0x70)]
    [Source("objects taken from the heap when no slot is free")]
    public nint OverflowObjects;
}
