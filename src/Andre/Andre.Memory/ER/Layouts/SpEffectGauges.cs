using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::SpecialEffect points to at 0x18. It has no vtable, so the game doesn't tell its name. Accumulator gauges of a character, filled by the SpEffects of state info 303 to 312 and 506</summary>
[GameClass("CS::SpecialEffect+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct SpEffectGauges
{
    /// <summary>The SpEffects the gauges belong to</summary>
    [FieldOffset(0x0)]
    [Source("4FEF00 stores its owner; the getters ask it for state 303 and up")]
    public SpecialEffect* SpecialEffect;

    /// <summary>Gauge values, one for each state info from 303 to 312</summary>
    [FieldOffset(0x8)]
    [Source("4FF020 adds to entry i, never below 0")]
    public fixed int Values[10];

    /// <summary>Number of gauges, always 10</summary>
    [FieldOffset(0x38)]
    [Source("fixed vector size checked by 4FF020, set to 10")]
    public ulong ValueCount;

    /// <summary>SpEffect waiting to be applied by each gauge, or -1</summary>
    [FieldOffset(0x40)]
    [Source("4FF300 stores the over or under effect here, -1 for none")]
    public fixed int PendingSpEffectIds[10];

    /// <summary>Number of entries in the pending list, always 10</summary>
    [FieldOffset(0x70)]
    [Source("fixed vector size, set to 10")]
    public ulong PendingCount;

    /// <summary>Value of the extra gauge, used by state info 506</summary>
    [FieldOffset(0x78)]
    [Source("4FF2D0 returns it while state 506 is active")]
    public int SpecialValue;

    /// <summary>SpEffect waiting to be applied by the extra gauge, or -1</summary>
    [FieldOffset(0x7C)]
    [Source("4FF360 writes it, set to -1 at the start")]
    public int SpecialPendingSpEffectId;
}
