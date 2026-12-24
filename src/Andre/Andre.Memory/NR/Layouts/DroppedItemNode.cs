using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::MapItemManImpl points to at 0x38. It has no vtable, so the game doesn't tell its name. An item dropped by a player.</summary>
[GameClass("CS::MapItemManImpl+38", Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct DroppedItemNode
{
    /// <summary>Next older item in the list.</summary>
    [FieldOffset(0x0)]
    [Source("573D80 and 5750B0 follow it")]
    public DroppedItemNode* Next;

    /// <summary>Next newer item in the list.</summary>
    [FieldOffset(0x8)]
    [Source("5808A0 sets it on the old head; 580F70 takes an item out with it")]
    public DroppedItemNode* Previous;

    /// <summary>Item with its category in the top digit.</summary>
    [FieldOffset(0x28)]
    [Source("575490 logs it with the text CSPlaylog_PickUpItem; 571C50 checks the item kind in it")]
    public int ItemId;

    /// <summary>How many of the item.</summary>
    [FieldOffset(0x70)]
    [Source("575490 logs it next to ItemId")]
    public ushort ItemCount;

    /// <summary>Handle of this world item: its kind and number.</summary>
    [FieldOffset(0x78)]
    [Source("5808A0 numbers it from LastDroppedItemNumber; 582680 finds an item by it")]
    public int ItemHandle;

    /// <summary>Packed ID of the map Position is relative to.</summary>
    [FieldOffset(0x94)]
    [Source("5750B0 and 5729C0 convert Position with it (631530)")]
    public int MapId;

    /// <summary>Position of the item, relative to the map.</summary>
    [FieldOffset(0x98)]
    [Source("5750B0 writes it, 5729C0 converts it (631530)")]
    public Vector3 Position;

    [FieldOffset(0xCA)]
    public ushort Unk_CA;

    /// <summary>Server ID of the player who dropped the item.</summary>
    [FieldOffset(0xD0)]
    [Source("5808A0 compares it with the local player's server ID (AFE130)")]
    public int OwnerPlayerId;

    /// <summary>Item lot the item comes from.</summary>
    [FieldOffset(0xD8)]
    [Source("578B80 prints it with the text LotId")]
    public int ItemLotId;

    [FieldOffset(0xDC)]
    public byte Unk_DC;

    [FieldOffset(0xF8)]
    public byte Unk_F8;

    /// <summary>True while the item cannot be picked up yet.</summary>
    [FieldOffset(0xF9)]
    [Source("5803C0 and 5808A0 set it with PickupDelay when flag 800h of CA is on; 572D10 refuses the pick-up while it is 1")]
    public bool IsPickupDelayed;

    /// <summary>Time until the item can be picked up, in seconds.</summary>
    [FieldOffset(0xFC)]
    [Source("5803C0 and 5808A0 set 0.75")]
    public float PickupDelay;
}
