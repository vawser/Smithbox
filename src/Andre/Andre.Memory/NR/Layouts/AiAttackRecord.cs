using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xDEAC. It has no vtable, so the game doesn't tell its name. One attack in the history of an AI.</summary>
[GameClass("CS::CSAiThink+DEAC", Size = 0x14)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct AiAttackRecord
{
    [FieldOffset(0x0)]
    [Source("26BC60 compares it with the attack asked for")]
    public int AttackId;

    /// <summary>Seconds since the attack.</summary>
    [FieldOffset(0x4)]
    [Source("2BBA70 returns it, 26C150 counts it up to 3600")]
    public float TimeSinceAttack;

    /// <summary>Cooldown of the attack in seconds.</summary>
    [FieldOffset(0x8)]
    [Source("AI Lua GetRemainingAttackCoolTime 2BD1A0 returns it minus TimeSinceAttack")]
    public float CooldownTime;

    /// <summary>Cooldown the script asked for, kept also when CooldownTime is not changed.</summary>
    [FieldOffset(0xC)]
    [Source("AI Lua RegistAttackTimeInterval 2C05F0 stores it through 26BE70")]
    public float ScriptCooldownTime;

    /// <summary>The script can't change CooldownTime.</summary>
    [FieldOffset(0x10)]
    [Source("26BE70 leaves CooldownTime as it is when set")]
    public bool KeepsCooldownTime;

    /// <summary>The entry holds a real attack.</summary>
    [FieldOffset(0x11)]
    [Source("inferred: 26BC60 gives an entry with 0 here for an unknown attack, and 2BE5D0 then says the cooldown is over")]
    public bool IsValid;
}
