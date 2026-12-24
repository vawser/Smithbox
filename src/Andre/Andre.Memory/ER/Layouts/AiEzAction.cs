using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xE958. It has no vtable, so the game doesn't tell its name. An action that is asked for again until its time runs out.</summary>
[GameClass("CS::CSAiThink+E958", Size = 0x8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct AiEzAction
{
    /// <summary>Seconds left; 0 for none, below 0 for no time limit.</summary>
    [FieldOffset(0x0)]
    [Source("AI Lua DoEzAction; 2DAF00 counts it down")]
    public float RemainingTime;

    /// <summary>-1 for none.</summary>
    [FieldOffset(0x4)]
    [Source("AI Lua DoEzAction; 2DAF00 asks for it each frame")]
    public int ActionId;
}
