using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrExFollowCam. Camera that follows the player, turned by the stick or by the lock-on</summary>
[GameClass("NS_SPRJ::ChrExFollowCam", Vtable = 0x29A7D88, Size = 0x430)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x430)]
public unsafe struct ChrExFollowCam
{
    [FieldOffset(0x0)]
    public SprjPersCam Base;

    /// <summary>Place of the character the camera is built on, turned half round so that its forward axis points to the back. The last row is the followed position, which trails the character.</summary>
    [FieldOffset(0x60)]
    [Source("73C260 stores the character's axes and place in it; 73A380 draws it at chrOrgPos")]
    public Matrix4x4 CharacterTransform;

    /// <summary>Point the camera follows, above the character's feet.</summary>
    [FieldOffset(0xB0)]
    [Source("73C260 adds OriginOffset to the followed position; 73A380 draws it as chrOrgPos")]
    public Vector4 OriginPosition;

    /// <summary>Point the camera looks at.</summary>
    [FieldOffset(0xC0)]
    [Source("73C260 copies OriginPosition here and lets the camera look at it")]
    public Vector4 LookAtPosition;

    /// <summary>Point between the followed point and the camera that trails the character and so gives the camera its direction.</summary>
    [FieldOffset(0xE0)]
    [Source("73C260 moves it with the character by CameraParam.targetTransChaseRateXZ and targetTransChaseRateY and keeps it at FulcrumDistance; 73A380 draws it as fulcrumPos")]
    public Vector4 FulcrumPosition;

    /// <summary>Place the camera moves to.</summary>
    [FieldOffset(0xF0)]
    [Source("73C260 puts it at CameraDistance behind LookAtPosition, in front of walls; 73A380 draws it as targetPos")]
    public Vector4 TargetPosition;

    /// <summary>Position of the camera before walls push it forward.</summary>
    [FieldOffset(0x100)]
    [Source("73C260 moves it towards TargetPosition by the chase rates, then tests the way to it for walls")]
    public Vector4 UnblockedPosition;

    /// <summary>Position of the camera after the last update.</summary>
    [FieldOffset(0x110)]
    [Source("73C260 stores the position of the camera here at the end of the update")]
    public Vector4 LastPosition;

    /// <summary>Speed in metres per second at which something carries the camera along.</summary>
    [FieldOffset(0x120)]
    [Source("734790 takes it from WorldChrMan, 73C260 adds it times the frame time to all positions of the camera")]
    public Vector4 CarryVelocity;

    /// <summary>Turn speed in radians per second at which something carries the camera along.</summary>
    [FieldOffset(0x130)]
    [Source("734790 takes it from WorldChrMan, 73C260 turns the camera around the player by its second value times the frame time")]
    public Vector4 CarryTurnSpeed;

    /// <summary>Camera stick when it was last moved: up/down, then left/right.</summary>
    [FieldOffset(0x140)]
    [Source("73C260 keeps the camera stick here and goes on turning by it while TurnFadeLeft runs")]
    public Vector4 LastTurnInput;

    /// <summary>1 while the player turns the camera, then falls to 0. At 1 the camera moves to its place at once.</summary>
    [FieldOffset(0x150)]
    [Source("73C260 sets 1 on input and lowers it over CameraParam.rotCtrlEndReleaseTime after ManualTurnHoldLeft; debug menu 73B300 text RotCtrlRate")]
    public float ManualTurnWeight;

    /// <summary>Seconds until ManualTurnWeight begins to fall.</summary>
    [FieldOffset(0x154)]
    [Source("73C260 sets it to CameraParam.rotCtrlEndWaitTime on input and counts it down; debug menu 73B300 text RotCtrlEndWaitRemainTime")]
    public float ManualTurnHoldLeft;

    /// <summary>Seconds in which the turning still runs out after the stick was let go.</summary>
    [FieldOffset(0x158)]
    [Source("73C260 sets it to CameraParam.rotSpeedTransTime on input, counts it down and scales LastTurnInput by its share of TurnFadeTime")]
    public float TurnFadeLeft;

    /// <summary>Seconds the turning takes to run out.</summary>
    [FieldOffset(0x15C)]
    [Source("73C260 copies CameraParam.rotSpeedTransTime")]
    public float TurnFadeTime;

