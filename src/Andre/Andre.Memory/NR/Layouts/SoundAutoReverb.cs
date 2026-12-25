using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSSoundImp points to at 0x210. It has no vtable, so the game doesn't tell its name. Casts rays around the player, sorts the distances to walls and ceilings, and picks a reverb type from SoundAutoReverbSelectParam</summary>
[GameClass("CS::CSSoundImp+210")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7124)]
public unsafe struct SoundAutoReverb
{
    /// <summary>Whether the automatic reverb is running</summary>
    [FieldOffset(0x0)]
    [Source("F045E0 sets it after it has made the evaluators; the update F049E0 returns without it")]
    public bool IsStarted;

    /// <summary>Whether the automatic reverb may run</summary>
    [FieldOffset(0x1)]
    [Source("the update returns without it")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2)]
    public byte Unk_2;

    /// <summary>Whether the player counts as indoors</summary>
    [FieldOffset(0x3)]
    [Source("compared with SoundAutoReverbSelectParam.IndoorOutdoor")]
    public bool IsIndoor;

    /// <summary>Whether the player is in area 12 (the underground), which uses the second ray heights</summary>
    [FieldOffset(0x4)]
    [Source("F049E0 sets it when the area number +6B is 12")]
    public bool IsUndergroundArea;

    /// <summary>Whether hits on the floor are left out</summary>
    [FieldOffset(0x5)]
    [Source("F05810 drops hits whose slope is within +64 of flat when it is set")]
    public bool IsFloorIgnored;

    /// <summary>Reverb type found; -1 = none</summary>
    [FieldOffset(0x8)]
    [Source("SoundAutoReverbSelectParam.reverbType of the row found")]
    public int ReverbType;

    /// <summary>Collision filter of the rays</summary>
    [FieldOffset(0xC)]
    [Source("F05810 passes it to the ray casts DB0B80 and DAC580")]
    public int CollisionFilter;

    /// <summary>Length of the rays in metres</summary>
    [FieldOffset(0x10)]
    [Source("F05810 multiplies the ray direction by it and stores it as the distance of a ray without a hit")]
    public float RayLength;

    /// <summary>Length of the ray that looks for a ceiling, in metres</summary>
    [FieldOffset(0x14)]
    [Source("F05948, used by the upward ray when +4 is 0")]
    public float CeilingRayLength;

    /// <summary>Length of the ray that looks for a ceiling when the second heights are used, in metres</summary>
    [FieldOffset(0x18)]
    [Source("F05941, used by the upward ray when +4 is set")]
    public float AlternateCeilingRayLength;

    /// <summary>Number of rays cast in each update</summary>
    [FieldOffset(0x1C)]
    [Source("loop count of the ray cast in F05810 (F05A64)")]
    public int RaysPerUpdate;

    /// <summary>Point the rays start from</summary>
    [FieldOffset(0x20)]
    [Source("+70 plus a height, or half way to the ceiling")]
    public Vector4 RayOrigin;

    /// <summary>Height of the ray start above the player in metres</summary>
    [FieldOffset(0x30)]
    [Source("F0589B adds it to the height of +70 when +4 is 0")]
    public float RayOriginHeight;

    /// <summary>Second height of the ray start above the player in metres</summary>
    [FieldOffset(0x34)]
    [Source("F05894 adds it to the height of +70 when +4 is set")]
    public float AlternateRayOriginHeight;

    /// <summary>Lowest height of the ray start above the player in metres</summary>
    [FieldOffset(0x3C)]
    [Source("F05A41 keeps the height of +20 at least this far above +70")]
    public float MinRayOriginHeight;

    /// <summary>Seconds a hit point counts</summary>
    [FieldOffset(0x40)]
    [Source("F05D95 copies it into a new point")]
    public float PointLifetime;

    /// <summary>Ray start of the last update</summary>
    [FieldOffset(0x50)]
    [Source("F05A55 copies +20 into it before the rays are cast")]
    public Vector4 LastRayOrigin;

    /// <summary>Hits closer than this to the ray start are dropped, in metres</summary>
    [FieldOffset(0x60)]
    [Source("F05A59, compared with the distance of a hit from +50")]
    public float MinHitDistance;

    /// <summary>Slope in degrees up to which a hit counts as floor</summary>
    [FieldOffset(0x64)]
    [Source("F05810 compares it with the slope of the hit surface")]
    public float FloorAngle;

    /// <summary>Map the player is in</summary>
    [FieldOffset(0x68)]
    [Source("byte +6B is matched with SoundAutoReverbSelectParam.AreaNo")]
    public int PlayerMapId;

    /// <summary>Position of the player</summary>
    [FieldOffset(0x70)]
    [Source("the rays start from it plus a height")]
    public Vector4 PlayerPosition;

    /// <summary>Allocator of the evaluator list</summary>
    [FieldOffset(0x80)]
    [Source("F045E0 passes it as the head of the vector at +88")]
    public nint EvaluatorAllocator;

    /// <summary>First of the distance evaluators</summary>
    [FieldOffset(0x88)]
    [Source("vector begin; each entry averages the distances by its own rules")]
    public nint Evaluators;

    /// <summary>End of the distance evaluators</summary>
    [FieldOffset(0x90)]
    [Source("vector end of +88; F045E0 adds an entry at it")]
    public nint EvaluatorsEnd;

    /// <summary>End of the memory of the evaluator list</summary>
    [FieldOffset(0x98)]
    [Source("F045E0 compares +90 with it before it enlarges the vector")]
    public nint EvaluatorsCapacityEnd;

    /// <summary>Indices of the hit points in use</summary>
    [FieldOffset(0xA0)]
    [Source("F05810 adds indices at +70A0, F04FE0 walks them")]
    public fixed uint UsedPoints[512];

    /// <summary>Indices of the free hit points</summary>
    [FieldOffset(0x8A0)]
    [Source("index list, count at +70A4")]
    public fixed uint FreePoints[512];

    /// <summary>Number of hit points in use</summary>
    [FieldOffset(0x70A0)]
    [Source("count of +A0")]
    public int UsedPointCount;

    /// <summary>Number of free hit points</summary>
    [FieldOffset(0x70A4)]
    [Source("count of +8A0; starts at 512")]
    public int FreePointCount;

    /// <summary>Number of hit points in the last evaluation</summary>
    [FieldOffset(0x70B0)]
    [Source("F0543E copies +70A0 into it")]
    public int PointCount;

    /// <summary>Number of rays that hit something</summary>
    [FieldOffset(0x70B4)]
    [Source("F054C2 stores the number of points with a hit")]
    public int HitCount;

    /// <summary>Distance in metres from which a ray counts as having hit nothing</summary>
    [FieldOffset(0x70BC)]
    [Source("F053A2 compares the distance of a point with it")]
    public float NoHitDistance;

    /// <summary>Number of rays that hit nothing nearby or hit a part that isn't marked as indoors</summary>
    [FieldOffset(0x70C0)]
    [Source("F05448 stores the number of points without a hit, beyond +70BC or with the indoor byte 0")]
    public int FarOrNoHitCount;

    /// <summary>Average of the last ten counts in NoHitCountHistory</summary>
    [FieldOffset(0x70C4)]
    [Source("F054D5 stores the average of the entries at +70C8 that are in use; compared with NoHitNumMin in F04D30")]
    public int AverageNoHitCount;

    /// <summary>Last ten values of FarOrNoHitCount; below 0 = unused</summary>
    [FieldOffset(0x70C8)]
    [Source("F0545B writes the entry chosen by +70F0; F04C30 fills it with -1")]
    public fixed float NoHitCountHistory[10];

    /// <summary>Next place in the history</summary>
    [FieldOffset(0x70F0)]
    [Source("F04FE0 counts it from 0 to 9 and starts again")]
    public int NoHitCountHistoryIndex;

    /// <summary>Share of the hits that are on hard surfaces, 0-1</summary>
    [FieldOffset(0x70F4)]
    [Source("F054FE; F049E0 sends it as RTPC 13h MaterialHardness")]
    public float HardSurfaceRatio;

    /// <summary>Row of SoundAutoReverbSelectParam now used</summary>
    [FieldOffset(0x7110)]
    [Source("row index found in SoundAutoReverbSelectParam")]
    public int SelectParamRow;

    /// <summary>Number of rays that hit nothing</summary>
    [FieldOffset(0x7114)]
    [Source("F05507 stores the number of points without a hit")]
    public int NoHitCount;

    /// <summary>Debug: reverb type to use; -1 = none</summary>
    [FieldOffset(0x7120)]
    [Source("used instead of the search when it isn't -1")]
    public int ForcedReverbType;
}
