using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrExFollowCam. Camera that follows the player, turned by the stick or by the lock-on</summary>
[GameClass("CS::ChrExFollowCam", Vtable = 0x2A2CCB0, Size = 0x4A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4A0)]
public unsafe struct ChrExFollowCam
{
    [FieldOffset(0x0)]
    public CSPersCam Base;

    /// <summary>The camera that owns this one.</summary>
    [FieldOffset(0x60)]
    [Source("3B5410 sets it; 3B7BF0 reads the stick input through it")]
    public ChrCam* Owner;

    /// <summary>Movement in metres of the object under the player, which carries the player and the camera along.</summary>
    [FieldOffset(0x120)]
    [Source("3B11D0 copies it from the physics module's GroundMove, 3B5AD0 adds it to all positions of the camera")]
    public Vector4 GroundMove;

    /// <summary>Turn in radians of the object under the player, which carries the camera along.</summary>
    [FieldOffset(0x130)]
    [Source("copied beside GroundMove; 3B5AD0 turns the camera around the player by its second value")]
    public Vector4 GroundTurn;

    /// <summary>1 while the player turns the camera, then falls to 0.</summary>
    [FieldOffset(0x140)]
    [Source("3B7BF0 sets 1 on input and lowers it over ManualTurnFadeTime after ManualTurnHoldLeft")]
    public float ManualTurnWeight;

    /// <summary>Seconds until ManualTurnWeight begins to fall.</summary>
    [FieldOffset(0x144)]
    [Source("3B7BF0 sets it to ManualTurnHoldTime on input and takes the frame time off")]
    public float ManualTurnHoldLeft;

    /// <summary>How far the faster turning is reached, with the sign of the direction.</summary>
    [FieldOffset(0x148)]
    [Source("3B7BF0 moves it towards 1 or -1 while the stick is fully tilted sideways")]
    public float TurnBoost;

    /// <summary>Pitch and yaw of the camera in radians.</summary>
    [FieldOffset(0x150)]
    [Source("3B7BF0 adds the input to it, 3B58D0 and 1B9AC0 make the camera's rotation from it")]
    public Vector2 Angles;

    /// <summary>Pitch in radians the camera goes back to.</summary>
    [FieldOffset(0x160)]
    [Source("3B7BF0 stores the pitch on input and otherwise moves the pitch back towards it; PitchKeepRate sets how fast")]
    public float RestPitch;

    /// <summary>Offset in metres from the character to the point the camera follows.</summary>
    [FieldOffset(0x190)]
    [Source("3B7570 blends its second value towards LockCamParam.chrOrgOffset_Y, 3B8440 adds it to the character's position")]
    public Vector4 OriginOffset;

    /// <summary>Distance in metres between the followed point and the camera.</summary>
    [FieldOffset(0x1B8)]
    [Source("3B7570 blends it towards LockCamParam.camDistTarget")]
    public float CameraDistance;

    /// <summary>Share of the way to the character made up each frame, as used now.</summary>
    [FieldOffset(0x1CC)]
    [Source("moves towards FollowRate each frame, 3B8440 follows the character with it")]
    public float CurrentFollowRate;

    /// <summary>Wanted follow rate.</summary>
    [FieldOffset(0x1D0)]
    [Source("3B7570 takes LockCamParam.chrTransChaseRateForNormal, or DefaultFollowRate when that is negative")]
    public float FollowRate;

    /// <summary>Follow rate for rows without one.</summary>
    [FieldOffset(0x1D4)]
    [Source("3B7570 sets 0.1 or 0.15")]
    public float DefaultFollowRate;

    /// <summary>Share of the difference between the pitch and RestPitch that is left after 1/30 second; smaller means a faster return.</summary>
    [FieldOffset(0x1E0)]
    [Source("3B7BF0 multiplies the difference between the pitch and RestPitch by it, by 30 times the frame time; the constructor 3B3730 sets 0.3")]
    public float PitchKeepRate;

