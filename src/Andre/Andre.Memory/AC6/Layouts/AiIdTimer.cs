using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x36C. It has no vtable, so the game doesn't tell its name. A script timer that has a number as its name.</summary>
[GameClass("CS::CSAiThink+36C", Size = 0xC)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct AiIdTimer
{
    /// <summary>Number of the timer; -1 when unused.</summary>
    [FieldOffset(0x0)]
    [Source("525670 skips entries with -1")]
    public int Id;

    /// <summary>Seconds since the start.</summary>
    [FieldOffset(0x4)]
    [Source("525670 counts it up")]
    public float Time;

    /// <summary>Seconds since a script used the timer.</summary>
    [FieldOffset(0x8)]
    [Source("525670 counts it up")]
    public float TimeSinceUse;
}
