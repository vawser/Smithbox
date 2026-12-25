using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x3908. It has no vtable, so the game doesn't tell its name. Pool of the CSAiThink objects of characters, 0xF030 bytes each.</summary>
[GameClass("CS::CSWorldAiManagerImp+3908", Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct AiThinkPool
{
    [FieldOffset(0x8)]
    [Source("27E220 allocates all objects in one block, 0xF030 bytes each")]
    public nint Objects;

    /// <summary>Slot records: in use, index, object, next free slot.</summary>
    [FieldOffset(0x10)]
    [Source("27E220 makes one 0x18 byte record for each object")]
    public nint Slots;

    /// <summary>First record of the list of free slots.</summary>
    [FieldOffset(0x18)]
    [Source("taking an object unlinks the first one, giving it back links it again")]
    public nint FreeSlots;

    [FieldOffset(0x28)]
    [Source("list allocator of the hash map, 27E7C0 frees an entry with it")]
    public nint UsedSlotAllocator;

    /// <summary>Head of the list behind the hash map from object to slot.</summary>
    [FieldOffset(0x30)]
    [Source("giving an object back finds its slot here")]
    public nint UsedSlotsHead;

    /// <summary>List size beside its head.</summary>
    [FieldOffset(0x38)]
    [Source("27E7C0 lowers it when a slot is given back")]
    public long UsedSlotCount;

    /// <summary>Bucket array of the hash map, two list entries per bucket.</summary>
    [FieldOffset(0x48)]
    [Source("27E7C0 indexes it with the hash and the mask")]
    public nint UsedSlotBucketsBegin;

    /// <summary>Bucket count minus one.</summary>
    [FieldOffset(0x60)]
    [Source("27E7C0 ands the hash with it")]
    public ulong UsedSlotBucketMask;

    /// <summary>List of extra objects made while the pool was empty.</summary>
    [FieldOffset(0x70)]
    [Source("objects taken from the heap when no slot is free")]
    public nint OverflowObjects;
}
