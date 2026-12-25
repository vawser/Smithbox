using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSSoundImp points to at 0x208. It has no vtable, so the game doesn't tell its name. Casts rays around the player and tells Wwise which ground materials (default, grass, water, swamp, magma) lie in five zones</summary>
[GameClass("CS::CSSoundImp+208")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7148)]
public unsafe struct SoundMaterialProbe
{
    /// <summary>Whether the probe is running</summary>
    [FieldOffset(0x8)]
    [Source("set by start, cleared by stop; the update returns without it")]
    public bool IsStarted;

    /// <summary>Whether the probe may run</summary>
    [FieldOffset(0x9)]
    [Source("the update returns without it")]
    public bool IsEnabled;

    /// <summary>Whether there is no low ceiling above the player</summary>
    [FieldOffset(0xA)]
    [Source("+44 >= +48; picks the wide ray angles")]
    public bool IsOpenOverhead;

    /// <summary>Collision filter of the rays</summary>
    [FieldOffset(0xC)]
    [Source("0x5D, passed to the physics ray cast")]
    public int CollisionFilter;

    /// <summary>Length of the ground rays in metres</summary>
    [FieldOffset(0x10)]
    [Source("F02050 multiplies the ray direction by it at F0272E")]
    public float RayLength;

    /// <summary>Length of the ray that looks for a ceiling, in metres</summary>
    [FieldOffset(0x14)]
    [Source("F02050 adds it to the height of the upward ray at F02203")]
    public float CeilingRayLength;

    /// <summary>Seconds a hit point counts</summary>
    [FieldOffset(0x18)]
    [Source("3 s, copied into a new point")]
    public float PointLifetime;

    /// <summary>Position of the player</summary>
    [FieldOffset(0x20)]
    [Source("copied from the player each update")]
    public Vector4 PlayerPosition;

    /// <summary>Point the ground rays start from</summary>
    [FieldOffset(0x30)]
    [Source("half way to the ceiling hit, or +40 above the player")]
    public Vector4 RayOrigin;

    /// <summary>Height of the ray start above the player when there is no ceiling, in metres</summary>
    [FieldOffset(0x40)]
    [Source("F02050 adds it to the player's height at +34")]
    public float RayOriginHeight;

    /// <summary>Height of the ray start above the player now, in metres</summary>
    [FieldOffset(0x44)]
    [Source("F02050: difference of +34 and +24, without sign")]
    public float ActualOriginHeight;

    /// <summary>Ray start height from which the place counts as open, in metres</summary>
    [FieldOffset(0x48)]
    [Source("2.1, compared with +44")]
    public float OpenOverheadHeight;

    /// <summary>Angles in degrees below the horizontal of the ground rays under a low ceiling: minimum and maximum of two sets, then two values that are not used</summary>
    [FieldOffset(0x4C)]
    [Source("F02050 reads its ray angles from here when +A is 0 (F02476); F02ADB ends after two ray sets")]
    public fixed float LowCeilingAngles[6];

    /// <summary>Angles in degrees below the horizontal of the ground rays in the open: minimum and maximum of two sets, then two values that are not used</summary>
    [FieldOffset(0x64)]
    [Source("F02050 reads its ray angles from here when +A is 1 (F02468); F02ADB ends after two ray sets")]
    public fixed float OpenAngles[6];

    /// <summary>Steepest surface that counts, in degrees; below 0 = no limit</summary>
    [FieldOffset(0x7C)]
    [Source("30, compared with the angle of the hit surface")]
    public float MaxSurfaceSlope;

    /// <summary>Half width of the outer zones in metres</summary>
    [FieldOffset(0x80)]
    [Source("F0237E writes it to the half size of the zones other than the first")]
    public float OuterZoneHalfWidth;

    /// <summary>Half height of the outer zones in metres</summary>
    [FieldOffset(0x84)]
    [Source("F0238E writes it to the half size of the zones other than the first")]
    public float OuterZoneHalfHeight;

    /// <summary>Half width of the centre zone in metres</summary>
    [FieldOffset(0x88)]
    [Source("F02354 writes it to the half size of the first zone")]
    public float CenterZoneHalfWidth;

