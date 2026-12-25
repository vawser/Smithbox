using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::EquipInventoryData. Inventory of parts and items. Each entry is 16 bytes: item handle, item ID, count and the number of the pick-up.</summary>
[GameClass("CS::EquipInventoryData", Vtable = 0x37469A8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct EquipInventoryData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of entries the inventory can hold, key items included.</summary>
    [FieldOffset(0x8)]
    [Source("476630 and 474860 compare entry indices with it")]
    public int TotalCapacity;

    /// <summary>Number of entries for ordinary items.</summary>
    [FieldOffset(0xC)]
    [Source("C2A580 saves and C2A4A0 loads that many ordinary entries")]
    public int ItemCapacity;

    /// <summary>Array of the ordinary entries.</summary>
    [FieldOffset(0x10)]
    [Source("C2A4A0 walks it with ItemCapacity")]
    public nint Items;

    /// <summary>Number of ordinary item entries in use.</summary>
    [FieldOffset(0x18)]
    [Source("C2A180 adds one for a new entry, C2A210 takes one off; saved by C2A580")]
    public int ItemCount;

    /// <summary>Number of entries for key items. They come first in the entry numbers.</summary>
    [FieldOffset(0x1C)]
    [Source("476630 and 474860 take entries with a lower index from the key item array")]
    public int KeyItemCapacity;

    /// <summary>Array of the key item entries (goods with goodsType 1).</summary>
    [FieldOffset(0x20)]
    [Source("C2A4A0 walks it with KeyItemCapacity; 474D80 puts goods with goodsType 1 there")]
    public nint KeyItems;

    /// <summary>Number of key item entries in use.</summary>
    [FieldOffset(0x28)]
    [Source("C2A0F0 adds one for a new entry, C2A210 takes one off; saved by C2A580")]
    public int KeyItemCount;

    /// <summary>Array of the ordinary entries as used by the lookups.</summary>
    [FieldOffset(0x30)]
    [Source("476630 and 474860 take an entry from it by its index minus KeyItemCapacity")]
    public nint ItemEntries;

    /// <summary>Address of the count that belongs to ItemEntries.</summary>
    [FieldOffset(0x38)]
    [Source("C2A2C0 stores the address of ItemCount, C2A180 counts through it")]
    public nint ItemCountAddress;

    /// <summary>Array of the key item entries as used by the lookups.</summary>
    [FieldOffset(0x40)]
    [Source("476630 and 474860 take an entry below KeyItemCapacity from it")]
    public nint KeyItemEntries;

    /// <summary>Address of the count that belongs to KeyItemEntries.</summary>
    [FieldOffset(0x48)]
    [Source("C2A2C0 stores the address of KeyItemCount, C2A0F0 counts through it")]
    public nint KeyItemCountAddress;

    /// <summary>Highest entry index in use.</summary>
    [FieldOffset(0x70)]
    [Source("474D80 raises it to the index of a new entry, 475150 lowers it by one when the last entry is removed; saved by 4752B0")]
    public int LastEntryIndex;

    /// <summary>Number the next picked up item gets, for sorting by the order of pick-up.</summary>
    [FieldOffset(0x74)]
    [Source("constructor 473550 starts it at 1; 474D80 gives it to a new entry and adds one; saved by 4752B0")]
    public int NextAcquireNumber;

    [FieldOffset(0x78)]
    [Source("constructor 473550, first member of the vector")]
    public nint DeferredItemsAllocator;

    /// <summary>First handle of the items kept back, 4 bytes each.</summary>
    [FieldOffset(0x80)]
    [Source("474D80 adds the handle of an item here through 477170 and does not add the item while IsAddDeferred is set")]
    public nint DeferredItemsBegin;

    /// <summary>End of the items kept back.</summary>
    [FieldOffset(0x88)]
    [Source("end of the vector filled by 477170")]
    public nint DeferredItemsEnd;

    [FieldOffset(0x90)]
    [Source("477170 compares it before it adds a handle")]
    public nint DeferredItemsCapacityEnd;

    /// <summary>True for the storage box.</summary>
    [FieldOffset(0x98)]
    [Source("constructor 473550 argument: 0 for the inventory (46A1D0), 1 for PlayerGameData.StorageBox (48BFD0)")]
    public bool IsStorageBox;

    /// <summary>New items are put on the list of items kept back.</summary>
    [FieldOffset(0x99)]
    [Source("474D80 tests it")]
    public bool IsAddDeferred;
}
