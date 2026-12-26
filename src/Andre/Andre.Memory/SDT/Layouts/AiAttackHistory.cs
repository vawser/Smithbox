using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xAEC0. It has no vtable, so the game doesn't tell its name. Time since each attack and its cooldown.</summary>
[GameClass("NS_SPRJ::SprjAiThink+AEC0", Size = 0x828)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x828)]
public unsafe struct AiAttackHistory
{
    [FieldOffset(0x0)]
    [Source("constructor 5A09D0")]
    public CSAiThink* AiThink;

    /// <summary>The AI's attack hit something.</summary>
    [FieldOffset(0x8)]
    [Source("AI Lua IsHitAttack")]
    public bool HasHitAttack;

    [FieldOffset(0xA)]
    [Source("5AB6D0 chooses new goals when it is set and the character can be interrupted, then clears it")]
    public bool IsAttackInterrupted;

    /// <summary>Attack asked for last.</summary>
    [FieldOffset(0x10)]
    [Source("5A0E80 stores the attack of AI Lua SetAttackRequest, 5E8600 that of AI Lua StartAttackPassedTimer")]
    public int LastAttackId;

    /// <summary>Attack times are shared by all characters of the same model. Nothing in this game turns it on.</summary>
    [FieldOffset(0x14)]
    [Source("5A0D40 then looks in SharedAttackTimes of CSWorldAiManager instead, by the NpcParam ID divided by 10000 (10C6490)")]
    public bool UsesSharedTimes;

    /// <summary>Number of attacks in the history.</summary>
    [FieldOffset(0x18)]
    [Source("5A0D40 searches this many entries of 0x10 bytes")]
    public int AttackCount;

    /// <summary>First entry of the history.</summary>
    [FieldOffset(0x1C)]
    [Source("5A0D40 searches the entries from here")]
    public AiAttackRecord FirstAttack;
}
