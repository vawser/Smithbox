using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ResultTrackData points to at 0xA7C0. It has no vtable, so the game doesn't tell its name. Effects and relics of one player in an expedition.</summary>
[GameClass("CS::ResultTrackData+A7C0", Size = 0x27C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x27C)]
public unsafe struct ResultPlayerEffects
{
    /// <summary>Number of entries in PermanentBuffIds.</summary>
    [FieldOffset(0x0)]
    [Source("BE9FE0 counts it up, at most 60")]
    public ushort PermanentBuffCount;

    /// <summary>Number of entries in ActiveEffectIds.</summary>
    [FieldOffset(0x2)]
    [Source("BEACF0 counts it up, at most 40")]
    public ushort ActiveEffectCount;

    /// <summary>Lasting buffs the player collected.</summary>
    [FieldOffset(0x4)]
    [Source("BE9FE0 adds an effect that has a PermanentBuffParam row")]
    public fixed int PermanentBuffIds[60];

    /// <summary>SpEffects active on the player.</summary>
    [FieldOffset(0xF4)]
    [Source("BEACF0 lists the effects of the character again shortly after one changes")]
    public fixed int ActiveEffectIds[40];

    /// <summary>How often each entry of ActiveEffectIds is active.</summary>
    [FieldOffset(0x194)]
    [Source("BEACF0 counts up when the same effect is found again")]
    public fixed byte ActiveEffectStacks[40];

    /// <summary>First of the player's six relics.</summary>
    [FieldOffset(0x1BC)]
    [Source("BEA100 goes through 6 entries of 20h bytes")]
    public ResultRelic Relic1;
}
