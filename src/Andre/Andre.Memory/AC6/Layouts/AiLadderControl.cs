using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x37E0. It has no vtable, so the game doesn't tell its name. Looks for ladders and keeps track of climbing.</summary>
[GameClass("CS::CSAiThink+37E0", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct AiLadderControl
{
    [FieldOffset(0x0)]
    [Source("constructor 55DFC0")]
    public CSAiThink* AiThink;

    /// <summary>The ladder the character uses; -1 for none.</summary>
    [FieldOffset(0x18)]
    [Source("5615D0 stores the ladder it found near the character; -1 for none")]
    public long LadderHandle;

    /// <summary>Seconds between two searches; 0.7.</summary>
    [FieldOffset(0x24)]
    [Source("5615D0 searches again when SearchTimer reaches it")]
    public float SearchInterval;

    /// <summary>Seconds since the last search.</summary>
    [FieldOffset(0x28)]
    [Source("5615D0 counts it up and clears it")]
    public float SearchTimer;
}
