using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrNerveLoadModule. Screen effects of a strained pilot, driven by special effects that build up a curse</summary>
[GameClass("CS::CSChrNerveLoadModule", Vtable = 0x38118E0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSChrNerveLoadModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public CSGparamIdLerper GparamIdLerper;

    /// <summary>1 while the inverse load state is active.</summary>
    [FieldOffset(0x38)]
    [Source("85F090 stores 1 while the special effect state 7EE is active, else 0; virtual 48 returns it")]
    public int IsInverseLoad;

    /// <summary>Not named yet. Seen: returned by 85EB10 virtual CS::CSChrNerveLoadModule[50]; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Strain on the pilot; it falls by itself.</summary>
    [FieldOffset(0x50)]
    [Source("85FCB0 adds SpEffectParam.registCurse of PendingSpEffectId, takes the recovery off (TentativePlayerParam.resistRecoverPoint_Curse1_Player or Curse2_Player), keeps it between 0 and the larger of the two curse resistances and stores it back")]
    public short NerveLoad;

    /// <summary>Part of the recovery below 1 that hasn't been taken off NerveLoad yet.</summary>
    [FieldOffset(0x54)]
    [Source("85FCB0 adds the recovery of the frame, takes the whole part off NerveLoad and stores the rest here")]
    public float RecoverRemainder;

    /// <summary>Special effect whose load is added in the next update; -1 is none.</summary>
    [FieldOffset(0x58)]
    [Source("85FCB0 looks the SpEffectParam row up with it, adds registCurse and sets it back to -1")]
    public int PendingSpEffectId;

    /// <summary>A special effect puts the character in the inverse load state.</summary>
    [FieldOffset(0x71)]
    [Source("85F090 stores whether the special effect state 7EE is active")]
    public bool HasInverseLoadEffect;

    /// <summary>How far the inverse load effect has come: it grows from 0 to 1 minus the value of the param while the state is active.</summary>
    [FieldOffset(0x74)]
    [Source("inferred: 85F090 stores the square of InverseTimer's progress times 1 - GameSystemParam.NerveLoad_InverseCompRate, and 0 when the state ends; no reader found")]
    public float InverseLoadRate;

    /// <summary>Time in seconds left of the change of the picture settings.</summary>
    [FieldOffset(0x78)]
    [Source("85F090 sets it to GameSystemParam.NerveLoad_GParamChangeTime and counts it down")]
    public float GParamChangeTimer;

    /// <summary>Seconds since the change of the inverted colours started.</summary>
    [FieldOffset(0x7C)]
    [Source("85F090 adds the frame time and divides it by GameSystemParam.NerveLoad_InverseCompTime")]
    public float InverseTimer;
}
