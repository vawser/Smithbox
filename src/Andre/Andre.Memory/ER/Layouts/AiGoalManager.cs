using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0x40. It has no vtable, so the game doesn't tell its name. The logic script and the goals of one AI.</summary>
[GameClass("CS::CSAiThink+40", Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct AiGoalManager
{
    [FieldOffset(0x0)]
    [Source("constructor 2D5950")]
    public CSAiThink* AiThink;

    /// <summary>Points to the param row ID, with the row 8 bytes after it.</summary>
    [FieldOffset(0x8)]
    [Source("constructor stores the address of CSAiThink.NpcThinkParamId")]
    public nint NpcThinkParam;

    /// <summary>Logic script the AI runs.</summary>
    [FieldOffset(0x10)]
    [Source("2D62E0 reads NpcThinkParam.logicId")]
    public int LogicId;

    /// <summary>Battle goal the AI uses.</summary>
    [FieldOffset(0x14)]
    [Source("2D62E0 reads NpcThinkParam.battleGoalID")]
    public int BattleGoalId;

    /// <summary>The 32 goals this AI can use, 0x3D0 bytes each.</summary>
    [FieldOffset(0x20)]
    [Source("constructor takes a block from GoalPool")]
    public nint Goals;

    /// <summary>The logic script that LogicId names.</summary>
    [FieldOffset(0x28)]
    [Source("2D62E0 looks LogicId up in the AI scripts; 327F30 (UpdateTableLogic) runs it")]
    public nint LogicScript;

    /// <summary>First goal; the others are its sub goals.</summary>
    [FieldOffset(0x30)]
    [Source("AI Lua GetTopGoal and AddTopGoal")]
    public AiGoal* TopGoal;
}
