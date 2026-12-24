using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xDE68. It has no vtable, so the game doesn't tell its name. Decides when the AI chooses its goals again.</summary>
[GameClass("CS::CSAiThink+DE68", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct AiReplanning
{
    [FieldOffset(0x0)]
    [Source("2851E0")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("2851E0 calls it to choose new goals")]
    public CSIAiReplanningCtrlImpl* Callback;

    [FieldOffset(0x11)]
    [Source("2851E0 clears it when the goals are chosen")]
    public bool IsRequested;
}
