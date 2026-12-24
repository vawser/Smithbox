using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xDF28. It has no vtable, so the game doesn't tell its name. One attack in the history of an AI.</summary>
[GameClass("CS::CSAiThink+DF28", Size = 0x14)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct AiAttackRecord
{
    [FieldOffset(0x0)]
    [Source("2BCE50 compares it with the attack asked for")]
    public int AttackId;

    /// <summary>Seconds since the attack.</summary>
    [FieldOffset(0x4)]
    [Source("AI Lua GetAttackPassedTime; 2BD140 counts it up to 3600")]
    public float TimeSinceAttack;

    /// <summary>Cooldown of the attack in seconds, -1 before it is set.</summary>
    [FieldOffset(0x8)]
    [Source("AI Lua GetRemainingAttackCoolTime returns it minus TimeSinceAttack; 2BCE50 starts it at -1")]
    public float CooldownTime;
}
