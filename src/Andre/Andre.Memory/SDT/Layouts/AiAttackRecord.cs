using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xAEDC. It has no vtable, so the game doesn't tell its name. One attack in the history of an AI.</summary>
[GameClass("NS_SPRJ::SprjAiThink+AEDC", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct AiAttackRecord
{
    [FieldOffset(0x0)]
    [Source("5A0D40 compares it with the attack asked for")]
    public int AttackId;

    /// <summary>Seconds since the attack.</summary>
    [FieldOffset(0x4)]
    [Source("AI Lua GetAttackPassedTime")]
    public float TimeSinceAttack;

    /// <summary>Seconds from the attack until it may be used again. This game never stores a real time in it.</summary>
    [FieldOffset(0x8)]
    [Source("AI Lua GetRemainingAttackCoolTime returns it minus TimeSinceAttack; 5A0EF0 is the only writer and 5A0E80 always gives it the largest float")]
    public float CooldownTime;

    /// <summary>CooldownTime counts for this attack.</summary>
    [FieldOffset(0xC)]
    [Source("5E4310 and 5E53B0 use CooldownTime only while it is set")]
    public bool HasCooldown;
}
