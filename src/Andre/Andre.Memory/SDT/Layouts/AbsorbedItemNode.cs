using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MapItemManImpl points to at 0x60. It has no vtable, so the game doesn't tell its name. Copy of an item on a corpse while the player draws it in.</summary>
[GameClass("NS_SPRJ::MapItemManImpl+60", Size = 0x5C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C0)]
public unsafe struct AbsorbedItemNode
{
    /// <summary>Next item in the list.</summary>
    [FieldOffset(0x0)]
    [Source("followed by 920D20")]
    public AbsorbedItemNode* Next;

    /// <summary>Previous item in the list.</summary>
    [FieldOffset(0x8)]
    [Source("91DE50 links it")]
    public AbsorbedItemNode* Previous;

    /// <summary>Place where the item started. It stays the same while the effect flies.</summary>
    [FieldOffset(0x30)]
    [Source("copied by 91DE50 from the corpse item; 920D20 measures the distance to the player from it")]
    public Vector3 Position;

    /// <summary>Bits 11 to 13 are the state: 0 = waiting until the player is within 30 meters, 1 = first delay, 2 = waiting its turn, 3 = flying to the player, 4 = arrived.</summary>
    [FieldOffset(0x48)]
    [Source("920D20 changes bits 11 to 13")]
    public uint Flags;

    /// <summary>Time left before the item gets its turn to fly, in seconds.</summary>
    [FieldOffset(0xC4)]
    [Source("920D20 counts it down in state 1")]
    public float StartDelay;

    /// <summary>Time until the item starts flying to the player, in seconds.</summary>
    [FieldOffset(0xC8)]
    [Source("920D20 gives every item a value 0.25 higher than the one before and counts it down in state 2")]
    public float FlyDelay;

    /// <summary>True while the item shows its effect.</summary>
    [FieldOffset(0x16C)]
    [Source("91DE50 copies it from the corpse item together with the effect")]
    public bool HasEffect;

    [FieldOffset(0x170)]
    public FXHGSfxCtrl FXHGSfxCtrl;
}
