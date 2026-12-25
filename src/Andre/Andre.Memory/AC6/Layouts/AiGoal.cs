using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x70. It has no vtable, so the game doesn't tell its name. One goal of an AI, with its sub goals. Goals form a tree.</summary>
[GameClass("CS::CSAiThink+70", Size = 0x5B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5B0)]
public unsafe struct AiGoal
{
    [FieldOffset(0x0)]
    [Source("5D3100 reads ScriptBlockIndex through it")]
    public CSAiThink* AiThink;

    /// <summary>Seconds until the goal ends; -1 for no limit.</summary>
    [FieldOffset(0x28)]
    [Source("5D1870 (AI Lua AddSubGoal) stores its life argument")]
    public float Life;

    /// <summary>Queue of the sub goals, first to run first.</summary>
    [FieldOffset(0x30)]
    [Source("5D2D80 takes entry 0 of the queue that begins here")]
    public nint SubGoals;

    [FieldOffset(0x58)]
    [Source("AI Lua GetSubGoalNum")]
    public long SubGoalCount;

    /// <summary>The first 8 parameters of the goal.</summary>
    [FieldOffset(0x60)]
    [Source("AI Lua GetParam")]
    public fixed float Params[8];

    /// <summary>Parameters after the first 8, floats.</summary>
    [FieldOffset(0x88)]
    [Source("AI Lua GetParam reads the numbers above 7 from it")]
    public nint ExtraParamsBegin;

    [FieldOffset(0x90)]
    [Source("end of the same vector")]
    public nint ExtraParamsEnd;

    /// <summary>Number of the goal, as in the scripts' REGISTER_GOAL.</summary>
    [FieldOffset(0xA0)]
    [Source("5D3100 stores it and looks the script up by it")]
    public int GoalId;

    /// <summary>The code of the goal.</summary>
    [FieldOffset(0xA8)]
    [Source("5D3100 stores what 658B40 finds for GoalId")]
    public CSGoalBase* Script;

    /// <summary>Seconds left on each timer of the goal.</summary>
    [FieldOffset(0xB8)]
    [Source("AI Lua SetTimer and GetTimer of a goal (5CC300, 5587D0)")]
    public fixed float Timers[16];

    /// <summary>Values the goal's script keeps.</summary>
    [FieldOffset(0xF8)]
    [Source("AI Lua GetNumber of a goal (5CC060)")]
    public fixed double Numbers[64];

    /// <summary>-1 failed, 0 running, 1 succeeded.</summary>
    [FieldOffset(0x300)]
    [Source("AI Lua GetLastResult")]
    public int LastResult;

    /// <summary>Seconds left to turn before the attack.</summary>
    [FieldOffset(0x334)]
    [Source("AI Lua SetTimerForTurnBeforeAtk")]
    public float TurnBeforeAttackTimer;

    /// <summary>
    /// Bit 1: IsActivated. The goal has started (AI Lua IsActiveGoal and 55B2A0 test it)<br/>
    /// Bit 4: IsLifeEndSuccess. The goal succeeds when its life runs out (AI Lua SetLifeEndSuccess)<br/>
    /// </summary>
    [FieldOffset(0x5A8)]
    public byte Flags_5A8;
    public readonly bool IsActivated => (Flags_5A8 >> 1 & 1) != 0;
    public readonly bool IsLifeEndSuccess => (Flags_5A8 >> 4 & 1) != 0;
}
