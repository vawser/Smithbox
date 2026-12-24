using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::MapItemManImpl points to at 0x30. It has no vtable, so the game doesn't tell its name. An item placed by an MSB Treasure event.</summary>
[GameClass("CS::MapItemManImpl+30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x558)]
public unsafe struct TreasureItemNode
{
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list")]
    public TreasureItemNode* Next;

    [FieldOffset(0x8)]
    [Source("used when an item is taken out of the list")]
    public TreasureItemNode* Previous;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Handle of this world item.</summary>
    [FieldOffset(0x20)]
    [Source("given from NextTreasureItemNumber; compared on lookup")]
    public int ItemHandle;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x48)]
    public float Unk_48;

    [FieldOffset(0x4C)]
    public float Unk_4C;

    /// <summary>The Treasure event's InChest value: 0 corpse, 1 chest, 2 shining item.</summary>
    [FieldOffset(0x53)]
    [Source("copied from the MSB Treasure event's InChest; picks the corpse, box or shine value of GameSystemCommonParam msbEventGeomTreasureInfo")]
    public byte InChest;

    /// <summary>ActionButtonParam ID of the pick-up prompt, -1 for the GameSystemCommonParam default.</summary>
    [FieldOffset(0x54)]
    [Source("copied from the MSB Treasure event's ActionButtonID")]
    public int ActionButtonId;

    /// <summary>Animation the player plays when picking the item up, -1 for the GameSystemCommonParam default.</summary>
    [FieldOffset(0x58)]
    [Source("copied from the MSB Treasure event's PickupAnimID")]
    public int PickupAnimId;

    [FieldOffset(0x550)]
    public ulong Unk_550;
}
