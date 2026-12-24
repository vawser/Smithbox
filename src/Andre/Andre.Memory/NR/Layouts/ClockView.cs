using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ClockViewModel. Clock shown on the HUD while time passes</summary>
[GameClass("CS::ClockViewModel", Vtable = 0x2C47608, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct ClockView
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Seconds the clock takes to fade in or out</summary>
    [FieldOffset(0x38)]
    [Source("argument of ESD ShowClock and HideClock (FDEE30); about 2.47 for events (621610)")]
    public float FadeTime;

    /// <summary>Seconds since the clock began to fade in or out</summary>
    [FieldOffset(0x3C)]
    [Source("the frame time is added each frame (8B1CF0), FDEE30 and 621610 reset it")]
    public float Time;

    /// <summary>What the clock is doing; 0 is showing, 1 is hiding</summary>
    [FieldOffset(0x40)]
    [Source("0 from the event step (621610), 1 from the constructor (74936F4)")]
    public int FadeType;

    /// <summary>True while the clock moves and shortly after</summary>
    [FieldOffset(0x44)]
    [Source("set while TurnTime is below the end of the turn (8B1DF1); the event step waits for it to clear (621AD0); stays set for a while after the end time is reached")]
    public bool IsTurning;

    /// <summary>Time of day the clock shows, in hours</summary>
    [FieldOffset(0x48)]
    [Source("result of 8B1CF0: from StartTime to EndTime while turning, then the time of the world")]
    public float ShownTime;

    /// <summary>Time of day the clock starts from, in hours</summary>
    [FieldOffset(0x4C)]
    [Source("the time stays here until TurnDelay has passed (8B1CF0)")]
    public float StartTime;

    /// <summary>Time of day the clock stops at, in hours</summary>
    [FieldOffset(0x50)]
    [Source("target of the interpolation, 24 is added when it is earlier (8B1CF0)")]
    public float EndTime;

    /// <summary>Seconds the clock takes to go from start to end</summary>
    [FieldOffset(0x54)]
    [Source("copied from clockMoveTimeS (621610); elapsed time minus TurnDelay is divided by it (8B1CF0)")]
    public float TurnDuration;

    /// <summary>Seconds before the clock begins to turn</summary>
    [FieldOffset(0x58)]
    [Source("copied from clockStartupDelayS (621610)")]
    public float TurnDelay;

    /// <summary>Seconds the clock is meant to stay after it stopped</summary>
    [FieldOffset(0x5C)]
    [Source("copied from clockFinishDelayS (621610); nothing found reads it here")]
    public float FinishDelay;

    /// <summary>Seconds since the clock was told to turn</summary>
    [FieldOffset(0x60)]
    [Source("frame time is added; reset when IsTurnRequested is seen (8B1CF0)")]
    public float TurnTime;

    /// <summary>Time of day in the world now, in hours</summary>
    [FieldOffset(0x64)]
    [Source("copied from the world time every frame (8B1D26)")]
    public float WorldTime;

    /// <summary>True to start turning the clock from StartTime to EndTime</summary>
    [FieldOffset(0x68)]
    [Source("set by the event step (621610), resets TurnTime and is cleared (8B1CF0)")]
    public bool IsTurnRequested;
}
