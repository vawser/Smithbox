using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrPaModule. Pulse Armor of the character: a gauge that takes hits in place of AP</summary>
[GameClass("CS::CSChrPaModule", Vtable = 0x381AB60, Size = 0x6E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6E0)]
public unsafe struct CSChrPaModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Reader of the Pulse Armor values, either from the part the player has equipped or from NpcParam.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 8A02C0 sets it with 8A2530; 8A0670 points it at the weapon row reader (8A4C80) or the NpcParam reader (8A4C70), 8A1850 calls its virtual functions for each value")]
    public nint Params;

    /// <summary>Not named yet. Seen: returned by 8A0C40 virtual CS::CSChrPaModule[18]; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Param row of the player's Pulse Armor part; 0 is none.</summary>
    [FieldOffset(0x40)]
    [Source("8A0670 stores the EquipParamWeapon row of weapon slot 13 (903C20, 9057C0, 158E890) for the player")]
    public nint WeaponRow;

    /// <summary>Highest value of the gauge (paGaugeMax).</summary>
    [FieldOffset(0x60)]
    [Source("8A1850 fills it from the param; 8A0720 keeps Gauge at or below it, 8A0E60 fills Gauge with it")]
    public float MaxGauge;

    /// <summary>Gauge points recovered per second while the armor isn't deployed.</summary>
    [FieldOffset(0x64)]
    [Source("8A20B0 adds it per second to Gauge while the armor is ready (State 0)")]
    public float RecoverSpeed;

    /// <summary>Gauge points recovered per second after the armor collapsed.</summary>
    [FieldOffset(0x68)]
    [Source("8A1FE0 adds it per second to Gauge after a collapse (State 1)")]
    public float CollapsedRecoverSpeed;

    /// <summary>Gauge points recovered per second while the armor is deployed.</summary>
    [FieldOffset(0x6C)]
    [Source("8A1850 stores the recovery speed times a rate; 8A2240 and 8A2350 add it per second to Gauge (State 2 and 3)")]
    public float DeployedRecoverSpeed;

    /// <summary>Seconds without recovery after the gauge has gone down (paGaugeRecoverDelayTimeSec).</summary>
    [FieldOffset(0x70)]
    [Source("8A1BB0 puts it into RecoverDelayTimer when Gauge is above 0")]
    public float RecoverDelay;

    /// <summary>Seconds without recovery after the armor has collapsed.</summary>
    [FieldOffset(0x74)]
    [Source("8A1BB0 puts it into RecoverDelayTimer when Gauge is empty")]
    public float CollapsedRecoverDelay;

    /// <summary>Value the gauge must reach after a collapse before the armor can be deployed again (paRecoverGaugePoint).</summary>
    [FieldOffset(0x78)]
    [Source("8A1FE0 leaves State 1 when Gauge reaches it")]
    public float RedeployGauge;

    /// <summary>0 ready, 1 collapsed and recovering, 2 deployed, 3 just deployed.</summary>
    [FieldOffset(0x7C)]
    [Source("8A1040 picks the update by it and 8A1C50 changes it: 8A20B0 for 0, 8A1FE0 for 1, 8A2240 for 2, 8A2350 for 3")]
    public byte State;

    /// <summary>Seconds in the current State.</summary>
    [FieldOffset(0x80)]
    [Source("8A1040 adds the frame time; 8A0E60 clears it with State")]
    public float StateTime;

    /// <summary>Pulse Armor that is left.</summary>
    [FieldOffset(0x84)]
    [Source("8A0720 raises it up to MaxGauge, 8A1A00 lowers it; at 0 the armor collapses (8A2240)")]
    public float Gauge;

    /// <summary>Seconds left before the gauge starts to recover.</summary>
    [FieldOffset(0x88)]
    [Source("8A1BB0 sets it, 8A1040 counts it down; Gauge recovers only when it is over")]
    public float RecoverDelayTimer;

    /// <summary>Seconds left before a deployment starts with the short, stronger State 3 again.</summary>
    [FieldOffset(0x8C)]
    [Source("8A1040 sets it from the param while deployed and counts it down in State 0 and 1; 8A20B0 goes to State 3 only when it is over and else to 2")]
    public float DeployBonusCooldownTimer;

    /// <summary>Visual effect that plays for the current State; -1 is none.</summary>
    [FieldOffset(0xA0)]
    [Source("8A16D0 compares it with the effect it is asked for and stores that; starts as -1")]
    public int SfxId;

    /// <summary>Not named yet. Seen: passed as xmm0 to 8A55A0.</summary>
    [FieldOffset(0xE0)]
    public Vector4 Unk_E0;

    /// <summary>vtable of an embedded FX4HG::FXHGSfxCtrl, whose own fields aren't traced</summary>
    [FieldOffset(0xF0)]
    public nint FXHGSfxCtrl;

    /// <summary>vtable of an embedded FX4HG::FXHGSfxCtrl, whose own fields aren't traced</summary>
    [FieldOffset(0x3E0)]
    public nint FXHGSfxCtrl_3E0;

    /// <summary>Not named yet. Seen: set to the result of 2B56080; compared with 0; passed as rcx to 2B566D0.</summary>
    [FieldOffset(0x6D0)]
    public ulong Unk_6D0;
}
