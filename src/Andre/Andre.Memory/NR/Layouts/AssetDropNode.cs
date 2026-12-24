using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::MapItemManImpl points to at 0x68. It has no vtable, so the game doesn't tell its name. An item given by an asset.</summary>
[GameClass("CS::MapItemManImpl+68", Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct AssetDropNode
{
    /// <summary>Next older item in the list.</summary>
    [FieldOffset(0x0)]
    [Source("57D0A0 follows it")]
    public AssetDropNode* Next;

    /// <summary>Next newer item in the list.</summary>
    [FieldOffset(0x8)]
    [Source("580F70 takes an item out with it")]
    public AssetDropNode* Previous;

    /// <summary>Item with its category in the top digit.</summary>
    [FieldOffset(0x28)]
    [Source("same item block as the other lists, 575490")]
    public int ItemId;

    /// <summary>How many of the item.</summary>
    [FieldOffset(0x70)]
    [Source("575490 logs it next to ItemId")]
    public ushort ItemCount;

    /// <summary>Handle of this world item: its kind and number.</summary>
    [FieldOffset(0x78)]
    [Source("5803C0 numbers it from LastAssetDropNumber")]
    public int ItemHandle;

    /// <summary>Handle of the asset that gave the item.</summary>
    [FieldOffset(0x80)]
    [Source("57D0A0 compares it with the asset's handle")]
    public long OwnerHandle;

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
