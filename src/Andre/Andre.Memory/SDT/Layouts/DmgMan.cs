using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::DmgManImpl. Every attack hitbox that is active now</summary>
[GameClass("NS_SPRJ::DmgManImpl", Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct DmgMan
{
    /// <summary>First active attack; 0 when there is none</summary>
    [FieldOffset(0x0)]
    [Source("update 9A0DC0 walks the attacks from here, 9A15F0 looks one up by handle")]
    public DmgAttack* FirstAttack;

    /// <summary>First unused attack of the pool</summary>
    [FieldOffset(0x8)]
    [Source("9A0F70 takes an attack from here, 9A0DC0 puts a finished one back")]
    public DmgAttack* FirstFreeAttack;

    /// <summary>Pool of 128 attack entries, 688 bytes each</summary>
    [FieldOffset(0x10)]
    [Source("constructor 99E830 allocates it; 9A0B80 picks the entry by the upper half of the attack's handle")]
    public nint AttackPool;

    /// <summary>Number for the next attack that has to be made beyond the pool</summary>
    [FieldOffset(0x18)]
    [Source("9A0F70 counts it up to 65534 and puts it in the handle of an attack made beyond the pool")]
    public int NextAttackNumber;

    /// <summary>Debug: distance at which an attack makes sparks on the map</summary>
    [FieldOffset(0x1C)]
    [Source("debug menu 99F580 labels it as the distance at which sparks fly; constructor sets 0.5")]
    public float DebugSparkDistance;

    /// <summary>Debug menu of the attacks</summary>
    [FieldOffset(0x20)]
    [Source("99F580 creates the menu and hangs every item below it")]
    public nint DebugMenu;

    /// <summary>Debug menu with one item for each active attack</summary>
    [FieldOffset(0x28)]
    [Source("99F580 creates it below DebugMenu; 99F310 adds an item for each new attack to it")]
    public nint DebugAttackMenu;

    /// <summary>Debug: draws the hitboxes as balls</summary>
    [FieldOffset(0x30)]
    [Source("debug menu 99F580 labels it as the debug ball display")]
    public bool DebugDrawSpheres;

    /// <summary>Debug: second display of the hitboxes as balls</summary>
    [FieldOffset(0x31)]
    [Source("debug menu 99F580 labels it as the second debug ball display")]
    public bool DebugDrawSpheres2;

    /// <summary>Debug: shows information about each attack</summary>
    [FieldOffset(0x32)]
    [Source("debug menu 99F580 labels it as the debug information display")]
    public bool DebugShowInfo;

    /// <summary>Debug: shows the farthest point an attack reached</summary>
    [FieldOffset(0x33)]
    [Source("debug menu 99F580 labels it as showing the farthest point an attack reaches")]
    public bool DebugDrawFarthestReach;

    /// <summary>Attacks start at the dummy polys of the weapon</summary>
    [FieldOffset(0x34)]
    [Source("debug menu 99F580 labels it as whether damage comes from the weapon's dummy polys; on by default")]
    public bool DamagesFromWeaponDummyPolys;

    /// <summary>Attacks take their values from AtkParam</summary>
    [FieldOffset(0x35)]
    [Source("debug menu 99F580 labels it as whether damage is made by looking at the attack params; on by default")]
    public bool UsesAttackParams;

    /// <summary>An attack that turns far in one frame is tested in several steps</summary>
    [FieldOffset(0x36)]
    [Source("debug menu 99F580 labels it as casting an attack with a large turn in several steps; on by default")]
    public bool SplitsWideSwings;

    /// <summary>Debug: shows the damage of attacks for the player</summary>
    [FieldOffset(0x37)]
    [Source("debug menu 99F580 labels it as the debug display of the damage that occurs, towards the player; constructor 99E830 clears it")]
    public bool DebugShowPlayerDamage;

    /// <summary>Debug: shows the damage of attacks for everyone but the player</summary>
    [FieldOffset(0x38)]
    [Source("debug menu 99F580 labels it as the debug display of the damage that occurs, towards others; constructor 99E830 clears it")]
    public bool DebugShowOtherDamage;

    /// <summary>Debug: how long the rays that look for cover against damage are shown</summary>
    [FieldOffset(0x40)]
    [Source("debug menu 99F580 labels it as how long the damage cover casts are shown, in seconds")]
    public FD4TimeTemplate_float DebugCoverCastTime;

    /// <summary>How long damage is held back after a hit</summary>
    [FieldOffset(0x50)]
    [Source("debug menu 99F580 labels it as the damage delay mode; 9A16F0 uses DamageDelay for 1, a debug property for 2 and no delay for the rest")]
    public int DamageDelayMode;

    /// <summary>Seconds that damage is held back in mode 1</summary>
    [FieldOffset(0x54)]
    [Source("9A16F0 returns it in mode 1")]
    public float DamageDelay;

    /// <summary>Share of the damage delay for which damage is held back, 1 by default; the rest is made up by slowing the game down</summary>
    [FieldOffset(0x58)]
    [Source("debug menu 99F580 labels it as the ratio between the damage delay and slow motion; 99CBE0 multiplies the delay with it, B56400 multiplies it with 1 less this and slows the game down by that")]
    public float DamageDelaySlowRate;

    /// <summary>Memory source of DelayedHits</summary>
    [FieldOffset(0x60)]
    [Source("constructor 99E830 stores the allocator in front of the vector")]
    public nint DelayedHitsAllocator;

    /// <summary>First pointer to a group of hits of one attack that wait for their damage</summary>
    [FieldOffset(0x68)]
    [Source("99EE00 puts a hit here when 99CBE0 finds a damage delay; it looks for the group whose first hit has the same attack handle and makes a new group otherwise")]
    public nint DelayedHitsBegin;

    /// <summary>End of the groups in use</summary>
    [FieldOffset(0x70)]
    [Source("99EE00 stops there")]
    public nint DelayedHitsEnd;

    /// <summary>End of the memory reserved for the groups</summary>
    [FieldOffset(0x78)]
    [Source("set with the vector by constructor 99E830")]
    public nint DelayedHitsCapacityEnd;
}
