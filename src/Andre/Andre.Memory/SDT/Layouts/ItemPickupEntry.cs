using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ItemGetMenuManImpl points to at 0x8. It has no vtable, so the game doesn't tell its name. Item the player picked up, waiting to be shown on the HUD</summary>
[GameClass("NS_SPRJ::ItemGetMenuManImpl+8", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ItemPickupEntry
{
    /// <summary>Next entry; null in the last one</summary>
    [FieldOffset(0x0)]
    [Source("8B93D0 links it to the entry that was first before")]
    public ItemPickupEntry* Next;

    /// <summary>What the entry is about; 0 is an item</summary>
    [FieldOffset(0x8)]
    [Source("0 for an item (8B93D0), 1 for the other kind of message (8B94A0); E34AB0 shows only kind 0")]
    public int Kind;

    /// <summary>How the item is shown, 0 to 4, from the item's param row</summary>
    [FieldOffset(0xC)]
    [Source("84D270 reads itemUIDisplayType of the item's param row (8B93D0)")]
    public int ItemDisplayType;

    /// <summary>Kind of item, in the high four bits</summary>
    [FieldOffset(0x10)]
    [Source("category handed to 84D270 (8B93D0), such as 10000000h for armour and 40000000h for goods")]
    public int ItemCategory;

    /// <summary>Param row id of the item</summary>
    [FieldOffset(0x14)]
    [Source("id handed to 84D270 with the category (8B93D0)")]
    public int ItemId;

    /// <summary>How many were picked up</summary>
    [FieldOffset(0x18)]
    [Source("fourth argument of 8B93D0; E34AB0 hands it to the item panel")]
    public int Count;
}
