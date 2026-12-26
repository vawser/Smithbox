using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x9020. It has no vtable, so the game doesn't tell its name. Small movements the AI does itself, one at a time.</summary>
[GameClass("NS_SPRJ::SprjAiThink+9020", Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CsAiMoveBehaviorCtrl
{
    [FieldOffset(0x0)]
    [Source("constructor 5A65E0")]
    public CSAiThink* AiThink;

    /// <summary>Makes room for another character.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 5A65E0")]
    public CsAiAvoidChrMoveBehavior* AvoidBehavior;

    /// <summary>Turns the character.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 5A65E0")]
    public CsAiTurnMoveBehavior* TurnBehavior;

    /// <summary>0 AvoidBehavior, 1 TurnBehavior, -1 none.</summary>
    [FieldOffset(0x18)]
    [Source("5A69B0 updates the behavior it names and sets -1 when it is done")]
    public int CurrentBehavior;

    /// <summary>The object AvoidBehavior points to.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 5A65E0")]
    public CsAiAvoidChrMoveBehavior AvoidBehaviorObject;

    /// <summary>The object TurnBehavior points to.</summary>
    [FieldOffset(0x50)]
    [Source("constructor 5A65E0")]
    public CsAiTurnMoveBehavior TurnBehaviorObject;
}
