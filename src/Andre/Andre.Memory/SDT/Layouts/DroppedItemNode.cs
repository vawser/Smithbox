using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MapItemManImpl points to at 0x20. It has no vtable, so the game doesn't tell its name. An item dropped by the player or by a drop event.</summary>
[GameClass("NS_SPRJ::MapItemManImpl+20", Size = 0x5C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C0)]
public unsafe struct DroppedItemNode
{
    /// <summary>Next item in the list.</summary>
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list, 91E3A0")]
    public DroppedItemNode* Next;

    /// <summary>Previous item in the list.</summary>
    [FieldOffset(0x8)]
    [Source("91E3A0 links it; used when an item is taken out of the list")]
    public DroppedItemNode* Previous;

    /// <summary>Not named yet. Seen: passed as rdx to 91B0B0; copied to another object; tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; copied to another object; tested for 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Handle of this world item.</summary>
    [FieldOffset(0x20)]
    [Source("91E3A0 makes it from NextDroppedItemNumber; the lowest 4 bits are the kind of item")]
    public int ItemHandle;

    /// <summary>Event flag that is on while an item of a drop event lies there.</summary>
    [FieldOffset(0x24)]
    [Source("919A30 stores it and sets bit 19 of Flags; 9209A0 turns on the flag from 11810601 to 11810621 that equals it")]
    public int DropEventFlagId;

    /// <summary>Event flag that is set once the item is taken.</summary>
    [FieldOffset(0x28)]
    [Source("917BC0 takes it from the item lot result; 917300 tests this event flag when it is above 0; 921E40 sets it")]
    public int PickupFlagId;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    /// <summary>Place of the item.</summary>
    [FieldOffset(0x30)]
    [Source("917BC0 copies the place it is given")]
    public Vector3 Position;

    /// <summary>Direction the item faces, in radians.</summary>
    [FieldOffset(0x3C)]
    [Source("917EB0 turns the item with it")]
    public float RotationY;

    /// <summary>Bits 0 to 3 are the rarity. Bit 6: can be picked up by hand. Bit 7: shared with the other players of a session. Bit 8: dropped on purpose. Bit 19: made by a drop event. Bit 20: the drop isn't reported to the event scripts.</summary>
    [FieldOffset(0x48)]
    [Source("917BC0 stores the rarity and sets bits 4, 6, 19 and 20; 9173E0 sets bit 7 from disableMultiDropShare; 91D450 tests bit 19, 91C380 bit 6, 91D290 bit 20")]
    public uint Flags;

    /// <summary>Number of different items in this pick-up, fewer than 6.</summary>
    [FieldOffset(0x54)]
    [Source("917BC0 stores the count of the item lot result")]
    public int ItemCount;

    /// <summary>The items, 4 numbers each: item ID, amount, one unused, and the kind of source (1 for dropped).</summary>
    [FieldOffset(0x58)]
    [Source("917BC0 fills the entries of 16 bytes: item ID, amount, -1 and 1")]
    public fixed int Items[24];

    /// <summary>True while the item shows its pick-up effect.</summary>
    [FieldOffset(0x16C)]
    [Source("91B0B0 sets it when it makes the pick-up effect, 91C0F0 removes the effect while it is set")]
    public bool HasEffect;

    /// <summary>Not named yet. Seen: set to the result of 914D70; points to an object: reads its +20 (UInt64); tested for 0.</summary>
    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;
}
