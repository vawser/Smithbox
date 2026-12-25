using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::LockTgtManImp. Lock-on: collects the lock-on points in range every frame, scores them and picks the player's target</summary>
[GameClass("CS::LockTgtManImp", Vtable = 0x2C36628, Size = 0x29C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29C0)]
public unsafe struct LockTgtMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First lock-on candidate of this frame</summary>
    [FieldOffset(0x10)]
    [Source("function 757D20 rebuilds the list from the ActPntMan points in range")]
    public LockOnCandidate* FirstCandidate;

    /// <summary>Last lock-on candidate of the list</summary>
    [FieldOffset(0x18)]
    [Source("function 757D20 appends new candidates here")]
    public LockOnCandidate* LastCandidate;

    /// <summary>Unused candidate entries</summary>
    [FieldOffset(0x20)]
    [Source("function 757D20 takes one and puts dropped ones back")]
    public LockOnCandidate* FirstFreeCandidate;

    /// <summary>The player is locked on to a target</summary>
    [FieldOffset(0x2830)]
    [Source("function 757D20 locks the player's target only when it is set, clears it when no target is found")]
    public bool IsLockedOn;

    /// <summary>The state asked for the next update: 1 to lock on, 0 to release</summary>
    [FieldOffset(0x2831)]
    [Source("lock-on button code (C3B6A0) sets it to the opposite of IsLockedOn")]
    public bool LockOnRequest;

    /// <summary>Set it to 1 to drop the lock-on at the next update</summary>
    [FieldOffset(0x2832)]
    [Source("function 757D20 clears the lock when it is set, then clears it")]
    public bool ReleaseRequest;

    [FieldOffset(0x2838)]
    public ChrCam* ChrCam;

    /// <summary>Seconds before the right stick, while held, can switch target again; only used when flick detection is off</summary>
    [FieldOffset(0x2840)]
    [Source("functions 757D20 and 75B2F0: set to 0.5 at each switch, counts down while the stick is tilted, cleared when it isn't")]
    public float SwitchCooldown;

    /// <summary>Seconds before the mouse can switch target again</summary>
    [FieldOffset(0x2844)]
    [Source("function 757D20 counts it down while the mouse movement passes the key config's threshold; 75B2F0 sets it to 0.5 at each switch")]
    public float MouseSwitchCooldown;

    /// <summary>Largest angle, in radians, between the stick or mouse direction and a target on the screen for the lock to switch to it</summary>
    [FieldOffset(0x2850)]
    [Source("function 75B2F0 compares its cosine with the angle, on screen, between the input and each other candidate")]
    public float SwitchMaxAngle;

    /// <summary>The lock moved to another target in this update</summary>
    [FieldOffset(0x2914)]
    [Source("function 757D20 clears it each update; 75B2F0 and 75B060 set it when the lock moves to another candidate")]
    public bool HasSwitchedTarget;

    /// <summary>Largest character height, in metres, used to place the point the lock-on looks from; default 10</summary>
    [FieldOffset(0x2918)]
    [Source("function 757D20: smaller of this and the player's height")]
    public float MaxEyeHeight;

    /// <summary>Part of the player's height where the point the lock-on looks from sits</summary>
    [FieldOffset(0x291C)]
    [Source("function 757D20 multiplies the player's height by it")]
    public float EyeHeightRatio;

    /// <summary>Seconds between two line-of-sight checks of a candidate; default 0.5</summary>
    [FieldOffset(0x2920)]
    [Source("function 757D20 adds it to a candidate's timer after each ray cast")]
    public float VisibilityCheckInterval;

    /// <summary>Seconds a locked target may stay out of sight before the lock is lost</summary>
    [FieldOffset(0x2924)]
    [Source("function 757D20 sets a candidate's timer to it while visible and releases the lock at 0; one character type (id 1221h) uses a PlayerCommonParam value instead")]
    public float HiddenKeepTime;

    /// <summary>Metres added to all lock-on ranges; default 0</summary>
    [FieldOffset(0x2928)]
    [Source("function 757D20 adds it to every candidate's own radius")]
    public float RangeBonus;

    /// <summary>Angle from the camera's direction, in radians, up to which a candidate gets its whole range bonus; default 0</summary>
    [FieldOffset(0x292C)]
    [Source("function 757D20 compares its cosine with the candidate's angle from the camera")]
    public float FullBonusAngle;

    /// <summary>Angle from the camera's direction, in radians, past which a candidate gets no range bonus; default 40 degrees</summary>
    [FieldOffset(0x2930)]
    [Source("function 757D20 compares its cosine with the candidate's angle from the camera")]
    public float NoBonusAngle;

    /// <summary>Lock-on range in metres</summary>
    [FieldOffset(0x2934)]
    [Source("LockCamParam.chrLockRangeMaxRadius, blended by RangeBlendRate")]
    public float LockRange;

    /// <summary>Lock-on range in dark places, in metres; nothing found uses it to pick targets</summary>
    [FieldOffset(0x2938)]
    [Source("LockCamParam.chrLockRangeMaxRadius_forD, blended by RangeBlendRate in 757D20, which picks targets with LockRange only")]
    public float LockRangeDark;

    /// <summary>Lock-on range in pitch dark places, in metres; nothing found uses it to pick targets</summary>
    [FieldOffset(0x293C)]
    [Source("LockCamParam.chrLockRangeMaxRadius_forPD, blended by RangeBlendRate in 757D20, which picks targets with LockRange only")]
    public float LockRangePitchDark;

    /// <summary>Distance from the player, in metres, in which a target can be locked in any direction; default 4</summary>
    [FieldOffset(0x2940)]
    [Source("function 757D20 accepts a candidate this near whatever its direction")]
    public float NearRange;

    /// <summary>NearRange for lock-on points that have their own flag for it; default 0</summary>
    [FieldOffset(0x2944)]
    [Source("function 757D20 uses it in place of NearRange when flag 10 of the lock-on point's byte 75 is set")]
    public float NearRangeAlt;

    /// <summary>Angle in radians from where the player faces in which PlayerConeRange applies; default 30 degrees</summary>
    [FieldOffset(0x2948)]
    [Source("function 757D20 compares its cosine with the candidate's angle from the player's facing")]
    public float PlayerConeAngle;

    /// <summary>Range in metres for targets in front of the player; default 5</summary>
    [FieldOffset(0x294C)]
    [Source("function 757D20 compares the player's distance with it inside PlayerConeAngle")]
    public float PlayerConeRange;

    /// <summary>Weight, in metres, of being in front of the player when targets are scored against distance; default 30</summary>
    [FieldOffset(0x2950)]
    [Source("function 757D20 multiplies the angle part of the score by it; the angle is from the facing that 3CE860 returns")]
    public float AngleScoreWeight;

    /// <summary>Angle in radians from where the player faces that still gets the whole angle score; default 0</summary>
    [FieldOffset(0x2954)]
    [Source("function 757D20 takes its cosine as the value that gives the whole angle score")]
    public float FullScoreAngle;

    /// <summary>Cosine of FullScoreAngle</summary>
    [FieldOffset(0x2958)]
    [Source("function 757D20 stores the cosine of FullScoreAngle each frame")]
    public float FullScoreAngleCos;

    /// <summary>Distance from the camera, in metres, in which a target can be locked in any direction; default 0</summary>
    [FieldOffset(0x295C)]
    [Source("function 757D20 accepts a candidate this near the camera whatever its direction")]
    public float CameraNearRange;

    /// <summary>Angle in radians from the camera's direction in which CameraConeRange applies; default 30 degrees</summary>
    [FieldOffset(0x2960)]
    [Source("function 757D20 compares its cosine with the candidate's angle from the camera")]
    public float CameraConeAngle;

    /// <summary>Range in metres, from the camera, for targets in front of the camera; default 22</summary>
    [FieldOffset(0x2964)]
    [Source("function 757D20 compares the camera's distance with it inside CameraConeAngle")]
    public float CameraConeRange;

    /// <summary>LockCamParam row in use</summary>
    [FieldOffset(0x2968)]
    [Source("function 757D20 looks this LockCamParam row up for the ranges")]
    public int LockCamParamId;

    /// <summary>LockCamParam row of the place the player stands in; -1 for none</summary>
    [FieldOffset(0x296C)]
    [Source("function C3B6A0 sets it from the place the player stands in")]
    public int AreaLockCamParamId;

    /// <summary>LockCamParam row that replaces the area's one; -1 for none</summary>
    [FieldOffset(0x2970)]
    [Source("function 757D20 uses it before AreaLockCamParamId when it isn't negative")]
    public int OverrideLockCamParamId;

    /// <summary>Part of the way the ranges move to the param's values each frame; default 0.1</summary>
    [FieldOffset(0x2974)]
    [Source("function 757D20 moves each range by this part of the difference every frame")]
    public float RangeBlendRate;

    /// <summary>Seconds a locked target may stay out of range before the lock is lost; 0 or less loses it at once</summary>
    [FieldOffset(0x2978)]
    [Source("LockCamParam.lockTgtKeepTime of row 0 or of the target's NpcParam row")]
    public float LockKeepTime;

    /// <summary>Seconds the locked target has been out of range</summary>
    [FieldOffset(0x297C)]
    [Source("function 757D20 counts it up while the target is out of range")]
    public float LockKeepTimer;

    /// <summary>Memory source of the list of weakened parts</summary>
    [FieldOffset(0x2980)]
    [Source("757D20 makes the list at ScratchedPartsBegin larger with it, 7570D0 frees it")]
    public nint ScratchedPartsAllocator;

    /// <summary>Start of the parts of characters in lock-on range that are weakened as set in ScratchedPartsParam: character handle, part index at +8, position at +10</summary>
    [FieldOffset(0x2988)]
    [Source("function 757D20 fills it with 32 bytes for each lock-on point in range that has flag IsScratchedPart; menu code 7DB2F0 draws a tag for each")]
    public nint ScratchedPartsBegin;

    /// <summary>End of the weakened parts in range</summary>
    [FieldOffset(0x2990)]
    [Source("function 757D20 adds the elements, 7DB2F0 loops up to it")]
    public nint ScratchedPartsEnd;

    /// <summary>End of the memory reserved for the weakened parts</summary>
    [FieldOffset(0x2998)]
    [Source("function 757D20 grows the list when ScratchedPartsEnd reaches it")]
    public nint ScratchedPartsCapacityEnd;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x29A0)]
    public ulong Unk_29A0;

    /// <summary>Lock-on works at all; when off, the lock-on button only resets the camera</summary>
    [FieldOffset(0x29AB)]
    [Source("function 757D20 clears the lock and the request when it is off")]
    public bool IsLockOnAllowed;

    /// <summary>The player character turns to the locked target; when off only the camera follows it</summary>
    [FieldOffset(0x29AC)]
    [Source("function 757D20 passes the target to the character only when it is set")]
    public bool FaceTarget;

    /// <summary>The camera follows the locked target</summary>
    [FieldOffset(0x29AD)]
    [Source("function 757D20 passes the target to the camera only when it is set")]
    public bool CameraFollowsTarget;

    /// <summary>The locked target can be switched with the camera inputs</summary>
    [FieldOffset(0x29AE)]
    [Source("function 757D20 reads the switching inputs only when it is set")]
    public bool CanSwitchTarget;

    /// <summary>Switch target on a flick of the right stick; when off, on any strong tilt</summary>
    [FieldOffset(0x29AF)]
    [Source("function 757D20 picks the flick check (75AA10) or the plain tilt check")]
    public bool UseFlickSwitch;

    /// <summary>Lock on to the next best target when the locked one is lost; when off the lock-on ends</summary>
    [FieldOffset(0x29B0)]
    [Source("function 757D20 ends the lock on losing the target when it is off")]
    public bool RelockOnLoss;

    /// <summary>No range bonus for candidates in the update that replaces a lost target</summary>
    [FieldOffset(0x29B1)]
    [Source("function 757D20 uses a range bonus of 0 once the locked target was lost")]
    public bool NoBonusOnRelock;

    /// <summary>The range bonus shrinks from FullBonusAngle to NoBonusAngle</summary>
    [FieldOffset(0x29B2)]
    [Source("function 757D20 scales the range bonus by angle only when it is set")]
    public bool ReduceBonusByAngle;

    /// <summary>A target out of sight for HiddenKeepTime is lost</summary>
    [FieldOffset(0x29B3)]
    [Source("function 757D20 counts the HiddenKeepTime timer only when it is set")]
    public bool LoseHiddenTarget;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x29B4)]
    public byte Unk_29B4;
}
