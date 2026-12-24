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

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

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

    /// <summary>Packed ID of the map Position is relative to.</summary>
    [FieldOffset(0x94)]
    [Source("578110 converts Position with it (631530)")]
    public int MapId;

    /// <summary>Position of the item, relative to the map.</summary>
    [FieldOffset(0x98)]
    [Source("578110 converts it (631530) for the action button region")]
    public Vector3 Position;

    [FieldOffset(0xB0)]
    public float Unk_B0;

    [FieldOffset(0xBC)]
    public float Unk_BC;

    /// <summary>Animation the player plays when picking the item up, -1 for the default.</summary>
    [FieldOffset(0xC0)]
    [Source("578110 reads it before it falls back to GameSystemCommonParam msbEventGeomTreasureInfo_itemGetAnimId")]
    public int PickupAnimId;

    /// <summary>Where the treasure lies: 0 corpse, 1 or 4 box, 2 or 3 shining spot.</summary>
    [FieldOffset(0xC8)]
    [Source("578110 picks the animation of GameSystemCommonParam by it")]
    public byte TreasureKind;

    [FieldOffset(0xCA)]
    public ushort Unk_CA;

    /// <summary>Item lot the item comes from.</summary>
    [FieldOffset(0xD8)]
    [Source("578B80 prints it with the text LotId")]
    public int ItemLotId;

    [FieldOffset(0xDC)]
    public byte Unk_DC;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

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
