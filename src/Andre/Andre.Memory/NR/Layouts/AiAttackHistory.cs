using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xDE90. It has no vtable, so the game doesn't tell its name. Time since each attack and its cooldown.</summary>
[GameClass("CS::CSAiThink+DE90", Size = 0xA50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA50)]
public unsafe struct AiAttackHistory
{
    [FieldOffset(0x0)]
    [Source("26BC60 reads the character's NpcParam row through it")]
    public CSAiThink* AiThink;

    /// <summary>The AI's attack hit something.</summary>
    [FieldOffset(0x8)]
    [Source("AI Lua IsHitAttack 2BE770, 26BE20 sets it")]
    public bool HasHitAttack;

    /// <summary>Attack started last.</summary>
    [FieldOffset(0xC)]
    [Source("26BDB0 stores the attack that starts")]
    public int LastAttackId;

    /// <summary>Attack whose timer was started last.</summary>
    [FieldOffset(0x10)]
    [Source("26BDB0 stores the same attack as in LastAttackId")]
    public int LastTimedAttackId;

    /// <summary>The time since an attack is shared by all characters with the same model.</summary>
    [FieldOffset(0x14)]
    [Source("26BC60 looks in CSWorldAiManager.SharedAttackTimers instead of the own list when set")]
    public bool UsesSharedTimers;

    /// <summary>Number of attacks in the history.</summary>
    [FieldOffset(0x18)]
    [Source("26C150 and 26BC60 loop over this many entries")]
    public int AttackCount;

    /// <summary>First entry of the history.</summary>
    [FieldOffset(0x1C)]
    [Source("26BC60 searches the entries of 0x14 bytes from here")]
    public AiAttackRecord FirstAttack;

    [FieldOffset(0xA30)]
    [Source("map allocator")]
    public nint CheckedAttacksAllocator;

    /// <summary>Head of the set of attacks the unfavorable attack check is on for.</summary>
    [FieldOffset(0xA38)]
    [Source("26BDB0 searches the attack in it")]
    public nint CheckedAttacksHead;

    [FieldOffset(0xA40)]
    [Source("map size")]
    public long CheckedAttackCount;

    /// <summary>The last attack is one the unfavorable attack check is on for.</summary>
    [FieldOffset(0xA48)]
    [Source("26BDB0 sets it when the attack is in the set")]
    public bool IsCheckedAttack;
}
