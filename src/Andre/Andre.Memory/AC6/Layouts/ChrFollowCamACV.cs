using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ChrFollowCamACV. Camera that follows the player's AC, turned by the stick or by the lock-on. Its settings come from LockCamParam.</summary>
[GameClass("CS::ChrFollowCamACV", Vtable = 0x37D3100, Size = 0x1620)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1620)]
public unsafe struct ChrFollowCamACV
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 2A00C0; passed as xmm0 to 2A00C0; address passed as rdx to 2A00C0.</summary>
    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    /// <summary>Not named yet. Seen: passed as xmm1 to 2A00C0.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    /// <summary>Not named yet. Seen: passed as xmm0 to 6BF4E0; passed as xmm1 to 6E76F0; passed as xmm2 to 2A00C0.</summary>
    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addps CS::ChrFollowCamACV+40); returned by 6E2BB0 virtual CS::ChrFollowCamACV[188]; passed as xmm3 to 2A00C0.</summary>
    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    /// <summary>Orientation of the character and the smoothed position the camera follows.</summary>
    [FieldOffset(0x140)]
    [Source("6E2F30 builds it each frame from the character's orientation and the followed position; the last row is that position")]
    public Matrix4x4 FollowMatrix;

    /// <summary>Point the camera turns around, a little beside or above the followed position.</summary>
    [FieldOffset(0x180)]
    [Source("6E2F30 adds OriginOffset, turned by FollowMatrix, to its position")]
    public Vector4 FocusPoint;

    /// <summary>Position the camera should have, with obstacles counted.</summary>
    [FieldOffset(0x190)]
    [Source("6E2F30 places it behind FocusPoint by the angles at CurrentDistance; a hit of the collision test 6BF720 pulls it in")]
    public Vector4 TargetPosition;

    /// <summary>Position the camera would have at the full distance.</summary>
    [FieldOffset(0x1A0)]
    [Source("6E2F30 stretches the way from FocusPoint to TargetPosition to WantedDistance; the collision test 6BF720 gets it too and can pull it in")]
    public Vector4 FullDistancePosition;

    /// <summary>Position the camera had after the last update.</summary>
    [FieldOffset(0x1B0)]
    [Source("6E2F30 stores the final position of the camera here and measures CurrentDistance from it in the next frame")]
    public Vector4 LastPosition;

    /// <summary>Speed in metres per second that carries the camera along.</summary>
    [FieldOffset(0x1C0)]
    [Source("set by the virtual function 6E2D60; 6E2F30 adds it times the frame time to all positions of the camera")]
    public Vector4 ExtraMove;

    /// <summary>Turn speed in radians per second that carries the camera along.</summary>
    [FieldOffset(0x1D0)]
    [Source("set by the virtual function 6E2D60; 6E2F30 turns the camera around the character by its second value times the frame time")]
    public Vector4 ExtraTurn;

    /// <summary>1 while the player turns the camera, then falls to 0.</summary>
    [FieldOffset(0x1E0)]
    [Source("6E2F30 sets 1 while the player turns the camera and lowers it over AfterTurnFadeTime once AfterTurnHoldLeft is used up")]
    public float AfterTurnWeight;

    /// <summary>Seconds until AfterTurnWeight begins to fall.</summary>
    [FieldOffset(0x1E4)]
    [Source("6E2F30 sets it to AfterTurnHoldTime while the player turns the camera and takes the frame time off")]
    public float AfterTurnHoldLeft;

    /// <summary>How far the faster turning is reached, with the sign of the direction.</summary>
    [FieldOffset(0x1E8)]
    [Source("6E2F30 stores what 6E7610 makes of the stick; 6E5700 mixes TurnSpeed and BoostTurnSpeed by its size")]
    public float TurnBoost;

    /// <summary>True to put the camera in place at once this frame.</summary>
    [FieldOffset(0x1EC)]
    [Source("set by the virtual function 6E2E70, cleared at the end of 6E2F30, which takes the angles anew instead of turning while it is set")]
    public bool IsResetRequested;

    /// <summary>True if the next reset is to use ResetAngles; without it the view direction is kept.</summary>
    [FieldOffset(0x1ED)]
    [Source("6E2F30 takes ResetAngles on a reset when it is set and clears it; the virtual function 6E2D30 returns it")]
    public bool HasResetAngles;

    /// <summary>Pitch and yaw of the camera in radians.</summary>
    [FieldOffset(0x1F0)]
    [Source("6E2F30 adds the stick to it and turns the camera by it")]
    public Vector2 Angles;

    /// <summary>Pitch and yaw in radians on top of Angles.</summary>
    [FieldOffset(0x200)]
    [Source("6E2F30 adds it to Angles for the camera's rotation; a reset clears it")]
    public Vector2 ExtraAngles;

    /// <summary>Sideways tilt of the camera in radians while the AC moves sideways fast.</summary>
    [FieldOffset(0x210)]
    [Source("6E2F30 stores the result of 6E5BC0, which works with the ZTilt fields of TentativePlayerParam, and rolls the camera by it")]
    public float RollAngle;

    /// <summary>Pitch and yaw in radians for the next reset.</summary>
    [FieldOffset(0x220)]
    [Source("6E2F30 copies it to Angles on a reset if HasResetAngles is set")]
    public Vector2 ResetAngles;

    /// <summary>Pitch in radians the camera goes back to.</summary>
    [FieldOffset(0x230)]
    [Source("6E2F30 stores the pitch while the player turns the camera and moves the pitch back towards it with PitchKeepRate")]
    public float RestPitch;

    /// <summary>0 while the player turns the camera, 1 when he lets the stick go or a target is locked, then falls to 0.</summary>
    [FieldOffset(0x234)]
    [Source("6E2F30 writes 0 while IsManualTurn is set, 1 on the frame the stick is let go, on a reset and with a lock-on target, and lowers it over StickReleaseFadeTime once StickReleaseHoldLeft is used up")]
    public float StickReleaseWeight;

    /// <summary>Seconds until StickReleaseWeight begins to fall.</summary>
    [FieldOffset(0x238)]
    [Source("6E2F30 sets it to StickReleaseHoldTime when the stick is let go, on a reset and with a lock-on target, writes 0 during the turn and takes the frame time off otherwise")]
    public float StickReleaseHoldLeft;

    /// <summary>True while the player turns the camera with the stick.</summary>
    [FieldOffset(0x23C)]
    [Source("6E2F30 sets it if the stick is not in its middle; false on a reset or with a lock-on target")]
    public bool IsManualTurn;

    /// <summary>True if the camera looks past the side of the AC.</summary>
    [FieldOffset(0x23D)]
    [Source("6E9630 sets it if LockCamParam.shoulderOverDeg is not 0")]
    public bool IsOverShoulder;

    /// <summary>Angle in radians by which the camera stands to the side.</summary>
    [FieldOffset(0x240)]
    [Source("6E9630 stores LockCamParam.shoulderOverDeg in radians; 6E6660 moves OverShoulderBlend to it")]
    public float OverShoulderAngle;

    /// <summary>Side angle as used now, in radians.</summary>
    [FieldOffset(0x244)]
    [Source("6E6660 blends it towards OverShoulderAngle, with the sign of the side")]
    public BlendedFloat OverShoulderBlend;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x268)]
    public uint Unk_268;

    /// <summary>Offset in metres from the character to the point the camera turns around.</summary>
    [FieldOffset(0x270)]
    [Source("6E2F30 adds it, turned by FollowMatrix, to the followed position; 6E9630 takes its second value from OriginHeight")]
    public Vector4 OriginOffset;

    /// <summary>Height in metres of that point above the character's position.</summary>
    [FieldOffset(0x280)]
    [Source("6E9630 blends it towards LockCamParam.chrOrgOffset_Y")]
    public BlendedFloat OriginHeight;

    [FieldOffset(0x2A4)]
    public float Unk_2A4;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::ChrFollowCamACV+2A4.</summary>
    [FieldOffset(0x2A8)]
    public float Unk_2A8;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::ChrFollowCamACV+2A4; address passed as rcx to 307A3EC.</summary>
    [FieldOffset(0x2AC)]
    public float Unk_2AC;

    /// <summary>Distance in metres between FocusPoint and the camera, as reached now.</summary>
    [FieldOffset(0x2B0)]
    [Source("6E2F30 measures it from FocusPoint to LastPosition, at least 0.5; the virtual function 6E2A90 returns it")]
    public float CurrentDistance;

    /// <summary>Distance in metres the camera should have without obstacles.</summary>
    [FieldOffset(0x2B4)]
    [Source("6E2F30 copies the value of DistanceBlend")]
    public float WantedDistance;

    /// <summary>WantedDistance on its way to a new setting.</summary>
    [FieldOffset(0x2B8)]
    [Source("6E9630 blends it towards LockCamParam.camDistTarget")]
    public BlendedFloat DistanceBlend;

    /// <summary>Camera distance of the row in use, in metres.</summary>
    [FieldOffset(0x2DC)]
    [Source("6E9630 stores LockCamParam.camDistTarget")]
    public float DistanceSetting;

    /// <summary>Radius in metres of the ball that looks for walls between FocusPoint and the camera.</summary>
    [FieldOffset(0x2E0)]
    [Source("constructor 6E0730 sets 0.5; 6E2F30 passes it to the collision test 6BF720")]
    public float CollisionRadius;

    /// <summary>Share of the way forward to the character made up in 1/30 second, as used now.</summary>
    [FieldOffset(0x2F4)]
    [Source("6E91A0 copies the value of FollowRateFrontBlend; 6E5F00 follows the character with it")]
    public float FollowRateFront;

    /// <summary>The same for the way back.</summary>
    [FieldOffset(0x2F8)]
    [Source("6E91A0 copies the value of FollowRateBackBlend; 6E5F00 follows the character with it")]
    public float FollowRateBack;

    /// <summary>Follow rate to the sides, from the row in use.</summary>
    [FieldOffset(0x2FC)]
    [Source("6E9630 stores LockCamParam.chrTransChaseRateForNormalX, between 0 and 1")]
    public float FollowRateSideSetting;

    /// <summary>Follow rate upwards, from the row in use.</summary>
    [FieldOffset(0x300)]
    [Source("6E9630 stores LockCamParam.chrTransChaseRateForNormalU, between 0 and 1")]
    public float FollowRateUpSetting;

    /// <summary>Follow rate downwards, from the row in use.</summary>
    [FieldOffset(0x304)]
    [Source("constructor 6E0730 sets TentativePlayerParam.chrTransChaseRateForNormal; 6E9630 stores LockCamParam.chrTransChaseRateForNormalD, between 0 and 1")]
    public float FollowRateDownSetting;

    /// <summary>Follow rate forwards, from the row in use.</summary>
    [FieldOffset(0x308)]
    [Source("6E91A0 blends FollowRateFront towards it; constructor 6E0730 sets TentativePlayerParam.chrTransChaseRateForNormal")]
    public float FollowRateFrontSetting;

    /// <summary>Follow rate backwards, from the row in use.</summary>
    [FieldOffset(0x30C)]
    [Source("6E9630 stores LockCamParam.chrTransChaseRateForNormalB, between 0 and 1; 6E91A0 blends FollowRateBack towards it")]
    public float FollowRateBackSetting;

    /// <summary>Sideways acceleration at which the follow rate has dropped to SideRateMin.</summary>
    [FieldOffset(0x310)]
    [Source("6E9630 stores LockCamParam.chrTransChaseRateParam_AccelMaxX")]
    public float SideAccelMax;

    /// <summary>Lowest follow rate to the sides.</summary>
    [FieldOffset(0x314)]
    [Source("6E9630 stores the side rate less LockCamParam.chrTransChaseRateParam_ChaseRateDecreaseMaxX")]
    public float SideRateMin;

    /// <summary>Highest follow rate to the sides.</summary>
    [FieldOffset(0x318)]
    [Source("6E9630 stores the same value as in FollowRateSideSetting")]
    public float SideRateMax;

    /// <summary>How fast the follow rate to the sides changes.</summary>
    [FieldOffset(0x31C)]
    [Source("6E9630 stores LockCamParam.chrTransChaseRateForNormalX_LerpRate")]
    public float SideRateLerpRate;

    /// <summary>Vertical acceleration at which the follow rate has dropped to its lowest value.</summary>
    [FieldOffset(0x328)]
    [Source("6E9630 stores LockCamParam.chrTransChaseRateParam_AccelMaxY; 6E5F00 reads it")]
    public float HeightAccelMax;

    /// <summary>Lowest follow rate upwards.</summary>
    [FieldOffset(0x32C)]
    [Source("6E9630 stores the up rate less LockCamParam.chrTransChaseRateParam_ChaseRateDecreaseMaxY; 6E5F00 reads it")]
    public float UpRateMin;

    /// <summary>Highest follow rate upwards.</summary>
    [FieldOffset(0x330)]
    [Source("6E9630 stores the same value as in FollowRateUpSetting")]
    public float UpRateMax;

    /// <summary>Lowest follow rate downwards.</summary>
    [FieldOffset(0x334)]
    [Source("6E9630 stores the down rate less LockCamParam.chrTransChaseRateParam_ChaseRateDecreaseMaxY; 6E5F00 reads it")]
    public float DownRateMin;

    /// <summary>Highest follow rate downwards.</summary>
    [FieldOffset(0x338)]
    [Source("6E9630 stores the same value as in FollowRateDownSetting")]
    public float DownRateMax;

    /// <summary>How fast the follow rate upwards and downwards changes.</summary>
    [FieldOffset(0x33C)]
    [Source("6E9630 stores LockCamParam.chrTransChaseRateForNormalY_LerpRate; 6E5F00 reads it")]
    public float HeightRateLerpRate;

    /// <summary>FollowRateFront on its way to a new setting.</summary>
    [FieldOffset(0x348)]
    [Source("6E91A0 moves it to FollowRateFrontSetting in FollowRateBlendTime")]
    public TimedFloat FollowRateFrontBlend;

    /// <summary>FollowRateBack on its way to a new setting.</summary>
    [FieldOffset(0x360)]
    [Source("6E91A0 moves it to FollowRateBackSetting in FollowRateBlendTime")]
    public TimedFloat FollowRateBackBlend;

    /// <summary>Seconds a new follow rate takes to be reached.</summary>
    [FieldOffset(0x378)]
    [Source("constructor 6E0730 and 6E9630 set 0.2; 6E91A0 takes the settings at once when it is not above 0")]
    public float FollowRateBlendTime;

    /// <summary>Not named yet. Seen: copied to CS::ChrFollowCamACV+2F8 FollowRateBack; copied to CS::ChrFollowCamACV+2F4 FollowRateFront.</summary>
    [FieldOffset(0x37C)]
    public float Unk_37C;

    /// <summary>Share of the difference between the pitch and RestPitch that is left after a frame of 1/30 second; smaller means a faster return.</summary>
    [FieldOffset(0x384)]
    [Source("6E2F30 sets the pitch to RestPitch plus the difference times this and times the frame time in units of 1/30 second; constructor 6E0730 sets 0.3")]
    public float PitchKeepRate;

    /// <summary>Not named yet. Seen: set to a calculation with CS::ChrFollowCamACV+38C; used in addss with a calculation with CS::ChrFollowCamACV+38C; used in subss with CS::ChrFollowCamACV+38C.</summary>
    [FieldOffset(0x388)]
    public float Unk_388;

    /// <summary>Not named yet. Seen: subss CS::ChrFollowCamACV+388.</summary>
    [FieldOffset(0x38C)]
    public float Unk_38C;

    /// <summary>Not named yet. Seen: copied to CS::ChrFollowCamACV+388.</summary>
    [FieldOffset(0x390)]
    public uint Unk_390;

    /// <summary>Difference to OverShoulderAngle in radians that still counts as reached.</summary>
    [FieldOffset(0x3B0)]
    [Source("6E91A0 stores TentativePlayerParam.CameraHorizontalRotMarginDeg in radians; 6E6660 compares the angle left to turn with it")]
    public float OverShoulderMargin;

    [FieldOffset(0x3B8)]
    public float Unk_3B8;

    [FieldOffset(0x3BC)]
    public float Unk_3BC;

    /// <summary>Seconds StickReleaseWeight stays at 1 after the stick is let go.</summary>
    [FieldOffset(0x3C0)]
    [Source("6E2F30 copies it to StickReleaseHoldLeft; constructor 6E0730 sets 0")]
    public float StickReleaseHoldTime;

    /// <summary>Seconds in which StickReleaseWeight falls to 0.</summary>
    [FieldOffset(0x3C4)]
    [Source("6E2F30 divides the frame time by it; constructor 6E0730 sets 1")]
    public float StickReleaseFadeTime;

    /// <summary>Seconds AfterTurnWeight holds after the last stick input.</summary>
    [FieldOffset(0x3C8)]
    [Source("6E2F30 copies it to AfterTurnHoldLeft; constructor 6E0730 sets 2")]
    public float AfterTurnHoldTime;

    /// <summary>Seconds in which AfterTurnWeight falls to 0.</summary>
    [FieldOffset(0x3CC)]
    [Source("6E2F30 divides the frame time by it; constructor 6E0730 sets 1")]
    public float AfterTurnFadeTime;

    /// <summary>Lower limit of the pitch in radians.</summary>
    [FieldOffset(0x3D4)]
    [Source("6E9630 and its part CCF44 blend it towards LockCamParam.rotRangeMinX in radians; 6E5700 limits the pitch with it")]
    public BlendedFloat PitchMin;

    /// <summary>Upper limit of the pitch in radians.</summary>
    [FieldOffset(0x3F8)]
    [Source("the same function blends it towards LockCamParam.rotRangeMaxX; constructor 6E0730 sets 70 degrees")]
    public BlendedFloat PitchMax;

    /// <summary>Lower limit of the yaw in radians.</summary>
    [FieldOffset(0x41C)]
    [Source("the same function blends it towards LockCamParam.rotRangeMinY; constructor 6E0730 sets -360 degrees")]
    public BlendedFloat YawMin;

    /// <summary>Upper limit of the yaw in radians.</summary>
    [FieldOffset(0x440)]
    [Source("the same function blends it towards LockCamParam.rotRangeMaxY; constructor 6E0730 sets 360 degrees")]
    public BlendedFloat YawMax;

    /// <summary>Turn speed at full tilt in radians per second: pitch, yaw.</summary>
    [FieldOffset(0x480)]
    [Source("6E91A0 mixes TurnSpeedSlow and TurnSpeedFast with the square of SpeedSetting")]
    public Vector2 TurnSpeed;

    /// <summary>Turn speed at the lowest camera speed setting, from the row in use.</summary>
    [FieldOffset(0x490)]
    [Source("6E9630 stores LockCamParam.rotSpeed_Min_Y and rotSpeed_Min_X in radians, in its part 5C45675; constructor 6E0730 starts with TentativePlayerParam.Camera_rotSpeed_Min; 6E91A0 uses it for a SpeedSetting of 0")]
    public Vector2 TurnSpeedSlow;

    /// <summary>Turn speed at the highest camera speed setting, from the row in use.</summary>
    [FieldOffset(0x4A0)]
    [Source("6E9630 stores LockCamParam.rotSpeed_Max_Y and rotSpeed_Max_X in radians, in its part 5C45675; constructor 6E0730 starts with TentativePlayerParam.Camera_rotSpeed_Max; 6E91A0 uses it for a SpeedSetting of 1")]
    public Vector2 TurnSpeedFast;

    /// <summary>Turn speed while the stick is held at full tilt, in radians per second: pitch, yaw.</summary>
    [FieldOffset(0x4B0)]
    [Source("6E91A0 mixes it from the next two values; 6E5700 reaches it when TurnBoost is 1 or -1")]
    public Vector2 BoostTurnSpeed;

    /// <summary>BoostTurnSpeed at the lowest camera speed setting, from the row in use.</summary>
    [FieldOffset(0x4C0)]
    [Source("6E9630 stores LockCamParam.rotHiSpeed_Min_Y and rotHiSpeed_Min_X in radians, in its part 5C45675; 6E91A0 uses it for a SpeedSetting of 0")]
    public Vector2 BoostTurnSpeedSlow;

    /// <summary>BoostTurnSpeed at the highest camera speed setting, from the row in use.</summary>
    [FieldOffset(0x4D0)]
    [Source("6E9630 stores LockCamParam.rotHiSpeed_Max_Y and rotHiSpeed_Max_X in radians, in its part 5C45675; constructor 6E0730 starts with TentativePlayerParam.Camera_rotHiSpeed_Max; 6E91A0 uses it for a SpeedSetting of 1")]
    public Vector2 BoostTurnSpeedFast;

    /// <summary>Camera speed setting from 0 to 1.</summary>
    [FieldOffset(0x4E0)]
    [Source("set by the virtual function 6E2DF0, which keeps it between 0 and 1; 6E91A0 mixes the slow and the fast speeds by its square; constructor 6E0730 sets 0.5")]
    public float SpeedSetting;

    /// <summary>Value of that field on its way to the setting of the row in use.</summary>
    [FieldOffset(0x514)]
    [Source("6E9630 blends it towards LockCamParam.lockRotXShiftRatio_Base")]
    public BlendedFloat LockRotXShiftRatioBlend;

    /// <summary>Position of the locked target.</summary>
    [FieldOffset(0x550)]
    [Source("set by the virtual function 6E2DB0 together with HasLockTarget; 6E6660 measures the distance to it")]
    public Vector4 LockTargetPosition;

    /// <summary>True if the camera is to face a locked target this frame.</summary>
    [FieldOffset(0x560)]
    [Source("set by the virtual function 6E2DB0 and cleared at the end of 6E2F30, so it has to be set every frame; the stick does not turn the camera while it is set")]
    public bool HasLockTarget;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x563)]
    public byte Unk_563;

    /// <summary>Not named yet. Seen: set to the result of 6E6B00; returned by 6E2AF0 virtual CS::ChrFollowCamACV[80]; passed as xmm0 to 3093450.</summary>
    [FieldOffset(0x584)]
    public float Unk_584;

    /// <summary>Distance in metres of the point the player aims at.</summary>
    [FieldOffset(0x588)]
    [Source("6E76F0 blends it towards the result of 6E6A30, which reads TentativePlayerParam.shootTargetOffsetDistanceAtUnlock")]
    public float AimDistance;

    /// <summary>Factor on AimDistance.</summary>
    [FieldOffset(0x58C)]
    [Source("the virtual function 6E2B40 returns AimDistance times this; constructor 6E0730 sets 1")]
    public float AimDistanceScale;

    /// <summary>Not named yet. Seen: passed as xmm0 to 2ACAA0; used in subss with CS::ChrFollowCamACV+1F4 Angles+4; set to 0.</summary>
    [FieldOffset(0x5A4)]
    public float Unk_5A4;

    [FieldOffset(0x5E4)]
    public float Unk_5E4;

    [FieldOffset(0x5F0)]
    public float Unk_5F0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x60C)]
    public byte Unk_60C;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x614)]
    public uint Unk_614;

    /// <summary>Row of LockCamParam asked for by the game, used if its priority is high enough; -1 for none.</summary>
    [FieldOffset(0x61C)]
    [Source("set by the virtual function 6E2DA0; 6E6CA0 compares the priority of its row with that of the normal row")]
    public int OverrideLockCamRow;

    /// <summary>Row of LockCamParam in use.</summary>
    [FieldOffset(0x620)]
    [Source("6E4820 and 6E91A0 store the row they found: the wanted row plus the offset of the legs (legTypeLockCamIdOffset), or one of the rows without it")]
    public int LockCamParamId;

    /// <summary>How fast the camera changes over to the settings of another row.</summary>
    [FieldOffset(0x624)]
    [Source("6E91A0 stores LockCamParam.lockCamParamLerpRate and gives it to all blends")]
    public float LerpRate;

    /// <summary>Seconds a blend to other settings takes, if BlendKind is 1.</summary>
    [FieldOffset(0x628)]
    [Source("6E9630 gives it to all blends as the time for blends of the timed kind; constructor 6E0730 sets 0.3")]
    public float BlendTime;

    /// <summary>How the settings change over: 0 at LerpRate, 1 in BlendTime.</summary>
    [FieldOffset(0x62C)]
    [Source("6E9630 gives it to all blends")]
    public byte BlendKind;

    /// <summary>True if the player may turn the camera.</summary>
    [FieldOffset(0x62D)]
    [Source("set by the virtual function 6E2D90; 6E2F30 takes the stick as not moved while it is false")]
    public bool IsStickEnabled;

    /// <summary>True if things between the camera and the AC may be faded out.</summary>
    [FieldOffset(0x62E)]
    [Source("6E2F30 runs ObstacleFade only when it is set and passes it to the collision test")]
    public bool IsObstacleFadeEnabled;

    /// <summary>Part that fades out things between the camera and the AC.</summary>
    [FieldOffset(0x630)]
    [Source("6E2F30 updates it with the things in front of the camera; its constructor 6F2080 reads the settings Game.Camera.Obstacle; its table stands here")]
    public nint ObstacleFade;

    /// <summary>Not named yet. Seen: passed as xmm2 to 5A13F7E.</summary>
    [FieldOffset(0x688)]
    public float Unk_688;

    /// <summary>Not named yet. Seen: used in mulss with CS::ChrFollowCamACV+68C; mulss CS::ChrFollowCamACV+68C.</summary>
    [FieldOffset(0x68C)]
    public float Unk_68C;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 8 of CS::ChrFollowCamACV.</summary>
    [FieldOffset(0x690)]
    public ulong Unk_690;

    /// <summary>RollAngle in degrees.</summary>
    [FieldOffset(0x15D4)]
    [Source("6E2F30 stores RollAngle in degrees")]
    public float RollAngleDegrees;
}
