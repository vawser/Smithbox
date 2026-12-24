using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xDC60. It has no vtable, so the game doesn't tell its name. Looks for ladders and keeps track of climbing.</summary>
[GameClass("CS::CSAiThink+DC60", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct AiLadderControl
{
    [FieldOffset(0x0)]
    [Source("constructor 2D8050")]
    public CSAiThink* AiThink;

    /// <summary>The ladder the character uses; -1 for none.</summary>
    [FieldOffset(0x18)]
    [Source("2DA960 stores the handle of the ladder it finds; 452520 reads it for the ladder module")]
    public long LadderHandle;

    /// <summary>Seconds between two searches; 0.7.</summary>
    [FieldOffset(0x24)]
    [Source("2DA960 looks for a ladder when SearchTimer reaches it")]
    public float SearchInterval;

    /// <summary>Seconds since the last search.</summary>
    [FieldOffset(0x28)]
    [Source("2DA960 counts it up")]
    public float SearchTimer;
}