    /// <summary>How far the faster turning is reached, with the sign of the direction.</summary>
    [FieldOffset(0x160)]
    [Source("73C260 moves it towards 1 or -1 over CameraParam.rotHiSpeedRateIncTime while the stick is fully tilted sideways; debug menu 73B300 text RotHiSpeedRate")]
    public float TurnBoost;

    /// <summary>Request: put the camera in its place at once, behind the player or at SnapAngles.</summary>
    [FieldOffset(0x164)]
    [Source("73C260 then puts the camera in place without any chasing and clears it; 734790 sets it; debug menu 73B300 text ResetRequest")]
    public bool IsSnapRequested;

    /// <summary>A snap uses the yaw of SnapAngles too.</summary>
    [FieldOffset(0x165)]
    [Source("73C260 takes both SnapAngles when it is set and clears it, else the yaw behind the player; debug menu 73B300 text ResetCamRot")]
    public bool HasSnapAngles;

    /// <summary>Pitch and yaw of the camera in radians.</summary>
    [FieldOffset(0x170)]
    [Source("73C260 adds the input to it and makes the camera's direction from it; debug menu 73B300 text CamRotX for the first value")]
    public Vector2 Angles;

    /// <summary>Pitch and yaw in radians for the next snap. The yaw counts only with HasSnapAngles.</summary>
    [FieldOffset(0x180)]
    [Source("734790 fills it from the aim camera when aiming ends, 73C260 copies it to Angles; debug menu 73B300 texts ResetCamRotX and ResetCamRotY")]
    public Vector2 SnapAngles;

    /// <summary>Pitch in radians the camera goes back to when it turns behind the player.</summary>
    [FieldOffset(0x190)]
    [Source("73C260 stores the pitch here while the player turns the camera, and uses it as the pitch of a reset; debug menu 73B300 text TargetRotX")]
    public float RestPitch;

    /// <summary>1 after the player has turned the camera: it keeps its direction when the character walks. At 0 the direction trails the character.</summary>
    [FieldOffset(0x194)]
    [Source("73C260 sets 0 while the stick turns the camera and 1 after it, then lowers it over CameraParam.transChaseByControlEndReleaseTime; it moves FulcrumPosition with the character by this share; debug menu 73B300 text TransChaseByControlEndRate")]
    public float ManualFollowRate;

    /// <summary>Seconds until ManualFollowRate begins to fall.</summary>
    [FieldOffset(0x198)]
    [Source("73C260 sets it to CameraParam.transChaseByControlEndWaitTime and counts it down; debug menu 73B300 text TransChaseByControlEndWaitRemainTime")]
    public float ManualFollowHoldLeft;

    /// <summary>The player turns the camera.</summary>
    [FieldOffset(0x19C)]
    [Source("73C260 sets it while the stick or mouse turns the camera; debug menu 73B300 text IsHandControl")]
    public bool IsManualTurn;

    /// <summary>The camera turns to the target of the grappling hook.</summary>
    [FieldOffset(0x19D)]
    [Source("73C260 turns by CameraParam.wireRotX and wireRotY to the target of WireActionTargetMng while it is set and clears it when both angles are reached or the player turns the camera")]
    public bool IsTurningToWireTarget;

    /// <summary>The camera stick was in use in the last update.</summary>
    [FieldOffset(0x19F)]
    [Source("73C260 stores at each update whether the camera stick was in use")]
    public bool WasStickTurning;

    /// <summary>CameraParam row in use; 0 for the blended values in ChrCamParam.</summary>
    [FieldOffset(0x1A4)]
    [Source("73C260 copies it from GameMan, 741E70 looks the CameraParam row up; debug menu 73B300 names it the camera param ID with 0 as default")]
    public int CameraParamId;

    /// <summary>Position of the character in the last update.</summary>
    [FieldOffset(0x1C0)]
    [Source("1155D20 stores the character's position here and measures its movement with it")]
    public Vector4 LastCharacterPosition;

    /// <summary>Position that trails the character, before walls are tested.</summary>
    [FieldOffset(0x1D0)]
    [Source("1155D20 stores the position it worked out here")]
    public Vector4 FollowedPosition;

    /// <summary>Yaw in radians an animation turns the camera to.</summary>
    [FieldOffset(0x1E0)]
    [Source("73C260 stores the yaw an animation event asks for here, turned the asked way round")]
    public float AnimCameraYaw;

