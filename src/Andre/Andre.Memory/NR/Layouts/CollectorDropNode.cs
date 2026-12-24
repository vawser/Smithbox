using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::MapItemManImpl points to at 0x78. It has no vtable, so the game doesn't tell its name. An item of the collector list.</summary>
[GameClass("CS::MapItemManImpl+78", Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CollectorDropNode
{
    /// <summary>Next older item in the list.</summary>
    [FieldOffset(0x0)]
    [Source("573D80 and 577960 follow it")]
    public CollectorDropNode* Next;

    /// <summary>Next newer item in the list.</summary>
    [FieldOffset(0x8)]
    [Source("580F70 takes an item out with it")]
    public CollectorDropNode* Previous;

    /// <summary>Item with its category in the top digit.</summary>
    [FieldOffset(0x28)]
    [Source("57D0A0 reads it; 575490 logs it")]
    public int ItemId;

    /// <summary>How many of the item.</summary>
    [FieldOffset(0x70)]
    [Source("575490 logs it next to ItemId")]
    public ushort ItemCount;

    /// <summary>Handle of this world item: its kind and number.</summary>
    [FieldOffset(0x78)]
    [Source("5803C0 numbers it from LastCollectorDropNumber; 577960")]
    public int ItemHandle;

    /// <summary>Handle of the character the item belongs to.</summary>
    [FieldOffset(0x80)]
    [Source("577960 compares it")]
    public long OwnerHandle;

    /// <summary>Packed ID of the map Position is relative to.</summary>
    [FieldOffset(0x94)]
    [Source("57D0A0 hands it on with Position")]
    public int MapId;

    /// <summary>Position of the item, relative to the map.</summary>
    [FieldOffset(0x98)]
    [Source("57D0A0")]
    public Vector3 Position;

    [FieldOffset(0xCA)]
    public ushort Unk_CA;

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
