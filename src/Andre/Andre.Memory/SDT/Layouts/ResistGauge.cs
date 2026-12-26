using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ResistGaugeMenuManImpl points to at 0x8. It has no vtable, so the game doesn't tell its name. Gauge of a status build-up of the player</summary>
[GameClass("NS_SPRJ::ResistGaugeMenuManImpl+8", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct ResistGauge
{
    /// <summary>Next gauge; null in the last one</summary>
    [FieldOffset(0x0)]
    [Source("walked in 8BAB60")]
    public ResistGauge* Next;

    /// <summary>Which status the gauge is for, 0 to 4</summary>
    [FieldOffset(0x8)]
    [Source("8BA880 goes over five statuses and 8BAB60 looks a gauge up by it")]
    public int StatusIndex;

    /// <summary>Resistance that is left; the status starts at 0</summary>
    [FieldOffset(0x14)]
    [Source("8BA880 hands over the current resistance of the player; the gauge fills as it goes down (8BAB60)")]
    public float Remaining;

    /// <summary>Full resistance of the player</summary>
    [FieldOffset(0x18)]
    [Source("8BA880 hands over the full resistance of the player; no gauge is made while Remaining isn't below it (8BAB60)")]
    public float Max;

    /// <summary>Seconds the gauge still stays while the status is active</summary>
    [FieldOffset(0x1C)]
    [Source("8BAB60 takes the frame time off while the status is active")]
    public float TimeLeft;

    /// <summary>True while the player suffers from the status</summary>
    [FieldOffset(0x22)]
    [Source("bit of the active statuses in the player data (8BA880), stored in 8BAB60")]
    public bool IsStatusActive;
}
