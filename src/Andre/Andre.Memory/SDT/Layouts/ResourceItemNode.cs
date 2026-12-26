using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MapItemManImpl points to at 0x50. It has no vtable, so the game doesn't tell its name. A resource item, a small pick-up from an object or an enemy that flies to the player.</summary>
[GameClass("NS_SPRJ::MapItemManImpl+50", Size = 0x5C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C0)]
public unsafe struct ResourceItemNode
{
    /// <summary>Next item in the list.</summary>
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list, 91E740")]
    public ResourceItemNode* Next;

    /// <summary>Previous item in the list.</summary>
    [FieldOffset(0x8)]
    [Source("91E740 links it; used when an item is taken out of the list")]
    public ResourceItemNode* Previous;

    /// <summary>Handle of this world item.</summary>
    [FieldOffset(0x20)]
    [Source("91E740 makes it from NextResourceItemNumber; the lowest 4 bits are the kind of item")]
    public int ItemHandle;

    /// <summary>Event flag of the item lot entry that is set once the item is taken.</summary>
    [FieldOffset(0x28)]
    [Source("918D40 takes it from the lottery result")]
    public int PickupFlagId;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    /// <summary>Place of the item.</summary>
    [FieldOffset(0x30)]
    [Source("923190 moves it towards the player")]
    public Vector3 Position;

    /// <summary>Bit 9: flying to the player. Bit 10: nearest item in reach.</summary>
    [FieldOffset(0x48)]
    [Source("923190 sets bit 9 when the item starts to fly and bit 10 for the nearest one; 918D40 can set bit 9 at once")]
    public uint Flags;

    /// <summary>Number of different items in this pick-up, always 1.</summary>
    [FieldOffset(0x54)]
    [Source("918D40 stores 1")]
    public int ItemCount;

    /// <summary>The items, 4 numbers each: item ID, amount, one unused, and the kind of source (4 for resource items). Only the first entry is used.</summary>
    [FieldOffset(0x58)]
    [Source("918D40 fills the first entry from ResourceItemParam.ItemID")]
    public fixed int Items[24];

    /// <summary>Time since the item started flying to the player, in seconds.</summary>
    [FieldOffset(0xC4)]
    [Source("923190 counts it up while the item flies")]
    public float FlyingTime;

    /// <summary>Speed of the item on its way to the player.</summary>
    [FieldOffset(0xCC)]
    [Source("918D40 starts it at random between ResourceItemParam GetVelocityMin and GetVelocityMax; 923190 moves the item with it")]
    public float FlyingSpeed;

    [FieldOffset(0xD0)]
    public uint Unk_D0;

    /// <summary>ResourceItemLotParam ID the item came from.</summary>
    [FieldOffset(0xD4)]
    [Source("918D40 stores the lot it drew from")]
    public int ResourceItemLotId;

    /// <summary>True when the item can be seen and picked up.</summary>
    [FieldOffset(0x100)]
    [Source("923C90 changes it when the action unlocks of the player change")]
    public bool IsAvailable;

    /// <summary>Number of the kind of action unlock the player needs for the item, 255 for none.</summary>
    [FieldOffset(0x101)]
    [Source("91E740 stores ResourceItemParam.ActionUnlockType; 923C90 tests the bit with this number in ActionUnlockFlags")]
    public byte ActionUnlockType;

    /// <summary>True while the item shows its pick-up effect.</summary>
    [FieldOffset(0x16C)]
    [Source("91B0B0 sets it when it makes the pick-up effect, 91C0F0 removes the effect while it is set")]
    public bool HasEffect;

    /// <summary>Not named yet. Seen: set to the result of 914D70; points to an object: reads its +20 (UInt64); tested for 0.</summary>
    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;
}
