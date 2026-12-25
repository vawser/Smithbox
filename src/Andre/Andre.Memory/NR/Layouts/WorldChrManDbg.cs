using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldChrManDbgImp. Its size isn't known: the struct ends at the last field found. Debug settings for characters: what is drawn on them, how often they are updated and values for effects</summary>
[GameClass("CS::WorldChrManDbgImp", Vtable = 0x2C1BB30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10D)]
public unsafe struct WorldChrManDbg
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>No character is updated.</summary>
    [FieldOffset(0x8)]
    [Source("608CD0 (SetDisableAllChrUpdate) sets it; 601280 copies it to IsUpdateDisabled of every character")]
    public bool IsAllChrUpdateDisabled;

    /// <summary>Debug: shows how often each character is updated.</summary>
    [FieldOffset(0x9)]
    [Source("3C9D20 draws a shape on each character with a colour from its update rate (3D0AE0)")]
    public bool IsUpdateFrequencyDrawn;

    /// <summary>Leaves characters with a slow update out of some work.</summary>
    [FieldOffset(0xA)]
    [Source("3D3840 and 3DF280 return false with it for characters updated less often than every 5 frames (3D0AE0 above 4)")]
    public bool IsSlowUpdateChrExcluded;

    /// <summary>Characters over the budget are updated every 30 frames instead of every 5.</summary>
    [FieldOffset(0xB)]
    [Source("5255D0 loads it from the map's settings; 521460 then uses every 30 frames where it would use every 5")]
    public bool IsSlowUpdatePreferred;

    /// <summary>Which row of the update budgets is in use, 0 to 2.</summary>
    [FieldOffset(0x1C)]
    [Source("521130 sets 2, 1 or 0 from the load balancer when the map changes and takes that row of the two tables")]
    public int BudgetLevel;

    /// <summary>Debug: fixed row of the update budgets; 0 none.</summary>
    [FieldOffset(0x20)]
    [Source("521130 uses it instead of BudgetLevel when it is above 0")]
    public int BudgetLevelOverride;

    /// <summary>How many characters may be updated every frame, per BudgetLevel.</summary>
    [FieldOffset(0x24)]
    [Source("525590 fills it; 521130 copies the row of BudgetLevel to WorldChrMan FullRateBudget")]
    public fixed int FullRateBudgets[3];

    /// <summary>How many characters may be updated every second frame, per BudgetLevel.</summary>
    [FieldOffset(0x30)]
    [Source("5255B0 fills it; 521130 copies the row of BudgetLevel to WorldChrMan HalfRateBudget")]
    public fixed int HalfRateBudgets[3];

    /// <summary>Distance within which dead characters are updated more often (metres).</summary>
    [FieldOffset(0x3C)]
    [Source("520D30 updates a character without HP every 5 frames when it is nearer, every 30 otherwise")]
    public float DeadChrUpdateDistance;

    /// <summary>Distance from which characters outside the view are updated rarely (metres).</summary>
    [FieldOffset(0x40)]
    [Source("520D30 and 3DE450 compare DistanceSquared with its square; farther away outside the view the update runs every 30 frames")]
    public float OutOfViewUpdateDistance;

    /// <summary>Distance from which characters in view are updated rarely when the budgets are used up (metres).</summary>
    [FieldOffset(0x44)]
    [Source("521460 compares with its square once the budgets are used up; farther away the update runs every 30 frames, otherwise every 5")]
    public float InViewUpdateDistance;

    [FieldOffset(0x48)]
    public float Unk_48;

    /// <summary>Added to the update priority of characters in view.</summary>
    [FieldOffset(0x4C)]
    [Source("3DC730 adds it to UpdatePriority of a character in view when virtual 440 answers no")]
    public float InViewPriorityBonus;

    /// <summary>Added to the update priority of other players.</summary>
    [FieldOffset(0x50)]
    [Source("3DC730 adds it to UpdatePriority when virtual 120 says that it is a player")]
    public float PlayerPriorityBonus;

    [FieldOffset(0x54)]
    public float Unk_54;

    /// <summary>How much the height of a character counts when its size is worked out.</summary>
    [FieldOffset(0x58)]
    [Source("3D1C30: 1.8 plus (height minus 1.8) times it")]
    public float EvaluationHeightRate;

    /// <summary>Height added for a mount with a rider when its size is worked out (metres).</summary>
    [FieldOffset(0x5C)]
    [Source("3D1C30 adds it to the height when the ride module says that the character is ridden (484DD0)")]
    public float RideHeightBonus;

    /// <summary>Debug: prints how often each character is updated and why.</summary>
    [FieldOffset(0x60)]
    [Source("3C9D20 prints the text of 3DE450 (why the update runs at its rate) when set")]
    public bool IsUpdateReasonDrawn;

    /// <summary>Debug: prints how the evaluation score of each character is worked out.</summary>
    [FieldOffset(0x61)]
    [Source("3C9D20 prints \"distance*1.8/size\" when set")]
    public bool IsEvaluationDrawn;

    [FieldOffset(0x63)]
    public byte Unk_63;

    /// <summary>Debug: main switch of the drawing on characters.</summary>
    [FieldOffset(0x65)]
    [Source("5182F0 calls the debug drawing (virtual 628) of every character only when set")]
    public bool IsDebugDrawEnabled;

    /// <summary>Debug: draws the collision shape of the characters in view.</summary>
    [FieldOffset(0x66)]
    [Source("3C9D20 draws the shapes of the physics module (4654E0, 465500)")]
    public bool IsCapsuleDrawn;

    /// <summary>Debug: shows which player controls an enemy and its rating for that.</summary>
    [FieldOffset(0x67)]
    [Source("3C9D20 draws a marker and the number of GetNetAIEvalValue on characters from the map")]
    public bool IsNetAuthorityDrawn;

    /// <summary>Debug: shows the poise of the characters.</summary>
    [FieldOffset(0x68)]
    [Source("3C9D20 prints \"強靭度 [now]/[max]\" within 20 m")]
    public bool IsToughnessDrawn;

    /// <summary>Debug: shows the super armour of the characters.</summary>
    [FieldOffset(0x69)]
    [Source("3C9D20 prints \"SA値 現[now]/基[base]\" with a bar within 20 m")]
    public bool IsSuperArmorDrawn;

    /// <summary>Near limit (metres), far limit (metres) and the value reached at the far limit, for spreading fire over an object.</summary>
    [FieldOffset(0x6C)]
    [Source("6D5500: nearer than the first the value is 1/60, up to the second it rises by the third, beyond it is 0; 4B97D0 hands them to the burning of characters")]
    public fixed float BurnDistanceRange[3];

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x78)]
    public uint Unk_78;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x7C)]
    public uint Unk_7C;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x80)]
    public uint Unk_80;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x84)]
    public uint Unk_84;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x88)]
    public uint Unk_88;

    /// <summary>Limit on the fall height for effects at the character's action points.</summary>
    [FieldOffset(0x8C)]
    [Source("inferred: 4B5C10 compares the height of the fall module (442070) with it when it is above 0")]
    public float MinFallHeightForActPoint;

    /// <summary>Debug: hit stops use the times set here.</summary>
    [FieldOffset(0x90)]
    [Source("4444F0 starts every hit stop with rate 1; 444850 takes the end time from A0")]
    public bool IsHitStopOverridden;

    /// <summary>Factor on the hit stop time of characters with hit stop type 1.</summary>
    [FieldOffset(0x94)]
    [Source("4444F0 multiplies the hit stop time of the attack by it for NpcParam.hitStopType 1 (type 2 uses 1, type 0 uses 0)")]
    public float HitStopTypeRate;

    /// <summary>Length of the first step of a hit stop (seconds).</summary>
    [FieldOffset(0x98)]
    [Source("4444F0 starts the timer with it; 444850 goes to the second step after it")]
    public float HitStopStartTime;

    /// <summary>Length of the second step of a hit stop (seconds).</summary>
    [FieldOffset(0x9C)]
    [Source("444850 goes from the second to the third step after it")]
    public float HitStopHoldTime;

    /// <summary>Length of the last step of a hit stop (seconds).</summary>
    [FieldOffset(0xA0)]
    [Source("444850 ends the hit stop after it when IsHitStopOverridden is set")]
    public float HitStopEndTime;

    /// <summary>Number of characters that died since the start.</summary>
    [FieldOffset(0xA4)]
    [Source("3DD3D0 adds 1 when a character dies")]
    public int DeathCount;

    /// <summary>Pad control for the character chosen for debugging.</summary>
    [FieldOffset(0xA8)]
    [Source("524DF0 creates it; 5255E0 gives it to the character to control")]
    public PlayerPadManipulator* DebugPadManipulator;

    /// <summary>Session holder that DebugPadManipulator needs.</summary>
    [FieldOffset(0xB0)]
    [Source("524DF0 creates it for DebugPadManipulator")]
    public PlayerSessionHolder* DebugSessionHolder;

    /// <summary>Debug: character controlled in place of the player.</summary>
    [FieldOffset(0xB8)]
    [Source("5255E0 stores the character and gives it DebugPadManipulator, or null for the player")]
    public ChrIns* DebugControlledChr;

    /// <summary>Debug: prints values of the characters' collision.</summary>
    [FieldOffset(0xC0)]
    [Source("3A0AC0 prints four numbers of the collision when set")]
    public bool IsCollisionInfoDrawn;

    /// <summary>Weapons draw a trace while they are swung.</summary>
    [FieldOffset(0xC1)]
    [Source("415EA0 doesn't start a weapon trace without it; 4C6480 checks it for running ones")]
    public bool IsWeaponTraceEnabled;

    /// <summary>Foot effects follow the material of the ground.</summary>
    [FieldOffset(0xC2)]
    [Source("443B50 and 4C1BC0 read the ground material for foot effects only when set")]
    public bool IsFootEffectByMaterial;

    [FieldOffset(0xC4)]
    public float Unk_C4;

    [FieldOffset(0xC8)]
    public float Unk_C8;

    [FieldOffset(0xCC)]
    public float Unk_CC;

    /// <summary>Foot effects are skipped for characters updated this rarely: 0 never, 1 always, 2 every 2 frames, 3 every 5, 4 every 30.</summary>
    [FieldOffset(0xD4)]
    [Source("3D3A20 takes the frames from a table (none, 0, 2, 5, 30) and 40E910 then skips foot effects")]
    public int FootEffectUpdateLimit;

    /// <summary>Sounds of animations are skipped for characters updated this rarely, values as in FootEffectUpdateLimit.</summary>
    [FieldOffset(0xD8)]
    [Source("3D46E0 takes the frames from the same table; 40F060, 40FCD0 and 414820 then skip sounds")]
    public int SoundUpdateLimit;

    /// <summary>Effects are skipped for characters updated this rarely, values as in FootEffectUpdateLimit.</summary>
    [FieldOffset(0xDC)]
    [Source("3D4770 takes the frames from the same table; 489130 and other functions of the SFX module then stop")]
    public int SfxUpdateLimit;

    /// <summary>The number of characters made active in one frame is limited.</summary>
    [FieldOffset(0xE0)]
    [Source("520680 sorts and limits the characters to make active when set")]
    public bool IsValidateLimited;

    /// <summary>Most characters that may be made active at once.</summary>
    [FieldOffset(0xE4)]
    [Source("520680 subtracts ValidatedChrCount from it")]
    public int ValidateLimit;

    /// <summary>Most characters that may think at once.</summary>
    [FieldOffset(0xE8)]
    [Source("520680 subtracts ValidatedChrCount from it; 32DAF0 makes the AI pool for 10 more")]
    public int ValidatePriorityLimit;

    /// <summary>The limits for a warp are used.</summary>
    [FieldOffset(0xEC)]
    [Source("6132E0 sets it at a fade warp, 613180 and 611AD0 clear it; 520680 then uses F0 and F4")]
    public bool IsWarpLimitUsed;

    /// <summary>ValidateLimit during a warp.</summary>
    [FieldOffset(0xF0)]
    [Source("520680 uses it instead of ValidateLimit while IsWarpLimitUsed is set")]
    public int WarpValidateLimit;

    /// <summary>ValidatePriorityLimit during a warp.</summary>
    [FieldOffset(0xF4)]
    [Source("520680 uses it instead of ValidatePriorityLimit while IsWarpLimitUsed is set")]
    public int WarpValidatePriorityLimit;

    /// <summary>Debug: shows whether the characters are loaded and enabled.</summary>
    [FieldOffset(0xF8)]
    [Source("3C9D20 draws a shape with a colour from the state in the ChrSetEntry")]
    public bool IsActivationDrawn;

    /// <summary>Added to the score of characters beyond their draw distance.</summary>
    [FieldOffset(0xFC)]
    [Source("3DC730 adds it to EvaluationScore when the distance is beyond DrawDistance")]
    public float OutOfRangeScorePenalty;

    /// <summary>Added to the score of characters that are already set up.</summary>
    [FieldOffset(0x100)]
    [Source("inferred: 3DC730 adds it to EvaluationScore of characters that are already set up")]
    public float SetUpScorePenalty;

    /// <summary>Longest time to wait for the characters after a rest (seconds).</summary>
    [FieldOffset(0x108)]
    [Source("51E620 turns it into clock ticks and compares the time the characters take to come back (525440)")]
    public float RespawnTimeout;

    /// <summary>The check for characters to make active was run in this frame.</summary>
    [FieldOffset(0x10C)]
    [Source("520680 sets it at its end, 51E620 clears it each frame")]
    public bool WasValidationRun;
}
