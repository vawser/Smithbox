using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0x70. It has no vtable, so the game doesn't tell its name. One goal of an AI, with its sub goals. Goals form a tree.</summary>
[GameClass("CS::CSAiThink+70", Size = 0x3D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D0)]
public unsafe struct AiGoal
{
    [FieldOffset(0x0)]
    [Source("constructor 317AD0")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("318DC0 stores the goal it adds to; AI Lua AddLifeParentSubGoal reads the life of it")]
    public AiGoal* ParentGoal;

    [FieldOffset(0x10)]
    [Source("318DC0 stores the new goal in its parent")]
    public AiGoal* LastAddedSubGoal;

    /// <summary>Seconds until the goal ends; -1 for no limit.</summary>
    [FieldOffset(0x28)]
    [Source("AI Lua GetLife; 31AD80 counts it down")]
    public float Life;

    /// <summary>Seconds until the goal's script is updated again.</summary>
    [FieldOffset(0x2C)]
    [Source("31AD80 counts it down and takes a new time from the goal script")]
    public float TimeToUpdate;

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
    [Source("31A640 stores it and looks the script up with it; -1 marks a free goal")]
    public int GoalId;

    /// <summary>The code of the goal.</summary>
    [FieldOffset(0xA8)]
    [Source("31A640 looks it up by GoalId")]
    public CSGoalBase* Script;

    /// <summary>What happens when the goal fails.</summary>
    [FieldOffset(0xB4)]
    [Source("AI Lua SetFailedEndOption")]
    public int FailedEndOption;

    /// <summary>Seconds since the last frame.</summary>
    [FieldOffset(0xB8)]
    [Source("31AD80 stores its argument")]
    public float FrameTime;

    /// <summary>Seconds left on each timer of the goal.</summary>
    [FieldOffset(0xBC)]
    [Source("AI Lua GetTimer and SetTimer of goals")]
    public fixed float Timers[16];

    /// <summary>Values the goal's script keeps.</summary>
    [FieldOffset(0xFC)]
    [Source("AI Lua GetNumber and SetNumber of goals")]
    public fixed float Numbers[8];

    /// <summary>-1 failed, 0 running, 1 succeeded.</summary>
    [FieldOffset(0x11C)]
    [Source("AI Lua GetLastResult; 31AD80 stores it")]
    public int LastResult;

    /// <summary>-1 failed, 0 running, 1 succeeded.</summary>
    [FieldOffset(0x120)]
    [Source("AI Lua GetLastSubGoalResult; 31AD80 stores the result of the sub goals")]
    public int LastSubGoalResult;

    /// <summary>Seconds left to turn before the attack.</summary>
    [FieldOffset(0x150)]
    [Source("AI Lua SetTimerForTurnBeforeAtk and IsFinishTimerForTurnBeforeAtk")]
    public float TurnBeforeAttackTimer;

    [FieldOffset(0x2F8)]
    [Source("31A440 stores it before the interrupt code; AI Lua IsInterruptSubGoalChanged compares it")]
    public int SubGoalCountBeforeInterrupt;

    [FieldOffset(0x300)]
    [Source("constructor")]
    public EzActionExecCtrl EzActionControl;

    /// <summary>
    /// Bit 1: IsActivated (318A00 sets it when it runs the goal's Activate code)<br/>
    /// Bit 4: IsLifeEndSuccess. The goal succeeds when its life runs out (AI Lua SetLifeEndSuccess)<br/>
    /// Bit 5: IsManagementGoal (AI Lua SetManagementGoal)<br/>
    /// </summary>
    [FieldOffset(0x3C8)]
    public byte Flags_3C8;
    public readonly bool IsActivated => (Flags_3C8 >> 1 & 1) != 0;
    public readonly bool IsLifeEndSuccess => (Flags_3C8 >> 4 & 1) != 0;
    public readonly bool IsManagementGoal => (Flags_3C8 >> 5 & 1) != 0;

    /// <summary>Who added the goal: 0 normal script code, 1 an interrupt, 2 the game itself.</summary>
    [FieldOffset(0x3CC)]
    [Source("318DC0 copies CSAiThink.GoalAddSource")]
    public int AddSource;
}
