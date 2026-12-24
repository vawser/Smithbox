using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xDEE8. It has no vtable, so the game doesn't tell its name. Decides when the AI chooses its goals again.</summary>
[GameClass("CS::CSAiThink+DEE8", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct AiReplanning
{
    [FieldOffset(0x0)]
    [Source("constructor 2D6740")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("constructor; 2D68F0 calls it to choose new goals")]
    public CSIAiReplanningCtrlImpl* Callback;

    [FieldOffset(0x11)]
    [Source("AI Lua Replaning sets it; cleared when the goals are chosen")]
    public bool IsRequested;
}
