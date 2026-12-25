using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x50. It has no vtable, so the game doesn't tell its name. The logic script and the goals of one AI.</summary>
[GameClass("CS::CSAiThink+50", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiGoalManager
{
    [FieldOffset(0x0)]
    [Source("constructor 55AA70")]
    public CSAiThink* AiThink;

    /// <summary>Points to the param row ID, with the row 8 bytes after it.</summary>
    [FieldOffset(0x8)]
    [Source("55AD20 and 55B180 read logicId through it")]
    public nint NpcThinkParam;

    /// <summary>The 32 goals this AI can use, 0x5B0 bytes each.</summary>
    [FieldOffset(0x10)]
    [Source("55AA70 allocates 0xB600 bytes")]
    public nint Goals;

    /// <summary>The logic script of the AI.</summary>
    [FieldOffset(0x18)]
    [Source("55B180 stores what CSWorldAiManager finds for logicId")]
    public nint LogicScript;

    /// <summary>First goal; the others are its sub goals.</summary>
    [FieldOffset(0x20)]
    [Source("AI Lua GetTopGoal and IsActiveGoal")]
    public AiGoal* TopGoal;
}
