using System.Numerics;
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

    /// <summary>Next item lying at the same place.</summary>
    [FieldOffset(0x10)]
    [Source("563F10 gives the pick-up effect to this item when the first one of the group is taken; 55E7A0 walks the group")]
    public TreasureItemNode* NextInGroup;

    /// <summary>Previous item lying at the same place, empty for the first one.</summary>
    [FieldOffset(0x18)]
    [Source("563F10 takes the item out of the group; only an item without a previous one has a pick-up effect")]
    public TreasureItemNode* PreviousInGroup;

    /// <summary>Handle of this world item.</summary>
    [FieldOffset(0x20)]
    [Source("given from NextTreasureItemNumber; compared on lookup")]
    public int ItemHandle;

    /// <summary>Event flag switched on when the item is picked up.</summary>
    [FieldOffset(0x28)]
    [Source("copied from the item lot result by 55C5B0, 55D290 and 55DFB0; 562080 switches this event flag on when the item is taken")]
    public int PickupFlagId;

    /// <summary>Not named yet. Seen: address passed as rdx to 5E6030.</summary>
    [FieldOffset(0x30)]
    public uint Unk_30;

    /// <summary>Packed ID of the map Position is relative to.</summary>
    [FieldOffset(0x38)]
    [Source("61F420 converts Position with it")]
    public int MapId;

    /// <summary>Position of the item, relative to the map.</summary>
    [FieldOffset(0x3C)]
    [Source("61F420 turns it into a world position for the effect and the action button")]
    public Vector3 Position;

    /// <summary>Turn of the item around the vertical axis, in radians.</summary>
    [FieldOffset(0x48)]
    [Source("55F2E0 builds a rotation around the vertical axis with it (1B9AC0)")]
    public float RotationY;

    /// <summary>Added to the radius in which the item can be picked up.</summary>
    [FieldOffset(0x4C)]
    [Source("55F2E0 passes it on to A67F80, which adds it to ActionButtonParam.radius")]
    public float ExtraPickupRadius;

    /// <summary>Bits: 0-3 rarity, 4-5 kind of effect, 6 shown, 7 shared with the session, 14 has an event flag.</summary>
    [FieldOffset(0x50)]
    [Source("bits 0-3 rarity from the item lot, 4-5 kind of effect, 6 shown (55E7A0), 7 shared with the session (55E7A0, 562BE0), 14 has an event flag (55E8D0)")]
    public ushort Flags;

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

    /// <summary>Dummy polygon the pick-up effect is attached to.</summary>
    [FieldOffset(0x5C)]
    [Source("starts at 90; 5604B0 passes it to 3FA170 for the shine on a character")]
    public int EffectDummyPolyId;

    /// <summary>How many different items are given.</summary>
    [FieldOffset(0x60)]
    [Source("5649D0 writes it, followed by up to 10 entries of 10h bytes with item ID and amount")]
    public int ItemCount;

    /// <summary>True while the pick-up effect exists.</summary>
    [FieldOffset(0x120)]
    [Source("5604B0 sets it after creating the pick-up effect, 560AA0 clears it when it removes the effect")]
    public bool HasEffect;

    /// <summary>True while the pick-up effect still has to be created.</summary>
    [FieldOffset(0x121)]
    [Source("5604B0 sets it when the position can't be converted yet, 55F840 then tries again every frame")]
    public bool IsEffectPending;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x550)]
    public ulong Unk_550;
}
