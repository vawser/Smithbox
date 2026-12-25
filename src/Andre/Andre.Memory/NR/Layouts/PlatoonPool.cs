using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x3918. It has no vtable, so the game doesn't tell its name. Pool of platoons, and of the member arrays of platoons.</summary>
[GameClass("CS::CSWorldAiManagerImp+3918", Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct PlatoonPool
{
    /// <summary>Platoons of 0x930 bytes each.</summary>
    [FieldOffset(0x8)]
    [Source("27C7F0 allocates all platoons in one block, 27D0B0 takes one")]
    public nint Platoons;

    /// <summary>Slot records: in use, index, platoon, next free slot.</summary>
    [FieldOffset(0x10)]
    [Source("constructor allocates one 0x18 byte record for each platoon")]
    public nint PlatoonSlots;

    /// <summary>First record of the list of free slots.</summary>
    [FieldOffset(0x18)]
    [Source("27D0B0 unlinks the first one")]
    public nint FreePlatoonSlots;

    /// <summary>Head of the list behind the hash map from platoon to slot.</summary>
    [FieldOffset(0x30)]
    [Source("27D320 finds the slot of a platoon here when it is given back")]
    public nint UsedPlatoonSlotsHead;

    [FieldOffset(0x38)]
    [Source("list size beside its head")]
    public long UsedPlatoonSlotCount;

    /// <summary>Bucket array of the hash map, two list entries per bucket.</summary>
    [FieldOffset(0x48)]
    [Source("27D320 indexes it with the hash and the mask")]
    public nint UsedPlatoonSlotBucketsBegin;

    /// <summary>Bucket count minus one.</summary>
    [FieldOffset(0x60)]
    [Source("27D320 ands the hash with it")]
    public ulong UsedPlatoonSlotBucketMask;

    /// <summary>List of extra platoons made while the pool was empty.</summary>
    [FieldOffset(0x70)]
    [Source("27D0B0 adds a platoon here when it had to take it from the heap")]
    public nint OverflowPlatoons;

    /// <summary>Arrays of 32 platoon members of 0x120 bytes.</summary>
    [FieldOffset(0x78)]
    [Source("constructor allocates all arrays in one block, 27D1C0 takes one")]
    public nint MemberArrays;

    /// <summary>Slot records: in use, index, array, next free slot.</summary>
    [FieldOffset(0x80)]
    [Source("constructor allocates one 0x18 byte record for each array")]
    public nint MemberArraySlots;

    /// <summary>First record of the list of free slots.</summary>
    [FieldOffset(0x88)]
    [Source("27D1C0 unlinks the first one")]
    public nint FreeMemberArraySlots;

    /// <summary>List of extra member arrays made while the pool was empty.</summary>
    [FieldOffset(0xE0)]
    [Source("27D1C0 adds an array here when it had to take it from the heap")]
    public nint OverflowMemberArrays;
}
