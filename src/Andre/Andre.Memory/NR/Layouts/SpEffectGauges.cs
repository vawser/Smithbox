using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::SpecialEffect points to at 0x18. It has no vtable, so the game doesn't tell its name. Accumulator gauges of a character, filled by the SpEffects of state info 303 to 312</summary>
[GameClass("CS::SpecialEffect+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x190)]
public unsafe struct SpEffectGauges
{
    /// <summary>The SpEffects the gauges belong to</summary>
    [FieldOffset(0x0)]
    [Source("same use as in ER, function 50E680")]
    public SpecialEffect* SpecialEffect;

    /// <summary>Gauge values, one for each state info from 303 to 312</summary>
    [FieldOffset(0x8)]
    [Source("50E240 adds to entry i, never below 0")]
    public fixed int Values[10];

    /// <summary>Number of gauges, always 10</summary>
    [FieldOffset(0x38)]
    [Source("fixed vector size checked by 50E240, set to 10")]
    public ulong ValueCount;

    /// <summary>Number of lists of waiting SpEffects, one for each gauge</summary>
    [FieldOffset(0x188)]
    [Source("50E680 walks this many lists of 32 bytes from +40 and applies each effect in them")]
    public ulong PendingCount;
}