    /// <summary>Seconds in which the distance rates still differ after the camera hit a wall.</summary>
    [FieldOffset(0x1E4)]
    [Source("73C260 sets it to CameraParam.targetChaseDistRateTime when a wall stands in the way of the camera, and counts it down")]
    public float WallHitTimeLeft;

    /// <summary>Share of the way to the wanted distance the camera makes up each update, on the ground plane.</summary>
    [FieldOffset(0x1E8)]
    [Source("73C260 mixes CameraParam.targetChaseDistRateXZ_ForHitWall and targetChaseDistRateXZ by WallHitTimeLeft")]
    public float DistanceRateXZ;

    /// <summary>The same for the height.</summary>
    [FieldOffset(0x1EC)]
    [Source("73C260 mixes CameraParam.targetChaseDistRateY_ForHitWall and targetChaseDistRateY by WallHitTimeLeft")]
    public float DistanceRateY;

    /// <summary>Pitch and yaw in radians when an animation began to turn the camera.</summary>
    [FieldOffset(0x1F0)]
    [Source("73C260 stores the angles at the start of an animation's camera event and blends from them")]
    public Vector2 AnimStartAngles;

    /// <summary>Offset in metres from the character to the point the camera follows, along the axes of CharacterTransform.</summary>
    [FieldOffset(0x200)]
    [Source("73C260 takes it from CameraParam.chrOrgOffsetX to Z and blends the second value towards LockCamParam.chrOrgOffset_Y; debug menu 73B300 text ChrOrgOffset")]
    public Vector4 OriginOffset;

    /// <summary>Distance in metres from LookAtPosition to FulcrumPosition.</summary>
    [FieldOffset(0x210)]
    [Source("73C260 takes CameraParam.fulcrumDistRate of PositionDistance, at least fulcrumDistMin; debug menu 73B300 text FulcrumDist")]
    public float FulcrumDistance;

    /// <summary>Distance in metres between LookAtPosition and the wanted place of the camera.</summary>
    [FieldOffset(0x214)]
    [Source("73C260 puts TargetPosition this far from LookAtPosition; debug menu 73B300 text CamDist")]
    public float CameraDistance;

    /// <summary>Distance CameraDistance is set to.</summary>
    [FieldOffset(0x218)]
    [Source("73C260 blends it towards LockCamParam.camDistTarget or the distance an animation asks for, then sets CameraDistance to it; debug menu 73B300 text CamDistTarget")]
    public float TargetCameraDistance;

    /// <summary>Distance in metres when an animation began to change it.</summary>
    [FieldOffset(0x21C)]
    [Source("73C260 copies TargetCameraDistance here when an animation begins to change the distance, and blends from it")]
    public float AnimDistanceStart;

    /// <summary>Share of the way to the character made up in each thirtieth of a second, on the ground plane.</summary>
    [FieldOffset(0x220)]
    [Source("73C260 moves it to CameraParam.chrTransChaseRateXZ_ForNormal, or sets chrTransChaseRateXZ_ForEscapeWall at a wall; 1155D20 follows the character with it; debug menu 73B300 text ChrTransChaseRateXZ")]
    public float FollowRateXZ;

    /// <summary>The same for the height.</summary>
    [FieldOffset(0x224)]
    [Source("the same with CameraParam.chrTransChaseRateY_ForNormal and chrTransChaseRateY_ForEscapeWall; debug menu 73B300 text ChrTransChaseRateY")]
    public float FollowRateY;

    /// <summary>Share of the way to TargetPosition the camera makes up on the ground plane when it is not locked on or resetting.</summary>
    [FieldOffset(0x228)]
    [Source("73C260 moves it to CameraParam.targetChaseRateXZForNormal, or sets targetChaseRateXZForEscapeWall at a wall, and moves the camera to TargetPosition with it; debug menu 73B300 text TargetChaseRateXZ")]
    public float TargetChaseRateXZ;

    /// <summary>Distance in metres between LookAtPosition and the camera, walls included.</summary>
    [FieldOffset(0x22C)]
    [Source("73C260 measures it from LookAtPosition to the camera")]
    public float PositionDistance;

    /// <summary>Lower limit of the pitch in radians.</summary>
    [FieldOffset(0x230)]
    [Source("742230 blends it towards LockCamParam.rotRangeMinX, turned from degrees to radians; debug menu 73B300 text MinX of RotRange")]
    public float PitchMin;

    /// <summary>Upper limit of the pitch in radians.</summary>
    [FieldOffset(0x234)]
    [Source("742230 blends it towards CameraParam.rotRangeXMax; debug menu 73B300 text MaxX of RotRange")]
    public float PitchMax;

