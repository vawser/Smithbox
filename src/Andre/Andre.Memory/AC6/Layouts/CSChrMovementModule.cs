using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrMovementModule. How the character moves: speeds, boosting, blade homing and dash stamina</summary>
[GameClass("CS::CSChrMovementModule", Vtable = 0x38114F8, Size = 0x11A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11A0)]
public unsafe struct CSChrMovementModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Reader of the movement values, from the booster and legs of the player or from NpcParam.</summary>
    [FieldOffset(0x18)]
    [Source("84BA50 and 8391C0 read the movement values (brake rates and others) through its virtual functions; 837CF0 and 837B10 point it at one of the readers at 108, 120 and 138")]
    public nint MoveParams;

    /// <summary>EquipParamBooster row the character moves with; 0 is none.</summary>
    [FieldOffset(0x158)]
    [Source("8E30D0 reads QB_ReloadTimeSec of EquipParamBooster at 84 of it, 78F1D0 hands it to the boost module")]
    public nint BoosterRow;

    /// <summary>Movement row the current animation asks for; -1 is none.</summary>
    [FieldOffset(0x194)]
    [Source("inferred: time act event 9800 stores it (84BA90); 85D450 uses it once and sets it back to -1")]
    public int RequestedMoveParamId;

    [FieldOffset(0x230)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x250)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_250;

    /// <summary>Speed the character got from outside, in metres per second.</summary>
    [FieldOffset(0x2C0)]
    [Source("84B470 stores the velocity 8CC120 hands over from the physics module; 84FCB0 takes it over for the fall")]
    public Vector4 LaunchVelocity;

    /// <summary>Speed from knockback, in metres per second.</summary>
    [FieldOffset(0x2D0)]
    [Source("84B980 stores the velocity the knockback module works out (8AA970, called in 8CC120)")]
    public Vector4 KnockBackVelocity;

    /// <summary>The movement of the animation counts even when it is zero.</summary>
    [FieldOffset(0x3E4)]
    [Source("inferred: time act event 757 sets it (84AC70); 85B870 and 85BEA0 then skip the test that the animation's horizontal or vertical speed is above 0.0001 km/h; 85CC22 clears it after the update")]
    public bool AppliesZeroAnimMove;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrMovementModule+428).</summary>
    [FieldOffset(0x428)]
    public float Unk_428;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x42C)]
    public float Unk_42C;

    [FieldOffset(0x4B8)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_4B8;

    [FieldOffset(0x4E8)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_4E8;

    [FieldOffset(0x510)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_510;

    [FieldOffset(0x558)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_558;

    [FieldOffset(0x588)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_588;

    [FieldOffset(0x5A8)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0x5D0)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_5D0;

    [FieldOffset(0x5F8)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_5F8;

    [FieldOffset(0x620)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_620;

    [FieldOffset(0x648)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_648;

    [FieldOffset(0x670)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_670;

    [FieldOffset(0x698)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_698;

    /// <summary>Not named yet. Seen: passed as rcx to 8544C0; passed as rcx to 852090; passed as rcx to 851810.</summary>
    [FieldOffset(0xDD0)]
    public CSChrMovementModule* Unk_DD0;

    /// <summary>Not named yet. Seen: points to an object: reads its +220 (Packed128_Float32); passed as rcx to 835A20; address passed as rcx to 84DBC0.</summary>
    [FieldOffset(0xE00)]
    public CSChrMovementModule* Unk_E00;

    /// <summary>Not named yet. Seen: passed as rcx to 835A20; address passed as rcx to 85CDD0; address passed as rcx to 84C860.</summary>
    [FieldOffset(0xF20)]
    public CSChrMovementModule* Unk_F20;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrMovementModule+F50).</summary>
    [FieldOffset(0xF50)]
    public float Unk_F50;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrMovementModule+F54).</summary>
    [FieldOffset(0xF54)]
    public float Unk_F54;

    [FieldOffset(0xF58)]
    public float Unk_F58;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrMovementModule+F5C).</summary>
    [FieldOffset(0xF5C)]
    public float Unk_F5C;

    /// <summary>The animation turns the character towards its target for a blade attack.</summary>
    [FieldOffset(0xFB8)]
    [Source("time act event 732 sets it with the turn speed (84AA40); 84A570 does the same")]
    public bool HasBladeHoming;

    /// <summary>Turn speed during the blade homing, in radians per second.</summary>
    [FieldOffset(0xFC4)]
    [Source("time act event 732 turns modelRotSpeedDegPerSec of its BladeHomingAngSpeedParam row into radians (776130) and stores it (84AA40); 0 or less takes the value of 859890, in radians too")]
    public float BladeHomingTurnSpeed;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrMovementModule+FD0).</summary>
    [FieldOffset(0xFD0)]
    public float Unk_FD0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrMovementModule+FD4).</summary>
    [FieldOffset(0xFD4)]
    public float Unk_FD4;

    [FieldOffset(0xFD8)]
    public float Unk_FD8;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrMovementModule+FDC).</summary>
    [FieldOffset(0xFDC)]
    public float Unk_FDC;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrMovementModule+FF0).</summary>
    [FieldOffset(0xFF0)]
    public float Unk_FF0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrMovementModule+FF4).</summary>
    [FieldOffset(0xFF4)]
    public float Unk_FF4;

    [FieldOffset(0xFF8)]
    public float Unk_FF8;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrMovementModule+FFC).</summary>
    [FieldOffset(0xFFC)]
    public float Unk_FFC;

    /// <summary>Not named yet. Seen: points to an object: reads its +384 (Float32); points to an object: reads its +388 (Float32); points to an object: reads its +380 (Float32).</summary>
    [FieldOffset(0x1020)]
    public CSChrMovementModule* Unk_1020;

    /// <summary>Dash stamina is being used in this update.</summary>
    [FieldOffset(0x1070)]
    [Source("update 84C700 starts DashStaminaState 1 when it is set and clears it at the end; 85D7B0 lowers DashStamina only while it is set")]
    public bool IsDraining;

    /// <summary>Dash stamina that is left.</summary>
    [FieldOffset(0x1074)]
    [Source("837E90 starts it at TentativePlayerParam.DashStaminaMaxValue; 85D7B0 lowers it by DashStaminaDrainValuePerSec, 85D8D0 raises it by DashStaminaHealValuePerSec up to the maximum")]
    public float DashStamina;

    /// <summary>State of the dash stamina: 0 recovering, 1 draining, 2 waiting before it recovers.</summary>
    [FieldOffset(0x1078)]
    [Source("84C700 stores 1 when the draining starts and picks the update by it: 85D7B0 stores 2 when the draining ends, 85D6F0 stores 0 when TentativePlayerParam.DashStaminaCoolTimeSec is over")]
    public byte DashStaminaState;

    /// <summary>Seconds in the current DashStaminaState.</summary>
    [FieldOffset(0x1088)]
    [Source("FD4Time at 1080; 85D7B0 and 85D6F0 set it to 0 with the state, 85D6F0 compares it with DashStaminaCoolTimeSec")]
    public float DashStaminaStateTime;

    /// <summary>Horizontal speed of LaunchVelocity, in km/h.</summary>
    [FieldOffset(0x1108)]
    [Source("84B470 turns the horizontal part of LaunchVelocity into km/h")]
    public float LaunchSpeedHorizontal;

    /// <summary>Vertical speed of LaunchVelocity, in km/h.</summary>
    [FieldOffset(0x110C)]
    [Source("84B470 turns the vertical part of LaunchVelocity into km/h")]
    public float LaunchSpeedVertical;
}