    /// <summary>The camera lags behind the player a little; off, it stays in place.</summary>
    [FieldOffset(0x240)]
    [Source("inferred: byte 2Fh of the game options; 3B7570 sets low follow rates with it and rates of 1 without")]
    public bool IsFollowLagEnabled;

    /// <summary>Seconds the manual turn holds after the last input, 2.</summary>
    [FieldOffset(0x24C)]
    [Source("3B7BF0 copies it to ManualTurnHoldLeft")]
    public float ManualTurnHoldTime;

    /// <summary>Seconds in which ManualTurnWeight falls to 0.</summary>
    [FieldOffset(0x250)]
    [Source("3B7BF0 divides the frame time by it")]
    public float ManualTurnFadeTime;

    /// <summary>Seconds of full tilt until the faster turning is reached.</summary>
    [FieldOffset(0x254)]
    [Source("3B7BF0 divides the frame time by it for TurnBoost")]
    public float TurnBoostTime;

    /// <summary>Lower limit of the pitch in radians.</summary>
    [FieldOffset(0x258)]
    [Source("3B7570 blends it towards LockCamParam.rotRangeMinX, 3B7BF0 limits the pitch with it")]
    public float PitchMin;

    /// <summary>Upper limit of the pitch in radians.</summary>
    [FieldOffset(0x25C)]
    [Source("3B7BF0 limits the pitch with it")]
    public float PitchMax;

    /// <summary>Turn speed at full tilt in radians per second: pitch, yaw.</summary>
    [FieldOffset(0x270)]
    [Source("3B5AD0 mixes TurnSpeedSlow and TurnSpeedFast with the square of SpeedSetting")]
    public Vector2 TurnSpeed;

    /// <summary>Turn speed at the lowest camera speed setting.</summary>
    [FieldOffset(0x280)]
    [Source("3B5AD0 uses it for a SpeedSetting of 0")]
    public Vector2 TurnSpeedSlow;

    /// <summary>Turn speed at the highest camera speed setting.</summary>
    [FieldOffset(0x290)]
    [Source("3B5AD0 uses it for a SpeedSetting of 1")]
    public Vector2 TurnSpeedFast;

    /// <summary>Turn speed with full TurnBoost.</summary>
    [FieldOffset(0x2A0)]
    [Source("3B5AD0 mixes the two after it like TurnSpeed; 3B7BF0 blends towards it by TurnBoost")]
    public Vector2 BoostedTurnSpeed;

    /// <summary>BoostedTurnSpeed at the lowest camera speed setting.</summary>
    [FieldOffset(0x2B0)]
    [Source("3B5AD0 uses it for a SpeedSetting of 0")]
    public Vector2 BoostedTurnSpeedSlow;

    /// <summary>BoostedTurnSpeed at the highest camera speed setting.</summary>
    [FieldOffset(0x2C0)]
    [Source("3B5AD0 uses it for a SpeedSetting of 1")]
    public Vector2 BoostedTurnSpeedFast;

    /// <summary>Camera speed from the options, 0 to 1.</summary>
    [FieldOffset(0x2D0)]
    [Source("3B11D0 takes a tenth of the first byte of the game options, limited to 0 to 1")]
    public float SpeedSetting;

    /// <summary>Where a locked target sits up and down in the picture.</summary>
    [FieldOffset(0x2E4)]
    [Source("3B7570 blends it towards LockCamParam.lockRotXShiftRatio, 3B9990 multiplies the field of view by it")]
    public float LockPitchShiftRatio;

    /// <summary>Position of the locked target.</summary>
    [FieldOffset(0x2F0)]
    [Source("3B11D0 copies it from the lock-on position record, 3B9990 turns the camera to it")]
    public Vector4 LockTargetPosition;

    /// <summary>The camera is turned to a locked target this frame.</summary>
    [FieldOffset(0x310)]
    [Source("3B11D0 sets it with a lock target, 3B5AD0 then runs the lock-on turning 3B9990 and clears it at the end")]
    public bool IsLockedOn;

