using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::DmgManImpl. Its size isn't known: the struct ends at the last field found. Every attack hitbox that is active now</summary>
[GameClass("CS::DmgManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct DmgMan
{
    /// <summary>First active attack; 0 when there is none</summary>
    [FieldOffset(0x0)]
    [Source("function 528390 walks the attacks from here")]
    public nint FirstAttack;

    /// <summary>First unused attack of the pool</summary>
    [FieldOffset(0x10)]
    [Source("528690 takes an attack from here and allocates one only when it is 0; 528C40 puts one back")]
    public DmgAttack* FirstFreeAttack;

    /// <summary>Pool of 128 attack entries, 768 bytes each</summary>
    [FieldOffset(0x18)]
    [Source("function 528320 picks the entry by the upper part of the attack's handle")]
    public nint AttackPool;

    /// <summary>Number for the next attack that doesn't fit into the pool</summary>
    [FieldOffset(0x20)]
    [Source("528690 builds the handle of an attack allocated beyond the pool from it and counts it up")]
    public int NextHeapAttackNumber;

    [FieldOffset(0x24)]
    public float Unk_24;

    /// <summary>Sends damage to the other players of a session</summary>
    [FieldOffset(0x28)]
    [Source("function 528380 hands damage to its packet code")]
    public nint NetDamageSync;

    [FieldOffset(0x30)]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask;

    [FieldOffset(0x60)]
    public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask_60;

    /// <summary>Array of 16 tasks that check hitboxes against the world</summary>
    [FieldOffset(0x90)]
    [Source("function 526FA0 hands work to one of 16 tasks of 78h bytes")]
    public nint ShapeCastTasks;

    /// <summary>Task that gets the next hitbox check</summary>
    [FieldOffset(0x98)]
    [Source("function 526FA0 adds one and keeps it below 16")]
    public int NextShapeCastTask;

    /// <summary>Not named yet. Seen: passed as rdx to 522350; tested for 0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Draws the hitboxes of active attacks</summary>
    [FieldOffset(0xA8)]
    [Source("function 521930 draws the attack shapes when it is set")]
    public bool DebugDrawAttacks;

    /// <summary>Draws the places that were hit, and the attack shapes</summary>
    [FieldOffset(0xA9)]
    [Source("function 524340 draws each hit when it is set")]
    public bool DebugDrawHits;

    /// <summary>Writes the values of each active attack on the screen</summary>
    [FieldOffset(0xAA)]
    [Source("527280 calls 521B90 for each active attack when it is set, which writes the attack's values on the screen")]
    public bool DebugDrawAttackText;

    [FieldOffset(0xAB)]
    public byte Unk_AB;

    /// <summary>Shows where the character stood when its attack began and the farthest point the attack reached</summary>
    [FieldOffset(0xAC)]
    [Source("function 4418E0 draws a sphere at the attack's start position and one at the farthest point reached when it is set")]
    public bool DebugDrawAttackReach;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xAF)]
    public byte Unk_AF;
}
