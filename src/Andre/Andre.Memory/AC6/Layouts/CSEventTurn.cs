using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrTurnModule points to at 0xC4. It has no vtable, so the game doesn't tell its name. Turn to an angle over a time</summary>
[GameClass("CS::CSChrTurnModule+C4", Size = 0x1C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct CSEventTurn
{
    /// <summary>The animation event is active in this update.</summary>
    [FieldOffset(0x0)]
    [Source("time act event 727 sets it (8FB430); 8FBD20 clears it at its end")]
    public bool IsRequested;

    /// <summary>The turn starts in this update.</summary>
    [FieldOffset(0x1)]
    [Source("time act event 727 sets it (8FB430) and sets Duration only with it; 8FBD20 takes the start and end angle when it is set")]
    public bool IsStarting;

    /// <summary>Time in seconds the turn takes.</summary>
    [FieldOffset(0x4)]
    [Source("time act event 727 sets it (8FB430); 8FBD20 divides Time by it")]
    public float Duration;

    /// <summary>Seconds since the turn started.</summary>
    [FieldOffset(0x8)]
    [Source("time act event 727 sets it (8FB430); 8FBD20 adds the frame time to it")]
    public float Time;

    /// <summary>The turn is running.</summary>
    [FieldOffset(0xC)]
    [Source("8FBD20 copies IsRequested into it")]
    public bool IsActive;

    /// <summary>The turn was running in the last update.</summary>
    [FieldOffset(0xD)]
    [Source("8FBD20 copies IsActive into it before the change")]
    public bool WasActive;

    /// <summary>Direction of the character at the start in radians.</summary>
    [FieldOffset(0x10)]
    [Source("8FBD20 takes the character's own turn from 739BC0 when the turn starts")]
    public float StartAngle;

    /// <summary>Direction the character ends up in, in radians.</summary>
    [FieldOffset(0x14)]
    [Source("8FBD20 takes the angle of the AI's target entry 66 plus half a turn when the turn starts")]
    public float EndAngle;

    /// <summary>Direction for this update in radians.</summary>
    [FieldOffset(0x18)]
    [Source("8FBD20 blends it from StartAngle to EndAngle with a sine curve")]
    public float CurrentAngle;
}
