using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xDF10. It has no vtable, so the game doesn't tell its name. Time since each attack and its cooldown.</summary>
[GameClass("CS::CSAiThink+DF10", Size = 0xA48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA48)]
public unsafe struct AiAttackHistory
{
    [FieldOffset(0x0)]
    [Source("constructor 2BCAC0")]
    public CSAiThink* AiThink;

    /// <summary>The AI's attack hit something.</summary>
    [FieldOffset(0x8)]
    [Source("AI Lua IsHitAttack")]
    public bool HasHitAttack;

    [FieldOffset(0xA)]
    [Source("HKS act 143 (InterruptAttack) sets it, 2D68F0 clears it")]
    public bool IsAttackInterrupted;

    /// <summary>Attack asked for last.</summary>
    [FieldOffset(0xC)]
    [Source("2BCE50 stores the attack of AI Lua SetAttackRequest")]
    public int LastAttackId;

    /// <summary>Number of attacks in the history.</summary>
    [FieldOffset(0x14)]
    [Source("2BCE50 searches this many entries of 0x14 bytes, at most 128")]
    public int AttackCount;

    /// <summary>First entry of the history.</summary>
    [FieldOffset(0x18)]
    [Source("2BCE50 searches the entries from here")]
    public AiAttackRecord FirstAttack;

    [FieldOffset(0xA28)]
    [Source("map allocator")]
    public nint CheckedAttacksAllocator;

    /// <summary>Head of the set of attacks the unfavorable attack check is on for.</summary>
    [FieldOffset(0xA30)]
    [Source("AI Lua EnableUnfavorableAttackCheck adds to it")]
    public nint CheckedAttacksHead;

    [FieldOffset(0xA38)]
    [Source("map size")]
    public long CheckedAttackCount;

    /// <summary>The last attack is one the unfavorable attack check is on for.</summary>
    [FieldOffset(0xA40)]
    [Source("2BCE50 sets it when the attack asked for is in the set")]
    public bool IsCheckedAttack;
}
