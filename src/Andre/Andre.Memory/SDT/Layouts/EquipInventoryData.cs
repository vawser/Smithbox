using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EquipInventoryData. A list of items: what a player carries, or the storage box. Key items have an array of their own.</summary>
[GameClass("NS_SPRJ::EquipInventoryData", Vtable = 0x29C65E8, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct EquipInventoryData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of entries for all items together: 2048 for the storage box and the local player, 48 for other players.</summary>
    [FieldOffset(0x10)]
    [Source("C3D240 stores the size it is given: 2048 from 7BFE80 (storage box) and 799670 (local player), 48 for other players")]
    public int TotalCapacity;

    /// <summary>Number of entries in the array of normal items.</summary>
    [FieldOffset(0x14)]
    [Source("C3D240 stores the total minus the key item capacity")]
    public int ItemCapacity;

    /// <summary>Array of normal items; an entry is item handle, item ID, amount and sort key.</summary>
    [FieldOffset(0x18)]
    [Source("C3D240 allocates it, 16 bytes per entry")]
    public nint ItemStorage;

    /// <summary>Number of normal items held.</summary>
    [FieldOffset(0x20)]
    [Source("raised when an entry is filled, lowered when it is emptied")]
    public int ItemCount;

    /// <summary>Number of entries in the key item array: 256, or 4 for other players.</summary>
    [FieldOffset(0x24)]
    [Source("constructor argument of C3D240: 256, or 4 for other players; entry indices below it go to the key item array")]
    public int KeyItemCapacity;

    /// <summary>Array of key items, goods of EquipParamGoods.goodsType 1.</summary>
    [FieldOffset(0x28)]
    [Source("C3D240 allocates it, 16 bytes per entry")]
    public nint KeyItemStorage;

    /// <summary>Number of key items held.</summary>
    [FieldOffset(0x30)]
    [Source("count that belongs to KeyItemStorage")]
    public int KeyItemCount;

    /// <summary>Second key item array, a leftover from multiplayer.</summary>
    [FieldOffset(0x38)]
    [Source("C3DEB0 makes it the array in use in place of KeyItemStorage; only A6F060 asks for that, in a multiplayer session")]
    public nint MultiplayKeyItemStorage;

    /// <summary>Number of entries in the second key item array, a leftover from multiplayer.</summary>
    [FieldOffset(0x40)]
    [Source("count that belongs to MultiplayKeyItemStorage")]
    public int MultiplayKeyItemCount;

    /// <summary>Array of normal items in use.</summary>
    [FieldOffset(0x48)]
    [Source("set to ItemStorage")]
    public nint ItemEntries;

    /// <summary>Address of the count that belongs to ItemEntries.</summary>
    [FieldOffset(0x50)]
    [Source("set to the address of ItemCount")]
    public nint ItemCountPointer;

    /// <summary>Key item array in use.</summary>
    [FieldOffset(0x58)]
    [Source("C3DEB0 switches it between the two key item arrays")]
    public nint KeyItemEntries;

    /// <summary>Address of the count that belongs to KeyItemEntries.</summary>
    [FieldOffset(0x60)]
    [Source("C3DEB0 switches it together with KeyItemEntries")]
    public nint KeyItemCountPointer;

    /// <summary>First node for each hash value, to find an entry by item ID.</summary>
    [FieldOffset(0x68)]
    [Source("C3D240 allocates 2017 shorts")]
    public nint LookupHeads;

    /// <summary>Number of nodes in LookupNodes.</summary>
    [FieldOffset(0x70)]
    [Source("C3D240 stores the total capacity plus 1")]
    public int LookupNodeCount;

    /// <summary>Nodes of the lookup by item ID.</summary>
    [FieldOffset(0x78)]
    [Source("C3D240 allocates it, 8 bytes per node")]
    public nint LookupNodes;

    /// <summary>Index of the first node not in use.</summary>
    [FieldOffset(0x80)]
    [Source("taken when an entry is added to the lookup")]
    public short FirstFreeLookupNode;

    /// <summary>Index of the last entry in use.</summary>
    [FieldOffset(0x88)]
    [Source("debug text \"Tail Data Idx\"; walks over the inventory run up to it")]
    public int LastEntryIndex;

    /// <summary>True for the storage box, false for what the player carries.</summary>
    [FieldOffset(0x8C)]
    [Source("constructor argument; set by 7BFE80 for the storage of PlayerGameData, off in 799670; tested by 7A82D0")]
    public bool IsStorageBox;

    /// <summary>How many items the player has that unlock each kind of action.</summary>
    [FieldOffset(0x90)]
    [Source("7A9A80 adds the amount to every kind that is switched on in the ActionUnlockParam row of the goods or weapon (actionUnlockParamId); 7A7FE0 tests them")]
    public fixed int ActionUnlockCounts[30];

    /// <summary>Kinds of action the debug menu unlocks.</summary>
    [FieldOffset(0x118)]
    [Source("7A7FE0 counts a set bit as unlocked; debug menu 7A9E30 switches the bits")]
    public uint DebugActionUnlockFlags;
}
