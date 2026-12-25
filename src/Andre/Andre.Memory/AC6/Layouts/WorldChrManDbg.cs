using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldChrManDbg. How often characters are updated and how many may be active, plus debug switches for characters; the exe has no name for it, this one comes from its role in Elden Ring</summary>
[GameClass("CS::WorldChrManDbg", Size = 0x230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x230)]
public unsafe struct WorldChrManDbg
{
    /// <summary>Characters that would be updated every 5 frames are updated every 30 frames instead; ACs are left out</summary>
    [FieldOffset(0x1A)]
    [Source("EMEVD 2004[56] sets it (B028C0); 9860E0 and 986F60 then use every 30 frames where they would use every 5, but not for ACs")]
    public bool IsSlowUpdatePreferred;

    /// <summary>Characters updated every frame</summary>
    [FieldOffset(0x1C)]
    [Source("988CD0 clears it in each frame, 984DF0 adds one for each character updated every frame")]
    public int EveryFrameChrCount;

    /// <summary>Characters updated every second frame</summary>
    [FieldOffset(0x20)]
    [Source("988CD0 clears it in each frame, 984DF0 adds one for each character updated every 2 frames")]
    public int Every2FramesChrCount;

    /// <summary>Characters updated every fifth frame</summary>
    [FieldOffset(0x24)]
    [Source("988CD0 clears it in each frame, 984DF0 adds one for each character updated every 5 frames")]
    public int Every5FramesChrCount;

    /// <summary>Characters updated less often than every fifth frame, normally every 30 frames</summary>
    [FieldOffset(0x28)]
    [Source("988CD0 clears it in each frame, 984DF0 adds one for each character with any slower rate")]
    public int SlowerChrCount;

    /// <summary>Which row of the update budgets is in use, 0 to 2</summary>
    [FieldOffset(0x2C)]
    [Source("986F60 sets 2, 1 or 0 from the load balancer; 9860E0 and 986F60 take that row of the two tables")]
    public int BudgetLevel;

    /// <summary>Fixed row of the update budgets; 0 for none</summary>
    [FieldOffset(0x30)]
    [Source("9860E0 and 986F60 use it instead of BudgetLevel when it is above 0")]
    public int BudgetLevelOverride;

    /// <summary>How many characters may be updated every frame, for each BudgetLevel</summary>
    [FieldOffset(0x34)]
    [Source("9860E0 and 986F60 take the row of BudgetLevel; 61A90E4 fills it with the default values, 2F93B5 with one value for all rows")]
    public fixed int FullRateBudgets[3];

    /// <summary>How many characters may be updated every second frame, for each BudgetLevel</summary>
    [FieldOffset(0x40)]
    [Source("9860E0 and 986F60 take the row of BudgetLevel; 6401881 fills it with the default values, 2C9AC8 with one value for all rows")]
    public fixed int HalfRateBudgets[3];

    /// <summary>Characters get their update rate by ChrIns.UpdatePriority; if not, by distance alone</summary>
    [FieldOffset(0x4C)]
    [Source("988CD0 calls 986F60 when it is set and 9860E0 when not; 74A7B0 works out ChrIns.UpdatePriority only when it is set")]
    public bool IsUpdatePriorityUsed;

    /// <summary>Distance within which characters in hidden parts of the map are updated more often (metres), used with IsUpdatePriorityUsed</summary>
    [FieldOffset(0x50)]
    [Source("986F60 compares ChrIns.DistanceSquared with its square for a character whose map display groups are off (ChrIns.IsInMapDisplayGroup): nearer every 5 frames, farther every 30, in another map block than the player's not at all")]
    public float HiddenChrUpdateDistance;

    /// <summary>Distance from which characters outside the view are updated rarely (metres), used with IsUpdatePriorityUsed</summary>
    [FieldOffset(0x54)]
    [Source("986F60 compares ChrIns.DistanceSquared with its square; farther away outside the view the update runs every 30 frames")]
    public float OutOfViewUpdateDistance;

    /// <summary>Distance from which characters in view are updated rarely (metres), used with IsUpdatePriorityUsed</summary>
    [FieldOffset(0x58)]
    [Source("986F60 compares with its square once the budgets are used up; farther away the update runs every 30 frames, otherwise every 5")]
    public float InViewUpdateDistance;

    /// <summary>Added to the update priority of characters in view</summary>
    [FieldOffset(0x60)]
    [Source("74A7B0 adds it to UpdatePriority of a character in view unless virtual 508 (740040) answers yes")]
    public float InViewPriorityBonus;

    /// <summary>Added to the update priority of ACs other than the player's own</summary>
    [FieldOffset(0x64)]
    [Source("74A7B0 adds it to UpdatePriority when ChrIns.IsPlayerLike is set and the character isn't the main player")]
    public float AcPriorityBonus;

    /// <summary>The character the player aims at is updated every frame, used with IsUpdatePriorityUsed</summary>
    [FieldOffset(0x6E)]
    [Source("986F60 updates the main player's target (virtual 6B8, B682E0) every frame when it is set")]
    public bool IsPlayerTargetFullRate;

