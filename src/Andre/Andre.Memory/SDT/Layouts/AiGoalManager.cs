using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x40. It has no vtable, so the game doesn't tell its name. The logic script and the goals of one AI.</summary>
[GameClass("NS_SPRJ::SprjAiThink+40", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiGoalManager
{
    [FieldOffset(0x0)]
    [Source("constructor 5AD1D0")]
    public CSAiThink* AiThink;

    /// <summary>Points to the param row ID, with the row 8 bytes after it.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 5AD1D0 stores the address of SprjAiThink.NpcThinkParamId")]
    public nint NpcThinkParam;

    /// <summary>The 32 goals this AI can use.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 5AD1D0 allocates 0x9700 bytes for 32 goals")]
    public AiGoal* Goals;

    /// <summary>The logic script of the AI.</summary>
    [FieldOffset(0x18)]
    [Source("5AD450 looks NpcThinkParam.logicId up in the AI scripts")]
    public nint LogicScript;

    /// <summary>First goal; the others are its sub goals.</summary>
    [FieldOffset(0x20)]
    [Source("AI Lua GetTopGoal")]
    public AiGoal* TopGoal;
}
