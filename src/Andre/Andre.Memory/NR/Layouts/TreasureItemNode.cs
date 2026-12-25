using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::MapItemManImpl points to at 0x48. It has no vtable, so the game doesn't tell its name. An item placed by an MSB Treasure event.</summary>
[GameClass("CS::MapItemManImpl+48", Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct TreasureItemNode
{
    /// <summary>Next older item in the list.</summary>
    [FieldOffset(0x0)]
    [Source("578110 and 577960 follow it")]
    public TreasureItemNode* Next;

    /// <summary>Next newer item in the list.</summary>
    [FieldOffset(0x8)]
    [Source("580F70 takes an item out with it")]
    public TreasureItemNode* Previous;

    /// <summary>Next item lying at the same place.</summary>
    [FieldOffset(0x10)]
    [Source("57CF30 walks the group; 580F70 takes the item out of it")]
    public TreasureItemNode* NextInGroup;

    /// <summary>Previous item lying at the same place, empty for the first one.</summary>
    [FieldOffset(0x18)]
    [Source("572D10 only allows picking up an item without a previous one; 580F70 takes the item out")]
    public TreasureItemNode* PreviousInGroup;

    /// <summary>Item with its category in the top digit.</summary>
    [FieldOffset(0x28)]
    [Source("571C50 checks the item kind in it; 575490 logs it")]
    public int ItemId;

    /// <summary>How many of the item.</summary>
    [FieldOffset(0x70)]
    [Source("575490 logs it next to ItemId")]
    public ushort ItemCount;

    /// <summary>Handle of this world item: its kind and number.</summary>
    [FieldOffset(0x78)]
    [Source("5803C0 numbers it from LastTreasureItemNumber; 578110 hands it to the pick-up list")]
    public int ItemHandle;

    /// <summary>Handle of the character or asset that holds the treasure.</summary>
    [FieldOffset(0x80)]
    [Source("577960 compares it")]
    public long OwnerHandle;

    /// <summary>Event flag switched on when the item is picked up.</summary>
    [FieldOffset(0x90)]
    [Source("576F00 fills it with the item lot's event flag, changed for the player by 5E17F0")]
    public int PickupFlagId;

    /// <summary>Packed ID of the map Position is relative to.</summary>
    [FieldOffset(0x94)]
    [Source("578110 converts Position with it (631530)")]
    public int MapId;

    /// <summary>Position of the item, relative to the map.</summary>
    [FieldOffset(0x98)]
    [Source("578110 converts it (631530) for the action button region")]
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

    /// <summary>Animation the player plays when picking the item up, -1 for the default.</summary>
    [FieldOffset(0xC0)]
    [Source("578110 reads it before it falls back to GameSystemCommonParam msbEventGeomTreasureInfo_itemGetAnimId")]
    public int PickupAnimId;

    /// <summary>Where the treasure lies: 0 corpse, 1 or 4 box, 2 or 3 shining spot.</summary>
    [FieldOffset(0xC8)]
    [Source("578110 picks the animation of GameSystemCommonParam by it")]
    public byte TreasureKind;

    /// <summary>Bits: 0-3 rarity, 4 other effect colour, 6 shown, 7-8 number of the only player who can see it (0 for all), 11 pick-up is delayed.</summary>
    [FieldOffset(0xCA)]
    [Source("bits 0-3 rarity from the item lot, 4 other effect colour (572220), 6 shown (57CDD0), 7-8 number of the only player who sees it (572C10), 11 pick-up delayed")]
    public ushort Flags;

    /// <summary>Item lot the item comes from.</summary>
    [FieldOffset(0xD8)]
    [Source("578B80 prints it with the text LotId")]
    public int ItemLotId;

    /// <summary>Which ItemLotParam table ItemLotId belongs to.</summary>
    [FieldOffset(0xDC)]
    [Source("578B80 looks ItemLotId up in ItemLotParam_enemy or ItemLotParam_map by it (E8F910)")]
    public byte ItemLotTable;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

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
