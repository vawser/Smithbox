using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x4900. It has no vtable, so the game doesn't tell its name. Progress on the patrol route.</summary>
[GameClass("CS::CSAiThink+4900", Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct AiMovePoints
{
    [FieldOffset(0x8)]
    [Source("constructor 636430")]
    public CSAiThink* AiThink;

    [FieldOffset(0x10)]
    [Source("5214F0 reads it; -1 when there is no route")]
    public int CurrentPointIndex;

    /// <summary>Point the character came from.</summary>
    [FieldOffset(0x14)]
    [Source("5214F0 reads it; -1 at first")]
    public int PreviousPointIndex;
}
