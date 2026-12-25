using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EquipInventoryData</summary>
[GameClass("CS::EquipInventoryData", Vtable = 0x29E7F28, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct EquipInventoryData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of entries the inventory can hold, key items included.</summary>
    [FieldOffset(0x8)]
    [Source("constructor argument of the item container that starts here: 3072 for the local player, 2048 for the storage box, 48 for others")]
    public int TotalCapacity;

    /// <summary>Number of entries for ordinary items.</summary>
    [FieldOffset(0xC)]
    [Source("constructor sets it to the total minus the key item capacity")]
    public int ItemCapacity;

    /// <summary>Number of ordinary item entries in use.</summary>
    [FieldOffset(0x18)]
    [Source("compared with ItemCapacity before an item is added")]
    public int ItemCount;

    /// <summary>Number of entries in the key item array.</summary>
    [FieldOffset(0x1C)]
    [Source("constructor argument; entry indices below it go to the key item array")]
    public int KeyItemCapacity;

    /// <summary>Number of key item entries in use.</summary>
    [FieldOffset(0x28)]
    [Source("compared with KeyItemCapacity before a key item is added")]
    public int KeyItemCount;

    /// <summary>Entries after the key items; 24 bytes each, starting with the item handle.</summary>
    [FieldOffset(0x40)]
    [Source("entry index minus the first capacity, 24 bytes each")]
    public nint ItemEntries;

    /// <summary>Entries of key items in use; 24 bytes each, starting with the item handle.</summary>
    [FieldOffset(0x50)]
    [Source("entry index below the key item capacity, 24 bytes each; goods with goodsType 1, 10, 11 or 15 are added here; can be switched to a second array with only the goods allowed in multiplayer")]
    public nint KeyItemEntries;

    /// <summary>Index of the last entry in use.</summary>
    [FieldOffset(0x80)]
    [Source("every walk over the inventory runs up to this plus 1; saved")]
    public int LastEntryIndex;

    /// <summary>Number the next picked up item gets, for sorting by the order of pick-up.</summary>
    [FieldOffset(0x84)]
    [Source("constructor 24BBF0 starts it at 1; 24CFD0 and 24DDA0 add an entry with this number (713C40) and count it up; saved with the entries (24CE50, 24D5C0)")]
    public int NextAcquireNumber;

    /// <summary>Throwing pots carried, per pot group.</summary>
    [FieldOffset(0x88)]
    [Source("counted for goods with goodsType 0 by EquipParamGoods.potGroupId")]
    public fixed int PotCounts[16];

    /// <summary>Empty pot containers owned, per pot group; the most pots of that group that can be carried.</summary>
    [FieldOffset(0xC8)]
    [Source("counted for goods with goodsType 11 by EquipParamGoods.potGroupId")]
    public fixed int PotContainerCounts[16];

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x108)]
    [Source("allocator of the list after it")]
    public nint NewestListAllocator;

    /// <summary>Indices of the most recently acquired items.</summary>
    [FieldOffset(0x110)]
    [Source("linked list sorted by each entry's acquire number, highest first, with a capped length")]
    public nint NewestList;

    /// <summary>Number of recently acquired items listed.</summary>
    [FieldOffset(0x118)]
    [Source("size of that list")]
    public long NewestListCount;

    /// <summary>True for the storage box, false for the carried inventory.</summary>
    [FieldOffset(0x120)]
    [Source("true for the one at PlayerGameData StorageBox; skips the effects of carrying an item")]
    public bool IsStorageBox;

    /// <summary>True for the local player's own inventory.</summary>
    [FieldOffset(0x121)]
    [Source("needed for the updates of the local player's stone, pouch and pot counts")]
    public bool IsLocalPlayer;
}
