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
    public ulong Unk_28;

    /// <summary>Head of the list behind the hash map from object to slot.</summary>
    [FieldOffset(0x30)]
    [Source("giving an object back finds its slot here")]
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

    /// <summary>List of extra objects made while the pool was empty.</summary>
    [FieldOffset(0x70)]
    [Source("objects taken from the heap when no slot is free")]
    public nint OverflowObjects;
}
