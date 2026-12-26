using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrAccumulateFireModule. Accumulator gauges of a character, filled by the SpEffects of state info 305 to 314</summary>
[GameClass("NS_SPRJ::CSChrAccumulateFireModule", Vtable = 0x2A71D40, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct SpEffectGauges
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Value of the first gauge, state info 305; the other nine follow, each 32 bytes further</summary>
    [FieldOffset(0x10)]
    [Source("B26930 adds to entry i, 32 bytes each, never below 0")]
    public int Gauge0Value;

    /// <summary>An "over" or "under" effect of the first gauge waits to be applied</summary>
    [FieldOffset(0x14)]
    [Source("B26D60 sets it with the effect, B26E50 clears it after applying the effect")]
    public bool Gauge0IsFirePending;

    /// <summary>Character the waiting effect of the first gauge is applied to</summary>
    [FieldOffset(0x18)]
    [Source("B26D60 copies it from the effect, B26E50 applies the effect to it")]
    public ChrIns* Gauge0Character;

    /// <summary>Character that caused the waiting effect of the first gauge</summary>
    [FieldOffset(0x20)]
    [Source("B26D60 copies it from the effect, B26E50 needs it to be set")]
    public ChrIns* Gauge0Applier;

    /// <summary>SpEffect waiting to be applied by the first gauge</summary>
    [FieldOffset(0x28)]
    [Source("B26D60 stores it, B26E50 applies it")]
    public int Gauge0SpEffectId;

    /// <summary>Number of gauges, always 10</summary>
    [FieldOffset(0x158)]
    [Source("debug menu B26A70 and update B26E50 walk this many entries")]
    public ulong ValueCount;
}
