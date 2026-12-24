using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldPlayAreaManagerImp points to at 0x4F0. It has no vtable, so the game doesn't tell its name. Result of placing one circle, as the placement task gives it.</summary>
[GameClass("CS::WorldPlayAreaManagerImp+4F0", Size = 0x2C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C)]
public unsafe struct PlacedPlayAreaCircle
{
    /// <summary>Radius in metres.</summary>
    [FieldOffset(0x0)]
    [Source("6917C0 copies it to the radius of the circle")]
    public float Radius;

    /// <summary>X of the centre on the whole map, from a fixed reference tile.</summary>
    [FieldOffset(0x4)]
    [Source("68C990 works it out as tile difference * 256 + 128 + PosX")]
    public float WorldPosX;

    /// <summary>Z of the centre on the whole map, from a fixed reference tile.</summary>
    [FieldOffset(0x8)]
    [Source("68C990 works it out as tile difference * 256 + 128 + PosZ")]
    public float WorldPosZ;

    /// <summary>X of the centre, relative to the map tile.</summary>
    [FieldOffset(0xC)]
    [Source("6917C0 copies it to the centre of the circle")]
    public float PosX;

    /// <summary>Z of the centre, relative to the map tile.</summary>
    [FieldOffset(0x10)]
    [Source("6917C0 copies it to the centre of the circle")]
    public float PosZ;

    /// <summary>First part (AA) of the map ID.</summary>
    [FieldOffset(0x14)]
    [Source("6917C0 copies it to the circle")]
    public byte MapAreaNo;

    /// <summary>Second part (BB) of the map ID.</summary>
    [FieldOffset(0x15)]
    [Source("6917C0 copies it to the circle")]
    public byte MapGridX;

    /// <summary>Third part (CC) of the map ID.</summary>
    [FieldOffset(0x16)]
    [Source("6917C0 copies it to the circle")]
    public byte MapGridZ;

    /// <summary>Hour when the shrinking to this circle starts.</summary>
    [FieldOffset(0x17)]
    [Source("6917C0 copies it to the circle")]
    public byte StartHour;

    /// <summary>Minute when the shrinking to this circle starts.</summary>
    [FieldOffset(0x18)]
    [Source("6917C0 copies it to the circle")]
    public byte StartMinute;

    /// <summary>Hour when the circle has reached this size.</summary>
    [FieldOffset(0x19)]
    [Source("6917C0 copies it to the circle")]
    public byte EndHour;

    /// <summary>Minute when the circle has reached this size.</summary>
    [FieldOffset(0x1A)]
    [Source("6917C0 copies it to the circle")]
    public byte EndMinute;

    /// <summary>SpEffect that players outside get.</summary>
    [FieldOffset(0x1C)]
    [Source("6917C0 copies it to the circle")]
    public int OutsideSpEffectId;

    /// <summary>Event flag of the Day 1 play area.</summary>
    [FieldOffset(0x20)]
    [Source("68C990 copies the manager's Day1EventFlagId")]
    public int Day1EventFlagId;

    /// <summary>Event flag of the Day 2 play area.</summary>
    [FieldOffset(0x24)]
    [Source("68C990 copies the manager's Day2EventFlagId")]
    public int Day2EventFlagId;
}
