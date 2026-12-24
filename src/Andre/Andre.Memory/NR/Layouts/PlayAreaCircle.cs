using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldPlayAreaManagerImp points to at 0x38. It has no vtable, so the game doesn't tell its name. One circle of the Night's Tide. The area shrinks from the circle before it to this one between the start and the end time.</summary>
[GameClass("CS::WorldPlayAreaManagerImp+38", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct PlayAreaCircle
{
    /// <summary>First part (AA) of the map ID the centre is relative to, 0 for an unused circle.</summary>
    [FieldOffset(0x0)]
    [Source("6917C0 copies it; 696170 builds a map ID from the first four bytes")]
    public byte MapAreaNo;

    /// <summary>Second part (BB) of the map ID.</summary>
    [FieldOffset(0x1)]
    [Source("6917C0 copies it")]
    public byte MapGridX;

    /// <summary>Third part (CC) of the map ID.</summary>
    [FieldOffset(0x2)]
    [Source("6917C0 copies it")]
    public byte MapGridZ;

    /// <summary>Last part (DD) of the map ID.</summary>
    [FieldOffset(0x3)]
    [Source("6917C0 sets 0; 696170 uses it as the last part of the map ID")]
    public byte MapIndex;

    /// <summary>Centre of the circle, relative to the map tile.</summary>
    [FieldOffset(0x4)]
    [Source("6917C0 copies X and Z and sets Y to 230")]
    public Vector3 Center;

    /// <summary>Radius in metres.</summary>
    [FieldOffset(0x10)]
    [Source("6917C0 copies it; 696170 blends it into CircleRadius")]
    public float Radius;

    /// <summary>Hour when the shrinking to this circle starts.</summary>
    [FieldOffset(0x14)]
    [Source("696170 compares the clock with StartHour * 60 + StartMinute")]
    public byte StartHour;

    /// <summary>Minute when the shrinking to this circle starts.</summary>
    [FieldOffset(0x15)]
    [Source("696170 compares the clock with it")]
    public byte StartMinute;

    /// <summary>Hour when the circle has reached this size.</summary>
    [FieldOffset(0x16)]
    [Source("696170 compares the clock with EndHour * 60 + EndMinute; 0:00 counts as 24:00")]
    public byte EndHour;

    /// <summary>Minute when the circle has reached this size.</summary>
    [FieldOffset(0x17)]
    [Source("696170 compares the clock with it")]
    public byte EndMinute;

    /// <summary>SpEffect that players outside get in this phase, -1 for none.</summary>
    [FieldOffset(0x18)]
    [Source("696170 gives it to every player outside")]
    public int OutsideSpEffectId;

    /// <summary>Day of the circle: 0 Day 1, 1 Day 2.</summary>
    [FieldOffset(0x1C)]
    [Source("68C990 writes the number of the day; 696170 copies it to the manager")]
    public byte DayIndex;
}
