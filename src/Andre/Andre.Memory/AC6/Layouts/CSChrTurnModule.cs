using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrTurnModule. Turns the character towards its target</summary>
[GameClass("CS::CSChrTurnModule", Vtable = 0x3827F20, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSChrTurnModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>ChrActTurnParam row in use.</summary>
    [FieldOffset(0x10)]
    [Source("update 8FB560 compares it with the wanted row and changes it with 8FB110")]
    public int TurnParamId;

    /// <summary>The ChrActTurnParam row itself.</summary>
    [FieldOffset(0x18)]
    [Source("8FB110 looks it up; update 8FB560 reads all turning speeds from it")]
    public nint TurnParamRow;

    /// <summary>ChrActTurnParam row the current animation asks for.</summary>
    [FieldOffset(0x20)]
    [Source("time act event 9801 sets it (8FB4A0); 8FB560 works the wanted row out with it")]
    public int ParamIdFromAnim;

    /// <summary>Added to the character's own ChrActTurnParam row when nothing else asks for one.</summary>
    [FieldOffset(0x24)]
    [Source("update 8FB560 adds it to the row from 8FCEF0 and uses the sum")]
    public int BaseParamIdOffset;

    /// <summary>Added instead for one update; -1 is none.</summary>
    [FieldOffset(0x28)]
    [Source("update 8FB560 uses it in place of BaseParamIdOffset when it isn't -1 and sets it back to -1")]
    public int OverrideParamIdOffset;

    /// <summary>Turning speed in degrees per second, before the rates for speed and time.</summary>
    [FieldOffset(0x2C)]
    [Source("update 8FB560 stores baseTurnSpeedDPS, or lookTargetModeTurnSpeedDPS while it faces its target")]
    public float TurnSpeed;

    /// <summary>Turning speed the current animation asks for; below 0 is none.</summary>
    [FieldOffset(0x30)]
    [Source("update 8FB560 takes it from the action flag module; for characters that aren't players it is used as FinalTurnSpeed, for players it only limits the speed (8FD1C0)")]
    public float AnimTurnSpeed;

    /// <summary>Turning acceleration the current animation asks for; below 0 is none.</summary>
    [FieldOffset(0x34)]
    [Source("update 8FB560 takes it from the action flag module; for characters that aren't players it is used as FinalTurnAccel, for players it isn't used")]
    public float AnimTurnAccel;

    /// <summary>Factor on the turning speed for how fast the character moves.</summary>
    [FieldOffset(0x38)]
    [Source("8FD360 works it out from the movement speed and ChrActTurnParam.speedTurnRate_MinSpeedTurnRate to MaxSpeedTurnRate")]
    public float SpeedTurnRate;

    /// <summary>Factor on the turning speed for how long the row has been in use.</summary>
    [FieldOffset(0x3C)]
    [Source("8FD360 works it out from TimeSinceParamChange and ChrActTurnParam.timeTurnRate_MinTimeTurnRate to MaxTimeTurnRate")]
    public float TimeTurnRate;

    /// <summary>Factor on the turning acceleration for how long the row has been in use.</summary>
    [FieldOffset(0x40)]
    [Source("update 8FB560 works it out from TimeSinceParamChange and ChrActTurnParam.timeTurnRate_MinTimeTurnAccelRate to MaxTimeTurnAccelRate")]
    public float TimeTurnAccelRate;

    /// <summary>Turning speed in degrees per second after all factors.</summary>
    [FieldOffset(0x44)]
    [Source("update 8FB560 multiplies TurnSpeed with its factors and puts in the overrides; 8FBF10 turns the character with it")]
    public float FinalTurnSpeed;

    /// <summary>Turning acceleration after all factors.</summary>
    [FieldOffset(0x48)]
    [Source("update 8FB560 multiplies ChrActTurnParam.turnAccelDPSS with TimeTurnAccelRate and puts in the overrides; 8FBF10 turns the character with it")]
    public float FinalTurnAccel;

    /// <summary>Time in seconds left to blend from the old row to the new one.</summary>
    [FieldOffset(0x4C)]
    [Source("8FB110 sets it from ChrActTurnParam.paramEndIntpTimeSec of the row it leaves")]
    public float ParamBlendTimer;

    /// <summary>Turning acceleration at the time the row changed.</summary>
    [FieldOffset(0x50)]
    [Source("8FB110 stores FinalTurnAccel when the row changes; 8FB560 blends from it over ParamBlendTimer")]
    public float PreviousTurnAccel;

    /// <summary>Seconds since the ChrActTurnParam row changed.</summary>
    [FieldOffset(0x68)]
    [Source("8FB110 sets it to 0; update 8FB560 adds the frame time up to 9999")]
    public float TimeSinceParamChange;

    /// <summary>An animation event sets the turning speed and acceleration for this update.</summary>
    [FieldOffset(0xB8)]
    [Source("time act events 732 and 776 set it (8FB3E0); update 8FB560 uses it up and clears it")]
    public bool HasEventTurnOverride;

    /// <summary>Turning speed from the animation event; below 0 leaves the speed as it is.</summary>
    [FieldOffset(0xBC)]
    [Source("time act events 732 and 776 set it (8FB3E0); update 8FB560 stores it as FinalTurnSpeed when it isn't below 0")]
    public float EventTurnSpeed;

    /// <summary>Turning acceleration from the animation event; 0 turns at full speed at once, below 0 leaves the acceleration as it is.</summary>
    [FieldOffset(0xC0)]
    [Source("time act events 732 and 776 set it (8FB3E0); update 8FB560 stores it as FinalTurnAccel when it is above 0, and 999999 for 0")]
    public float EventTurnAccel;

    /// <summary>Turn to an angle over a time that an animation event asks for.</summary>
    [FieldOffset(0xC4)]
    [Source("time act event 727 fills it (8FB430); update 8FB560 runs it with 8FBD20")]
    public CSEventTurn EventTurn;
}
