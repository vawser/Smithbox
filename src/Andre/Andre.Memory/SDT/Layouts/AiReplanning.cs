using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xAE78. It has no vtable, so the game doesn't tell its name. Decides when the AI chooses its goals again.</summary>
[GameClass("NS_SPRJ::SprjAiThink+AE78", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct AiReplanning
{
    [FieldOffset(0x0)]
    [Source("constructor 5AB500")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("constructor 5AB500; 5AB6D0 calls it to choose new goals")]
    public CSIAiReplanningCtrlImpl* Callback;

    [FieldOffset(0x11)]
    [Source("AI Lua Replanning sets it; cleared when the goals are chosen")]
    public bool IsRequested;
}
