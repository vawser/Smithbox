using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrPhysicsVelocityChange. Movement that replaces the normal one: jumps, homing and the flight of the grappling hook</summary>
[GameClass("NS_SPRJ::CSChrPhysicsVelocityChange", Vtable = 0x2A86140, Size = 0x5C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C0)]
public unsafe struct CSChrPhysicsVelocityChange
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public CSEasingValue EasingValue;

    [FieldOffset(0x40)]
    public CSEasingValue EasingValue_40;

    /// <summary>Row of the velocity change that is running; -1 none.</summary>
    [FieldOffset(0x68)]
    [Source("debug text \"VelocityChangeId\" (BB45C0)")]
    public int VelocityChangeId;

    /// <summary>Target the movement homes in on.</summary>
    [FieldOffset(0x88)]
    [Source("constructor BAA850; HKS acts 3019, 3021 and 3022 set the target in it")]
    public CSChrPhysicsHomingTargetHolder HomingTarget;

    /// <summary>Blend of the speed along the ground.</summary>
    [FieldOffset(0xE0)]
    [Source("constructor BAA850; debug text \"平面速度補間\" (BB45C0)")]
    public CSEasingValue HorizontalEasing;

    /// <summary>Blend of the speed up and down.</summary>
    [FieldOffset(0x108)]
    [Source("constructor BAA850; debug text \"鉛直速度補間\" (BB45C0)")]
    public CSEasingValue VerticalEasing;

    [FieldOffset(0x150)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    /// <summary>Character that is moved.</summary>
    [FieldOffset(0x160)]
    [Source("BB14D0 takes the modules from it")]
    public ChrIns* Owner;

    [FieldOffset(0x168)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_168;

    [FieldOffset(0x178)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_178;

    /// <summary>The character turns to its homing target.</summary>
    [FieldOffset(0x1A0)]
    [Source("debug text \"DoesTurnToHomingTarget\" (BB45C0)")]
    public bool TurnsToHomingTarget;

    /// <summary>Size of the sphere that checks the path of the grappling hook, in metres.</summary>
    [FieldOffset(0x1F0)]
    [Source("debug text \"WireAccelerationSphereCastRadius\" (BB45C0)")]
    public float WireSphereCastRadius;

    /// <summary>Animation of the grappling hook flight that is being checked; -1 none.</summary>
    [FieldOffset(0x200)]
    [Source("debug text \"TempWireAccelerationInfo\" (BB45C0); BB17B0 copies the block to 300")]
    public int TempWireActionAnimId;

    [FieldOffset(0x208)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_208;

    [FieldOffset(0x218)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_218;

    [FieldOffset(0x230)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_230;

    /// <summary>Animation of the last flight whose path was clear; -1 none.</summary>
    [FieldOffset(0x300)]
    [Source("debug text \"TaeActionAnimId\" of the valid flight (BB45C0)")]
    public int ValidWireActionAnimId;

    [FieldOffset(0x308)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_308;

    [FieldOffset(0x318)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_318;

    [FieldOffset(0x330)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_330;

    /// <summary>Seconds for which that flight may still be used.</summary>
    [FieldOffset(0x408)]
    [Source("debug text \"ValidWireAccelerationInfoTimeLeft\" (BB45C0); BB17B0 sets 1")]
    public float ValidWireInfoTimeLeft;

    /// <summary>Animation of the grappling hook flight that began last; it stays after the flight. -1 none yet.</summary>
    [FieldOffset(0x410)]
    [Source("BB2280 copies the block of the valid flight here when a flight begins; nothing resets it; debug text \"TaeActionAnimId\" of the applied flight (BB45C0)")]
    public int AppliedWireActionAnimId;

    [FieldOffset(0x418)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_418;

    [FieldOffset(0x428)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_428;

    [FieldOffset(0x440)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_440;

    /// <summary>The hook has been shot in the air and the flight hasn't begun yet.</summary>
    [FieldOffset(0x510)]
    [Source("debug text \"AirWireShooting\" (BB45C0)")]
    public bool IsAirWireShooting;

    /// <summary>Debug: draws the homing target of the action.</summary>
    [FieldOffset(0x518)]
    [Source("debug text \"DispActionHomingTarget\" (BB45C0)")]
    public bool ShowActionHomingTarget;

    /// <summary>Debug: draws the target the character turns to.</summary>
    [FieldOffset(0x519)]
    [Source("debug text \"DispTurnHomingTarget\" (BB45C0)")]
    public bool ShowTurnHomingTarget;

    /// <summary>Debug: draws the target used to choose hook points.</summary>
    [FieldOffset(0x51A)]
    [Source("debug text \"DispHomingTargetForWireFiltering\" (BB45C0)")]
    public bool ShowWireFilterTarget;

    /// <summary>Debug: draws the velocity change; needed for the records below.</summary>
    [FieldOffset(0x51B)]
    [Source("debug text \"DispVelocityChange\" (BB45C0)")]
    public bool ShowVelocityChange;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x520)]
    public ulong Unk_520;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x528)]
    public ulong Unk_528;

    /// <summary>Debug: draws the path the character really took.</summary>
    [FieldOffset(0x540)]
    [Source("debug text \"DispVelocityChangeActualFallOrbit\" (BB45C0)")]
    public bool ShowActualFallOrbit;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x548)]
    public ulong Unk_548;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x550)]
    public ulong Unk_550;

    /// <summary>Debug: draws the correction of the fall.</summary>
    [FieldOffset(0x568)]
    [Source("debug text \"DispFallCorrection\" (BB45C0)")]
    public bool ShowFallCorrection;

    /// <summary>Acceleration from the stick in the air, in m/s2.</summary>
    [FieldOffset(0x5A0)]
    [Source("debug text \"スティック入力加速度\" (BAFAF0)")]
    public Vector4 StickAcceleration;

    /// <summary>Debug: draws the expected path of the checked flight.</summary>
    [FieldOffset(0x5B0)]
    [Source("debug text \"DispPredictedOrbit\" of the checked flight (BB45C0)")]
    public bool ShowTempPredictedOrbit;

    /// <summary>Debug: draws its corrected path.</summary>
    [FieldOffset(0x5B1)]
    [Source("debug text \"DispCorrectedOrbit\" (BB45C0)")]
    public bool ShowTempCorrectedOrbit;

    /// <summary>Debug: draws the spheres that check it.</summary>
    [FieldOffset(0x5B2)]
    [Source("debug text \"DispSphereCast\" (BB45C0)")]
    public bool ShowTempSphereCast;

    /// <summary>Debug: draws the expected path of the valid flight.</summary>
    [FieldOffset(0x5B3)]
    [Source("debug text \"DispPredictedOrbit\" of the valid flight (BB45C0)")]
    public bool ShowValidPredictedOrbit;

    /// <summary>Debug: draws its corrected path.</summary>
    [FieldOffset(0x5B4)]
    [Source("debug text \"DispCorrectedOrbit\" (BB45C0)")]
    public bool ShowValidCorrectedOrbit;

    /// <summary>Debug: draws the spheres that check it.</summary>
    [FieldOffset(0x5B5)]
    [Source("debug text \"DispSphereCast\" (BB45C0)")]
    public bool ShowValidSphereCast;

    /// <summary>Debug: draws the expected path of the running flight.</summary>
    [FieldOffset(0x5B6)]
    [Source("debug text \"DispPredictedOrbit\" of the applied flight (BB45C0)")]
    public bool ShowAppliedPredictedOrbit;

    /// <summary>Debug: draws its corrected path.</summary>
    [FieldOffset(0x5B7)]
    [Source("debug text \"DispCorrectedOrbit\" (BB45C0)")]
    public bool ShowAppliedCorrectedOrbit;

    /// <summary>Debug: draws the spheres that check it.</summary>
    [FieldOffset(0x5B8)]
    [Source("debug text \"DispSphereCast\" (BB45C0)")]
    public bool ShowAppliedSphereCast;

    /// <summary>The flight is sped up so that it always reaches the hook point.</summary>
    [FieldOffset(0x5B9)]
    [Source("debug text \"DoesWireAccelerationGuaranteeArrival\" (BB45C0)")]
    public bool GuaranteesWireArrival;
}
