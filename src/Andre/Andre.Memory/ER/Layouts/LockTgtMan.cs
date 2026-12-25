using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::LockTgtManImp. Lock-on: collects the lock-on points in range every frame, scores them and picks the player's target</summary>
[GameClass("CS::LockTgtManImp", Vtable = 0x2A92410, Size = 0x29A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29A0)]
public unsafe struct LockTgtMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First lock-on candidate of this frame (next at +80, its lock-on point at +88, score at +78, flags at +90, where 20 is the locked one)</summary>
    [FieldOffset(0x10)]
    [Source("function 717560 rebuilds the list from the ActPntMan points in range")]
    public nint FirstCandidate;

    /// <summary>Last lock-on candidate of the list</summary>
    [FieldOffset(0x18)]
    [Source("function 717560 appends new candidates here")]
    public nint LastCandidate;

    /// <summary>Unused candidate entries, linked at +80</summary>
    [FieldOffset(0x20)]
    [Source("function 718A00 takes one, 718A70 puts one back")]
    public nint FirstFreeCandidate;

    /// <summary>The player is locked on to a target</summary>
    [FieldOffset(0x2830)]
    [Source("function 717560 locks the player's target only when it is set, clears it when no target is found")]
    public bool IsLockedOn;

    /// <summary>The state asked for the next update: 1 to lock on, 0 to release</summary>
    [FieldOffset(0x2831)]
    [Source("lock-on button code (B01800) sets it to the opposite of IsLockedOn")]
    public bool LockOnRequest;

    /// <summary>Set it to 1 to drop the lock-on at the next update</summary>
    [FieldOffset(0x2832)]
    [Source("function 717560 clears the lock when it is set, then clears it")]
    public bool ReleaseRequest;

    [FieldOffset(0x2838)]
    public ChrCam* ChrCam;

    /// <summary>Seconds before the right stick, while held, can switch target again; only used when flick detection is off</summary>
    [FieldOffset(0x2840)]
    [Source("functions 7198E0 and 719A60: set to 0.5 at each switch, counts down while the stick is tilted, cleared when it isn't")]
    public float SwitchCooldown;

    /// <summary>Seconds before the mouse can switch target again</summary>
    [FieldOffset(0x2844)]
    [Source("functions 719730 and E2CA50: the input is the mouse movement, compared with the key config's TargetSwitchThreshold")]
    public float MouseSwitchCooldown;

    /// <summary>Most frames the right stick may stay tilted before it is let go to count as a flick that switches target; default 5</summary>
    [FieldOffset(0x2848)]
    [Source("function 719450 counts the frames with tilt before the stick is back at rest; more than this is not a flick")]
    public int FlickFrameLimit;

    /// <summary>Stick tilt, 0 to 1, a flick has to reach to switch target; default 0.8</summary>
    [FieldOffset(0x284C)]
    [Source("function 719450 compares the stick's largest tilt with it")]
    public float FlickMinTilt;

    /// <summary>Largest angle, in radians, between the stick or mouse direction and a target for the lock to switch to it</summary>
    [FieldOffset(0x2850)]
    [Source("719A60 compares its cosine with the angle, on screen, between the input and each other candidate")]
    public float SwitchMaxAngle;

    /// <summary>Right stick over the last 16 frames, newest first: X, Y and tilt for each; only filled while locked on with UseFlickSwitch on</summary>
    [FieldOffset(0x2854)]
    [Source("function 719450 shifts it each frame and writes the stick's X, Y and tilt in front")]
    public fixed float StickHistory[48];

    /// <summary>Largest character height, in metres, used to place the point the lock-on looks from; default 10</summary>
    [FieldOffset(0x2914)]
    [Source("function 717560: smaller of this and the player's height")]
    public float MaxEyeHeight;

    /// <summary>Part of the player's height where the point the lock-on looks from sits; default 0.8</summary>
    [FieldOffset(0x2918)]
    [Source("function 717560 multiplies the player's height by it")]
    public float EyeHeightRatio;

    /// <summary>Seconds between two line-of-sight checks of a candidate; default 0.5</summary>
    [FieldOffset(0x291C)]
    [Source("function 717560 adds it to a candidate's timer after each ray cast")]
    public float VisibilityCheckInterval;

    /// <summary>Seconds a locked target may stay out of sight before the lock is lost; default 2</summary>
    [FieldOffset(0x2920)]
    [Source("function 717560 sets a candidate's timer to it while visible and releases the lock at 0")]
    public float HiddenKeepTime;

    /// <summary>Metres added to all lock-on ranges; default 0</summary>
    [FieldOffset(0x2924)]
    [Source("function 717560 adds it to every candidate's own radius")]
    public float RangeBonus;

    /// <summary>Angle from the camera's direction, in radians, up to which a candidate gets its whole range bonus; default 0</summary>
    [FieldOffset(0x2928)]
    [Source("function 717560 compares its cosine with the candidate's angle from the camera")]
    public float FullBonusAngle;

    /// <summary>Angle from the camera's direction, in radians, past which a candidate gets no range bonus; default 40 degrees</summary>
    [FieldOffset(0x292C)]
    [Source("function 717560 compares its cosine with the candidate's angle from the camera")]
    public float NoBonusAngle;

    /// <summary>Lock-on range in metres</summary>
    [FieldOffset(0x2930)]
    [Source("LockCamParam.chrLockRangeMaxRadius, blended by RangeBlendRate")]
    public float LockRange;

    /// <summary>Lock-on range in dark places, in metres; nothing found uses it to pick targets</summary>
    [FieldOffset(0x2934)]
    [Source("LockCamParam.chrLockRangeMaxRadius_forD, blended by RangeBlendRate in 717560, which picks targets with LockRange only")]
    public float LockRangeDark;

    /// <summary>Lock-on range in pitch dark places, in metres; nothing found uses it to pick targets</summary>
    [FieldOffset(0x2938)]
    [Source("LockCamParam.chrLockRangeMaxRadius_forPD, blended by RangeBlendRate in 717560, which picks targets with LockRange only")]
    public float LockRangePitchDark;

    /// <summary>Distance from the player, in metres, in which a target can be locked in any direction; default 4</summary>
    [FieldOffset(0x293C)]
    [Source("function 717560 accepts a candidate this near whatever its direction")]
    public float NearRange;

    /// <summary>NearRange for lock-on points that have their own flag for it; default 0</summary>
    [FieldOffset(0x2940)]
    [Source("function 717560 uses it in place of NearRange when flag 10 of the lock-on point's byte 75 is set")]
    public float NearRangeAlt;

    /// <summary>Angle in radians from where the player faces in which PlayerConeRange applies; default 30 degrees</summary>
    [FieldOffset(0x2944)]
    [Source("function 717560 compares its cosine with the candidate's angle from the player's facing")]
    public float PlayerConeAngle;

    /// <summary>Range in metres for targets in front of the player; default 5</summary>
    [FieldOffset(0x2948)]
    [Source("function 717560 compares the player's distance with it inside PlayerConeAngle")]
    public float PlayerConeRange;

    /// <summary>Weight, in metres, of being in front of the player when targets are scored against distance; default 30</summary>
    [FieldOffset(0x294C)]
    [Source("function 717560 multiplies the angle part of the score by it; the angle is from the facing that 3EE880 returns")]
    public float AngleScoreWeight;

    /// <summary>Angle in radians from where the player faces that still gets the whole angle score; default 0</summary>
    [FieldOffset(0x2950)]
    [Source("function 717560 takes its cosine as the value that gives the whole angle score")]
    public float FullScoreAngle;

    /// <summary>Cosine of FullScoreAngle</summary>
    [FieldOffset(0x2954)]
    [Source("function 717560 stores the cosine of FullScoreAngle each frame")]
    public float FullScoreAngleCos;

    /// <summary>Distance from the camera, in metres, in which a target can be locked in any direction; default 0</summary>
    [FieldOffset(0x2958)]
    [Source("function 717560 accepts a candidate this near the camera whatever its direction")]
    public float CameraNearRange;

    /// <summary>Angle in radians from the camera's direction in which CameraConeRange applies; default 30 degrees</summary>
    [FieldOffset(0x295C)]
    [Source("function 717560 compares its cosine with the candidate's angle from the camera")]
    public float CameraConeAngle;

    /// <summary>Range in metres, from the camera, for targets in front of the camera; default 22</summary>
    [FieldOffset(0x2960)]
    [Source("function 717560 compares the camera's distance with it inside CameraConeAngle")]
    public float CameraConeRange;

    /// <summary>LockCamParam row in use</summary>
    [FieldOffset(0x2964)]
    [Source("function 717560 looks this LockCamParam row up for the ranges")]
    public int LockCamParamId;

    /// <summary>LockCamParam row of the place the player stands in; -1 for none</summary>
    [FieldOffset(0x2968)]
    [Source("function B01800 sets it from the place the player stands in")]
    public int AreaLockCamParamId;

    /// <summary>LockCamParam row that replaces the area's one; -1 for none</summary>
    [FieldOffset(0x296C)]
    [Source("function 717560 uses it before AreaLockCamParamId when it isn't negative")]
    public int OverrideLockCamParamId;

    /// <summary>Part of the way the ranges move to the param's values each frame; default 0.1</summary>
    [FieldOffset(0x2970)]
    [Source("function 717560 moves each range by this part of the difference every frame")]
    public float RangeBlendRate;

    /// <summary>Seconds a locked target may stay out of range before the lock is lost; 0 or less loses it at once</summary>
    [FieldOffset(0x2974)]
    [Source("LockCamParam.lockTgtKeepTime of row 0 or of the target's NpcParam row")]
    public float LockKeepTime;

    /// <summary>Seconds the locked target has been out of range</summary>
    [FieldOffset(0x2978)]
    [Source("function 717560 counts it up while the target is out of range")]
    public float LockKeepTimer;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x2980)]
    public ulong Unk_2980;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x298A)]
    public byte Unk_298A;

    /// <summary>Lock-on works at all; when off, the lock-on button only resets the camera</summary>
    [FieldOffset(0x298B)]
    [Source("function 717560 clears the lock and the request when it is off")]
    public bool IsLockOnAllowed;

    /// <summary>The player character turns to the locked target; when off only the camera follows it</summary>
    [FieldOffset(0x298C)]
    [Source("function 717560 passes the target to the character only when it is set")]
    public bool FaceTarget;

    /// <summary>The camera follows the locked target</summary>
    [FieldOffset(0x298D)]
    [Source("function 717560 passes the target to the camera only when it is set")]
    public bool CameraFollowsTarget;

    /// <summary>The locked target can be switched with the camera inputs</summary>
    [FieldOffset(0x298E)]
    [Source("function 717560 reads the switching inputs only when it is set")]
    public bool CanSwitchTarget;

    /// <summary>Switch target on a flick of the right stick; when off, on any strong tilt</summary>
    [FieldOffset(0x298F)]
    [Source("function 717560 picks the flick check (719450) or the plain tilt check (7198E0)")]
    public bool UseFlickSwitch;

    /// <summary>Lock on to the next best target when the locked one is lost; when off the lock-on ends</summary>
    [FieldOffset(0x2990)]
    [Source("function 717560 ends the lock on losing the target when it is off")]
    public bool RelockOnLoss;

    /// <summary>No range bonus for candidates in the update that replaces a lost target</summary>
    [FieldOffset(0x2991)]
    [Source("function 717560 uses a range bonus of 0 once the locked target was lost")]
    public bool NoBonusOnRelock;

    /// <summary>The range bonus shrinks from FullBonusAngle to NoBonusAngle</summary>
    [FieldOffset(0x2992)]
    [Source("function 717560 scales the range bonus by angle only when it is set")]
    public bool ReduceBonusByAngle;

    /// <summary>A target out of sight for HiddenKeepTime is lost</summary>
    [FieldOffset(0x2993)]
    [Source("function 717560 counts the HiddenKeepTime timer only when it is set")]
    public bool LoseHiddenTarget;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x2994)]
    public ushort Unk_2994;
}
