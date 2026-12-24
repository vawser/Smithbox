using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xC438. It has no vtable, so the game doesn't tell its name. The attack the AI asked for and the one that runs.</summary>
[GameClass("CS::CSAiThink+C438", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct AiAttackControl
{
    [FieldOffset(0x0)]
    [Source("constructor 2D8130")]
    public CSAiThink* AiThink;

    /// <summary>Attack that runs, -1 for none.</summary>
    [FieldOffset(0x8)]
    [Source("2DB8B0 stores the action the character does")]
    public int CurrentAttack;

    [FieldOffset(0xC)]
    [Source("2DB8B0 sets it while the character does an attack")]
    public bool IsAttacking;

    /// <summary>The AI has asked for an attack.</summary>
    [FieldOffset(0xD)]
    [Source("AI Lua SetAttackRequest sets it; AI Lua IsFinishAttack needs it")]
    public bool HasRequested;

    [FieldOffset(0xE)]
    [Source("2DB8B0 sets it when an attack ends or changes; AI Lua IsFinishAttack reads it")]
    public bool IsFinished;

    /// <summary>Attack that ran before.</summary>
    [FieldOffset(0x10)]
    [Source("2DB8B0 stores CurrentAttack when it ends")]
    public int LastAttack;

    /// <summary>Attack asked for in this frame, -1 for none.</summary>
    [FieldOffset(0x14)]
    [Source("AI Lua SetAttackRequest; cleared each frame")]
    public int RequestedAttack;

    [FieldOffset(0x18)]
    [Source("AI Lua SetAttackRequest stores it beside RequestedAttack")]
    public int LastRequestedAttack;
}
