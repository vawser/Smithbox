using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EquipInventoryData. The items one player carries.</summary>
[GameClass("CS::EquipInventoryData", Vtable = 0x2BE4A40, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct EquipInventoryData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of entries the inventory can hold, key items included.</summary>
    [FieldOffset(0x8)]
    [Source("754470 fills the container that starts here; 1F61C0 saves by it")]
    public int TotalCapacity;

    /// <summary>Number of entries for ordinary items.</summary>
    [FieldOffset(0xC)]
    [Source("754E80 reads this many ordinary entries from the save")]
    public int ItemCapacity;

    /// <summary>Entries of ordinary items; 20 bytes each, starting with the item handle.</summary>
    [FieldOffset(0x10)]
    [Source("754E80 loads the ordinary entries here, 20 bytes each")]
    public nint ItemStorage;

    /// <summary>Number of ordinary item entries in use.</summary>
    [FieldOffset(0x18)]
    [Source("754E80 loads it before the entries")]
    public int ItemCount;

    /// <summary>Number of entries in the key item array.</summary>
    [FieldOffset(0x1C)]
    [Source("1F5470 sends entry indices below it to the key item array")]
    public int KeyItemCapacity;

    /// <summary>Entries of key items; 20 bytes each, starting with the item handle.</summary>
    [FieldOffset(0x20)]
    [Source("754E80 loads the key item entries here, 20 bytes each")]
    public nint KeyItemStorage;

    /// <summary>Number of key item entries in use.</summary>
    [FieldOffset(0x28)]
    [Source("754E80 loads it before the entries")]
    public int KeyItemCount;

    /// <summary>Ordinary item entries used by lookups; 20 bytes each, starting with the item handle.</summary>
    [FieldOffset(0x30)]
    [Source("1F5470: entry index minus KeyItemCapacity, 20 bytes each")]
    public nint ItemEntries;

    /// <summary>Key item entries used by lookups; 20 bytes each, starting with the item handle.</summary>
    [FieldOffset(0x40)]
    [Source("1F5470: entry index below KeyItemCapacity, 20 bytes each")]
    public nint KeyItemEntries;

    /// <summary>Index of the last entry in use.</summary>
    [FieldOffset(0x70)]
    [Source("1F5170 walks up to this plus 1; 1F61C0 saves it")]
    public int LastEntryIndex;

    /// <summary>Number the next picked up item gets, for sorting by the order of pick-up.</summary>
    [FieldOffset(0x74)]
    [Source("constructor 1F4EF0 starts it at 1; 1F62A0 and 1F6AA0 add an entry with this number (754180) and count it up; saved with the entries (1F6780, 1F61C0)")]
    public int NextAcquireNumber;

    /// <summary>True for the storage box, false for the items a player carries.</summary>
    [FieldOffset(0x78)]
    [Source("constructor argument of 1F4EF0; 1F6E70 skips the effects of carrying an item when it is set; same as in ER")]
    public bool IsStorageBox;

    /// <summary>True for the local player's own inventory.</summary>
    [FieldOffset(0x79)]
    [Source("1F4EF0 constructor argument; 1F6E70 updates the player's pouch and slot counts only when set")]
    public bool IsLocalPlayer;
}
