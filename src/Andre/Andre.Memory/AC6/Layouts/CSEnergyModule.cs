using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEnergyModule. EN of the character: what is left, what it costs and how it comes back</summary>
[GameClass("CS::CSEnergyModule", Vtable = 0x3816F48, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSEnergyModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Nothing costs EN until the EN is full again.</summary>
    [FieldOffset(0x10)]
    [Source("88C0E0 and 88A0F0 return without taking EN while it is set; update 88B770 clears it when EN is full")]
    public bool IsConsumptionOff;

    /// <summary>EN has been filled up at the start.</summary>
    [FieldOffset(0x11)]
    [Source("update 88B770 fills Energy with MaxEnergy once and sets it")]
    public bool IsInitialized;

    /// <summary>The character, as the EN calculation keeps it.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 889CD0; the EN calculation 88B550 takes the special effects from it")]
    public ChrIns* EnergyOwner;

    /// <summary>Maximum EN (EN capacity).</summary>
    [FieldOffset(0x20)]
    [Source("update 88B770 stores 88BAE0: CharaInitParam.overrideEnergyMax or the parts, times the special effects; getter 88A3A0; debug text EN : [%.2f / %.2f]")]
    public float MaxEnergy;

    /// <summary>Current EN. It can fall below 0 down to TentativePlayerParam.EN_MinValue.</summary>
    [FieldOffset(0x24)]
    [Source("88B730 stores the result of 88B550; debug text EN : [%.2f / %.2f] in 88BE40")]
    public float Energy;

    /// <summary>Time in seconds until EN starts to recover; it starts again whenever EN is used.</summary>
    [FieldOffset(0x30)]
    [Source("88B770 counts it down; 88B550 adds PendingRecovery only when it isn't above 0; debug text RecoverDelayTime")]
    public float RecoveryDelay;

    /// <summary>Delay in seconds after EN has been used.</summary>
    [FieldOffset(0x40)]
    [Source("88C520 stores what 88BB60 works out (CharaInitParam.overrideEnergyRecoveryDelayTimeSec or the generator); 88B550 copies it into RecoveryDelay when EN was used")]
    public float RecoveryDelayAfterUse;

    /// <summary>Delay in seconds after EN has run out.</summary>
    [FieldOffset(0x50)]
    [Source("88C520 stores the second value of 88BB60; 88B550 copies it into RecoveryDelay when Energy reaches 0")]
    public float RecoveryDelayAfterEmpty;

    /// <summary>EN won back in this frame.</summary>
    [FieldOffset(0x58)]
    [Source("88B770 adds the recovery per second times the frame time; 88B550 adds it to Energy and clears it")]
    public float PendingRecovery;

    /// <summary>EN given in this frame without waiting for the recovery delay.</summary>
    [FieldOffset(0x5C)]
    [Source("88B550 adds it to Energy whether or not the recovery is delayed, then clears it")]
    public float PendingGain;

    /// <summary>EN used in this frame.</summary>
    [FieldOffset(0x60)]
    [Source("88C0E0 adds each cost to it; 88B550 takes it from Energy and clears it; debug text FrameDrainValue")]
    public float PendingCost;

    /// <summary>EN given at once when the recovery starts after EN has run out (Post-Recovery EN Supply).</summary>
    [FieldOffset(0x64)]
    [Source("88C460 copies EquipParamGenerator.energyRecoverValForEmpty; 88B550 adds it once when the recovery starts after EN had run out")]
    public float EmptyRecovery;

    /// <summary>EN was used in this frame in a way that delays the recovery.</summary>
    [FieldOffset(0x68)]
    [Source("88C0E0 sets it with a cost above 0; 88B550 starts RecoveryDelay for it and clears it")]
    public bool HasUsedEnergy;

    /// <summary>The current action keeps EN from recovering.</summary>
    [FieldOffset(0x69)]
    [Source("88C410 sets it when the ENAutoRecoveryControlParam entry of the current animation has DoDelayENRecovery; 88B550 starts RecoveryDelay again while it is set")]
    public bool KeepsDelayingRecovery;

    /// <summary>EN has run out and hasn't started to recover yet.</summary>
    [FieldOffset(0x6A)]
    [Source("88B550 sets it when Energy reaches 0 and clears it when the recovery starts; the debug text writes 緊急 (emergency) for it")]
    public bool IsEmpty;

    /// <summary>Bit 0: IsNoEnergyConsume. EN can't go down (88C320 returns it; 88C0E0, 88A0F0 and 88A420 ask it before EN is used)</summary>
    [FieldOffset(0x70)]
    public byte Flags_70;
    public readonly bool IsNoEnergyConsume => (Flags_70 >> 0 & 1) != 0;
}
