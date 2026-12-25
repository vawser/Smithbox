using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::GameDataMan points to at 0x40. It has no vtable, so the game doesn't tell its name. The parts of EquipmentLineupParam and what the player got of them.</summary>
[GameClass("CS::GameDataMan+40", Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct EquipmentLineup
{
    [FieldOffset(0x0)]
    [Source("constructor 4329F0, first member of the map at 8")]
    public nint PartsAllocator;

    /// <summary>Map from an item ID to the stored state of the part, 16 bytes each. The first byte tells whether the player got it.</summary>
    [FieldOffset(0x8)]
    [Source("434FC0 makes an entry for each EquipmentLineupParam row, 4362B0 loads the 16 bytes of each from the save; 436940 takes a first byte other than 0 as obtained")]
    public nint Parts;

    /// <summary>Number of parts in the map.</summary>
    [FieldOffset(0x10)]
    [Source("size of the map at Parts")]
    public long PartCount;

    [FieldOffset(0x18)]
    [Source("constructor 4329F0, first member of the map at 20")]
    public nint RowIdsAllocator;

    /// <summary>Map from an item ID to its EquipmentLineupParam row.</summary>
    [FieldOffset(0x20)]
    [Source("434FC0 stores the row ID for the item, 4343F0 looks it up")]
    public nint RowIds;

    /// <summary>Number of entries in RowIds.</summary>
    [FieldOffset(0x28)]
    [Source("size of the map at RowIds")]
    public long RowIdCount;

    [FieldOffset(0x30)]
    [Source("constructor 4329F0, first member of the map at 38")]
    public nint TrophyPartsAllocator;

    /// <summary>Map from the item ID of a part that counts for the achievements to its category.</summary>
    [FieldOffset(0x38)]
    [Source("434FC0 adds the parts with EquipmentLineupParam isTrophyTarget, with the category from 4393C0")]
    public nint TrophyParts;

    /// <summary>Number of entries in TrophyParts.</summary>
    [FieldOffset(0x40)]
    [Source("size of the map at TrophyParts")]
    public long TrophyPartCount;

    /// <summary>For each category of parts: true when the player got every part of it that counts for the achievements.</summary>
    [FieldOffset(0x48)]
    [Source("436940 sets all to 1 and clears the category of every part in TrophyParts the player neither got nor owns; 436050 returns it for the unlock condition \"all parts of a category\"")]
    public fixed bool HasAllParts[4];
}