    /// <summary>Half height of the centre zone in metres</summary>
    [FieldOffset(0x8C)]
    [Source("F02364 writes it to the half size of the first zone")]
    public float CenterZoneHalfHeight;

    /// <summary>Distance of the outer zones from the player along the world's X axis in metres; they do not turn with the player</summary>
    [FieldOffset(0x90)]
    [Source("20, times -1, 0 or 1 for each zone and added to the player's X")]
    public float ZoneOffsetX;

    /// <summary>Distance of the outer zones from the player along the world's Z axis in metres; they do not turn with the player</summary>
    [FieldOffset(0x94)]
    [Source("20, times -1, 0 or 1 for each zone and added to the player's Z")]
    public float ZoneOffsetZ;

    /// <summary>Share of a zone's ground materials that is added to the other zones; 0 = none</summary>
    [FieldOffset(0x98)]
    [Source("F02050 adds each zone's ratios times this to those of the four other zones")]
    public float NeighborZoneShare;

    /// <summary>Debug: the only set of rays to cast; -1 = all</summary>
    [FieldOffset(0x9C)]
    [Source("only this set is cast when it isn't -1")]
    public int DebugRaySet;

    /// <summary>Offset of the centre zone from the player</summary>
    [FieldOffset(0xA0)]
    [Source("F02050: first of five zone records of 1660h bytes, computed from +90 and +94")]
    public Vector4 CenterZoneOffset;

    /// <summary>Half size of the centre zone along X in metres</summary>
    [FieldOffset(0xB0)]
    [Source("F0235C copies it from +88")]
    public float CenterZoneHalfSizeX;

    /// <summary>Half size of the centre zone along Y in metres</summary>
    [FieldOffset(0xB4)]
    [Source("F0236C copies it from +8C")]
    public float CenterZoneHalfSizeY;

    /// <summary>Half size of the centre zone along Z in metres</summary>
    [FieldOffset(0xB8)]
    [Source("from +88")]
    public float CenterZoneHalfSizeZ;

    /// <summary>Lowest corner of the centre zone</summary>
    [FieldOffset(0xC0)]
    [Source("F02050: player + offset - half size")]
    public Vector4 CenterZoneMin;

    /// <summary>Highest corner of the centre zone</summary>
    [FieldOffset(0xD0)]
    [Source("F02050: player + offset + half size")]
    public Vector4 CenterZoneMax;

    /// <summary>Indices of the centre zone's hit points in use</summary>
    [FieldOffset(0xE0)]
    [Source("index list of the points in use, count at +16C0")]
    public fixed uint CenterUsedPoints[100];

    /// <summary>Indices of the centre zone's free hit points</summary>
    [FieldOffset(0x270)]
    [Source("F02050 takes the last index from it, count at +16C4")]
    public fixed uint CenterFreePoints[100];

    /// <summary>Number of the centre zone's hit points in use</summary>
    [FieldOffset(0x16C0)]
    [Source("count of +E0")]
    public int CenterUsedPointCount;

    /// <summary>Number of the centre zone's free hit points</summary>
    [FieldOffset(0x16C4)]
    [Source("count of +270")]
    public int CenterFreePointCount;

    /// <summary>Share of each ground material in the centre zone: default, grass, water, swamp, magma</summary>
    [FieldOffset(0x16D0)]
    [Source("F02050 divides the points of each material by all points; names in the table at 2CB68A0")]
    public fixed float CenterMaterialRatios[5];

    /// <summary>Part of the other zones' ground materials added to the centre zone: default, grass, water, swamp, magma</summary>
    [FieldOffset(0x16E4)]
    [Source("F02050 adds the other zones' ratios times +98")]
    public fixed float CenterMixedRatios[5];

    /// <summary>Material ratios for Wwise: 25 entries of a float ratio and a bool that says it changed</summary>
    [FieldOffset(0x7080)]
    [Source("F01900 walks 19h entries of 8 bytes, a float and a changed mark, sends the changed ones to the sound object and clears the mark")]
    public fixed byte SentRatios[200];
}
