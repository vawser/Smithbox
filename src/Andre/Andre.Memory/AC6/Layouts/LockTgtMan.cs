using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::LockTgtManImp. Lock-on: collects the lock-on points in range every frame, scores them and picks the player's target, for normal lock, target assist and the multi-lock of the weapons</summary>
[GameClass("CS::LockTgtManImp", Size = 0x5C80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C80)]
public unsafe struct LockTgtMan
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::LockTgtManImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>First lock-on candidate of this frame. An entry holds position at 0, distance at 60, score at 8C, the next entry at 98, its lock-on point at A0 and flags at B0, where 20 is the chosen target and 80 one that is out of sight</summary>
    [FieldOffset(0x10)]
    [Source("function C33CC0 rebuilds the list from the ActPntMan points in range")]
    public nint FirstCandidate;

    /// <summary>Last lock-on candidate of the list</summary>
    [FieldOffset(0x18)]
    [Source("function C33CC0 appends new candidates here")]
    public nint LastCandidate;

    /// <summary>Unused candidate entries, linked at +98</summary>
    [FieldOffset(0x20)]
    [Source("function C39130 takes one, C391E0 puts one back")]
    public nint FirstFreeCandidate;

    /// <summary>Candidate that is locked now, with or without target assist; 0 for none</summary>
    [FieldOffset(0x3030)]
    [Source("function C33CC0 stores the candidate with the best score here; C33980 returns it while lock-on is active")]
    public nint Target;

    /// <summary>Target the player aims at; normally the same as Target</summary>
    [FieldOffset(0x3038)]
    [Source("function C33CC0 sets it to Target, but keeps the old one while the lock-on camera is busy and the old one can still be locked; the aim is taken from it")]
    public nint AssistTarget;

    /// <summary>Candidate for the second aim position of the player; 0 for none. Nothing found sets it.</summary>
    [FieldOffset(0x3040)]
    [Source("function C33CC0 copies its position and character to PlayerIns+4A50 and +4A60 as it does with AssistTarget for the first aim; every write found clears it")]
    public nint SecondAimTarget;

    /// <summary>Candidate for the third aim position of the player; 0 for none. Nothing found sets it.</summary>
    [FieldOffset(0x3048)]
    [Source("function C33CC0 copies its position and character to PlayerIns+4A70 and +4A80; every write found clears it")]
    public nint ThirdAimTarget;

    /// <summary>Target locked last, which isn't picked again for a short time after the lock ended</summary>
    [FieldOffset(0x3050)]
    [Source("function C33CC0 stores Target while locked and gives it the lowest score while PreviousTargetBlockTimer runs")]
    public nint PreviousTarget;

    /// <summary>Handle of the character this weapon is locking on to; FFFFFFFF for none. First of four entries, one for each weapon slot; the members up to 3098 repeat for each</summary>
    [FieldOffset(0x3060)]
    [Source("function C2F010 fills it, C2EED0 runs it for each of four weapon slots, 40 bytes hex apart")]
    public ulong WeaponLockTarget;

    /// <summary>Position of that target</summary>
    [FieldOffset(0x3070)]
    [Source("function C2F010 copies the target's position and compares its direction with the new one")]
    public Vector4 WeaponLockPosition;

    /// <summary>Weapon slot the entry was filled for; 255 when nothing is locked</summary>
    [FieldOffset(0x3090)]
    [Source("function C2F010 starts over when it differs from the slot of the weapon; C2EED0 sets FF")]
    public byte WeaponLockSlot;

    /// <summary>The weapon has a full lock on the target</summary>
    [FieldOffset(0x3091)]
    [Source("function C2F010 sets it when WeaponLockProgress reaches 70 and clears it at 40 or below; C33840 returns it for a weapon")]
    public bool IsWeaponLocked;

    /// <summary>How far the weapon's lock has come, 0 to 100; locked from 70 on, lost again at 40</summary>
    [FieldOffset(0x3094)]
    [Source("function C2F010 raises it by a rate made from BehaviorParam.lockTimeSec and lowers it when the target moves quickly across the view")]
    public float WeaponLockProgress;

    /// <summary>WeaponLockProgress as 0 to 1 for the lock-on display</summary>
    [FieldOffset(0x3098)]
    [Source("function C2F010: progress from 0 to 70 while locking, from 40 to 70 once locked; the lock-on display CEF710 reads it")]
    public float WeaponLockRate;

    /// <summary>Lock-on works now and there is a target</summary>
    [FieldOffset(0x3180)]
    [Source("function C33CC0 works it out from the request, the timer and the stick, and clears it when there is no target; C33980 returns the target only while it is set")]
    public bool IsLockOnActive;

    /// <summary>Target assist can be on while there is nothing to lock</summary>
    [FieldOffset(0x3181)]
    [Source("functions C33B60 and C33CC0 leave target assist on without a target when it or IsStickAimAllowed is set")]
    public bool KeepAssistWithoutTarget;

    /// <summary>With target assist on, moving the camera stick aims freely instead of switching targets</summary>
    [FieldOffset(0x3182)]
    [Source("function C336D0 lets go of the target while the stick is moved only when it is set; C33CC0 then doesn't switch targets with the stick; 1274D30 gives manual aim instead of a camera reset when the button is held")]
    public bool IsStickAimAllowed;

    /// <summary>Manual aim: nothing is locked on to until the lock-on button is pressed again</summary>
    [FieldOffset(0x3183)]
    [Source("function C33CC0 drops every target while it is set; C339A0 sets it when the lock-on button is held, C33B60 clears it")]
    public bool IsManualAim;

    /// <summary>AimPoint was worked out this frame. While it is set, no new target is searched for.</summary>
    [FieldOffset(0x3184)]
    [Source("function C38CB0 sets it from AimPointRequest and works out AimPoint only when it is on; C33CC0 then leaves out the search for targets")]
    public bool HasAimPoint;

    /// <summary>Lock-on is asked for in this update</summary>
    [FieldOffset(0x3185)]
    [Source("input code 1274D30 sets it each frame, C33CC0 takes it as the reason to lock on")]
    public bool LockOnRequest;

    /// <summary>Seconds for which lock-on stays active without a request</summary>
    [FieldOffset(0x3190)]
    [Source("function C33CC0 counts it down, keeps lock-on active while it is above 0 and copies it to ChrCam+1150; nothing found raises it")]
    public float LockOnTimer;

    /// <summary>Set it to 1 to drop the lock-on at the next update</summary>
    [FieldOffset(0x3198)]
    [Source("function C33CC0 clears lock-on, its timer and target assist when it is set, then clears it; the camera's 6C02B0 and PlayerIns' B73270 set it")]
    public bool ReleaseRequest;

    /// <summary>Asks for AimPoint to be worked out in the next update</summary>
    [FieldOffset(0x3199)]
    [Source("pad code 724260 writes it; C38CB0 clears it when it takes it over")]
    public bool AimPointRequest;

    /// <summary>The player's camera</summary>
    [FieldOffset(0x31A0)]
    [Source("function C33CC0 reads the view from it and hands it the target")]
    public ChrCam* Camera;

    /// <summary>Point the lock-on looks from, X, Y and Z</summary>
    [FieldOffset(0x31A8)]
    [Source("function C33CC0 stores the player's position raised by the smaller of MaxEyeHeight and the player's height, times EyeHeightRatio")]
    public fixed float EyePosition[3];

    /// <summary>Target assist (hard lock): the camera follows the target</summary>
    [FieldOffset(0x31B4)]
    [Source("function C33B60 turns it on and off for the lock-on button; C33560 reports a hard lock while it is set and there is a target")]
    public bool IsTargetAssistOn;

    /// <summary>A lock-on point that must be locked was found; the camera follows it even without target assist</summary>
    [FieldOffset(0x31B5)]
    [Source("function C33CC0 sets it when a candidate's lock-on point has flag 1 of byte 76 and gives that point the best score")]
    public bool IsTargetForced;

    /// <summary>Character marked with the lock-on button in the special aim mode; -1 for none</summary>
    [FieldOffset(0x31C0)]
    [Source("function C36300 takes the character that the ray of C39470 hits, from the camera towards MarkPosition; cleared on ClearMarkRequest and when the character's HP is 0")]
    public ulong MarkedChrHandle;

    /// <summary>Point aimed at when a character is to be marked; the character is looked for on the line from the camera towards it</summary>
    [FieldOffset(0x31D0)]
    [Source("function C33950 stores the player's aim position together with MarkRequest; C39470 casts its ray from the camera towards it")]
    public Vector4 MarkPosition;

    /// <summary>Asks for a character to be marked</summary>
    [FieldOffset(0x31E0)]
    [Source("C33950 sets it when the lock-on button is pressed in the aim mode; C36300 handles and clears it")]
    public bool MarkRequest;

    /// <summary>Asks for the mark to be taken away</summary>
    [FieldOffset(0x31E1)]
    [Source("input code 1274D30 sets it outside the aim mode, C36300 then sets MarkedChrHandle to -1")]
    public bool ClearMarkRequest;

    /// <summary>First of up to three positions marked in the special aim mode; the game only ever stores one</summary>
    [FieldOffset(0x31F0)]
    [Source("function C36460 empties the list and adds the point C39670 finds straight ahead of the camera, up to 12288 m away; fixed vector with room for 3")]
    public Vector4 MarkedPoint;

    /// <summary>Number of positions in MarkedPoint</summary>
    [FieldOffset(0x3228)]
    [Source("function C36460 counts it up and stops at 3")]
    public ulong MarkedPointCount;

    /// <summary>Asks for MarkedPoint to be filled again</summary>
    [FieldOffset(0x3230)]
    [Source("input code 1274D30 sets it with MarkRequest, C36460 clears it")]
    public bool MarkPointRequest;

    /// <summary>Not 0 when an animation limits locking to the lock-on frame of the HUD in this frame; 0 for the whole screen</summary>
    [FieldOffset(0x3238)]
    [Source("animation event code 780FA0 sets it; function C39B50 then uses the zone of the HUD's lock-on frame in place of the whole screen")]
    public byte LockFrameRequest;

    /// <summary>LockFrameRequest of this frame, for the display</summary>
    [FieldOffset(0x3239)]
    [Source("function C33CC0 copies LockFrameRequest here before clearing it; the lock-on display D134E0 tests it")]
    public byte LastLockFrameRequest;

    /// <summary>The target went out of range in this update</summary>
    [FieldOffset(0x323A)]
    [Source("function C33CC0 sets it when the locked candidate is gone and lock-on was active")]
    public bool HasLostTarget;

    /// <summary>Target assist was turned on in this frame, so the target is chosen anew</summary>
    [FieldOffset(0x323B)]
    [Source("function C33B60 sets it when target assist goes on, C33CC0 clears it each frame; C39B50 then forgets the old target")]
    public bool WasAssistStarted;

    /// <summary>Longest distance at which a candidate of this frame can stay locked, in metres</summary>
    [FieldOffset(0x323C)]
    [Source("function C33CC0 starts it at LockKeepRange and C39B50 raises it to the longest range of a candidate")]
    public float LongestKeepRange;

    /// <summary>Detailed checks for a completely hidden target that are left in this frame</summary>
    [FieldOffset(0x3240)]
    [Source("function C33CC0 sets it to 2, C385D0 takes 1 off for each candidate it checks")]
    public sbyte VisibilityChecksLeft;

    /// <summary>Distance in metres up to which a target is checked for being completely hidden</summary>
    [FieldOffset(0x3244)]
    [Source("function C33CC0 copies TentativePlayerParam.completelyInvisibleCheckMaxDistance; C381A0 takes the larger of it and the value of the character")]
    public float HiddenCheckRange;

    /// <summary>Width of the view in which that check is made, in radians</summary>
    [FieldOffset(0x3248)]
    [Source("TentativePlayerParam.completelyInvisibleCheckHorizontalAngle, at least the camera's own width, in C33CC0")]
    public float HiddenCheckAngleX;

    /// <summary>Height of the view in which that check is made, in radians</summary>
    [FieldOffset(0x324C)]
    [Source("TentativePlayerParam.completelyInvisibleCheckVerticalAngle, at least the camera's own height, in C33CC0")]
    public float HiddenCheckAngleY;

    /// <summary>The locked target isn't lost in this frame although it left the view</summary>
    [FieldOffset(0x3250)]
    [Source("camera code 6CDFF0 sets it, C39B50 then restarts the out-of-range time of the locked candidate, C33CC0 clears it")]
    public bool KeepTargetRequest;

    /// <summary>Targets can't be switched with the stick now</summary>
    [FieldOffset(0x3251)]
    [Source("camera code 6CDFF0 writes it; C3B320, C3B670 and C3B9C0 don't switch targets while it is set")]
    public bool IsSwitchBlocked;

    /// <summary>The player is under an effect that shortens the lock-on range as smoke does</summary>
    [FieldOffset(0x3252)]
    [Source("function C33CC0 sets it when the player has a SpEffect with state info 2040; C38CB0 then shortens the aim ray by TentativePlayerParam.rockonSmokeRatePlayer")]
    public bool HasSmokeEffect;

    /// <summary>An animation keeps the current target for this frame</summary>
    [FieldOffset(0x3253)]
    [Source("animation event code 77C4A0 sets it, C33CC0 then doesn't replace Target and clears it")]
    public bool HoldTargetRequest;

    /// <summary>Seconds that free aiming goes on after the stick is let go</summary>
    [FieldOffset(0x3254)]
    [Source("function C33CC0 copies it to StickAimTimer while the stick aims freely")]
    public float StickAimHoldTime;

    /// <summary>Seconds of free aiming left</summary>
    [FieldOffset(0x3258)]
    [Source("function C33CC0 counts it down; C33740 reports free aiming while it is above 0")]
    public float StickAimTimer;

    /// <summary>A target was picked by an event or animation in the last frame</summary>
    [FieldOffset(0x3268)]
    [Source("function C33CC0 copies it from TargetOverrideRequest at the end of the check")]
    public bool WasTargetOverridden;

    /// <summary>Another part of the game picked the target for the next update</summary>
    [FieldOffset(0x3269)]
    [Source("function C32E10 sets it after it has chosen the candidate with the handle it was given")]
    public bool TargetOverrideRequest;

    /// <summary>The target is picked by another part of the game in this frame</summary>
    [FieldOffset(0x326A)]
    [Source("function C33CC0 copies TargetOverrideRequest here; C33B60 and C339A0 then change AssistAfterOverride instead of the lock")]
    public bool IsTargetOverridden;

    /// <summary>Target assist stays on when the picked target is let go</summary>
    [FieldOffset(0x326B)]
    [Source("function C33690 returns it during the override; C33CC0 turns target assist off afterwards when it is 0")]
    public bool AssistAfterOverride;

    /// <summary>Manual aim starts when the picked target is let go</summary>
    [FieldOffset(0x326C)]
    [Source("function C339A0 sets it; C33CC0 then goes to manual aim when the picked target is let go")]
    public bool ManualAimAfterOverride;

    /// <summary>Target assist to return to after an animation forced it on</summary>
    [FieldOffset(0x326D)]
    [Source("function C33CC0 puts it back into IsTargetAssistOn when the animation request ends; C33690 returns it meanwhile")]
    public bool AssistAfterForced;

    /// <summary>Manual aim to return to after an animation forced target assist</summary>
    [FieldOffset(0x326E)]
    [Source("function C33CC0 puts it back into IsManualAim when the animation request ends")]
    public bool ManualAimAfterForced;

    /// <summary>ForceAssistRequest of the last frame</summary>
    [FieldOffset(0x326F)]
    [Source("function C33CC0 copies ForceAssistRequest here")]
    public bool WasAssistForced;

    /// <summary>An animation wants target assist on in this frame</summary>
    [FieldOffset(0x3270)]
    [Source("animation event code 77B550 sets it through C32E00; C33CC0 turns target assist on and clears it")]
    public bool ForceAssistRequest;

    /// <summary>Target assist is on because of an animation</summary>
    [FieldOffset(0x3271)]
    [Source("function C33CC0 sets it with ForceAssistRequest and clears it when the request ends")]
    public bool IsAssistForced;

    /// <summary>ReleaseAssistRequest of the last frame</summary>
    [FieldOffset(0x3272)]
    [Source("function C33CC0 copies ReleaseAssistRequest here")]
    public bool WasAssistReleaseForced;

    /// <summary>An animation wants the target dropped in this frame</summary>
    [FieldOffset(0x3273)]
    [Source("animation event code 77B4F0 sets it through C32DF0; C33CC0 goes to manual aim and clears it")]
    public bool ReleaseAssistRequest;

    /// <summary>The lock-on button works; off while an animation forces target assist</summary>
    [FieldOffset(0x3274)]
    [Source("function C32BC0 lets the lock-on button work only when it is set; C32E00 clears it, C33CC0 sets it when no animation forces the lock any more")]
    public bool IsAssistInputAllowed;

    /// <summary>The lock state is stored away for now</summary>
    [FieldOffset(0x3275)]
    [Source("function C338B0 sets it when it saves the lock state, C33920 clears it when it puts the state back; the lock-on button doesn't work meanwhile")]
    public bool IsAssistSuspended;

    /// <summary>IsTargetAssistOn to go back to</summary>
    [FieldOffset(0x3276)]
    [Source("functions C338B0 and C33920 save and restore IsTargetAssistOn with it")]
    public bool SuspendedAssist;

    /// <summary>IsManualAim to go back to</summary>
    [FieldOffset(0x3277)]
    [Source("functions C338B0 and C33920 save and restore IsManualAim with it")]
    public bool SuspendedManualAim;

    /// <summary>The lock-on button does nothing until it is let go, because the press was used for something else</summary>
    [FieldOffset(0x3278)]
    [Source("pad code 723200 sets it, 1274D30 then takes no notice of the button and clears it when the button is up")]
    public bool IgnoreLockButton;

    /// <summary>Seconds before the stick, while held, can switch target again</summary>
    [FieldOffset(0x327C)]
    [Source("functions C3B320 and C3B670 set it to 0.5 at each switch and count it down while the stick is tilted, cleared when it isn't")]
    public float SwitchCooldown;

    /// <summary>Most frames the stick may stay tilted before it is let go to count as a flick that switches target</summary>
    [FieldOffset(0x3280)]
    [Source("function C3B320 counts the frames with tilt before the stick is back at rest; more than this is not a flick")]
    public int FlickFrameLimit;

    /// <summary>Stick tilt, 0 to 1, a flick has to reach to switch target</summary>
    [FieldOffset(0x3284)]
    [Source("function C3B320 compares the stick's largest tilt with it")]
    public float FlickMinTilt;

    /// <summary>SwitchInput over the last 16 frames, newest first: two directions and the tilt for each; only filled with UseFlickSwitch on</summary>
    [FieldOffset(0x328C)]
    [Source("function C3B320 shifts it each frame and writes SwitchInput in front")]
    public fixed float StickHistory[48];

    /// <summary>This object, for the multi-lock part that starts here</summary>
    [FieldOffset(0x3350)]
    [Source("function C2DC20 reads UseMultiLock through it")]
    public LockTgtMan* Owner;

    /// <summary>First of 16 targets of the multi-lock: character handle at 0, point number at 8, candidate at 20, locks on it by each weapon slot at 28, progress of the next lock by each weapon slot (0 to 1) at 38, seconds since it was last seen at 50 and score at 58</summary>
    [FieldOffset(0x3358)]
    [Source("function C2C0B0 finds or adds an entry of 60 bytes hex; C2DC20 adds the frame time at 50, C2D010 drops the entry at TentativePlayerParam.LockTargetMarking_TimeOutSec")]
    public nint MultiLockTargets;

    /// <summary>Number of targets in MultiLockTargets</summary>
    [FieldOffset(0x3960)]
    [Source("functions C2CB10 and C2DC20 walk this many entries of MultiLockTargets")]
    public ulong MultiLockTargetCount;

    /// <summary>Pointers to the multi-lock of each weapon slot; the weapon slot is its first byte and the time since the last lock is at 30</summary>
    [FieldOffset(0x5AE8)]
    [Source("function C2D490 updates the four objects; C2E1E0 gives out the locks by BehaviorParam.lockTimeSec, lockCountUpTimeSec and the weapon's largest number of locks")]
    public fixed ulong WeaponMultiLocks[4];

    /// <summary>Handle of the character AssistTarget belongs to, which the multi-lock takes first</summary>
    [FieldOffset(0x5B10)]
    [Source("function C33CC0 fills it from the point of AssistTarget through C2BD00")]
    public ulong AssistTargetHandle;

    /// <summary>Number of the lock-on point on that character</summary>
    [FieldOffset(0x5B18)]
    [Source("function C2BD00 takes bits 3 and up of the lock-on point's byte 75")]
    public int AssistTargetPointIndex;

    /// <summary>Lock-on point of AssistTarget</summary>
    [FieldOffset(0x5B20)]
    [Source("function C2BD00 stores the point")]
    public LockOnPoint* AssistTargetPoint;

    /// <summary>For each weapon slot: the weapon has a lock target</summary>
    [FieldOffset(0x5B28)]
    [Source("function C2D2A0 writes whether the entry of the weapon slot at 3060 has a target")]
    public fixed bool HasWeaponTarget[4];

    /// <summary>Direction the stick was first tilted in</summary>
    [FieldOffset(0x5B30)]
    [Source("function C3B670 stores the direction of SwitchInput and starts again when it turns too far")]
    public fixed float SwitchStartDirection[2];

    /// <summary>Seconds the stick has been held in one direction</summary>
    [FieldOffset(0x5B48)]
    [Source("function C3B670 adds the frame time while the stick stays in SwitchStartDirection")]
    public float SwitchHoldTime;

    /// <summary>Seconds for which PreviousTarget isn't locked on to again</summary>
    [FieldOffset(0x5B50)]
    [Source("function C33CC0 sets it to TentativePlayerParam.DisableLockPrevAutoSightingTargetTime and counts it down after the lock ended")]
    public float PreviousTargetBlockTimer;

    /// <summary>TentativePlayerParam.lockRangeDistanceForBackLock, in metres</summary>
    [FieldOffset(0x5B54)]
    [Source("function C33CC0 copies TentativePlayerParam.lockRangeDistanceForBackLock")]
    public float BackLockRange;

    /// <summary>Cosine of the angle in which another target is searched when switching</summary>
    [FieldOffset(0x5B58)]
    [Source("function C33CC0 stores the cosine of TentativePlayerParam.lockRangeAngleWhenSwitchTarget")]
    public float SwitchAngleCos;

    /// <summary>The stick was let go since lock-on started, so it can switch target</summary>
    [FieldOffset(0x5B5C)]
    [Source("function C3B670 sets it when the stick is tilted less than half and switches target only while it is set")]
    public bool IsSwitchReady;

    /// <summary>Input that switches the target: two directions and how far the stick is tilted</summary>
    [FieldOffset(0x5B60)]
    [Source("function C33CC0 builds it from the camera input of the player's manipulator; the switch functions use the third value as tilt")]
    public fixed float SwitchInput[3];

    /// <summary>Direction of SwitchInput with length 1; 0 while the stick is at rest</summary>
    [FieldOffset(0x5B70)]
    [Source("function C33CC0 divides SwitchInput by its tilt when that is above 0.5, otherwise 0")]
    public fixed float SwitchDirection[2];

    /// <summary>Seconds the mouse movement must last before it can switch target</summary>
    [FieldOffset(0x5B80)]
    [Source("function C33CC0 starts MouseSwitchTimer with it; the constructor takes it from TentativePlayerParam.LockTargetChangeWaitTimeMouse")]
    public float MouseSwitchDelay;

    /// <summary>Seconds left of MouseSwitchDelay</summary>
    [FieldOffset(0x5B84)]
    [Source("function C33CC0 counts it down while the scaled input is above 0.5")]
    public float MouseSwitchTimer;

    /// <summary>Scale of the mouse movement for switching target</summary>
    [FieldOffset(0x5B88)]
    [Source("function C33CC0 multiplies the mouse input by it; the constructor takes it from TentativePlayerParam.LockTargetChangeMouseInputCoefficient")]
    public float MouseSwitchScale;

    /// <summary>Point the player aims at without a target</summary>
    [FieldOffset(0x5B90)]
    [Source("function C38CB0 casts a ray along the camera, up to TentativePlayerParam.AimActLockRangeScale times the weapon's range, and stores what it hits")]
    public Vector4 AimPoint;

    /// <summary>Largest character height, in metres, used to place EyePosition</summary>
    [FieldOffset(0x5BA0)]
    [Source("function C33CC0: smaller of this and the player's height")]
    public float MaxEyeHeight;

    /// <summary>Part of the player's height where EyePosition sits</summary>
    [FieldOffset(0x5BA4)]
    [Source("function C33CC0 multiplies the player's height by it")]
    public float EyeHeightRatio;

    /// <summary>Seconds between two line-of-sight checks of a candidate</summary>
    [FieldOffset(0x5BA8)]
    [Source("function C39B50 adds it to a candidate's timer after each ray cast")]
    public float VisibilityCheckInterval;

    /// <summary>Seconds a locked target may stay out of sight before it counts as hidden</summary>
    [FieldOffset(0x5BAC)]
    [Source("function C33CC0 copies TentativePlayerParam.KeepLockWhenTgtInvisibleTime; C39B50 sets a candidate's timer to it while visible")]
    public float HiddenKeepTime;

    /// <summary>Seconds a target stays lockable after it left the lock-on frame or the range</summary>
    [FieldOffset(0x5BB0)]
    [Source("function C33CC0 copies TentativePlayerParam.LockOnRangeOutRemineTime; C39B50 sets a candidate's timer to it while it is in the lock-on frame and range")]
    public float OutOfViewKeepTime;

    /// <summary>Metres added to all lock-on ranges</summary>
    [FieldOffset(0x5BB4)]
    [Source("functions C33CC0 and C39B50 add it to every candidate's own radius")]
    public float RangeBonus;

    /// <summary>Angle from the camera's direction, in radians, up to which a candidate gets its whole range bonus</summary>
    [FieldOffset(0x5BB8)]
    [Source("function C39B50 compares its cosine with the candidate's angle from the camera")]
    public float FullBonusAngle;

    /// <summary>Angle from the camera's direction, in radians, past which a candidate gets no range bonus</summary>
    [FieldOffset(0x5BBC)]
    [Source("function C39B50 compares its cosine with the candidate's angle from the camera; C33CC0 uses FullBonusAngle when that is larger")]
    public float NoBonusAngle;

    /// <summary>Range in metres in which lock-on points are looked at</summary>
    [FieldOffset(0x5BC0)]
    [Source("LockCamParam.chrLockRangeMaxRadius, blended by RangeBlendRate in C33CC0")]
    public float LockRange;

    /// <summary>Range in metres in which a character on ground of stealth level 1 can be seen; the level comes from the map collision and is 0 in the game's maps</summary>
    [FieldOffset(0x5BC4)]
    [Source("function C39B50 marks a candidate as out of sight when it is farther away than this plus the range bonus and ChrIns+40DF is 1")]
    public float StealthRange1;

    /// <summary>Range in metres in which a character on ground of stealth level 2 or more can be seen; the level comes from the map collision and is 0 in the game's maps</summary>
    [FieldOffset(0x5BC8)]
    [Source("function C39B50 does the same when ChrIns+40DF is 2 or more")]
    public float StealthRange2;

    /// <summary>Not named yet. Seen: passed as xmm0 to 3092C80.</summary>
    [FieldOffset(0x5BD0)]
    public float Unk_5BD0;

    /// <summary>Weight, in metres, of being in front of the camera when targets are scored against distance</summary>
    [FieldOffset(0x5BDC)]
    [Source("function C33CC0 copies TentativePlayerParam.chrFrontScoreDirectionWeightWhenUnlock; C39B50 multiplies the squared cosine of the angle from the camera by it and takes the distance off")]
    public float AngleScoreWeight;

    /// <summary>Angle in radians from the front that gets the whole angle score</summary>
    [FieldOffset(0x5BE4)]
    [Source("inferred: same place and use as in ER; function C33CC0 takes its cosine each frame")]
    public float FullScoreAngle;

    /// <summary>Cosine of FullScoreAngle. Nothing found uses it.</summary>
    [FieldOffset(0x5BE8)]
    [Source("function C33CC0 stores the cosine of FullScoreAngle each frame; nothing found reads it")]
    public float FullScoreAngleCos;

    /// <summary>Range in metres in which a target can be locked, unless its lock-on point has its own</summary>
    [FieldOffset(0x5BF0)]
    [Source("function C33CC0 copies TentativePlayerParam.normalLock_MaxDist; C39B50 uses it for a lock-on point without a range of its own")]
    public float LockKeepRange;

    /// <summary>Distance in metres in which the next target is taken whatever its direction, after the last one is gone</summary>
    [FieldOffset(0x5BF4)]
    [Source("function C33CC0 copies TentativePlayerParam.lockRangeDistanceAfterKillClose; C38480 accepts any direction within it")]
    public float NearSearchRange;

    /// <summary>Largest distance in metres at which the next target is taken after the last one is gone</summary>
    [FieldOffset(0x5BF8)]
    [Source("function C33CC0 copies TentativePlayerParam.lockRangeDistanceAfterKillFar; C38480 refuses what is farther away")]
    public float FarSearchRange;

    /// <summary>Cosine of the angle from the camera in which the next target is taken beyond NearSearchRange</summary>
    [FieldOffset(0x5BFC)]
    [Source("function C33CC0 stores the cosine of TentativePlayerParam.lockRangeAngleAfterKill; C38480 compares it with the candidate's angle from the camera")]
    public float SearchAngleCos;

    /// <summary>Width of the area in which targets are locked, as an angle in radians</summary>
    [FieldOffset(0x5C00)]
    [Source("function C33CC0: TentativePlayerParam.lockRangeHorizontalScreenRatio of the camera's width; C382F0 takes the larger of it and the value of the character")]
    public float LockFrameAngleX;

    /// <summary>Height of the area in which targets are locked, as an angle in radians</summary>
    [FieldOffset(0x5C04)]
    [Source("function C33CC0: TentativePlayerParam.lockRangeVerticalScreenRatio of the camera's height")]
    public float LockFrameAngleY;

    /// <summary>LockCamParam row that replaces the area's one; -1 for none</summary>
    [FieldOffset(0x5C08)]
    [Source("function C33CC0 uses it before AreaLockCamParamId when it isn't negative")]
    public int OverrideLockCamParamId;

    /// <summary>LockCamParam row of the place the player stands in; -1 for none</summary>
    [FieldOffset(0x5C0C)]
    [Source("function 1274D30 sets it from the place the player stands in")]
    public int AreaLockCamParamId;

    /// <summary>Part of the way LockRange moves to the param's value each frame</summary>
    [FieldOffset(0x5C10)]
    [Source("function C33CC0 moves LockRange by this part of the difference every frame")]
    public float RangeBlendRate;

    /// <summary>Seconds for which the camera still counts as locked on after target assist was turned off</summary>
    [FieldOffset(0x5C14)]
    [Source("function C33B60 sets it to TentativePlayerParam.lockOnReleaseHoldTime when target assist goes off, C33CC0 counts it down; 6BB5B0 treats the player as locked on meanwhile")]
    public float ReleaseHoldTimer;

    /// <summary>Lock-on works at all</summary>
    [FieldOffset(0x5C24)]
    [Source("function C33CC0 clears the lock, the request and the timer when it is off")]
    public bool IsLockOnAllowed;

    /// <summary>The player character turns to the locked target</summary>
    [FieldOffset(0x5C25)]
    [Source("function C33CC0 hands the target's position to the character only when it is set")]
    public bool FaceTarget;

    /// <summary>The camera follows the target while target assist is on</summary>
    [FieldOffset(0x5C26)]
    [Source("function C33CC0 passes the target to the camera only when it is set")]
    public bool CameraFollowsTarget;

    /// <summary>The locked target can be switched with the camera inputs</summary>
    [FieldOffset(0x5C28)]
    [Source("function C33CC0 reads the switching inputs only when it is set")]
    public bool CanSwitchTarget;

    /// <summary>Switch target on a flick of the stick; when off, on any strong tilt</summary>
    [FieldOffset(0x5C29)]
    [Source("function C33CC0 picks the flick check (C3B320) or the plain tilt check (C3B670)")]
    public bool UseFlickSwitch;

    /// <summary>Take the next best target when the locked one is lost; when off target assist ends</summary>
    [FieldOffset(0x5C2A)]
    [Source("function C33CC0 turns target assist off on losing the target when it is off")]
    public bool RelockOnLoss;

    /// <summary>No range bonus for candidates in the update that replaces a lost target</summary>
    [FieldOffset(0x5C2B)]
    [Source("function C39B50 uses a range bonus of 0 once the locked target was lost")]
    public bool NoBonusOnRelock;

    /// <summary>The range bonus shrinks from FullBonusAngle to NoBonusAngle</summary>
    [FieldOffset(0x5C2C)]
    [Source("function C39B50 scales the range bonus by angle only when it is set")]
    public bool ReduceBonusByAngle;

    /// <summary>Weapons can lock on to several targets</summary>
    [FieldOffset(0x5C2F)]
    [Source("functions C33CC0 and C2DC20 fill MultiLockTargets only when it is set and empty the list otherwise")]
    public bool UseMultiLock;

    /// <summary>Switching target needs the stick to be held in one direction for a moment</summary>
    [FieldOffset(0x5C31)]
    [Source("function C3B670 switches target after SwitchHoldTime when it is set, at once when it isn't")]
    public bool UseHoldSwitch;

    /// <summary>AimPoint is worked out without a request</summary>
    [FieldOffset(0x5C32)]
    [Source("function C38CB0 works AimPoint out every frame when it is set")]
    public bool AlwaysFindAimPoint;

    /// <summary>Debug: draws the direction the lock-on looks in</summary>
    [FieldOffset(0x5C34)]
    [Source("function C33CC0 draws the lock-on direction from the camera when it is set")]
    public bool DebugDrawLockDirection;

    /// <summary>A target that rushed past the player isn't locked again at once</summary>
    [FieldOffset(0x5C35)]
    [Source("function C33CC0 blocks PreviousTarget when the target passed the player by more than TentativePlayerParam.UnlockAfterCrossingAngleThreshold only when it is set")]
    public bool BlockTargetAfterCrossing;

    /// <summary>Mouse movement used for switching target, before scaling</summary>
    [FieldOffset(0x5C40)]
    [Source("function C33CC0 writes the mouse input before scaling; nothing found reads it")]
    public Vector4 DebugRawInput;

    /// <summary>Mouse movement used for switching target, after scaling and a limit of 1</summary>
    [FieldOffset(0x5C50)]
    [Source("function C33CC0 writes the scaled input; nothing found reads it")]
    public Vector4 DebugScaledInput;

    /// <summary>Position of the last locked target</summary>
    [FieldOffset(0x5C60)]
    [Source("function C33CC0 copies the target's position each frame; nothing found reads it")]
    public Vector4 LastTargetPosition;

    /// <summary>Handle of the last locked character</summary>
    [FieldOffset(0x5C70)]
    [Source("function C33CC0 copies the handle of the target's character")]
    public ulong LastTargetHandle;
}
