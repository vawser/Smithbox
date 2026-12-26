using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x7420. It has no vtable, so the game doesn't tell its name. The attack the AI asked for and the one that runs.</summary>
[GameClass("NS_SPRJ::SprjAiThink+7420", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct AiAttackControl
{
    [FieldOffset(0x0)]
    [Source("constructor 5B2010")]
    public CSAiThink* AiThink;

    /// <summary>Attack that runs, -1 for none.</summary>
    [FieldOffset(0x8)]
    [Source("5B5E50 stores the attack the character does")]
    public int CurrentAttack;

    /// <summary>The character does an attack.</summary>
    [FieldOffset(0xC)]
    [Source("5B5E50 sets it while the character does an attack; AI Lua IsStartAttack reads it")]
    public bool IsAttacking;

    /// <summary>The AI has asked for an attack.</summary>
    [FieldOffset(0xD)]
    [Source("AI Lua SetAttackRequest sets it; AI Lua IsFinishAttack needs it")]
    public bool HasRequested;

    /// <summary>The attack ended, or another one began, in this frame.</summary>
    [FieldOffset(0xE)]
    [Source("5B5E50 sets it when an attack ends or changes; AI Lua IsFinishAttack reads it")]
    public bool IsFinished;

    /// <summary>Attack asked for in this frame, -1 for none.</summary>
    [FieldOffset(0x10)]
    [Source("AI Lua SetAttackRequest; cleared each frame by 5B4850")]
    public int RequestedAttack;
}