    /// <summary>Lower limit of the yaw in radians.</summary>
    [FieldOffset(0x238)]
    [Source("742230 blends it towards CameraParam.rotRangeYMin around a base direction; debug menu 73B300 text MinY of RotRange")]
    public float YawMin;

    /// <summary>Upper limit of the yaw in radians.</summary>
    [FieldOffset(0x23C)]
    [Source("742230 blends it towards CameraParam.rotRangeYMax around a base direction; debug menu 73B300 text MaxY of RotRange")]
    public float YawMax;

    /// <summary>Turn speed at full tilt in radians per second: pitch, yaw.</summary>
    [FieldOffset(0x250)]
    [Source("73C260 mixes CameraParam.rotSpeed_Min and rotSpeed_Max with the square of SpeedSetting; debug menu 73B300 text RotSpeed")]
    public Vector2 TurnSpeed;

    /// <summary>Turn speed with full TurnBoost in radians per second: pitch, yaw.</summary>
    [FieldOffset(0x260)]
    [Source("73C260 mixes CameraParam.rotHiSpeed_Min and rotHiSpeed_Max with the square of SpeedSetting; debug menu 73B300 text RotHiSpeed")]
    public Vector2 BoostedTurnSpeed;

    /// <summary>Camera speed from the options, 0 to 1.</summary>
    [FieldOffset(0x270)]
    [Source("734790 takes a tenth of the first byte of the game options, limited to 0 to 1; debug menu 73B300 text OptionRotSpeedRate")]
    public float SpeedSetting;

    /// <summary>How far from the middle of the picture a locked target sits up or down, as a share of half the field of view.</summary>
    [FieldOffset(0x278)]
    [Source("73C260 blends it towards LockCamParam.lockRotXShiftRatio and multiplies half the field of view by it; debug menu 73B300 text LockRotXShiftRatio")]
    public float LockPitchShiftRatio;

    /// <summary>Position of the locked target.</summary>
    [FieldOffset(0x280)]
    [Source("734790 copies it from the lock-on target handed over, 73C260 turns the camera to it")]
    public Vector4 LockTargetPosition;

    /// <summary>Point the lock-on turns the camera to.</summary>
    [FieldOffset(0x290)]
    [Source("73C260 takes CameraParam.lockTgtPosRate of the way from the followed point to LockTargetPosition; 73A380 draws it as lockTgtPos")]
    public Vector4 LockAimPosition;

    /// <summary>The camera is turned to a locked target in this update.</summary>
    [FieldOffset(0x2A0)]
    [Source("734790 sets it with a lock target, 73C260 then turns the camera to the target and clears it at the end")]
    public bool IsLockedOn;

    /// <summary>The locked target uses the LockCamParam row for bosses.</summary>
    [FieldOffset(0x2A1)]
    [Source("734790 sets it with the target; 73C260 looks for the boss lock-on row only while it is set")]
    public bool IsBossLockTarget;

    /// <summary>Request: turn the camera behind the player.</summary>
    [FieldOffset(0x2A2)]
    [Source("734790 sets it from the same flag of ChrCam, 73C260 starts the reset with it and clears it")]
    public bool IsResetRequested;

    /// <summary>The camera is turning behind the player.</summary>
    [FieldOffset(0x2A3)]
    [Source("73C260 sets it with ResetAngles, turns to them by CameraParam.lockRotChaseRateX and lockRotChaseRateY, and clears it within one degree")]
    public bool IsResetting;

    /// <summary>Seconds left of the reset. The player can't break it off by turning the camera before they are over.</summary>
    [FieldOffset(0x2A4)]
    [Source("73C260 sets it to CameraParam.forceFrontLockTime and counts it down; debug menu 73B300 text ForceFrontLockRemainTime")]
    public float ResetTimeLeft;

    /// <summary>Pitch and yaw in radians the reset turns to.</summary>
    [FieldOffset(0x2B0)]
    [Source("73C260 makes them from the character's facing and RestPitch and moves Angles to them")]
    public Vector2 ResetAngles;

    /// <summary>RestPitch follows the pitch while locked on.</summary>
    [FieldOffset(0x2C0)]
    [Source("73C260 then copies the pitch to RestPitch while locked on; debug menu 73B300 text UpdateTargetRotXByLock")]
    public bool UpdatesRestPitchOnLock;

