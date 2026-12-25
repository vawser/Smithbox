using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ChrSet. A group of characters, such as those of one map block, with a slot for each</summary>
[GameClass("CS::ChrSet", Vtable = 0x382BE48, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct ChrSet
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Index of the set: the block's index, or a number after the last block for the special sets</summary>
    [FieldOffset(0x8)]
    [Source("91B710 takes the block count of WorldInfo off it to get the number of a special set")]
    public int SetIndex;

    [FieldOffset(0xC)]
    public uint Unk_C;

    /// <summary>Number of character slots</summary>
    [FieldOffset(0x10)]
    [Source("function 919470 rejects a slot number at or above it")]
    public int SlotCount;

    /// <summary>Array of slots; each starts with a pointer to the character, 0 when the slot is empty</summary>
    [FieldOffset(0x18)]
    [Source("functions 919560 and 9194D0 return slot n, 16 bytes apart")]
    public nint Slots;

    /// <summary>Not named yet. Seen: set to -1.</summary>
    [FieldOffset(0x20)]
    public uint Unk_20;

    /// <summary>Memory source of the map from entity ID to character</summary>
    [FieldOffset(0x28)]
    [Source("91ACB0 looks a removed character up in the map that starts here")]
    public nint EntityIdMapAllocator;

    /// <summary>Head node of the map from entity ID to character</summary>
    [FieldOffset(0x30)]
    [Source("91ACB0 searches it through 91CE40 with the entity ID (73B120, virtual 360) of a removed character")]
    public nint EntityIdMap;

    /// <summary>Number of entries in EntityIdMap</summary>
    [FieldOffset(0x38)]
    [Source("constructor 917EA0 sets it to 0 beside the map head")]
    public long EntityIdMapCount;

    /// <summary>Memory source of the map from entity group ID to characters</summary>
    [FieldOffset(0x40)]
    [Source("91AD20 looks the entity groups of a removed character's CSMsbPartsEne up in the map that starts here")]
    public nint GroupIdMapAllocator;

    /// <summary>Head node of the map from entity group ID to its characters</summary>
    [FieldOffset(0x48)]
    [Source("91AD20 searches it for each entity group of the character; destructor 918260 frees every entry from it")]
    public nint GroupIdMap;
}
