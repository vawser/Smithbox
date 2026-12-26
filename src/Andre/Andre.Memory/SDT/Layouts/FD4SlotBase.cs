using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4SlotBase. Things kept in numbered slots, with a bit for each slot in use</summary>
[GameClass("FD4::FD4SlotBase", Vtable = 0x29D0BF8, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct FD4SlotBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the slots</summary>
    [FieldOffset(0x10)]
    [Source("2601D80 stores it and makes the bits with it")]
    public nint Allocator;

    /// <summary>Allocator of the map</summary>
    [FieldOffset(0x18)]
    [Source("2601D80 constructs the map header here")]
    public nint SlotMapAllocator;

    /// <summary>Head node of the map from slot number to the list of things in the slot</summary>
    [FieldOffset(0x20)]
    [Source("26018F0 looks the slot number up from it")]
    public nint SlotMapHead;

    /// <summary>Number of slots in the map</summary>
    [FieldOffset(0x28)]
    [Source("2601D80 constructs the map header; 26018F0 adds a slot through 4FAA50, which raises it")]
    public ulong SlotMapCount;

    /// <summary>Allocator of the lists</summary>
    [FieldOffset(0x30)]
    [Source("inferred: 2601D80 stores it behind the map header, which 26018F0 passes to the add function 4FAA50")]
    public nint ListAllocator;

    /// <summary>Bits of the slots in use, 32 slots in each number</summary>
    [FieldOffset(0x38)]
    [Source("26018F0 tests the bit of the slot number and sets it, 2601BA0 clears it when the thing is finished")]
    public nint UsedSlotBits;

    /// <summary>How many numbers UsedSlotBits has</summary>
    [FieldOffset(0x40)]
    [Source("2601D80 allocates this many 32-bit numbers")]
    public uint UsedSlotBitsLength;

    /// <summary>Number of slots</summary>
    [FieldOffset(0x44)]
    [Source("2601D80 stores its argument and works UsedSlotBitsLength out from it")]
    public uint SlotCount;
}
