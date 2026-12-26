using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::LockTgtManImp. Lock-on: collects the lock-on points in range every frame, scores them and picks the player's target</summary>
[GameClass("NS_SPRJ::LockTgtManImp", Vtable = 0x2A1D678, Size = 0x29D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29D0)]
public unsafe struct LockTgtMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First lock-on candidate of this frame</summary>
    [FieldOffset(0x10)]
    [Source("9C5FE0 rebuilds the list from the ActPntMan points in range")]
    public LockOnCandidate* FirstCandidate;

    /// <summary>Last lock-on candidate of the list</summary>
    [FieldOffset(0x18)]
    [Source("9C5FE0 appends new candidates here")]
    public LockOnCandidate* LastCandidate;

    /// <summary>First unused entry of the pool of 64 candidates</summary>
    [FieldOffset(0x20)]
    [Source("9C9230 takes one, 9C92A0 puts one back")]
    public LockOnCandidate* FirstFreeCandidate;

    /// <summary>Handle of the character the player is locked on to; FFFFFFFF for none</summary>
    [FieldOffset(0x28)]
    [Source("9C5FE0 copies the owner handle of the chosen candidate's point here, FFFFFFFF when not locked on")]
    public uint TargetHandle;

    /// <summary>The player is locked on to a target</summary>
    [FieldOffset(0x2830)]
    [Source("9C5FE0 locks the player's target only when it is set, clears it when no target is found")]
    public bool IsLockedOn;

    /// <summary>The state asked for the next update: 1 to lock on, 0 to release</summary>
    [FieldOffset(0x2831)]
    [Source("lock-on button code A74DC0 sets it to the opposite of IsLockedOn; 9C5FE0 copies it to IsLockedOn")]
    public bool LockOnRequest;

    /// <summary>Set it to 1 to drop the lock-on at the next update</summary>
    [FieldOffset(0x2832)]
    [Source("9C5FE0 clears the lock when it is set, then clears it")]
    public bool ReleaseRequest;

    /// <summary>Camera that follows the locked target</summary>
    [FieldOffset(0x2838)]
    [Source("A6F060 stores the map's ChrCam here, A6F8A0 clears it")]
    public ChrCam* ChrCam;

    /// <summary>Only this character may be locked on to in the next update; FFFFFFFF for no limit</summary>
    [FieldOffset(0x2840)]
    [Source("A74DC0 copies a handle from a module of the player here; 9C5FE0 skips every candidate with another owner and sets it back to FFFFFFFF")]
    public uint ForcedTargetHandle;

    /// <summary>Seconds before the right stick, while held, can switch target again; only used when UseFlickSwitch is off</summary>
    [FieldOffset(0x2844)]
    [Source("9CA480 sets it to 0.5 on a switch; 9CA2D0 counts it down and clears it when the stick is under half tilt")]
    public float SwitchCooldown;

    /// <summary>Seconds before the mouse can switch target again</summary>
    [FieldOffset(0x2848)]
    [Source("9CA480 sets it to 0.5 on a switch; 9CA120 counts it down and clears it when the mouse slows down")]
    public float MouseSwitchCooldown;

    /// <summary>Most frames the right stick may stay tilted before it is let go to count as a flick that switches target; default 5</summary>
    [FieldOffset(0x284C)]
    [Source("debug menu text スティック弾きフレーム; 9C9D40 counts the frames with tilt before the stick is back at rest, more than this is not a flick")]
    public int FlickFrameLimit;

    /// <summary>Stick tilt, 0 to 1, a flick has to reach to switch target; default 0.8</summary>
    [FieldOffset(0x2850)]
    [Source("debug menu text スティック弾き強度; 9C9D40 compares the stick's largest tilt with it")]
    public float FlickMinTilt;

    /// <summary>Largest angle, in radians, between the stick or mouse direction and a target for the lock to switch to it; default 90 degrees. Only that default is exact, unless SwitchByStickDirection is on</summary>
    [FieldOffset(0x2854)]
    [Source("debug menu text スティック弾き範囲; 9CA480 compares its cosine with the cosine of the angle, on screen, between the input and each other candidate, divided by their distance on screen unless SwitchByStickDirection is set")]
    public float SwitchMaxAngle;

    /// <summary>Right stick over the last 16 frames, newest first: X, Y and tilt for each; only filled while locked on with UseFlickSwitch on</summary>
    [FieldOffset(0x2858)]
    [Source("9C9D40 shifts it each frame and writes the stick's X, Y and tilt in front")]
    public fixed float StickHistory[48];

    /// <summary>The player switched the locked target in this update</summary>
    [FieldOffset(0x2918)]
    [Source("9CA480 sets it when the lock moves to another candidate; 9C5FE0 clears it before the switching inputs are read")]
    public bool HasSwitchedTarget;

    /// <summary>Largest character height, in metres, used to place the point the lock-on looks from; default 10</summary>
    [FieldOffset(0x291C)]
    [Source("debug menu text TgtHeightMax; 9C5FE0 takes the smaller of this and the player's height")]
    public float MaxEyeHeight;

    /// <summary>Part of the player's height where the point the lock-on looks from sits; default 0.8</summary>
    [FieldOffset(0x2920)]
    [Source("debug menu text TgtHeightRate; 9C5FE0 multiplies the player's height by it")]
    public float EyeHeightRatio;

    /// <summary>Seconds between two line-of-sight checks of a candidate; default 0.5</summary>
    [FieldOffset(0x2924)]
    [Source("debug menu text VisibleCheckIntervalTime; 9C5FE0 adds it to a candidate's timer after each ray cast")]
    public float VisibilityCheckInterval;

    /// <summary>Seconds a locked target may stay out of sight before the lock is lost; default 2</summary>
    [FieldOffset(0x2928)]
    [Source("debug menu text 不可視ロックタイムアウト時間; 9C5FE0 sets a candidate's timer to it while visible and releases the lock at 0")]
    public float HiddenKeepTime;

    /// <summary>Metres added to all lock-on ranges; default 0</summary>
    [FieldOffset(0x292C)]
    [Source("debug menu text LockRangeRadiusBonus; 9C5FE0 adds it to every point's own range bonus")]
    public float RangeBonus;

    /// <summary>Angle from the camera's direction, in radians, up to which a candidate gets its whole range bonus; default 0</summary>
    [FieldOffset(0x2930)]
    [Source("debug menu text ロック範囲半径ボーナス減衰開始角度; 9C5FE0 compares its cosine with the candidate's angle from the camera")]
    public float FullBonusAngle;

    /// <summary>Angle from the camera's direction, in radians, past which a candidate gets no range bonus; default 40 degrees</summary>
    [FieldOffset(0x2934)]
    [Source("debug menu text ロック範囲半径ボーナス減衰終了角度; 9C5FE0 compares its cosine with the candidate's angle from the camera")]
    public float NoBonusAngle;

    /// <summary>Lock-on range in metres, before the point's range bonus</summary>
    [FieldOffset(0x2938)]
    [Source("9C5FE0 moves it towards LockCamParam.chrLockRangeMaxRadius by RangeBlendRate")]
    public float LockRange;

    /// <summary>Range, in metres, past which a target in a dark place counts as out of sight</summary>
    [FieldOffset(0x293C)]
    [Source("9C5FE0 moves it towards LockCamParam.chrLockRangeMaxRadius_forD and hides candidates of darkness level 1 beyond it")]
    public float LockRangeDark;

    /// <summary>Range, in metres, past which a target in a pitch dark place counts as out of sight</summary>
    [FieldOffset(0x2940)]
    [Source("9C5FE0 moves it towards LockCamParam.chrLockRangeMaxRadius_forPD and hides candidates of darkness level 2 or more beyond it")]
    public float LockRangePitchDark;

    /// <summary>Distance from the player, in metres, in which a target can be locked in any direction; default 0</summary>
    [FieldOffset(0x2944)]
    [Source("debug menu text ChrAllRangeLockRadius; 9C5FE0 accepts a candidate this near whatever its direction")]
    public float NearRange;

    /// <summary>Angle in radians from where the player faces in which PlayerConeRange applies; default 30 degrees</summary>
    [FieldOffset(0x2948)]
    [Source("debug menu text ChrFrontRangeLockHalfAng; 9C5FE0 compares its cosine with the candidate's angle from the player's facing")]
    public float PlayerConeAngle;

    /// <summary>Range in metres for targets in front of the player; default 5</summary>
    [FieldOffset(0x294C)]
    [Source("debug menu text ChrFrontRangeLockRadius; 9C5FE0 compares the player's distance with it inside PlayerConeAngle")]
    public float PlayerConeRange;

    /// <summary>Weight, in metres, of being in front of the player when targets are scored against distance; default 10</summary>
    [FieldOffset(0x2950)]
    [Source("debug menu text ChrFrontScoreAddBonusMax; 9C8180 multiplies the player angle part of the score by it")]
    public float AngleScoreWeight;

    /// <summary>Angle, in degrees, from where the player faces that still gets the whole angle score; the game reads FullScoreAngleCos instead</summary>
    [FieldOffset(0x2954)]
    [Source("debug menu text ChrFrontScoreAddBonusMaxEndHalfAng, default 20 with the cosine of 20 degrees next to it")]
    public float FullScoreAngle;

    /// <summary>Cosine of FullScoreAngle</summary>
    [FieldOffset(0x2958)]
    [Source("constructor 9C48B0 stores the cosine of FullScoreAngle; 9C8180 divides the cosine plus 1 of the candidate by it plus 1")]
    public float FullScoreAngleCos;

    /// <summary>Distance from the camera, in metres, in which a target can be locked in any direction; default 0</summary>
    [FieldOffset(0x295C)]
    [Source("debug menu text CamAllRangeLockRadius; 9C5FE0 accepts a candidate this near the camera whatever its direction")]
    public float CameraNearRange;

    /// <summary>Half angle, in radians, left and right of the camera's direction, in which CameraNearConeRange applies while not locked on; default 60 degrees</summary>
    [FieldOffset(0x2960)]
    [Source("debug menu text CamFrontNearRangeLockHalfAng_Yaw; 9C5FE0 compares its cosine with the horizontal angle from the camera")]
    public float CameraNearConeYaw;

    /// <summary>Half angle, in radians, above and below the camera's direction, for CameraNearConeRange while not locked on; default 30 degrees</summary>
    [FieldOffset(0x2964)]
    [Source("debug menu text CamFrontNearRangeLockHalfAng_Pitch; 9C5FE0 compares its cosine with the vertical angle from the camera")]
    public float CameraNearConePitch;

    /// <summary>CameraNearConeYaw while already locked on; default 60 degrees</summary>
    [FieldOffset(0x2968)]
    [Source("debug menu text CamFrontNearRangeLockChangeHalfAng_Yaw; 9C5FE0 uses it in place of CameraNearConeYaw when ChrIns.IsLockedOn is set")]
    public float CameraNearConeYawLocked;

    /// <summary>CameraNearConePitch while already locked on; default 30 degrees</summary>
    [FieldOffset(0x296C)]
    [Source("debug menu text CamFrontNearRangeLockChangeHalfAng_Pitch; 9C5FE0 uses it in place of CameraNearConePitch when ChrIns.IsLockedOn is set")]
    public float CameraNearConePitchLocked;

    /// <summary>Range in metres, from the camera, of the wide cone in front of the camera; default 8</summary>
    [FieldOffset(0x2970)]
    [Source("debug menu text CamFrontNearRangeLockRadius; 9C5FE0 compares the camera's distance with it inside the near cone")]
    public float CameraNearConeRange;

    /// <summary>Half angle, in radians, left and right of the camera's direction, in which CameraFarConeRange applies while not locked on; default 45 degrees</summary>
    [FieldOffset(0x2974)]
    [Source("debug menu text CamFrontFarRangeLockHalfAng_Yaw; 9C5FE0 compares its cosine with the horizontal angle from the camera")]
    public float CameraFarConeYaw;

    /// <summary>Half angle, in radians, above and below the camera's direction, for CameraFarConeRange while not locked on; default 30 degrees</summary>
    [FieldOffset(0x2978)]
    [Source("debug menu text CamFrontFarRangeLockHalfAng_Pitch; 9C5FE0 compares its cosine with the vertical angle from the camera")]
    public float CameraFarConePitch;

    /// <summary>CameraFarConeYaw while already locked on; default 45 degrees</summary>
    [FieldOffset(0x297C)]
    [Source("debug menu text CamFrontFarRangeLockChangeHalfAng_Yaw; 9C5FE0 uses it in place of CameraFarConeYaw when ChrIns.IsLockedOn is set")]
    public float CameraFarConeYawLocked;

    /// <summary>CameraFarConePitch while already locked on; default 30 degrees</summary>
    [FieldOffset(0x2980)]
    [Source("debug menu text CamFrontFarRangeLockChangeHalfAng_Pitch; 9C5FE0 uses it in place of CameraFarConePitch when ChrIns.IsLockedOn is set")]
    public float CameraFarConePitchLocked;

    /// <summary>Range in metres, from the camera, of the narrow cone in front of the camera; default 200, so LockRange is the real limit</summary>
    [FieldOffset(0x2984)]
    [Source("debug menu text CamFrontFarRangeLockRadius; 9C5FE0 compares the camera's distance with it inside the far cone")]
    public float CameraFarConeRange;

    /// <summary>Weight, in metres, of being in the middle of the screen when targets are scored; default 25</summary>
    [FieldOffset(0x2988)]
    [Source("debug menu text CamFrontScoreAddBonusMax; 9C8180 multiplies the cosine of the angle from the camera by it")]
    public float CameraScoreWeight;

    /// <summary>Distance in metres: only when a character is this near does ScoreMode 1 score by distance and the player's facing, else by the middle of the screen; default 15</summary>
    [FieldOffset(0x298C)]
    [Source("debug menu text カメラの中心を優先してロックオンする半径; 9C5FE0 compares the player's distance to every candidate with it")]
    public float CloseFightDistance;

    /// <summary>Angle, in degrees, up or down from the player past which a character doesn't count for CloseFightDistance; default 45; the game reads CloseFightPitchCos instead</summary>
    [FieldOffset(0x2990)]
    [Source("debug menu text カメラの中心を優先してロックオンする角度 with its cosine kept in CloseFightPitchCos")]
    public float CloseFightPitch;

    /// <summary>Cosine of CloseFightPitch</summary>
    [FieldOffset(0x2994)]
    [Source("constructor 9C48B0 stores the cosine of 45 degrees; 9C5FE0 compares the slope to each near character with it")]
    public float CloseFightPitchCos;

    /// <summary>With SwitchPointMode 3: a character nearer than the locked target and at least this many metres from it offers its switch-only points; default 2</summary>
    [FieldOffset(0x2998)]
    [Source("debug menu text ロックオン対象より近いキャラの絞込半径A; 9C5FE0 compares the distance between the locked target and the other character with it")]
    public float SwitchPointMinSpacing;

    /// <summary>With SwitchPointMode 3: a character closer to the target than SwitchPointMinSpacing has to be this many metres nearer to the player to offer its switch-only points; default 1.5</summary>
    [FieldOffset(0x299C)]
    [Source("debug menu text ロックオン対象より近いキャラの絞込半径B; 9C5FE0 adds it to the character's distance and compares that with the locked target's")]
    public float SwitchPointMinLead;

    /// <summary>Seconds the right stick still counts as in use; read by ScoreMode 3 and 4</summary>
    [FieldOffset(0x29A0)]
    [Source("9C5FE0 sets it to StickInputGrace while the stick is used, else counts it down to 0")]
    public float StickInputTimer;

    /// <summary>Seconds the right stick counts as in use after it was let go; default 1</summary>
    [FieldOffset(0x29A4)]
    [Source("debug menu text 右スティックを操作しているとみなす猶予時間[s]")]
    public float StickInputGrace;

    /// <summary>LockCamParam row that replaces the area's one; -1 for none</summary>
    [FieldOffset(0x29A8)]
    [Source("debug menu text ロックカメラパラムID(-1:デフォルト); 9C5FE0 uses it before AreaLockCamParamId when it isn't negative")]
    public int OverrideLockCamParamId;

    /// <summary>LockCamParam row of the place the player stands in; -1 for none</summary>
    [FieldOffset(0x29AC)]
    [Source("debug menu text マップ指定ロックカメラパラムID; A74DC0 sets it from the place the player stands in")]
    public int AreaLockCamParamId;

    /// <summary>Part of the way the ranges move to the param's values each frame; default 0.1</summary>
    [FieldOffset(0x29B0)]
    [Source("debug menu text ロックカメラパラム補間率; 9C5FE0 moves each range by this part of the difference every frame")]
    public float RangeBlendRate;

    /// <summary>How the targets were scored in the last update: 0 distance, player's facing and middle of the screen, 1 distance and player's facing, 2 middle of the screen only</summary>
    [FieldOffset(0x29B4)]
    [Source("9C5FE0 stores the method it hands to 9C8180")]
    public int ScoreMethod;

    /// <summary>Draws the lock-on candidates</summary>
    [FieldOffset(0x29B8)]
    [Source("debug menu text ロックターゲットデバッグ表示が有効か")]
    public bool DebugDrawTargets;

    /// <summary>Shows which candidates had a line-of-sight check in this frame</summary>
    [FieldOffset(0x29B9)]
    [Source("debug menu text 可視判定をしたかデバッグ表示が有効か; 9C9370 colours the candidates that were checked")]
    public bool DebugDrawVisibilityChecks;

    /// <summary>Prints distances, angles and score at each candidate</summary>
    [FieldOffset(0x29BA)]
    [Source("debug menu text デバッグ表示が有効か; 9C9370 prints distance, angle and score of each candidate when set")]
    public bool DebugDrawScores;

    /// <summary>Lock-on works at all; when off, the lock-on button only resets the camera</summary>
    [FieldOffset(0x29BB)]
    [Source("debug menu text ロックモードが有効か; 9C5FE0 clears the lock and the request when it is off")]
    public bool IsLockOnAllowed;

    /// <summary>The player character turns to the locked target; when off only the camera follows it</summary>
    [FieldOffset(0x29BC)]
    [Source("debug menu text プレイヤロックが有効か; 9C5FE0 passes the target to the character only when it is set")]
    public bool FaceTarget;

    /// <summary>The camera follows the locked target</summary>
    [FieldOffset(0x29BD)]
    [Source("debug menu text カメラロックが有効か; 9C5FE0 passes the target to the camera only when it is set")]
    public bool CameraFollowsTarget;

    /// <summary>Debug switch for locking on to the character that talks. Not used in this game.</summary>
    [FieldOffset(0x29BE)]
    [Source("debug menu text 会話キャラを強制ロックが有効か; only the menu uses it")]
    public bool LockOnTalkingChr;

    /// <summary>The locked target can be switched with the camera inputs</summary>
    [FieldOffset(0x29BF)]
    [Source("debug menu text 手動ロック変更が有効か; 9C5FE0 reads the switching inputs only when it is set")]
    public bool CanSwitchTarget;

    /// <summary>Switch target on a flick of the right stick; when off, the default, on any strong tilt</summary>
    [FieldOffset(0x29C0)]
    [Source("debug menu text 弾きターゲット切替を使うか; 9C5FE0 picks the flick check 9C9D40 or the plain tilt check 9CA2D0")]
    public bool UseFlickSwitch;

    /// <summary>Lock on to the next best target when the locked one is lost; when off the lock-on ends</summary>
    [FieldOffset(0x29C1)]
    [Source("debug menu text オートロック変更が有効か; 9C5FE0 ends the lock on losing the target when it is off")]
    public bool RelockOnLoss;

    /// <summary>No range bonus for candidates in the update that replaces a lost target</summary>
    [FieldOffset(0x29C2)]
    [Source("debug menu text オートロック変更制限が有効か; 9C5FE0 uses a range bonus of 0 once the locked target was lost")]
    public bool NoBonusOnRelock;

    /// <summary>The range bonus shrinks from FullBonusAngle to NoBonusAngle</summary>
    [FieldOffset(0x29C3)]
    [Source("debug menu text ロック範囲半径ボーナス減衰が有効か; 9C5FE0 scales the range bonus by angle only when it is set")]
    public bool ReduceBonusByAngle;

    /// <summary>A target out of sight for HiddenKeepTime is lost</summary>
    [FieldOffset(0x29C4)]
    [Source("debug menu text ロック中ターゲットの可視判定でのタイムアウトが有効か; 9C5FE0 counts the HiddenKeepTime timer only when it is set")]
    public bool LoseHiddenTarget;

    /// <summary>Test switch: collision that doesn't stop the camera doesn't hide lock-on targets either</summary>
    [FieldOffset(0x29C5)]
    [Source("debug menu text カメラの当たらないヒットにロックも当たらないテストが有効か; 9C5FE0 casts the visibility ray with 94E4C0 instead of 94E310 when set")]
    public bool IgnoreCameraPassableHits;

    /// <summary>Debug: marks the character that magic would be aimed at. The label calls it the lock target for summoning magic. Off unless the debug menu turns it on.</summary>
    [FieldOffset(0x29C6)]
    [Source("debug menu text 召喚魔法用ロックターゲットデバッグ表示が有効か; 9C9370 draws a mark on the target that 9C5A80 picks while it is set")]
    public bool DebugDrawSummonTargets;

    /// <summary>Target switching goes by the direction of the input only; when off, the default, targets nearer to the locked one on screen are preferred</summary>
    [FieldOffset(0x29C7)]
    [Source("debug menu text スティック入力方向のみを考慮して切り替えするか; 9CA480 brings the direction to each candidate to length 1 when it is set")]
    public bool SwitchByStickDirection;

    /// <summary>Prints the lock-on angles of each character</summary>
    [FieldOffset(0x29C8)]
    [Source("debug menu text キャラごとのロック角度表示が有効か; 9C5FE0 prints yaw and pitch of each candidate when set")]
    public bool DebugDrawAngles;

    /// <summary>Which characters offer their switch-only points: 0 none, 1 every one, 2 the nearest one, 3 the locked target and those clearly nearer to the player; default 3</summary>
    [FieldOffset(0x29C9)]
    [Source("debug menu text ダミーポイントの絞り込み; 9C5FE0 branches on it for the points with IsSwitchOnly")]
    public byte SwitchPointMode;

    /// <summary>How ScoreMethod is chosen: 0 always 0, 1 by CloseFightDistance, 2 by the movement input, 3 by movement input and right stick, 4 by the right stick; default 0</summary>
    [FieldOffset(0x29CA)]
    [Source("debug menu text ロックオン時計算式; 9C5FE0 picks ScoreMethod by it")]
    public byte ScoreMode;
}