    /// <summary>A reset also levels the camera and changes RestPitch.</summary>
    [FieldOffset(0x2C1)]
    [Source("73C260 then levels the pitch in a reset and copies it to RestPitch, as with IsPitchResetEnabled; debug menu 73B300 text UpdateTargetRotXByFrontLock")]
    public bool UpdatesRestPitchOnReset;

    /// <summary>Option: a camera reset also resets up and down.</summary>
    [FieldOffset(0x2C2)]
    [Source("734790 copies the game option; 73C260 then turns the pitch to 0 in a reset instead of RestPitch; debug menu 73B300 text OptionIsReset_UD")]
    public bool IsPitchResetEnabled;

    /// <summary>The camera may turn away from a wall by itself.</summary>
    [FieldOffset(0x320)]
    [Source("73C260 sets it when neither of the two side tests hits a wall, clears it when the player, a lock-on, a reset or a snap turns the camera, and turns away from a wall only while it is set; debug menu 73B300 text IsEscapeWallMode")]
    public bool IsEscapeWallReady;

    /// <summary>Not used in this game; always 0.</summary>
    [FieldOffset(0x330)]
    [Source("73C260 only sets it to 0; debug menu 73B300 text EscapeWallRotX")]
    public float EscapeWallPitch;

    /// <summary>Yaw in radians the camera turns in this update to get away from a wall.</summary>
    [FieldOffset(0x334)]
    [Source("73C260 raises it by CameraParam.escapeWallRotAddY, limits it with escapeWallRotMaxY and takes it off the yaw at each update; debug menu 73B300 text EscapeWallRotY")]
    public float EscapeWallYawStep;

    /// <summary>Share of the way the test to one side got before it hit a wall; 0 when it hit nothing.</summary>
    [FieldOffset(0x340)]
    [Source("73C260 stores the result of the sphere cast to one side; debug menu 73B300 text EscapeWallWingHitFractionPlus")]
    public float EscapeWallHitPlus;

    /// <summary>Share of the way the test to the other side got before it hit a wall; 0 when it hit nothing.</summary>
    [FieldOffset(0x344)]
    [Source("73C260 stores the result of the sphere cast to the other side; debug menu 73B300 text EscapeWallWingHitFractionMinus")]
    public float EscapeWallHitMinus;

    /// <summary>The camera keeps out of the range around characters that can be locked on.</summary>
    [FieldOffset(0x348)]
    [Source("73C260 then moves the camera out of the ranges around the lock-on points; debug menu 73B300, switch for the use of the territory avoidance")]
    public bool IsTerritoryAvoided;

    /// <summary>Debug switch: draws the ranges the camera keeps out of.</summary>
    [FieldOffset(0x349)]
    [Source("73C260 then draws the ranges; debug menu 73B300, switch for showing the territory range")]
    public bool IsTerritoryDrawn;

    /// <summary>Place of the camera while the ranges around characters are tested.</summary>
    [FieldOffset(0x350)]
    [Source("73C260 copies the camera's matrix here, moves it out of the ranges and copies it back")]
    public Matrix4x4 TerritoryTransform;

    /// <summary>LockCamParam row that wins over all others; -1 for none.</summary>
    [FieldOffset(0x390)]
    [Source("73C260 takes it over all others when it is not negative; debug menu 73B300, lock camera row with -1 for the default; the constructor 739210 sets -1")]
    public int ForcedLockCamParamId;

    /// <summary>LockCamParam row that replaces the one of an event; -1 for none.</summary>
    [FieldOffset(0x394)]
    [Source("73C260 takes it before the row an event stored in GameMan; debug menu 73B300, lock camera row given by an event")]
    public int EventLockCamParamId;

    /// <summary>LockCamParam row that replaces the one for a locked boss; -1 for none.</summary>
    [FieldOffset(0x398)]
    [Source("73C260 takes it before the row in GameMan while IsBossLockTarget is set; debug menu 73B300, lock camera row for the boss lock-on")]
    public int BossLockCamParamId;

    /// <summary>LockCamParam row that replaces the one of the CameraSetParam row; every other row wins over it. -1 for none.</summary>
    [FieldOffset(0x39C)]
    [Source("73C260 takes it before the row of ChrCamParam; debug menu 73B300, lock camera row given by the map")]
    public int MapLockCamParamId;

