using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrExFollowCam. Camera that follows the player, turned by the stick or by the lock-on</summary>
[GameClass("CS::ChrExFollowCam", Vtable = 0x2C08000, Size = 0x570)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x570)]
public unsafe struct ChrExFollowCam
{
    [FieldOffset(0x0)]
    public CSPersCam Base;

    /// <summary>The camera that owns this one.</summary>
    [FieldOffset(0x60)]
    [Source("3725A0 sets it; 375980 reads the stick input through it")]
    public ChrCam* Owner;

    /// <summary>Movement in metres of the object under the player, which carries the player and the camera along.</summary>
    [FieldOffset(0x120)]
    [Source("36D740 copies it from the physics module's GroundMove (+190)")]
    public Vector4 GroundMove;

    /// <summary>Turn in radians of the object under the player, which carries the camera along.</summary>
    [FieldOffset(0x130)]
    [Source("36D740 copies it beside GroundMove (+1A0)")]
    public Vector4 GroundTurn;

    /// <summary>1 while the player turns the camera, then falls to 0.</summary>
    [FieldOffset(0x140)]
    [Source("375980 sets 1 on input and lowers it over ManualTurnFadeTime after ManualTurnHoldLeft")]
    public float ManualTurnWeight;

    /// <summary>Seconds until ManualTurnWeight begins to fall.</summary>
    [FieldOffset(0x144)]
    [Source("375980 sets it to ManualTurnHoldTime on input and takes the frame time off")]
    public float ManualTurnHoldLeft;

    /// <summary>How far the faster turning is reached, with the sign of the direction.</summary>
    [FieldOffset(0x148)]
    [Source("375980 moves it towards 1 or -1 while the stick is fully tilted sideways")]
    public float TurnBoost;

    /// <summary>Pitch and yaw of the camera in radians.</summary>
    [FieldOffset(0x150)]
    [Source("375980 adds the input to it; 370F00 and 370F40 return the direction from it")]
    public Vector2 Angles;

    /// <summary>Pitch in radians the camera goes back to.</summary>
    [FieldOffset(0x160)]
    [Source("375980 stores the pitch on input, 372800 uses it as the pitch of a reset")]
    public float RestPitch;

    /// <summary>Offset in metres from the character to the point the camera follows.</summary>
    [FieldOffset(0x190)]
    [Source("375FA0 takes it off the followed point, follows the character with F57230 and adds it again")]
    public Vector4 OriginOffset;

    /// <summary>Distance in metres between the followed point and the camera.</summary>
    [FieldOffset(0x1E8)]
    [Source("374F50 blends it towards LockCamParam.camDistTarget (E91990)")]
    public float CameraDistance;

    /// <summary>Share of the way to the character made up each frame, as used now.</summary>
    [FieldOffset(0x1FC)]
    [Source("375FA0 follows the character with it (F57230)")]
    public float CurrentFollowRate;

    /// <summary>Wanted follow rate.</summary>
    [FieldOffset(0x200)]
    [Source("374F50 takes the row's chase rate (E91BB0), or the default")]
    public float FollowRate;

    /// <summary>Follow rate for rows without one.</summary>
    [FieldOffset(0x204)]
    [Source("374F50 sets 0.1 or 0.15")]
    public float DefaultFollowRate;

    /// <summary>How fast the pitch goes back to RestPitch. In Elden Ring the same place is the share of the way that is kept, so a smaller value may mean faster here too.</summary>
    [FieldOffset(0x210)]
    [Source("inferred: 1708755, the end of the turn function 375980, multiplies the way from the pitch to RestPitch by it")]
    public float PitchReturnRate;

    /// <summary>The camera lags behind the player a little; off, it stays in place.</summary>
    [FieldOffset(0x270)]
    [Source("inferred: 36D740 sets it from byte 2Fh of the game options and clears it for a flag of the player's module +170; 374F50 sets low follow rates with it")]
    public bool IsFollowLagEnabled;

    /// <summary>Seconds the manual turn holds after the last input.</summary>
    [FieldOffset(0x298)]
    [Source("375980 copies it to ManualTurnHoldLeft")]
    public float ManualTurnHoldTime;

    /// <summary>Seconds in which ManualTurnWeight falls to 0.</summary>
    [FieldOffset(0x29C)]
    [Source("375980 divides the frame time by it")]
    public float ManualTurnFadeTime;

