using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x3AC0. It has no vtable, so the game doesn't tell its name. Time since each attack and its cooldown.</summary>
[GameClass("CS::CSAiThink+3AC0", Size = 0x828)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x828)]
public unsafe struct AiAttackHistory
{
    [FieldOffset(0x0)]
    [Source("constructor 50DC90")]
    public CSAiThink* AiThink;

    /// <summary>The AI's attack hit something.</summary>
    [FieldOffset(0x8)]
    [Source("AI Lua IsHitAttack")]
    public bool HasHitAttack;

    /// <summary>An attack was broken off.</summary>
    [FieldOffset(0xA)]
    [Source("AI Lua IsReplanning reads it and clears it")]
    public bool IsAttackInterrupted;

    /// <summary>The attack times are shared with other AIs of the same NpcParam group.</summary>
    [FieldOffset(0x14)]
    [Source("50DE60 reads the times from CSWorldAiManager.FirstSharedAttack instead when it is set")]
    public bool IsShared;

    /// <summary>Number of attacks in the history.</summary>
    [FieldOffset(0x18)]
    [Source("50DE60 and 50E170 walk that many entries")]
    public int AttackCount;

    /// <summary>First entry of the history, 128 in all.</summary>
    [FieldOffset(0x1C)]
    [Source("50DE60 steps by 0x10")]
    public AiAttackRecord FirstAttack;
}
