using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::MapItemManImpl points to at 0x20. It has no vtable, so the game doesn't tell its name. A dropped item.</summary>
[GameClass("CS::MapItemManImpl+20", Size = 0x3D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D0)]
public unsafe struct DroppedItemNode
{
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list")]
    public DroppedItemNode* Next;

    [FieldOffset(0x8)]
    [Source("A4DAE0 uses it when an item is taken out of the list")]
    public DroppedItemNode* Previous;

    /// <summary>Next item of the same group. Dropped items are not put in groups in this game.</summary>
    [FieldOffset(0x10)]
    [Source("A4DAE0 gives the pick-up effect to it when the first item is taken; A4D260 makes no groups")]
    public DroppedItemNode* NextInGroup;

    /// <summary>Previous item of the same group. Dropped items are not put in groups in this game.</summary>
    [FieldOffset(0x18)]
    [Source("A4DAE0; only an item without a previous one has a pick-up effect (A4D260)")]
    public DroppedItemNode* PreviousInGroup;

    /// <summary>Handle of this world item: the type (1 for a dropped item) and its number.</summary>
    [FieldOffset(0x20)]
    [Source("B89BA0 stores the number in the upper 28 bits, B89B50 reads the type from the lower 4")]
    public int ItemHandle;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x30)]
    public uint Unk_30;

    /// <summary>Handle of the character or object that left the item.</summary>
    [FieldOffset(0x38)]
    [Source("A4B0B0 and A4BF30 look the character up by it")]
    public ulong OwnerHandle;

    /// <summary>Packed ID of the map Position is relative to.</summary>
    [FieldOffset(0x40)]
    [Source("A4B0B0 hands it to the position conversion with Position")]
    public int MapId;

    /// <summary>Position of the item in its map.</summary>
    [FieldOffset(0x44)]
    [Source("A4B0B0")]
    public Vector3 Position;

    /// <summary>Rotation around the vertical axis, in radians.</summary>
    [FieldOffset(0x50)]
    [Source("A4B0B0 uses it to turn the effect")]
    public float RotationY;

    [FieldOffset(0x58)]
    [Source("A4B0B0 and A49CF0 test and clear bits")]
    public uint Flags;

    /// <summary>True while the pick-up effect exists.</summary>
    [FieldOffset(0xC8)]
    [Source("A4B0B0 sets it after creating the pick-up effect, A4BF30 clears it")]
    public bool HasEffect;

    /// <summary>True while the pick-up effect still has to be created.</summary>
    [FieldOffset(0xC9)]
    [Source("A4A570 tries A4B0B0 again every frame while it is set")]
    public bool IsEffectPending;

    /// <summary>The pick-up effect.</summary>
    [FieldOffset(0xD0)]
    [Source("vtable of an embedded FX4HG::FXHGSfxCtrl, whose own fields aren't traced")]
    public nint Effect;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x3C0)]
    public ulong Unk_3C0;
}
