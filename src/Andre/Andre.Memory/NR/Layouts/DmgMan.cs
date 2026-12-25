using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::DmgManImpl. Its size isn't known: the struct ends at the last field found. Every attack hitbox that is active now</summary>
[GameClass("CS::DmgManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct DmgMan
{
    /// <summary>First active attack; 0 when there is none</summary>
    [FieldOffset(0x0)]
    [Source("function 539B20 walks the attacks from here, 538470 puts a new one in front")]
    public DmgAttack* FirstAttack;

    /// <summary>First unused attack of the pool</summary>
    [FieldOffset(0x10)]
    [Source("function 538470 takes an attack from here and allocates one only when it is 0")]
    public DmgAttack* FirstFreeAttack;

    /// <summary>Pool of 128 attacks</summary>
    [FieldOffset(0x18)]
    [Source("function 539AC0 picks the entry by the upper part of the attack's handle, below 128, 912 bytes each")]
    public DmgAttack* AttackPool;

    /// <summary>Number for the next attack that doesn't fit into the pool</summary>
    [FieldOffset(0x20)]
    [Source("function 538470 builds the handle of an attack allocated beyond the pool from it and counts it up")]
    public int NextHeapAttackNumber;

    [FieldOffset(0x24)]
    public float Unk_24;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 28 of CS::DmgManImpl; address passed as rcx to virtual 20 of CS::DmgManImpl.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x58)]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask;

    /// <summary>Array of 16 tasks that check hitboxes against the world</summary>
    [FieldOffset(0x88)]
    [Source("function 5383A0 hands work to one of 16 tasks of 78h bytes")]
    public nint ShapeCastTasks;

    /// <summary>Task that gets the next hitbox check</summary>
    [FieldOffset(0x90)]
    [Source("function 5383A0 adds one and keeps it below 16")]
    public int NextShapeCastTask;

    /// <summary>Not named yet. Seen: passed as rdx to 533C90; tested for 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Draws the hitboxes of active attacks</summary>
    [FieldOffset(0xA0)]
    [Source("function 538750 tests it and draws each attack's shape with 533290")]
    public bool DebugDrawAttacks;

    /// <summary>Draws the places that were hit, and more about each active attack</summary>
    [FieldOffset(0xA1)]
    [Source("functions 534620, 535260 and 536EA0 draw hits when it is set, 538750 draws every attack with 532150")]
    public bool DebugDrawHits;

    /// <summary>Writes the values of each active attack on the screen</summary>
    [FieldOffset(0xA2)]
    [Source("538750 calls 533530 for each active attack when it is set, like 527280 in ER")]
    public bool DebugDrawAttackText;

    /// <summary>Not named yet. Seen: passed as rdx to 533530.</summary>
    [FieldOffset(0xA3)]
    public byte Unk_A3;

    /// <summary>Shows where the character stood when its attack began and the farthest point the attack reached</summary>
    [FieldOffset(0xA4)]
    [Source("function 432790 draws a sphere at the attack's start position and one at the farthest point reached when it is set")]
    public bool DebugDrawAttackReach;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xA7)]
    public byte Unk_A7;
}
