using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MapItemManImpl points to at 0x30. It has no vtable, so the game doesn't tell its name. An item placed by an MSB Treasure event.</summary>
[GameClass("NS_SPRJ::MapItemManImpl+30", Size = 0x5C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C0)]
public unsafe struct TreasureItemNode
{
    /// <summary>Next item in the list.</summary>
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list, 91E950")]
    public TreasureItemNode* Next;

    /// <summary>Previous item in the list.</summary>
    [FieldOffset(0x8)]
    [Source("91E950 links it; used when an item is taken out of the list")]
    public TreasureItemNode* Previous;

    /// <summary>Next item of the same object.</summary>
    [FieldOffset(0x10)]
    [Source("91E950 links items with the same OwnerHandle; 91F9A0 passes the pick-up effect on")]
    public TreasureItemNode* NextInGroup;

    /// <summary>Previous item of the same object, empty for the first one.</summary>
    [FieldOffset(0x18)]
    [Source("91E950 links items with the same OwnerHandle; 91F9A0 passes the pick-up effect on")]
    public TreasureItemNode* PreviousInGroup;

    /// <summary>Handle of this world item.</summary>
    [FieldOffset(0x20)]
    [Source("91E950 makes it from NextTreasureItemNumber; the lowest 4 bits are the kind of item")]
    public int ItemHandle;

    /// <summary>Event flag that is set once the item is taken.</summary>
    [FieldOffset(0x28)]
    [Source("9190D0 takes it from the item lot result; 921E40 sets this event flag on pick-up")]
    public int PickupFlagId;

    /// <summary>Handle of the object the item belongs to.</summary>
    [FieldOffset(0x2C)]
    [Source("9190D0 takes the handle of the object from WorldObjMan 899310; 91B0B0 finds the object with it")]
    public int OwnerHandle;

    /// <summary>Place of the item.</summary>
    [FieldOffset(0x30)]
    [Source("9190D0 fills it before it makes a treasure, 920670 builds the reach check from it")]
    public Vector3 Position;

    /// <summary>Direction the item faces, in radians.</summary>
    [FieldOffset(0x3C)]
    [Source("9190D0 stores the angle it works out from the direction of the map point; 920670 turns the item with it")]
    public float RotationY;

    /// <summary>Extra reach of the pick-up prompt, always 0 for a treasure.</summary>
    [FieldOffset(0x44)]
    [Source("9190D0 stores 0; 920670 passes it to the pick-up region with the ActionButtonParam row")]
    public float ExtraPickupRadius;

    /// <summary>Bits 0 to 3 are the rarity. Bit 6: can be picked up by hand. Bit 18: lies in a chest.</summary>
    [FieldOffset(0x48)]
    [Source("9190D0 stores the rarity and the chest bit; 91A240 tests bit 18, 91C380 bit 6")]
    public uint Flags;

    /// <summary>ActionButtonParam ID of the pick-up prompt, -1 for the usual one.</summary>
    [FieldOffset(0x4C)]
    [Source("9190D0 copies it from the Treasure event; 91A240 uses 4200, or 4300 in a chest, when it is -1")]
    public int ActionButtonId;

    /// <summary>Animation the player plays to pick the item up.</summary>
    [FieldOffset(0x50)]
    [Source("9190D0 copies it from the Treasure event, 91A240 hands it on")]
    public int PickupAnimId;

    /// <summary>Number of different items in this pick-up, fewer than 6.</summary>
    [FieldOffset(0x54)]
    [Source("9190D0 stores the count of the item lot result; 91FCF0 checks it against 6")]
    public int ItemCount;

    /// <summary>The items, 4 numbers each: item ID, amount, one unused, and the kind of source (3 for treasure).</summary>
    [FieldOffset(0x58)]
    [Source("9190D0 fills the entries, 91FCF0 walks them in steps of 16 bytes; item ID and amount come first")]
    public fixed int Items[24];

    /// <summary>ItemLotParam ID the items came from.</summary>
    [FieldOffset(0xD4)]
    [Source("debug list 91BB10 \"LotID\"")]
    public int ItemLotId;

    /// <summary>Always false: the object that holds the treasure shows the effect.</summary>
    [FieldOffset(0x16C)]
    [Source("91E950 clears it; 91B0B0 leaves it off for a treasure")]
    public bool HasEffect;

    /// <summary>Not named yet. Seen: set to the result of 914D70; points to an object: reads its +20 (UInt64); tested for 0.</summary>
    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;
}