    /// <summary>Seconds of full tilt until the faster turning is reached.</summary>
    [FieldOffset(0x2A0)]
    [Source("375980 divides the frame time by it for TurnBoost")]
    public float TurnBoostTime;

    /// <summary>Lower limit of the pitch in radians.</summary>
    [FieldOffset(0x2A4)]
    [Source("375980 limits the pitch with it")]
    public float PitchMin;

    /// <summary>Upper limit of the pitch in radians.</summary>
    [FieldOffset(0x2A8)]
    [Source("375980 limits the pitch with it")]
    public float PitchMax;

    /// <summary>Turn speed at full tilt in radians per second: pitch, yaw.</summary>
    [FieldOffset(0x2C0)]
    [Source("372800 mixes TurnSpeedSlow and TurnSpeedFast with the square of SpeedSetting")]
    public Vector2 TurnSpeed;

    /// <summary>Turn speed at the lowest camera speed setting.</summary>
    [FieldOffset(0x2D0)]
    [Source("372800 uses it for a SpeedSetting of 0")]
    public Vector2 TurnSpeedSlow;

    /// <summary>Turn speed at the highest camera speed setting.</summary>
    [FieldOffset(0x2E0)]
    [Source("372800 uses it for a SpeedSetting of 1")]
    public Vector2 TurnSpeedFast;

    /// <summary>Turn speed with full TurnBoost.</summary>
    [FieldOffset(0x2F0)]
    [Source("372800 mixes the two after it like TurnSpeed")]
    public Vector2 BoostedTurnSpeed;

    /// <summary>BoostedTurnSpeed at the lowest camera speed setting.</summary>
    [FieldOffset(0x300)]
    [Source("372800 uses it for a SpeedSetting of 0")]
    public Vector2 BoostedTurnSpeedSlow;

    /// <summary>BoostedTurnSpeed at the highest camera speed setting.</summary>
    [FieldOffset(0x310)]
    [Source("372800 uses it for a SpeedSetting of 1")]
    public Vector2 BoostedTurnSpeedFast;

    /// <summary>Camera speed from the options, 0 to 1.</summary>
    [FieldOffset(0x320)]
    [Source("36D740 takes a tenth of the first byte of the game options, limited to 0 to 1")]
    public float SpeedSetting;

    /// <summary>Where a locked target sits up and down in the picture.</summary>
    [FieldOffset(0x334)]
    [Source("6F36B2B, part of 374F50, blends it towards the row's lockRotXShiftRatio (E91C90); the lock-on turning reads it at 3783F3")]
    public float LockPitchShiftRatio;

    /// <summary>Position of the locked target.</summary>
    [FieldOffset(0x340)]
    [Source("36D740 copies it from the lock-on position record")]
    public Vector4 LockTargetPosition;

    /// <summary>The camera is turned to a locked target this frame.</summary>
    [FieldOffset(0x360)]
    [Source("36D740 sets it with a lock target, 372800 then runs the lock-on turning 377530 and clears it at the end")]
    public bool IsLockedOn;

    /// <summary>Request: put the camera in place at once.</summary>
    [FieldOffset(0x364)]
    [Source("36D740 sets it; 372800 then skips all blending and clears it")]
    public bool IsSnapRequested;

    /// <summary>A snap uses SnapAngles.</summary>
    [FieldOffset(0x365)]
    [Source("372800 takes SnapAngles when it is set and clears it, else the character's facing")]
    public bool HasSnapAngles;

    /// <summary>Pitch and yaw in radians for the next snap.</summary>
    [FieldOffset(0x370)]
    [Source("36D740 fills it from the aim camera when aiming ends, 372800 copies it to Angles")]
    public Vector2 SnapAngles;

    /// <summary>Request: turn the camera behind the player.</summary>
    [FieldOffset(0x381)]
    [Source("372800 starts the reset with it and clears it")]
    public bool IsResetRequested;

    /// <summary>The camera is turning behind the player.</summary>
    [FieldOffset(0x382)]
    [Source("372800 sets it, 376F70 clears it at the end of the turn")]
    public bool IsResetting;

    /// <summary>Seconds left of the reset.</summary>
    [FieldOffset(0x384)]
    [Source("372800 sets it to ResetTime, 376F70 takes the frame time off")]
    public float ResetTimeLeft;

