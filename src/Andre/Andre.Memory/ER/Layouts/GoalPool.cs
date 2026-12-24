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
    public ulong Unk_28;

    /// <summary>Head of the list behind the hash map from block to slot.</summary>
    [FieldOffset(0x30)]
    [Source("giving a block back finds its slot here")]
    public nint UsedSlotsHead;

    [FieldOffset(0x38)]
    [Source("list size beside its head")]
    public long UsedSlotCount;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>List of extra blocks made while the pool was empty.</summary>
    [FieldOffset(0x70)]
    [Source("blocks taken from the heap when no slot is free")]
    public nint OverflowObjects;
}
