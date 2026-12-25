using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ResultTrackData points to at 0x24. It has no vtable, so the game doesn't tell its name. One circle of the Night's Tide.</summary>
[GameClass("CS::ResultTrackData+24", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct ResultPlayArea
{
    /// <summary>Day of the circle, 0 for Day 1.</summary>
    [FieldOffset(0x0)]
    [Source("BEA2A0; 691270 passes DayIndex of the circle; first part of the order of the entries")]
    public byte Day;

    /// <summary>Number of the circle on that day, from 0.</summary>
    [FieldOffset(0x1)]
    [Source("BEA2A0; 691270 passes which of the three circles of the day it is; second part of the order")]
    public byte Phase;

    /// <summary>Radius of the circle in metres.</summary>
    [FieldOffset(0x4)]
    [Source("BEA2A0 stores its float argument; 691270 passes Radius of the circle")]
    public float Radius;

    /// <summary>Middle of the circle on the map.</summary>
    [FieldOffset(0x8)]
    [Source("BEA2A0 converts the position with the world map (910080)")]
    public Vector2 Position;

    /// <summary>Time in the expedition when the circle was set, in milliseconds.</summary>
    [FieldOffset(0x10)]
    [Source("BEA2A0 stores PlayTime (212650)")]
    public uint StartTime;

    /// <summary>Time in the expedition when the circle has reached its size, in milliseconds.</summary>
    [FieldOffset(0x14)]
    [Source("691270 works out how long it takes until EndHour and EndMinute of the circle, 212650 adds that to PlayTime")]
    public uint EndTime;
}
