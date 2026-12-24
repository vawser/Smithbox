using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFeManImp points to at 0x82B0. It has no vtable, so the game doesn't tell its name. Clock shown on the HUD while time passes</summary>
[GameClass("CS::CSFeManImp+82B0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x69)]
public unsafe struct ClockView
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Seconds the clock takes to fade in or out</summary>
    [FieldOffset(0x38)]
    [Source("argument of ESD ShowClock and HideClock; about 2.47 for events")]
    public float FadeTime;

    /// <summary>Seconds since the clock began to fade in or out</summary>
    [FieldOffset(0x3C)]
    [Source("ESD ShowClock and HideClock reset it; the frame time is added each frame (842AB0)")]
    public float Time;

    /// <summary>What the clock is doing; 0 is showing, 1 is hiding</summary>
    [FieldOffset(0x40)]
    [Source("0 from ESD ShowClock and the fade-out step, 1 from HideClock and the fade-in step")]
    public int FadeType;

    /// <summary>True from the start of the turn until a while after the hands have reached the end time</summary>
    [FieldOffset(0x44)]
    [Source("set by 842AB0 until TurnDelay, TurnDuration and a time as long as EndTime have passed; the event step waits for it to clear (610D80)")]
    public bool IsTurning;

    /// <summary>Time of day the clock shows, in hours</summary>
    [FieldOffset(0x48)]
    [Source("result of 842AB0 between StartTime and EndTime, in hours")]
    public float ShownTime;

    /// <summary>Time of day the clock starts from, in hours</summary>
    [FieldOffset(0x4C)]
    [Source("current world time in hours when time begins to pass (60FC80)")]
    public float StartTime;

    /// <summary>Time of day the clock stops at, in hours</summary>
    [FieldOffset(0x50)]
    [Source("target of the interpolation, 24 is added when it is earlier (842AB0)")]
    public float EndTime;

    /// <summary>Seconds the clock takes to go from start to end</summary>
    [FieldOffset(0x54)]
    [Source("elapsed time minus TurnDelay is divided by it (842AB0)")]
    public float TurnDuration;

    /// <summary>Seconds before the clock begins to turn</summary>
    [FieldOffset(0x58)]
    [Source("the time stays at StartTime until this has passed (842AB0)")]
    public float TurnDelay;

    /// <summary>Seconds since the clock was told to turn</summary>
    [FieldOffset(0x60)]
    [Source("frame time is added; reset when IsTurnRequested is seen (842AB0)")]
    public float TurnTime;

    /// <summary>Current time of day in the world, in hours</summary>
    [FieldOffset(0x64)]
    [Source("written each frame from CSWorldAreaTime (842AB0)")]
    public float WorldTime;

    /// <summary>True to start turning the clock from StartTime to EndTime</summary>
    [FieldOffset(0x68)]
    [Source("set by the event step, resets TurnTime and is cleared (842AB0)")]
    public bool IsTurnRequested;
}
