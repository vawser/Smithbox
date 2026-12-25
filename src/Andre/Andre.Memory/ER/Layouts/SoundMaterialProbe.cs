using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSoundImp points to at 0x248. It has no vtable, so the game doesn't tell its name. Casts rays around the player and tells Wwise which ground materials (default, grass, water, swamp) lie in five zones</summary>
[GameClass("CS::CSSoundImp+248")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70D0)]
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

    /// <summary>Whether the third set of rays is left out: the widest range in the open, the flattest under a low ceiling</summary>
    [FieldOffset(0xB)]
    [Source("set when EnvPlaceType is 120; the third ray set is then not cast")]
    public bool IsThirdRaySetSkipped;

    /// <summary>Collision filter of the rays</summary>
    [FieldOffset(0xC)]
    [Source("0x5D, passed to the physics ray cast")]
    public int CollisionFilter;

    /// <summary>Length of the ground rays in metres</summary>
    [FieldOffset(0x10)]
    [Source("120, multiplied with the ray direction")]
    public float RayLength;

    /// <summary>Length of the ray that looks for a ceiling, in metres</summary>
    [FieldOffset(0x14)]
    [Source("10, used by the upward ray")]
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
    [Source("8, added to the player's height")]
    public float RayOriginHeight;

    /// <summary>Height of the ray start above the player now, in metres</summary>
    [FieldOffset(0x44)]
    [Source("height of +30 above +20")]
    public float ActualOriginHeight;

    /// <summary>Ray start height from which the place counts as open, in metres</summary>
    [FieldOffset(0x48)]
    [Source("2.1, compared with +44")]
    public float OpenOverheadHeight;

    /// <summary>Angles in degrees below the horizontal of the ground rays under a low ceiling (minimum and maximum of three sets)</summary>
    [FieldOffset(0x4C)]
    [Source("15,25 10,20 2,12: bounds of the rolls of three ray sets; the +Z axis is turned down by the roll and then around")]
    public fixed float LowCeilingAngles[6];

    /// <summary>Angles in degrees below the horizontal of the ground rays in the open (minimum and maximum of three sets)</summary>
    [FieldOffset(0x64)]
    [Source("45,65 25,45 5,85: bounds of the rolls of three ray sets, used the same way")]
    public fixed float OpenAngles[6];

    /// <summary>Steepest surface that counts, in degrees; below 0 = no limit</summary>
    [FieldOffset(0x7C)]
    [Source("30, compared with the angle of the hit surface")]
    public float MaxSurfaceSlope;

    /// <summary>Half width of the outer zones in metres</summary>
    [FieldOffset(0x80)]
    [Source("20, written to the half size of the four outer zones")]
    public float OuterZoneHalfWidth;

    /// <summary>Half height of the outer zones in metres</summary>
    [FieldOffset(0x84)]
    [Source("15, written to the half size of the four outer zones")]
    public float OuterZoneHalfHeight;

    /// <summary>Half width of the centre zone in metres</summary>
    [FieldOffset(0x88)]
    [Source("10, written to the half size of the centre zone")]
    public float CenterZoneHalfWidth;

    /// <summary>Half height of the centre zone in metres</summary>
    [FieldOffset(0x8C)]
    [Source("5, written to the half size of the centre zone")]
    public float CenterZoneHalfHeight;

    /// <summary>Distance of the outer zones from the player along the world's X axis in metres; they do not turn with the player</summary>
    [FieldOffset(0x90)]
    [Source("20, times -1, 0 or 1 for each zone and added to the player's X")]
    public float ZoneOffsetX;

    /// <summary>Distance of the outer zones from the player along the world's Z axis in metres; they do not turn with the player</summary>
    [FieldOffset(0x94)]
    [Source("20, times -1, 0 or 1 for each zone and added to the player's Z")]
    public float ZoneOffsetZ;

    /// <summary>Share of a zone's result taken from the other zones</summary>
    [FieldOffset(0x98)]
    [Source("0.15, weight of the other zones' ratios")]
    public float NeighborZoneShare;

    /// <summary>Debug: the only set of rays to cast; -1 = all</summary>
    [FieldOffset(0x9C)]
    [Source("only this set is cast when it isn't -1")]
    public int DebugRaySet;

    /// <summary>Offset of the centre zone from the player</summary>
    [FieldOffset(0xA0)]
    [Source("first of five zone records of 1650h bytes")]
    public Vector4 CenterZoneOffset;

    /// <summary>Half size of the centre zone along X in metres</summary>
    [FieldOffset(0xB0)]
    [Source("from +88")]
    public float CenterZoneHalfSizeX;

    /// <summary>Half size of the centre zone along Y in metres</summary>
    [FieldOffset(0xB4)]
    [Source("from +8C")]
    public float CenterZoneHalfSizeY;

    /// <summary>Half size of the centre zone along Z in metres</summary>
    [FieldOffset(0xB8)]
    [Source("from +88")]
    public float CenterZoneHalfSizeZ;

    /// <summary>Indices of the centre zone's hit points in use</summary>
    [FieldOffset(0xE0)]
    [Source("index list of the points in use, count at +16C0")]
    public fixed uint CenterUsedPoints[100];

    /// <summary>Indices of the centre zone's free hit points</summary>
    [FieldOffset(0x270)]
    [Source("index list of the free points, count at +16C4")]
    public fixed uint CenterFreePoints[100];

    /// <summary>Number of the centre zone's hit points in use</summary>
    [FieldOffset(0x16C0)]
    [Source("count of +E0")]
    public int CenterUsedPointCount;

    /// <summary>Number of the centre zone's free hit points</summary>
    [FieldOffset(0x16C4)]
    [Source("count of +270")]
    public int CenterFreePointCount;

    /// <summary>Share of each ground material in the centre zone: default, grass, water, swamp</summary>
    [FieldOffset(0x16D0)]
    [Source("sent as Center_MatRatio_Default, Grass, Water, Swamp")]
    public fixed float CenterMaterialRatios[4];

    /// <summary>Part of the other zones' ground materials added to the centre zone: default, grass, water, swamp, magma</summary>
    [FieldOffset(0x16E0)]
    [Source("DBAEB0 adds the other zones' ratios times +98")]
    public fixed float CenterMixedRatios[5];

    /// <summary>Material ratios for Wwise: 20 entries of a float ratio and a bool that says it changed</summary>
    [FieldOffset(0x7030)]
    [Source("DBA9A0 walks 14h entries of 8 bytes, a float and a changed mark, sends the changed ones to the sound object and clears the mark")]
    public fixed byte SentRatios[160];
}
