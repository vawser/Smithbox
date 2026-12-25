using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSPersCam points to at 0x50. It has no vtable, so the game doesn't tell its name. A number that moves smoothly to a new value, either at a rate or in a fixed time</summary>
[GameClass("CS::CSPersCam+50", Size = 0x24)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct BlendedFloat
{
    /// <summary>How the value moves: 0 at a rate, 1 in a fixed time</summary>
    [FieldOffset(0x0)]
    [Source("6F0350 returns RateValue for 0 and TimedValue for 1; 6F03D0 takes over the kind it is given")]
    public byte BlendKind;

    /// <summary>Value the timed blend started from</summary>
    [FieldOffset(0x4)]
    [Source("6F04B0, called for the part from here on by 6F03D0, stores the value of the moment when a new target comes in")]
    public float TimedStart;

    /// <summary>Value now, for blends in a fixed time</summary>
    [FieldOffset(0x8)]
    [Source("6F0350 returns it for the kind 1")]
    public float TimedValue;

    /// <summary>Value the timed blend goes to</summary>
    [FieldOffset(0xC)]
    [Source("6F04B0 stores the new target here")]
    public float TimedTarget;

    /// <summary>Target asked for last; another one starts a new blend</summary>
    [FieldOffset(0x10)]
    [Source("6F04B0 compares the wanted value with it and starts a new blend when they differ")]
    public float LastTarget;

    /// <summary>Seconds since the timed blend started</summary>
    [FieldOffset(0x14)]
    [Source("6F04B0 clears it for a new target and adds the frame time up to TimedDuration")]
    public float TimedTime;

    /// <summary>Seconds the timed blend takes</summary>
    [FieldOffset(0x18)]
    [Source("6F04B0 stores its argument, the blend time")]
    public float TimedDuration;

    /// <summary>Value now, for blends at a rate</summary>
    [FieldOffset(0x1C)]
    [Source("6F0350 returns it for the kind 0")]
    public float RateValue;
}
