using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::MapItemManImpl points to at 0x30. It has no vtable, so the game doesn't tell its name. An item placed by an MSB Treasure event. Items left by enemies and objects are built the same way.</summary>
[GameClass("CS::MapItemManImpl+30", Size = 0x3D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D0)]
public unsafe struct TreasureItemNode
{
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list")]
    public TreasureItemNode* Next;

    [FieldOffset(0x8)]
    [Source("A4D4B0 sets it")]
    public TreasureItemNode* Previous;

    /// <summary>Next item that belongs to the same character or object.</summary>
    [FieldOffset(0x10)]
    [Source("A4AF70 adds a new item to the end of the group with the same OwnerHandle")]
    public TreasureItemNode* NextInGroup;

    /// <summary>Previous item that belongs to the same character or object, empty for the first one.</summary>
    [FieldOffset(0x18)]
    [Source("A4AF70; only an item without a previous one has a pick-up effect (A4D4B0)")]
    public TreasureItemNode* PreviousInGroup;

    /// <summary>Handle of this world item: the type (2 enemy drop, 3 treasure, 4 asset drop) and its number.</summary>
    [FieldOffset(0x20)]
    [Source("B89B90 stores the type in the lower 4 bits, B89BA0 the number above")]
    public int ItemHandle;

    /// <summary>Handle of the character or object the item belongs to.</summary>
    [FieldOffset(0x38)]
    [Source("A49B20 and A49DC0 compare it with a character's or object's handle")]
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
    [Source("A4B0B0 tests bits")]
    public uint Flags;

    /// <summary>True while the pick-up effect exists.</summary>
    [FieldOffset(0xC8)]
    [Source("A4B0B0 sets it after creating the pick-up effect, A4BF30 clears it")]
    public bool HasEffect;

    /// <summary>True while the pick-up effect still has to be created.</summary>
    [FieldOffset(0xC9)]
    [Source("A4A570 tries A4B0B0 again every frame while it is set")]
    public bool IsEffectPending;
}
