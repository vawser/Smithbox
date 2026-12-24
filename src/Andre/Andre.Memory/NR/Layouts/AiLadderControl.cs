using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xDBE0. It has no vtable, so the game doesn't tell its name. Looks for ladders and keeps track of climbing.</summary>
[GameClass("CS::CSAiThink+DBE0", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct AiLadderControl
{
    [FieldOffset(0x0)]
    [Source("constructor 286A80")]
    public CSAiThink* AiThink;

    /// <summary>The ladder the character uses; -1 for none.</summary>
    [FieldOffset(0x18)]
    [Source("2897D0 stores the handle of the ladder it finds")]
    public long LadderHandle;

    /// <summary>Seconds between two searches.</summary>
    [FieldOffset(0x24)]
    [Source("2897D0 looks for a ladder when SearchTimer reaches it")]
    public float SearchInterval;

    /// <summary>Seconds since the last search.</summary>
    [FieldOffset(0x28)]
    [Source("2897D0 counts it up")]
    public float SearchTimer;
}
