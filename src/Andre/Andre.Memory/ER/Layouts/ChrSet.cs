using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrSet. Its size isn't known: the struct ends at the last field found. A group of characters, such as those of one map block, with a slot for each</summary>
[GameClass("CS::ChrSet", Vtable = 0x2A43348)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct ChrSet
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Index of the set: the block's index, or a number after the last block for the special sets</summary>
    [FieldOffset(0x8)]
    [Source("functions 495680, 495760 and 495590 set it to the block count plus 0, 1 and 2")]
    public int SetIndex;

    [FieldOffset(0xC)]
    public uint Unk_C;

    /// <summary>Number of character slots</summary>
    [FieldOffset(0x10)]
    [Source("function 493D30 rejects a slot number at or above it")]
    public int SlotCount;

    /// <summary>Array of slots; each starts with a pointer to the character, 0 when the slot is empty</summary>
    [FieldOffset(0x18)]
    [Source("function 493E20 returns the first member of slot n, 16 bytes apart")]
    public nint Slots;

    /// <summary>Memory source of the map from entity ID to character</summary>
    [FieldOffset(0x28)]
    [Source("function 495B90 looks a character up in the map that starts here")]
    public nint EntityIdMapAllocator;

    /// <summary>Head node of the map from event entity ID to character</summary>
    [FieldOffset(0x30)]
    [Source("function 495B90 searches it with the entity ID of a removed character")]
    public nint EntityIdMap;

    /// <summary>Number of entries in EntityIdMap</summary>
    [FieldOffset(0x38)]
    [Source("constructor 4927F0 sets it to 0 beside the map head")]
    public long EntityIdMapCount;

    /// <summary>Memory source of the map from entity group ID to characters</summary>
    [FieldOffset(0x40)]
    [Source("function 495C00 looks a character's groups up in the map that starts here")]
    public nint GroupIdMapAllocator;

    /// <summary>Head node of the map from event entity group ID to its characters</summary>
    [FieldOffset(0x48)]
    [Source("function 495C00 searches it for each entity group of the character's CSMsbPartsEne")]
    public nint GroupIdMap;

    /// <summary>Number of entries in GroupIdMap</summary>
    [FieldOffset(0x50)]
    [Source("constructor 4927F0 sets it to 0 beside the map head")]
    public long GroupIdMapCount;
}
