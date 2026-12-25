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

    /// <summary>Next item lying at the same place.</summary>
    [FieldOffset(0x10)]
    [Source("57CF30 walks the group; 580F70 takes the item out of it")]
    public DroppedItemNode* NextInGroup;

    /// <summary>Previous item lying at the same place, empty for the first one.</summary>
    [FieldOffset(0x18)]
    [Source("572D10 only allows picking up an item without a previous one; 580F70 takes the item out")]
    public DroppedItemNode* PreviousInGroup;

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

    /// <summary>Event flag switched on when the item is picked up.</summary>
    [FieldOffset(0x90)]
    [Source("576F00 fills it with the item lot's event flag, changed for the player by 5E17F0")]
    public int PickupFlagId;

    /// <summary>Packed ID of the map Position is relative to.</summary>
    [FieldOffset(0x94)]
    [Source("5750B0 and 5729C0 convert Position with it (631530)")]
    public int MapId;

    /// <summary>Position of the item, relative to the map.</summary>
    [FieldOffset(0x98)]
    [Source("5750B0 writes it, 5729C0 converts it (631530)")]
    public Vector3 Position;

    /// <summary>Turn of the item around the vertical axis, in radians.</summary>
    [FieldOffset(0xB0)]
    [Source("577DF0 and 578110 turn the action button region by it")]
    public float RotationY;

    /// <summary>Dummy polygon the pick-up effect is attached to.</summary>
    [FieldOffset(0xB4)]
    [Source("starts at 90; 576F00 looks up this dummy polygon for the position")]
    public int EffectDummyPolyId;

    /// <summary>Added to the radius in which the item can be picked up.</summary>
    [FieldOffset(0xBC)]
    [Source("577DF0 and 578110 pass it to the action button region with the item, like the other game does")]
    public float ExtraPickupRadius;

    /// <summary>Bits: 0-3 rarity, 4 other effect colour, 6 shown, 7-8 number of the only player who can see it (0 for all), 11 pick-up is delayed.</summary>
    [FieldOffset(0xCA)]
    [Source("bits 0-3 rarity from the item lot, 4 other effect colour (572220), 6 shown (57CDD0), 7-8 number of the only player who sees it (572C10), 11 pick-up delayed")]
    public ushort Flags;

    /// <summary>Server ID of the player who dropped the item.</summary>
    [FieldOffset(0xD0)]
    [Source("5808A0 compares it with the local player's server ID (AFE130)")]
    public int OwnerPlayerId;

    /// <summary>Item lot the item comes from.</summary>
    [FieldOffset(0xD8)]
    [Source("578B80 prints it with the text LotId")]
    public int ItemLotId;

    /// <summary>Which ItemLotParam table ItemLotId belongs to.</summary>
    [FieldOffset(0xDC)]
    [Source("578B80 looks ItemLotId up in ItemLotParam_enemy or ItemLotParam_map by it (E8F910)")]
    public byte ItemLotTable;

    /// <summary>Pick-up effect of the item.</summary>
    [FieldOffset(0xF0)]
    [Source("570DD0 stops the effect (C93240) and releases the object; 582E20 moves it with the item")]
    public nint EffectObject;

    /// <summary>True while the pick-up effect still has to be created.</summary>
    [FieldOffset(0xF8)]
    [Source("572220 sets it when the effect can't be created yet, 578B80 then tries again every frame")]
    public bool IsEffectPending;

    /// <summary>True while the item cannot be picked up yet.</summary>
    [FieldOffset(0xF9)]
    [Source("5803C0 and 5808A0 set it with PickupDelay when flag 800h of CA is on; 572D10 refuses the pick-up while it is 1")]
    public bool IsPickupDelayed;

    /// <summary>Time until the item can be picked up, in seconds.</summary>
    [FieldOffset(0xFC)]
    [Source("5803C0 and 5808A0 set 0.75")]
    public float PickupDelay;
}
