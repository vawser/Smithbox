using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x7A48. It has no vtable, so the game doesn't tell its name. Pool of platoons, and of the member arrays of platoons.</summary>
[GameClass("CS::CSWorldAiManagerImp+7A48", Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct PlatoonPool
{
    /// <summary>Platoons of 0x8B0 bytes each.</summary>
    [FieldOffset(0x8)]
    [Source("constructor allocates all platoons in one block, 360FA0 takes one")]
    public nint Platoons;

    /// <summary>Slot records: in use, index, platoon, next free slot.</summary>
    [FieldOffset(0x10)]
    [Source("constructor allocates one 0x18 byte record for each platoon")]
    public nint PlatoonSlots;

    /// <summary>First record of the list of free slots.</summary>
    [FieldOffset(0x18)]
    [Source("360FA0 unlinks the first one")]
    public nint FreePlatoonSlots;

    [FieldOffset(0x28)]
    [Source("list allocator of the hash map, 2CCF90 frees with it")]
    public nint UsedPlatoonSlotAllocator;

    /// <summary>Head of the list behind the hash map from platoon to slot.</summary>
    [FieldOffset(0x30)]
    [Source("giving a platoon back finds its slot here")]
    public nint UsedPlatoonSlotsHead;

    [FieldOffset(0x38)]
    [Source("list size beside its head")]
    public long UsedPlatoonSlotCount;

    [FieldOffset(0x40)]
    [Source("2CCF90 frees the bucket array with it")]
    public nint UsedPlatoonSlotBucketsAllocator;

    /// <summary>Bucket array of the hash map, two list entries per bucket.</summary>
    [FieldOffset(0x48)]
    [Source("2CC600 indexes it with the hash and the mask")]
    public nint UsedPlatoonSlotBucketsBegin;

    [FieldOffset(0x50)]
    [Source("2CCF90 clears it with the begin pointer")]
    public nint UsedPlatoonSlotBucketsEnd;

    [FieldOffset(0x58)]
    [Source("2CCF90 clears it with the begin pointer")]
    public nint UsedPlatoonSlotBucketsCapacityEnd;

    /// <summary>Bucket count minus one.</summary>
    [FieldOffset(0x60)]
    [Source("2CC600 ands the hash with it")]
    public ulong UsedPlatoonSlotBucketMask;

    [FieldOffset(0x70)]
    [Source("platoons taken from the heap when no slot is free")]
    public nint OverflowPlatoons;

    /// <summary>Arrays of 32 platoon members of 0x120 bytes.</summary>
    [FieldOffset(0x78)]
    [Source("constructor allocates all arrays in one block, 351AA0 takes one")]
    public nint MemberArrays;

    /// <summary>Slot records: in use, index, array, next free slot.</summary>
    [FieldOffset(0x80)]
    [Source("constructor allocates one 0x18 byte record for each array")]
    public nint MemberArraySlots;

    /// <summary>First record of the list of free slots.</summary>
    [FieldOffset(0x88)]
    [Source("351AA0 unlinks the first one")]
    public nint FreeMemberArraySlots;

    [FieldOffset(0x98)]
    [Source("list allocator of the hash map, 2CCF90 frees with it")]
    public nint UsedMemberSlotAllocator;

    /// <summary>Head of the list behind the hash map from member array to slot.</summary>
    [FieldOffset(0xA0)]
    [Source("giving an array back finds its slot here")]
    public nint UsedMemberArraySlotsHead;

    [FieldOffset(0xA8)]
    [Source("list size beside its head")]
    public long UsedMemberArraySlotCount;

    [FieldOffset(0xB0)]
    [Source("2CCF90 frees the bucket array with it")]
    public nint UsedMemberSlotBucketsAllocator;

    /// <summary>Bucket array of the hash map, two list entries per bucket.</summary>
    [FieldOffset(0xB8)]
    [Source("2CC440 indexes it with the hash and the mask")]
    public nint UsedMemberSlotBucketsBegin;

    [FieldOffset(0xC0)]
    [Source("2CCF90 clears it with the begin pointer")]
    public nint UsedMemberSlotBucketsEnd;

    [FieldOffset(0xC8)]
    [Source("2CCF90 clears it with the begin pointer")]
    public nint UsedMemberSlotBucketsCapacityEnd;

    /// <summary>Bucket count minus one.</summary>
    [FieldOffset(0xD0)]
    [Source("2CC440 ands the hash with it")]
    public ulong UsedMemberSlotBucketMask;

    [FieldOffset(0xE0)]
    [Source("arrays taken from the heap when no slot is free")]
    public nint OverflowMemberArrays;
}
