using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MapItemManImpl points to at 0x40. It has no vtable, so the game doesn't tell its name. An item left by a defeated character.</summary>
[GameClass("NS_SPRJ::MapItemManImpl+40", Size = 0x5C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C0)]
public unsafe struct EnemyDropNode
{
    /// <summary>Next item in the list.</summary>
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list, 91E1B0")]
    public EnemyDropNode* Next;

    /// <summary>Previous item in the list.</summary>
    [FieldOffset(0x8)]
    [Source("91E1B0 links it; used when an item is taken out of the list")]
    public EnemyDropNode* Previous;

    /// <summary>Next item of the same character.</summary>
    [FieldOffset(0x10)]
    [Source("91E1B0 links items with the same OwnerHandle; 91F540 passes the pick-up effect on")]
    public EnemyDropNode* NextInGroup;

    /// <summary>Previous item of the same character, empty for the first one.</summary>
    [FieldOffset(0x18)]
    [Source("91E1B0 links items with the same OwnerHandle; 91F540 passes the pick-up effect on")]
    public EnemyDropNode* PreviousInGroup;

    /// <summary>Handle of this world item.</summary>
    [FieldOffset(0x20)]
    [Source("91E1B0 makes it from NextEnemyDropNumber; the lowest 4 bits are the kind of item")]
    public int ItemHandle;

    /// <summary>Event flag that is set once the item is taken.</summary>
    [FieldOffset(0x28)]
    [Source("918090 takes it from the item lot result; 921E40 sets this event flag on pick-up")]
    public int PickupFlagId;

    /// <summary>Handle of the character that left the item.</summary>
    [FieldOffset(0x2C)]
    [Source("919790 looks for the item of a character with it; 918090 stores the character's handle")]
    public int OwnerHandle;

    /// <summary>Place of the item.</summary>
    [FieldOffset(0x30)]
    [Source("918090 stores it; 920670 builds the reach check from it")]
    public Vector3 Position;

    /// <summary>Direction the item faces, in radians.</summary>
    [FieldOffset(0x3C)]
    [Source("920670 turns the item with it")]
    public float RotationY;

    /// <summary>Extra reach of the pick-up prompt.</summary>
    [FieldOffset(0x44)]
    [Source("918090 stores its argument; 920670 passes it to the pick-up region")]
    public float ExtraPickupRadius;

    /// <summary>Bits 0 to 3 are the rarity. Bits 4 and 5: 0 = the character itself glows, 1 = an effect shows, 2 or 3 = drawn in by the player. Bit 6: can be picked up by hand.</summary>
    [FieldOffset(0x48)]
    [Source("918090 stores the rarity; 91B0B0 and 91E1B0 test bits 4 and 5, 91C380 bit 6")]
    public uint Flags;

    /// <summary>Number of different items in this pick-up, fewer than 6.</summary>
    [FieldOffset(0x54)]
    [Source("918090 stores the count of the item lot result; 91FCF0 checks it against 6")]
    public int ItemCount;

    /// <summary>The items, 4 numbers each: item ID, amount, one unused, and the kind of source (2 for a character).</summary>
    [FieldOffset(0x58)]
    [Source("918090 fills the entries, 91FCF0 walks them in steps of 16 bytes; item ID and amount come first")]
    public fixed int Items[24];

    /// <summary>ItemLotParam ID the items came from.</summary>
    [FieldOffset(0xD4)]
    [Source("debug list 91BB10 \"LotID\"")]
    public int ItemLotId;

    /// <summary>True while the item shows a pick-up effect of its own.</summary>
    [FieldOffset(0x16C)]
    [Source("91B0B0 sets it when it makes the pick-up effect, only if bits 4 and 5 of Flags aren't both 0")]
    public bool HasEffect;

    /// <summary>Not named yet. Seen: set to the result of 914D70; points to an object: reads its +20 (UInt64); tested for 0.</summary>
    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;
}
