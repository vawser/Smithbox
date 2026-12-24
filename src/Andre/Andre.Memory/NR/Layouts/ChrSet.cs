using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrSet. Its size isn't known: the struct ends at the last field found. A group of characters, such as those of one map block, with a slot for each</summary>
[GameClass("CS::ChrSet", Vtable = 0x2C15D70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct ChrSet
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Index of the set: the block's index, or a number after the last block for the special sets</summary>
    [FieldOffset(0x8)]
    [Source("functions 4AE430, 4AE510, 4AE340 and 4AE250 set it to the block count plus 0, 1, 2 and 3")]
    public int SetIndex;

    /// <summary>Number of character slots</summary>
    [FieldOffset(0x10)]
    [Source("function 4AC680 rejects a slot number at or above it")]
    public int SlotCount;

    /// <summary>Array of slots; each starts with a pointer to the character, 0 when the slot is empty</summary>
    [FieldOffset(0x18)]
    [Source("function 4AC770 returns the first member of slot n, 16 bytes apart")]
    public nint Slots;

    /// <summary>Memory source of the map from entity ID to character</summary>
    [FieldOffset(0x28)]
    [Source("function 4ADC80 looks a removed character up in the map that starts here")]
    public nint EntityIdMapAllocator;

    /// <summary>Head node of the map from event entity ID to character</summary>
    [FieldOffset(0x30)]
    [Source("function 4ADC80 searches it with the entity ID that 3CF7D0 gives for the character")]
    public nint EntityIdMap;

    /// <summary>Memory source of the map from entity group ID to characters</summary>
    [FieldOffset(0x40)]
    [Source("function 4AE910 looks a character's groups up in the map that starts here")]
    public nint GroupIdMapAllocator;

    /// <summary>Head node of the map from event entity group ID to its characters</summary>
    [FieldOffset(0x48)]
    [Source("function 4AE910 searches it for each entity group of the character's CSMsbPartsEne")]
    public nint GroupIdMap;
}
