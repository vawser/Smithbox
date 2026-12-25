using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::ChrFollowCamACV points to at 0x348. It has no vtable, so the game doesn't tell its name. A number that moves to a new value in a fixed time</summary>
[GameClass("CS::ChrFollowCamACV+348", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct TimedFloat
{
    /// <summary>Value the blend started from</summary>
    [FieldOffset(0x0)]
    [Source("6F04B0 stores the value of the moment when a new target comes in")]
    public float Start;

    /// <summary>Value now</summary>
    [FieldOffset(0x4)]
    [Source("6E91A0 reads it after the update")]
    public float Value;

    /// <summary>Value the blend goes to</summary>
    [FieldOffset(0x8)]
    [Source("6F04B0 stores the new target here")]
    public float Target;

    /// <summary>Target asked for last; another one starts a new blend</summary>
    [FieldOffset(0xC)]
    [Source("6F04B0 compares the wanted value with it")]
    public float LastTarget;

    /// <summary>Seconds since the blend started</summary>
    [FieldOffset(0x10)]
    [Source("6F04B0 clears it for a new target and adds the frame time up to Duration")]
    public float Time;

    /// <summary>Seconds the blend takes</summary>
    [FieldOffset(0x14)]
    [Source("6F04B0 stores its argument")]
    public float Duration;
}
