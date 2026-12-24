using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrDataModule. HP, FP and stamina, and where the character comes from in the map</summary>
[GameClass("CS::CSChrDataModule", Vtable = 0x2A3A0C8, Size = 0x280)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x280)]
public unsafe struct CSChrDataModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>vtable of an embedded CS::CSMsbPartsEne, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint MsbPartsEne;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>The loaded map file (MSB) the character was placed by.</summary>
    [FieldOffset(0x60)]
    [Source("function 438CB0 stores it, 437770 looks the part up in it")]
    public nint MsbResource;

    /// <summary>Index of the character's part in its map file; -1 when it wasn't placed by one.</summary>
    [FieldOffset(0x70)]
    [Source("function 437770 uses it as the index in the MSB's part list")]
    public int MsbPartIndex;

    /// <summary>The map the character counts as being in, as bytes: the highest byte is the area.</summary>
    [FieldOffset(0x74)]
    [Source("function 438CB0 splits it for the text [%02d %02d %d]")]
    public uint BlockId;

    /// <summary>The map whose file placed the character.</summary>
    [FieldOffset(0x78)]
    [Source("function 438CB0 takes it from the MSB resource")]
    public uint MsbBlockId;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Current HP.</summary>
    [FieldOffset(0x138)]
    [Source("state machine 1000; state machine 1000 HP取得")]
    public int Hp;

    /// <summary>Maximum HP with every bonus applied.</summary>
    [FieldOffset(0x13C)]
    [Source("state machine 2013; state machine 2013 最大HP取得")]
    public int MaxHp;

    /// <summary>Maximum HP without the effects whose reduction the HP bar shows (SpEffectParam isMaxHpExpression). The HUD uses the difference to MaxHp for the lost part of the bar.</summary>
    [FieldOffset(0x140)]
    [Source("function 437FA0 computes it like MaxHp but leaves out the special effects with SpEffectParam.isMaxHpExpression; HUD code 771C10 shows it minus MaxHp")]
    public int UnreducedMaxHp;

    /// <summary>Maximum HP from the character's stats alone.</summary>
    [FieldOffset(0x144)]
    [Source("PlayerIns vfunc 200 sets it from the player data's value computed from the stats")]
    public int BaseMaxHp;

    /// <summary>Current FP.</summary>
    [FieldOffset(0x148)]
    [Source("state machine 2016; state machine 2016 MP取得")]
    public int Fp;

    /// <summary>Maximum FP.</summary>
    [FieldOffset(0x14C)]
    [Source("function 438990 limits FP to it")]
    public int MaxFp;

    /// <summary>Maximum FP from the character's stats alone.</summary>
    [FieldOffset(0x150)]
    [Source("PlayerIns vfunc 200 sets it from the player data's value computed from the stats")]
    public int BaseMaxFp;

    /// <summary>Current stamina; it can go down to -50.</summary>
    [FieldOffset(0x154)]
    [Source("state machine 1001; state machine 1001 スタミナ取得")]
    public int Stamina;

    /// <summary>Maximum stamina.</summary>
    [FieldOffset(0x158)]
    [Source("state machine 2010; state machine 2010 最大スタミナ取得")]
    public int MaxStamina;

    /// <summary>Maximum stamina from the character's stats alone.</summary>
    [FieldOffset(0x15C)]
    [Source("PlayerIns vfunc 200 sets it from the player data's value computed from the stats")]
    public int BaseMaxStamina;

    /// <summary>HP lost to recent damage that attacks can win back (state info 449).</summary>
    [FieldOffset(0x160)]
    [Source("HP setter 4374E0 adds the lost HP times a rate to it while state 449 is active; HUD adds it to HP")]
    public float RecoverableHp;

    /// <summary>Time left before the recoverable HP starts to drain.</summary>
    [FieldOffset(0x168)]
    [Source("inferred: HP setter 4374E0 sets it to 4 times a rate on damage when it has run out; the countdown was not found")]
    public float RecoverableHpDelay;

    /// <summary>ChrActivateConditionParam row that says when the character is present; 0 is always.</summary>
    [FieldOffset(0x170)]
    [Source("function 438B60 reads ChrActivateConditionParam with it")]
    public uint ActivateConditionId;

    /// <summary>Start of the time of day in which the character is present, in minutes after midnight.</summary>
    [FieldOffset(0x184)]
    [Source("ChrActivateConditionParam.timeStartHour and timeStartMin (438B60), hours times 60 plus minutes")]
    public int ActiveTimeStart;

    /// <summary>End of the time of day in which the character is present, in minutes after midnight.</summary>
    [FieldOffset(0x188)]
    [Source("ChrActivateConditionParam.timeEndHour and timeEndMin (438B60), hours times 60 plus minutes")]
    public int ActiveTimeEnd;

    /// <summary>
    /// Bit 6: IsStaminaLossDisabled. Stamina can't go down while it is set, unless the caller forces it (stamina setter 438A80 ignores any decrease while it is set)<br/>
    /// Bit 7: IsUnableToDie. HP stops at 1 (can't-die check 437D30 (state machine 1101))<br/>
    /// </summary>
    [FieldOffset(0x19A)]
    public byte Flags_19A;
    public readonly bool IsStaminaLossDisabled => (Flags_19A >> 6 & 1) != 0;
    public readonly bool IsUnableToDie => (Flags_19A >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsNoDeath. HP stops at 1 for this character (a debug switch) (can't-die check 437A60, beside the debug switch for all characters)<br/>
    /// Bit 2: IsNoFpConsume. FP can't go down for this character (FP setter 438990 ignores any decrease while it is set)<br/>
    /// Bit 3: IsNoStaminaConsume. Stamina can't go down for this character (stamina setter 438A80 ignores any decrease while it is set)<br/>
    /// </summary>
    [FieldOffset(0x19B)]
    public byte Flags_19B;
    public readonly bool IsNoDeath => (Flags_19B >> 0 & 1) != 0;
    public readonly bool IsNoFpConsume => (Flags_19B >> 2 & 1) != 0;
    public readonly bool IsNoStaminaConsume => (Flags_19B >> 3 & 1) != 0;

    [FieldOffset(0x228)]
    public ulong Unk_228;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x258)]
    public ulong Unk_258;

    [FieldOffset(0x270)]
    public ulong Unk_270;
}
