using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xBC. It has no vtable, so the game doesn't tell its name. A script timer that has a number as its name.</summary>
[GameClass("NS_SPRJ::SprjAiThink+BC", Size = 0xC)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct AiIdTimer
{
    /// <summary>Number of the timer; -1 when unused.</summary>
    [FieldOffset(0x0)]
    [Source("AI Lua StartIdTimer searches it")]
    public int Id;

    /// <summary>Seconds since the start.</summary>
    [FieldOffset(0x4)]
    [Source("608990 counts it up")]
    public float Time;

    /// <summary>Seconds since a script used the timer.</summary>
    [FieldOffset(0x8)]
    [Source("608990 counts it up beside Time")]
    public float TimeSinceUse;
}