    /// <summary>Pitch in radians the camera turns in each update of a fall; grows while it lasts.</summary>
    [FieldOffset(0x3A0)]
    [Source("73C260 raises it by CameraParam.fallTargetRot times the frame time and FallStrength, and adds it to the pitch at each update")]
    public float FallPitchSpeed;

    /// <summary>Seconds the camera still turns during a fall.</summary>
    [FieldOffset(0x3A4)]
    [Source("73C260 sets it between CameraParam.fallMinTime and fallMaxTime by FallStrength, and counts it down")]
    public float FallTurnTimeLeft;

    /// <summary>How strongly a fall turns the camera, 0 to 1.</summary>
    [FieldOffset(0x3A8)]
    [Source("73C260 divides the height of the fall by CameraParam.fallBaseHeight")]
    public float FallStrength;

    /// <summary>The camera stick turns the camera.</summary>
    [FieldOffset(0x3AC)]
    [Source("734790 copies its argument; 73C260 reads the camera stick only while it is set")]
    public bool IsStickEnabled;

    /// <summary>Things between the camera and the player are faded out.</summary>
    [FieldOffset(0x3AD)]
    [Source("73C260 then fades what a sphere cast from the camera to the player hits; constructor 739210 reads Game.Camera.Obstacle.EnableFade")]
    public bool IsObstacleFadeEnabled;

    /// <summary>The player is faded out when the camera is close.</summary>
    [FieldOffset(0x3AE)]
    [Source("73C260 then fades the player closer than CameraParam.playerFadeDist")]
    public bool IsPlayerFadeEnabled;

    /// <summary>During a throw the camera turns to the lock target only when that is not the character being thrown.</summary>
    [FieldOffset(0x3AF)]
    [Source("734790 tests it while the player is in a throw; debug menu 73B300, switch for changing the camera by throw and lock target")]
    public bool IsThrowTargetCameraEnabled;

    /// <summary>Fades the player and things that stand in the way of the camera.</summary>
    [FieldOffset(0x3B0)]
    [Source("vtable of an embedded NS_SPRJ::CSCamFadeSlot, whose own fields aren't traced")]
    public nint PlayerFade;

    /// <summary>Debug menu value for the test for things in front of the camera, in metres. The camera itself takes the radius from CameraParam.</summary>
    [FieldOffset(0x408)]
    [Source("debug menu 73B300 text CamCast Sphere radius(Grass); 73C260 does not read it")]
    public float FadeTestRadius;

    /// <summary>Opacity the player is faded to.</summary>
    [FieldOffset(0x40C)]
    [Source("73C260 gives it to PlayerFade for the player; debug menu 73B300 text CamFade Player Model Target Alpha")]
    public float PlayerFadeOpacity;

    /// <summary>Tilt of the picture to the side in radians; the debug menu shows it in degrees.</summary>
    [FieldOffset(0x418)]
    [Source("73C260 turns the finished camera around its forward axis by it; debug menu 73B300 text Dutch(degree)")]
    public float DutchAngle;

    /// <summary>Debug switch: draws the state of the camera.</summary>
    [FieldOffset(0x41C)]
    [Source("73A380 draws the points of the camera with it; debug menu 73B300 text EnableDbgDisp")]
    public bool IsDebugDrawEnabled;

    /// <summary>Debug switch: draws the wall tests.</summary>
    [FieldOffset(0x41D)]
    [Source("73A380 draws the wall tests with it; debug menu 73B300 text EnableDbgDispForEscapeWallWing")]
    public bool IsEscapeWallDrawn;

    /// <summary>Switch for the follow camera. It has no effect while the game runs.</summary>
    [FieldOffset(0x41E)]
    [Source("constructor 739210 reads Game.IsUseChrFollowCam; debug menu 73B300 text EnableChrFollowCam; only the constructor 733850 tests it")]
    public bool IsFollowEnabled;

    /// <summary>Debug menu switch that the camera does not read.</summary>
    [FieldOffset(0x41F)]
    [Source("debug menu 73B300, switch for the camera mode param of the map; 73C260 does not read it")]
    public bool IsMapParamEnabled;

    /// <summary>The camera sets the height of LookAtPosition by its distance.</summary>
    [FieldOffset(0x420)]
    [Source("73C260 then raises LookAtPosition when the camera stands so far away that half the picture is higher than OriginOffset; debug menu 73B300, automatic height adjustment")]
    public bool IsAutoHeightEnabled;
}