    /// <summary>Distance within which characters in hidden parts of the map are updated more often (metres), used without IsUpdatePriorityUsed</summary>
    [FieldOffset(0x70)]
    [Source("9860E0 compares the distance to the player with it for a character whose map display groups are off (ChrIns.IsInMapDisplayGroup): nearer every 5 frames, farther every 30, in another map block than the player's not at all")]
    public float HiddenChrDistance;

    /// <summary>Characters within this level distance are updated every frame (metres), used without IsUpdatePriorityUsed</summary>
    [FieldOffset(0x74)]
    [Source("9860E0 compares it with the level distance to the player; nearer characters are updated every frame")]
    public float FullRateDistance;

    /// <summary>Distance from which characters outside the view are updated rarely (metres), used without IsUpdatePriorityUsed</summary>
    [FieldOffset(0x78)]
    [Source("9860E0: a character outside the view is updated every 5 frames when it is nearer, every 30 otherwise")]
    public float OutOfViewDistance;

    /// <summary>Distance from which characters in view are updated rarely (metres), used without IsUpdatePriorityUsed</summary>
    [FieldOffset(0x7C)]
    [Source("9860E0: a character in view is updated every 5 frames when it is nearer and the budgets are used up, every 30 otherwise")]
    public float InViewDistance;

    /// <summary>From this distance characters are updated no more than every second frame (metres), used without IsUpdatePriorityUsed</summary>
    [FieldOffset(0x80)]
    [Source("9860E0 updates a character at this distance or beyond every 2 frames at most, unless virtual 508 (740040) answers yes")]
    public float Every2FramesDistance;

    /// <summary>From this distance characters are updated no more than every fifth frame (metres), used without IsUpdatePriorityUsed</summary>
    [FieldOffset(0x84)]
    [Source("9860E0 updates a character at this distance or beyond every 5 frames at most, unless virtual 508 (740040) answers yes")]
    public float Every5FramesDistance;

    /// <summary>From this distance characters are updated no more than every 30 frames (metres), used without IsUpdatePriorityUsed</summary>
    [FieldOffset(0x88)]
    [Source("9860E0 updates a character at this distance or beyond every 30 frames at most, unless virtual 508 (740040) answers yes")]
    public float Every30FramesDistance;

    /// <summary>Every character gets the full hit stop</summary>
    [FieldOffset(0x12D)]
    [Source("8A9090 uses the whole AtkParam.hitStopTime for every character when it is set, whatever NpcParam.hitStopType says")]
    public bool IsFullHitStopForced;

    /// <summary>Share of the hit stop that characters with a reduced hit stop get</summary>
    [FieldOffset(0x134)]
    [Source("8A9090 multiplies AtkParam.hitStopTime by it for characters whose NpcParam.hitStopType is 1; 0 gives none, 2 the whole time")]
    public float ReducedHitStopRate;

    /// <summary>Characters farther away than FootEffectDistance make no footstep effects</summary>
    [FieldOffset(0x1C8)]
    [Source("892DE0 checks FootEffectDistance only when it is set")]
    public bool IsFootEffectDistanceLimited;

    /// <summary>Distance within which footstep effects are made (metres), used with IsFootEffectDistanceLimited</summary>
    [FieldOffset(0x1CC)]
    [Source("892DE0 compares its square with ChrIns.DistanceSquared")]
    public float FootEffectDistance;

    /// <summary>No more than ActiveChrLimit characters may be active</summary>
    [FieldOffset(0x1DC)]
    [Source("97C4A0 keeps to ActiveChrLimit when it is set")]
    public bool IsActiveChrLimitOn;

    /// <summary>Largest number of active characters, used with IsActiveChrLimitOn</summary>
    [FieldOffset(0x1E0)]
    [Source("97C4A0 takes ActiveChrCount off it to get how many more characters may become active")]
    public int ActiveChrLimit;

    /// <summary>While the time of day is changed no more than TimeChangeChrLimit characters may be active; goes before IsActiveChrLimitOn</summary>
    [FieldOffset(0x1E4)]
    [Source("STEP_ApplyTime of CSEventWorldAreaTimeCtrl (B1C9F0) sets it, B1CF60 and B1B6D0 clear it; 97C4A0 then uses TimeChangeChrLimit")]
    public bool IsTimeChangeChrLimitOn;

    /// <summary>Largest number of active characters, used with IsTimeChangeChrLimitOn</summary>
    [FieldOffset(0x1E8)]
    [Source("97C4A0 takes ActiveChrCount off it when IsTimeChangeChrLimitOn is set")]
    public int TimeChangeChrLimit;

    /// <summary>Added to the score of characters beyond their draw distance; a higher score makes them less important</summary>
    [FieldOffset(0x1F0)]
    [Source("74A7B0 adds it to ChrIns.EvaluationScore when the character is farther away than DrawDistance")]
    public float BeyondDrawDistanceScoreBonus;

    /// <summary>Added to the score of characters that are set up already</summary>
    [FieldOffset(0x1F4)]
    [Source("74A7B0 adds it to ChrIns.EvaluationScore when ChrIns.IsSetUp is set")]
    public float SetUpScoreBonus;
}
