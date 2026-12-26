using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x60. It has no vtable, so the game doesn't tell its name. One goal of an AI, with its sub goals. Goals form a tree.</summary>
[GameClass("NS_SPRJ::SprjAiThink+60", Size = 0x4B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4B8)]
public unsafe struct AiGoal
{
    [FieldOffset(0x0)]
    [Source("constructor 5CD180")]
    public CSAiThink* AiThink;

    /// <summary>Goal this one is a sub goal of; null for the first goal.</summary>
    [FieldOffset(0x8)]
    [Source("5D0D50 stores the goal it is added to")]
    public AiGoal* ParentGoal;

    [FieldOffset(0x10)]
    [Source("5D0D50 stores the new goal in its parent; AI Lua GetLatestAddGoalFunc returns it")]
    public AiGoal* LastAddedSubGoal;

    /// <summary>The object whose methods the Lua scripts call as goal.</summary>
    [FieldOffset(0x18)]
    [Source("vtable of an embedded NS_SPRJ::SprjGoalFunc, whose own fields aren't traced")]
    public nint ScriptApi;

    /// <summary>Seconds until the goal ends; -1 for no limit.</summary>
    [FieldOffset(0x28)]
    [Source("AI Lua GetLife")]
    public float Life;

    /// <summary>Seconds until the script of the goal is updated again.</summary>
    [FieldOffset(0x2C)]
    [Source("5D06C0 counts it down and then runs the goal's script and starts it again with 5C6700")]
    public float TimeUntilUpdate;

    [FieldOffset(0x58)]
    [Source("AI Lua GetSubGoalNum")]
    public long SubGoalCount;

    /// <summary>The first 8 parameters of the goal.</summary>
    [FieldOffset(0x60)]
    [Source("AI Lua GetParam reads parameters 0 to 7 here")]
    public fixed float Params[8];

    /// <summary>Parameters after the first 8, floats.</summary>
    [FieldOffset(0x88)]
    [Source("AI Lua GetParam reads parameters 8 and up here")]
    public nint ExtraParamsBegin;

    [FieldOffset(0x90)]
    [Source("end of the same vector")]
    public nint ExtraParamsEnd;

    /// <summary>Number of the goal, as in the scripts' REGISTER_GOAL.</summary>
    [FieldOffset(0xA0)]
    [Source("5CFFA0 stores it and looks the script up with it; -1 marks a free goal")]
    public int GoalId;

    /// <summary>The code of the goal.</summary>
    [FieldOffset(0xA8)]
    [Source("5CFFA0 looks it up by GoalId")]
    public SprjGoalBase* Script;

    /// <summary>Seconds since the last frame.</summary>
    [FieldOffset(0xB4)]
    [Source("5D06C0 passes it on to the update of the sub goals")]
    public float FrameTime;

    /// <summary>Seconds left on each timer of the goal.</summary>
    [FieldOffset(0xB8)]
    [Source("AI Lua GetTimer and SetTimer of goals")]
    public fixed float Timers[16];

    /// <summary>Values the goal's script keeps.</summary>
    [FieldOffset(0xF8)]
    [Source("AI Lua GetNumber and SetNumber of goals, constructor clears 0x100 bytes")]
    public fixed float Numbers[64];

    /// <summary>-1 failed, 0 running, 1 succeeded.</summary>
    [FieldOffset(0x1F8)]
    [Source("AI Lua GetLastResult")]
    public int LastResult;

    /// <summary>-1 failed, 0 running, 1 succeeded.</summary>
    [FieldOffset(0x1FC)]
    [Source("AI Lua GetLastSubGoalResult")]
    public int LastSubGoalResult;

    /// <summary>Seconds left to turn before the attack.</summary>
    [FieldOffset(0x22C)]
    [Source("AI Lua SetTimerForTurnBeforeAtk and IsFinishTimerForTurnBeforeAtk")]
    public float TurnBeforeAttackTimer;

    [FieldOffset(0x3D0)]
    [Source("5CECE0 stores it before the interrupt code; AI Lua IsInterruptSubGoalChanged compares it")]
    public int SubGoalCountBeforeInterrupt;

    [FieldOffset(0x3D8)]
    [Source("constructor 5CD180")]
    public EzActionExecCtrl EzActionControl;

    /// <summary>
    /// Bit 5: IsLifeEndSuccess. The goal succeeds when its life runs out (AI Lua SetLifeEndSuccess)<br/>
    /// Bit 6: IsManagementGoal (AI Lua SetManagementGoal)<br/>
    /// </summary>
    [FieldOffset(0x4A0)]
    public byte Flags_4A0;
    public readonly bool IsLifeEndSuccess => (Flags_4A0 >> 5 & 1) != 0;
    public readonly bool IsManagementGoal => (Flags_4A0 >> 6 & 1) != 0;
}
