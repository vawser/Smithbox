using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSSoundImp points to at 0x250. It has no vtable, so the game doesn't tell its name. Casts rays around the player, sorts the distances to walls and ceilings, and picks a reverb type from SoundAutoReverbSelectParam</summary>
[GameClass("CS::CSSoundImp+250")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7124)]
public unsafe struct SoundAutoReverb
{
    /// <summary>Whether the automatic reverb is running</summary>
    [FieldOffset(0x0)]
    [Source("set by start, cleared by DBD9A0; the update returns without it")]
    public bool IsStarted;

    /// <summary>Whether the automatic reverb may run</summary>
    [FieldOffset(0x1)]
    [Source("the update returns without it")]
    public bool IsEnabled;

    [FieldOffset(0x2)]
    public byte Unk_2;

    /// <summary>Whether the player counts as indoors</summary>
    [FieldOffset(0x3)]
    [Source("compared with SoundAutoReverbSelectParam.IndoorOutdoor")]
    public bool IsIndoor;

    /// <summary>Whether the player is in area 12 (the underground), which uses the second ray heights</summary>
    [FieldOffset(0x4)]
    [Source("DBDA70 sets it when the area number is 12; picks +34 and +18 instead of +30 and +14")]
    public bool IsUndergroundArea;

    /// <summary>Whether hits on the floor are left out</summary>
    [FieldOffset(0x5)]
    [Source("DBE800 drops hits whose slope is within +64 of flat")]
    public bool IsFloorIgnored;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x6)]
    public byte Unk_6;

    /// <summary>Reverb type found; -1 = none</summary>
    [FieldOffset(0x8)]
    [Source("SoundAutoReverbSelectParam.reverbType of the row found")]
    public int ReverbType;

    /// <summary>Collision filter of the rays</summary>
    [FieldOffset(0xC)]
    [Source("0x5D, passed to the physics ray cast")]
    public int CollisionFilter;

    /// <summary>Length of the rays in metres</summary>
    [FieldOffset(0x10)]
    [Source("256, times the ray direction; also the distance of a ray without a hit")]
    public float RayLength;

    /// <summary>Length of the ray that looks for a ceiling, in metres</summary>
    [FieldOffset(0x14)]
    [Source("length of the upward ray when +4 is 0")]
    public float CeilingRayLength;

    /// <summary>Length of the ray that looks for a ceiling when the second heights are used, in metres</summary>
    [FieldOffset(0x18)]
    [Source("length of the upward ray when +4 is set")]
    public float AlternateCeilingRayLength;

    /// <summary>Number of rays cast in each update</summary>
    [FieldOffset(0x1C)]
    [Source("loop count of the ray cast in DBE800")]
    public int RaysPerUpdate;

    /// <summary>Point the rays start from</summary>
    [FieldOffset(0x20)]
    [Source("+70 plus a height, or half way to the ceiling")]
    public Vector4 RayOrigin;

    /// <summary>Height of the ray start above the player in metres</summary>
    [FieldOffset(0x30)]
    [Source("added to the height of +70 when +4 is 0")]
    public float RayOriginHeight;

    /// <summary>Second height of the ray start above the player in metres</summary>
    [FieldOffset(0x34)]
    [Source("added to the height of +70 when +4 is set")]
    public float AlternateRayOriginHeight;

    [FieldOffset(0x38)]
    public float Unk_38;

    /// <summary>Lowest height of the ray start above the player in metres</summary>
    [FieldOffset(0x3C)]
    [Source("floor for the height of +20 above +70")]
    public float MinRayOriginHeight;

    /// <summary>Seconds a hit point counts</summary>
    [FieldOffset(0x40)]
    [Source("1.8, copied into a new point")]
    public float PointLifetime;

    /// <summary>Ray start of the last update</summary>
    [FieldOffset(0x50)]
    [Source("copy of +20 each update")]
    public Vector4 LastRayOrigin;

    /// <summary>Hits closer than this to the ray start are dropped, in metres</summary>
    [FieldOffset(0x60)]
    [Source("squared and compared with the distance of a hit from +50")]
    public float MinHitDistance;

    /// <summary>Slope in degrees up to which a hit counts as floor</summary>
    [FieldOffset(0x64)]
    [Source("30, compared with the angle between the hit normal and up")]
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
    [Source("allocator of the vector at +88")]
    public nint EvaluatorAllocator;

    /// <summary>First of the distance evaluators</summary>
    [FieldOffset(0x88)]
    [Source("vector begin; each entry averages the distances by its own rules")]
    public nint Evaluators;

    /// <summary>End of the distance evaluators</summary>
    [FieldOffset(0x90)]
    [Source("vector end of +88")]
    public nint EvaluatorsEnd;

    /// <summary>End of the memory of the evaluator list</summary>
    [FieldOffset(0x98)]
    [Source("vector capacity end of +88")]
    public nint EvaluatorsCapacityEnd;

    /// <summary>Indices of the hit points in use</summary>
    [FieldOffset(0xA0)]
    [Source("index list, count at +70A0")]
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
    [Source("copy of +70A0 after the evaluation")]
    public int PointCount;

    /// <summary>Number of rays that hit something</summary>
    [FieldOffset(0x70B4)]
    [Source("counts the points whose no-hit byte is 0")]
    public int HitCount;

    /// <summary>Number of rays that hit a hard surface</summary>
    [FieldOffset(0x70B8)]
    [Source("counts the points whose material has HitMtrlParam.isHardnessForSoundReverb")]
    public int HardSurfaceCount;

    /// <summary>Distance in metres from which a ray counts as having hit nothing</summary>
    [FieldOffset(0x70BC)]
    [Source("a point farther than this counts in +70C0")]
    public float NoHitDistance;

    /// <summary>Number of rays that hit nothing nearby or hit a part that isn't marked as indoors</summary>
    [FieldOffset(0x70C0)]
    [Source("DBE0F0 counts points without a hit, beyond +70BC, or with the point's byte 0, which DBE800 sets when the part that was hit is marked indoors")]
    public int FarOrNoHitCount;

    /// <summary>Average of the last ten counts in NoHitCountHistory</summary>
    [FieldOffset(0x70C4)]
    [Source("average of +70C8; DBF2E0 sends it as RTPC 20 NoHitNum")]
    public int AverageNoHitCount;

    /// <summary>Last ten values of FarOrNoHitCount</summary>
    [FieldOffset(0x70C8)]
    [Source("ring written at +70F0, below 0 = unused")]
    public fixed float NoHitCountHistory[10];

    /// <summary>Next place in the history</summary>
    [FieldOffset(0x70F0)]
    [Source("0-9, wraps")]
    public int NoHitCountHistoryIndex;

    /// <summary>Share of the hits that are on hard surfaces, 0-1</summary>
    [FieldOffset(0x70F4)]
    [Source("+70B8 / +70B4; DBF2E0 sends it as RTPC 21 MaterialHardness")]
    public float HardSurfaceRatio;

    /// <summary>Row of SoundAutoReverbSelectParam now used</summary>
    [FieldOffset(0x7110)]
    [Source("row index found in SoundAutoReverbSelectParam")]
    public int SelectParamRow;

    /// <summary>Number of rays that hit nothing</summary>
    [FieldOffset(0x7114)]
    [Source("counts the points whose no-hit byte is set")]
    public int NoHitCount;

    /// <summary>Debug: reverb type to use; -1 = none</summary>
    [FieldOffset(0x7120)]
    [Source("used instead of the search when it isn't -1")]
    public int ForcedReverbType;
}