    /// <summary>Longest time of a reset in seconds.</summary>
    [FieldOffset(0x388)]
    [Source("372800 copies it to ResetTimeLeft")]
    public float ResetTime;

    /// <summary>Pitch and yaw the reset turns to.</summary>
    [FieldOffset(0x390)]
    [Source("372800 makes them from the character's facing and RestPitch, 376F70 moves Angles to them")]
    public Vector2 ResetAngles;

    /// <summary>LockCamParam row in use. Free: forced, event, talk, animation, area. Locked on: forced, target, area. The first that is not negative wins, else row 0.</summary>
    [FieldOffset(0x4B0)]
    [Source("374F50 stores the ID it chose and reads the row")]
    public int LockCamParamId;

    /// <summary>LockCamParam row of the place the player stands in; negative for none.</summary>
    [FieldOffset(0x4B4)]
    [Source("C3B6A0 sets it (3726D0) from the place the player stands in; last choice of 374F50")]
    public int AreaLockCamParamId;

    /// <summary>LockCamParam row an event asks for; negative for none.</summary>
    [FieldOffset(0x4B8)]
    [Source("EMEVD 2008[01] Change Camera stores it (608600); 374F50 uses it while not locked on")]
    public int EventLockCamParamId;

    /// <summary>LockCamParam row a talk script asks for; negative for none.</summary>
    [FieldOffset(0x4BC)]
    [Source("ESD command 138 stores it (FDEE30 at FE2310); 374F50 uses it after the event's row while not locked on")]
    public int TalkLockCamParamId;

    /// <summary>LockCamParam row the current animation asks for; -1 for none.</summary>
    [FieldOffset(0x4C0)]
    [Source("a TimeAct event stores it (410CA0 at 411504), 3736B0 sets -1 again; 374F50 uses it after the talk row while not locked on")]
    public int AnimLockCamParamId;

    /// <summary>LockCamParam row of the locked target; -1 for none.</summary>
    [FieldOffset(0x4C8)]
    [Source("757D20 stores what 3D00B0 returns for the locked target, 3736B0 sets -1 again; 374F50 uses it while locked on")]
    public int TargetLockCamParamId;

    /// <summary>LockCamParam row that wins over all others; -1 for none.</summary>
    [FieldOffset(0x4D0)]
    [Source("374F50 takes it before all others when it is not negative")]
    public int ForcedLockCamParamId;

    /// <summary>How fast the camera changes to a new LockCamParam row.</summary>
    [FieldOffset(0x4D4)]
    [Source("374F50 moves the values towards those of the row by this share, or at once for a snap")]
    public float ParamBlendRate;

    /// <summary>LockCamParam row 0, which the special rows are compared with.</summary>
    [FieldOffset(0x4D8)]
    [Source("made for row 0 (stored at 37098B); 374F50 subtracts its values from those of the beast rows before adding them")]
    public nint BaseLockCamParamRow;

    /// <summary>LockCamParam row 1000, the riding row of Elden Ring.</summary>
    [FieldOffset(0x4E0)]
    [Source("made for row 1000 (stored at 3709D4); no reader found in 374F50")]
    public nint RideLockCamParamRow;

    /// <summary>LockCamParam row 1001, the riding row of Elden Ring while locked on.</summary>
    [FieldOffset(0x4E8)]
    [Source("made for row 1001 (stored at 370A1D); no reader found in 374F50")]
    public nint RideLockOnCamParamRow;

    /// <summary>LockCamParam row 1500, for the beast form.</summary>
    [FieldOffset(0x4F0)]
    [Source("made for row 1500 (stored at 370A66); 374F50 adds its difference to row 0 while IsBeast is set")]
    public nint BeastLockCamParamRow;

    /// <summary>LockCamParam row 1501, for the beast form while locked on.</summary>
    [FieldOffset(0x4F8)]
    [Source("made for row 1501 (stored at 370AAF); 374F50 uses it in place of row 1500 while locked on")]
    public nint BeastLockOnCamParamRow;

    /// <summary>The player is in the beast form, so the beast rows are added.</summary>
    [FieldOffset(0x501)]
    [Source("372800 sets it from the beast module (458040); 374F50 then adds the beast rows")]
    public bool IsBeast;
}
