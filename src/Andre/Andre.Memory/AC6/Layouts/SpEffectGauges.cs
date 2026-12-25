using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::SpecialEffect points to at 0x18. It has no vtable, so the game doesn't tell its name. Accumulator gauges of a character, filled by the SpEffects of state info 299 to 308</summary>
[GameClass("CS::SpecialEffect+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct SpEffectGauges
{
    /// <summary>The SpEffects the gauges belong to</summary>
    [FieldOffset(0x0)]
    [Source("96D070 asks it whether state info 299 and up is active")]
    public SpecialEffect* SpecialEffect;

    /// <summary>Gauge values, one for each state info from 299 to 308</summary>
    [FieldOffset(0x8)]
    [Source("96D070 sets a gauge to 0 when its state info isn't active and adds what state info 309 gives to the others")]
    public fixed int Values[10];

    /// <summary>Number of gauges, always 10</summary>
    [FieldOffset(0x38)]
    [Source("96D070 and the debug menu 96CF00 loop up to it")]
    public ulong ValueCount;

    /// <summary>SpEffect waiting to be applied by each gauge in the low half, or -1</summary>
    [FieldOffset(0x40)]
    [Source("96CD50 stores the over or under effect here through 655A71; 96D070 applies the low half as a SpEffect ID and clears it")]
    public fixed ulong PendingSpEffectIds[10];

    /// <summary>Number of entries in the pending list, always 10</summary>
    [FieldOffset(0x98)]
    [Source("96D070 loops up to it")]
    public ulong PendingCount;
}
