using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xCC. It has no vtable, so the game doesn't tell its name. A script timer that has a number as its name.</summary>
[GameClass("CS::CSAiThink+CC", Size = 0xC)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct AiIdTimer
{
    /// <summary>Number of the timer; -1 when unused.</summary>
    [FieldOffset(0x0)]
    [Source("AI Lua StartIdTimer searches it")]
    public int Id;

    /// <summary>Seconds since the start.</summary>
    [FieldOffset(0x4)]
    [Source("2C6F90 counts it up")]
    public float Time;

    /// <summary>Seconds since a script used the timer.</summary>
    [FieldOffset(0x8)]
    [Source("2C6F90 counts it up, starting or reading the timer sets it to 0")]
    public float TimeSinceUse;
}
