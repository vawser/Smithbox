using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xCC. It has no vtable, so the game doesn't tell its name. A script timer that has a number as its name.</summary>
[GameClass("CS::CSAiThink+CC", Size = 0xC)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct AiIdTimer
{
    /// <summary>Number of the timer; -1 when unused.</summary>
    [FieldOffset(0x0)]
    [Source("same use as in ER, function 276D10")]
    public int Id;

    /// <summary>Seconds since the start.</summary>
    [FieldOffset(0x4)]
    [Source("276D10 counts it up")]
    public float Time;

    /// <summary>Seconds since a script used the timer.</summary>
    [FieldOffset(0x8)]
    [Source("276D10 counts it up")]
    public float TimeSinceUse;
}
