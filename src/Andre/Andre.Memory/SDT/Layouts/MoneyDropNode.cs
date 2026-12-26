using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MapItemManImpl points to at 0x68. It has no vtable, so the game doesn't tell its name. Sen lying in the world.</summary>
[GameClass("NS_SPRJ::MapItemManImpl+68", Size = 0x5C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C0)]
public unsafe struct MoneyDropNode
{
    /// <summary>Next item in the list.</summary>
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list, 91E560")]
    public MoneyDropNode* Next;

    /// <summary>Previous item in the list.</summary>
    [FieldOffset(0x8)]
    [Source("91E560 links it; used when an item is taken out of the list")]
    public MoneyDropNode* Previous;

    /// <summary>Handle of this world item.</summary>
    [FieldOffset(0x20)]
    [Source("91E560 makes it from NextMoneyNumber; the lowest 4 bits are the kind of item")]
    public int ItemHandle;

    /// <summary>Handle of the character that left the sen.</summary>
    [FieldOffset(0x2C)]
    [Source("918B10 stores the character's handle; 919790 looks for the sen of a character with it")]
    public int OwnerHandle;

    /// <summary>Place where the sen fell. It stays the same while the effect flies.</summary>
    [FieldOffset(0x30)]
    [Source("918B10 fills it, 91E560 copies it; 921F70 measures the distance to the player from it")]
    public Vector3 Position;

    /// <summary>Bits 11 to 13 are the state: 0 = lying until the player is within 30 meters, 1 = first delay, 2 = waiting its turn, 3 = flying to the player, 4 = arrived. Bit 6: can be picked up.</summary>
    [FieldOffset(0x48)]
    [Source("921F70 changes bits 11 to 13; 918B10 sets bit 6")]
    public uint Flags;

    /// <summary>Amount of sen.</summary>
    [FieldOffset(0x54)]
    [Source("918B10 stores its amount argument: 9FFD50 passes the sen of a defeated character, worked out by A25650, 9EAF60 the sen of NpcParam.damageDropSoul; 921F70 adds it up")]
    public int MoneyAmount;

    /// <summary>Time left before the sen gets its turn to fly, in seconds.</summary>
    [FieldOffset(0xC4)]
    [Source("921F70 counts it down in state 1")]
    public float StartDelay;

    /// <summary>Time until the sen starts flying to the player, in seconds.</summary>
    [FieldOffset(0xC8)]
    [Source("921F70 gives every sen drop a value 0.25 higher than the one before and counts it down in state 2")]
    public float FlyDelay;

    /// <summary>True when the sen can be seen and can fly to the player.</summary>
    [FieldOffset(0x100)]
    [Source("91E560 shows the sen only when it is set, 921F70 lets it fly only then")]
    public bool IsAvailable;

    /// <summary>Number of the group of sen drops that started to fly together.</summary>
    [FieldOffset(0x168)]
    [Source("921F70 stores NextMoneyGroupNumber in all sen drops that start together and finds the pick-up message with it")]
    public int GroupNumber;

    /// <summary>True while the sen shows its effect.</summary>
    [FieldOffset(0x16C)]
    [Source("91B0B0 sets it when it makes the effect, 91C0F0 removes the effect while it is set")]
    public bool HasEffect;

    /// <summary>Not named yet. Seen: set to the result of 914D70; points to an object: reads its +20 (UInt64); tested for 0.</summary>
    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;
}