    /// <summary>Request: put the camera in place at once.</summary>
    [FieldOffset(0x315)]
    [Source("3B5AD0 then skips all blending through 3BA8A0 and clears it")]
    public bool IsSnapRequested;

    /// <summary>A snap uses SnapAngles.</summary>
    [FieldOffset(0x316)]
    [Source("3BA8A0 takes SnapAngles when it is set and clears it, else the character's facing")]
    public bool HasSnapAngles;

    /// <summary>Pitch and yaw in radians for the next snap.</summary>
    [FieldOffset(0x320)]
    [Source("3B11D0 fills it from the aim camera when aiming ends, 3BA8A0 copies it to Angles")]
    public Vector2 SnapAngles;

    /// <summary>Request: turn the camera behind the player.</summary>
    [FieldOffset(0x331)]
    [Source("3B5AD0 starts the reset 3B6420 with it and clears it")]
    public bool IsResetRequested;

    /// <summary>The camera is turning behind the player.</summary>
    [FieldOffset(0x332)]
    [Source("3B6420 sets it, 3B92F0 clears it at the end of the turn")]
    public bool IsResetting;

    /// <summary>Seconds left of the reset.</summary>
    [FieldOffset(0x334)]
    [Source("3B6420 sets it to ResetTime, 3B92F0 takes the frame time off")]
    public float ResetTimeLeft;

    /// <summary>Longest time of a reset in seconds.</summary>
    [FieldOffset(0x338)]
    [Source("3B6420 copies it to ResetTimeLeft")]
    public float ResetTime;

    /// <summary>Pitch and yaw the reset turns to.</summary>
    [FieldOffset(0x340)]
    [Source("3B6420 makes them from the character's facing and RestPitch, 3B92F0 moves Angles to them")]
    public Vector2 ResetAngles;

    /// <summary>LockCamParam row in use. Free: forced, event, talk, animation, area. Locked on: forced, event, target, area. The first that is not negative wins, else row 0.</summary>
    [FieldOffset(0x460)]
    [Source("3B7570 stores the ID it chose and reads the row")]
    public int LockCamParamId;

    /// <summary>LockCamParam row of the place the player stands in; negative for none.</summary>
    [FieldOffset(0x464)]
    [Source("B01800 sets it from the place the player stands in; last choice of 3B7570")]
    public int AreaLockCamParamId;

    /// <summary>LockCamParam row that wins over all others; -1 for none.</summary>
    [FieldOffset(0x468)]
    [Source("3B7570 takes it before all others when it is not negative")]
    public int ForcedLockCamParamId;

    /// <summary>How fast the camera changes to a new LockCamParam row.</summary>
    [FieldOffset(0x46C)]
    [Source("3B7570 moves the values towards those of the row by this share each frame")]
    public float ParamBlendRate;

    /// <summary>LockCamParam row 0, subtracted from the riding rows.</summary>
    [FieldOffset(0x470)]
    [Source("constructor looks row 0 up")]
    public nint BaseLockCamParamRow;

    /// <summary>LockCamParam row 1000, for riding.</summary>
    [FieldOffset(0x478)]
    [Source("constructor looks row 1000 up; 3B7570 adds its difference to row 0 while riding")]
    public nint RideLockCamParamRow;

    /// <summary>LockCamParam row 1001, for riding while locked on.</summary>
    [FieldOffset(0x480)]
    [Source("constructor looks row 1001 up; 3B7570 uses it in place of row 1000 while locked on")]
    public nint RideLockOnCamParamRow;

    /// <summary>The player rides, so the riding rows are added.</summary>
    [FieldOffset(0x488)]
    [Source("3B5AD0 sets it from the ride node's RideState (478540, 477E20), 3B7570 then adds the values of rows 1000 and 1001")]
    public bool IsRiding;
}
