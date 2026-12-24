using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0x70. It has no vtable, so the game doesn't tell its name. One goal of an AI, with its sub goals. Goals form a tree.</summary>
[GameClass("CS::CSAiThink+70", Size = 0x3D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D0)]
public unsafe struct AiGoal
{
    [FieldOffset(0x0)]
    [Source("same use as in ER, function 2D11C0")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("same use as in ER, function 2D11C0")]
    public AiGoal* ParentGoal;

    /// <summary>The sub goal that was added last.</summary>
    [FieldOffset(0x10)]
    [Source("2CFCE0 stores a new sub goal here and this goal as its ParentGoal")]
    public AiGoal* LastAddedSubGoal;

    /// <summary>Seconds until the goal ends; -1 for no limit.</summary>
    [FieldOffset(0x28)]
    [Source("2D11C0 counts it down")]
    public float Life;

    /// <summary>Seconds until the goal's script is updated again.</summary>
    [FieldOffset(0x2C)]
    [Source("2D11C0 counts it down and takes a new time from 2D4FB0")]
    public float TimeToUpdate;

    [FieldOffset(0x58)]
    [Source("AI Lua GetSubGoalNum 2CB9A0")]
    public long SubGoalCount;

    /// <summary>The first 8 parameters of the goal.</summary>
    [FieldOffset(0x60)]
    [Source("2D0960 reads parameters 0 to 7 here")]
    public fixed float Params[8];

    /// <summary>Parameters after the first 8, floats.</summary>
    [FieldOffset(0x88)]
    [Source("2D0960 reads parameters 8 and up here")]
    public nint ExtraParamsBegin;

    [FieldOffset(0x90)]
    [Source("end of the same vector")]
    public nint ExtraParamsEnd;

    /// <summary>Number of the goal, as in the scripts' REGISTER_GOAL; -1 marks a free goal.</summary>
    [FieldOffset(0xA0)]
    [Source("2D03D0 stores it, 2D0C40 tests it for a free goal")]
    public int GoalId;

    /// <summary>The code of the goal.</summary>
    [FieldOffset(0xA8)]
    [Source("2D11C0 calls it, 2D4FB0 takes the update time from it")]
    public CSGoalBase* Script;

    /// <summary>What happens when the goal fails.</summary>
    [FieldOffset(0xB4)]
    [Source("2D0DF0")]
    public int FailedEndOption;

    /// <summary>Seconds since the last frame.</summary>
    [FieldOffset(0xB8)]
    [Source("2D11C0 stores its argument")]
    public float FrameTime;

    /// <summary>Seconds left on each timer of the goal.</summary>
    [FieldOffset(0xBC)]
    [Source("AI Lua GetTimer of goals, 2CB9F0")]
    public fixed float Timers[16];

    /// <summary>Values the goal's script keeps.</summary>
    [FieldOffset(0xFC)]
    [Source("AI Lua GetNumber 2CB930 and SetNumber 2CBAB0 of goals")]
    public fixed float Numbers[8];

    /// <summary>-1 failed, 0 running, 1 succeeded.</summary>
    [FieldOffset(0x11C)]
    [Source("2D1FD0 stores it")]
    public int LastResult;

    /// <summary>-1 failed, 0 running, 1 succeeded.</summary>
    [FieldOffset(0x120)]
    [Source("2D11C0 stores the result of the sub goals")]
    public int LastSubGoalResult;

    /// <summary>Seconds left to turn before the attack.</summary>
    [FieldOffset(0x150)]
    [Source("AI Lua IsFinishTimerForTurnBeforeAtk 2CBA00 and SetTimerForTurnBeforeAtk 2CBBF0")]
    public float TurnBeforeAttackTimer;

    /// <summary>Number of sub goals when the last interrupt code started.</summary>
    [FieldOffset(0x2F8)]
    [Source("AI Lua IsInterruptSubGoalChanged (2CBA20, 2D0B90) compares it with the number of sub goals now")]
    public int SubGoalCountBeforeInterrupt;

    [FieldOffset(0x300)]
    [Source("constructor calls 28AD30")]
    public EzActionExecCtrl EzActionControl;

    /// <summary>
    /// Bit 1: IsActivated (the goal code tests bit value 2 before it runs the Activate code)<br/>
    /// Bit 4: IsLifeEndSuccess. The goal succeeds when its life runs out (AI Lua SetLifeEndSuccess 2CBA80)<br/>
    /// Bit 5: IsManagementGoal (AI Lua SetManagementGoal 2CBAA0)<br/>
    /// </summary>
    [FieldOffset(0x3C8)]
    public byte Flags_3C8;
    public readonly bool IsActivated => (Flags_3C8 >> 1 & 1) != 0;
    public readonly bool IsLifeEndSuccess => (Flags_3C8 >> 4 & 1) != 0;
    public readonly bool IsManagementGoal => (Flags_3C8 >> 5 & 1) != 0;

    /// <summary>Who added the goal: 0 normal script code, 1 an interrupt, 2 the game itself.</summary>
    [FieldOffset(0x3CC)]
    [Source("2D0BC8 compares it with 1")]
    public int AddSource;
}
