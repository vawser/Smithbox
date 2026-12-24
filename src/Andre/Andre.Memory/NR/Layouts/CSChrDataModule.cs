using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrDataModule. HP, FP and stamina, and where the character comes from in the map</summary>
[GameClass("CS::CSChrDataModule", Vtable = 0x2C10B88, Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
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
    [Source("function 427FB0 stores it and looks the enemy parts up in it")]
    public nint MsbResource;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Index of the character's part in its map file; -1 when it wasn't placed by one.</summary>
    [FieldOffset(0x70)]
    [Source("function 427FB0 stores it; E3D910 subtracts the start of the MSB's enemy parts from it")]
    public int MsbPartIndex;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>The map the character counts as being in, as bytes: the highest byte is the area.</summary>
    [FieldOffset(0x80)]
    [Source("function 427FB0 splits it for the text [%02d %02d %d]; getter 426EF0")]
    public uint BlockId;

    /// <summary>The map the character was placed for, before BlockId is moved to the open-world block the part names.</summary>
    [FieldOffset(0x84)]
    [Source("function 427FB0 stores the block it is given before BlockId may be replaced by the one of the MSB part; getter 426E10")]
    public uint MsbBlockId;

    [FieldOffset(0x88)]
    public uint Unk_88;

    [FieldOffset(0x94)]
    public byte Unk_94;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x140)]
    [Source("state machine 1000 HP取得")]
    public int Hp;

    /// <summary>Maximum HP with every bonus applied.</summary>
    [FieldOffset(0x144)]
    [Source("function 428BF0 computes it from the base value and the special effects; state machine 2013 最大HP取得")]
    public int MaxHp;

    /// <summary>Maximum HP without the effects whose reduction the HP bar shows (SpEffectParam isMaxHpExpression). The HUD uses the difference to MaxHp for the lost part of the bar.</summary>
    [FieldOffset(0x148)]
    [Source("function 428BF0 computes it like MaxHp but has 50C1B0 leave some special effects out")]
    public int UnreducedMaxHp;

    /// <summary>Maximum HP from the character's stats alone.</summary>
    [FieldOffset(0x14C)]
    [Source("getter 426D40 (vfunc 10), 428BF0 multiplies it by the special effects")]
    public int BaseMaxHp;

    [FieldOffset(0x150)]
    [Source("state machine 2016 MP取得")]
    public int Fp;

    /// <summary>Maximum FP.</summary>
    [FieldOffset(0x154)]
    [Source("function 427E50 limits FP to it")]
    public int MaxFp;

    /// <summary>Maximum FP from the character's stats alone.</summary>
    [FieldOffset(0x158)]
    [Source("getter 426D50 (vfunc 18), 428BF0 multiplies it by the special effects")]
    public int BaseMaxFp;

    [FieldOffset(0x15C)]
    [Source("state machine 1001 スタミナ取得")]
    public int Stamina;

    [FieldOffset(0x160)]
    [Source("state machine 2010 最大スタミナ取得")]
    public int MaxStamina;

    /// <summary>Maximum stamina from the character's stats alone.</summary>
    [FieldOffset(0x164)]
    [Source("getter 426D60 (vfunc 20), 428BF0 multiplies it by the special effects")]
    public int BaseMaxStamina;

    /// <summary>HP lost to recent damage that attacks can win back (state info 449). It drains when RecoverableHpDelay has run out.</summary>
    [FieldOffset(0x168)]
    [Source("HP setter 426B00 adds the lost HP times a rate to it while state 449 is active; 4289C0 drains it by a share of MaxHp per second")]
    public float RecoverableHp;

    /// <summary>Part of RecoverableHp that doesn't drain until the delay is over.</summary>
    [FieldOffset(0x16C)]
    [Source("426B00 adds the same loss to it as to RecoverableHp; 4289C0 drains RecoverableHp only down to it and clears it when RecoverableHpDelay ends")]
    public float DelayedRecoverableHp;

    /// <summary>Time in seconds left before DelayedRecoverableHp starts to drain too.</summary>
    [FieldOffset(0x170)]
    [Source("function 4289C0 counts it down; HP setter 426B00 sets it to 4 times a rate on damage")]
    public float RecoverableHpDelay;

    /// <summary>HP won back but not yet added to Hp; the part below 1 waits here.</summary>
    [FieldOffset(0x174)]
    [Source("function 4275A0 adds the HP won back, at most RecoverableHp; 4289C0 moves its whole points to Hp each frame")]
    public float PendingHpRecovery;

    /// <summary>Maximum HP used to scale the current HP when the maximum changes; special effects that don't scale the current HP are left out of it.</summary>
    [FieldOffset(0x178)]
    [Source("function 428BF0 computes the maximum with 50C1B0's first argument set and scales Hp by how it changed")]
    public int ExpectedMaxHp;

    [FieldOffset(0x17C)]
    public uint Unk_17C;

    [FieldOffset(0x180)]
    public uint Unk_180;

    [FieldOffset(0x184)]
    public byte Unk_184;

    [FieldOffset(0x185)]
    public byte Unk_185;

    [FieldOffset(0x186)]
    public byte Unk_186;

    /// <summary>Bit 3: IsIndoor. The sounds of the character are played as indoors (function 428F10 stores 3D3D60, the test of the character's OutdoorIndoorType)</summary>
    [FieldOffset(0x187)]
    public byte Flags_187;
    public readonly bool IsIndoor => (Flags_187 >> 3 & 1) != 0;

    [FieldOffset(0x188)]
    public byte Unk_188;

    /// <summary>
    /// Bit 0: IsStaminaLossDisabled. Stamina can't go down while it is set, unless the caller forces it (stamina setter 427F00 ignores any decrease while it is set, unless its third argument is set)<br/>
    /// Bit 1: IsUnableToDie. HP stops at 1 (can't-die check 4272D0 and HP setter 427BC0, which then keeps 1 HP)<br/>
    /// Bit 2: IsNoDeath. HP stops at 1 for this character (a debug switch) (can't-die check 4272D0 and 4271B0, beside the debug switch for all characters)<br/>
    /// Bit 4: IsNoFpConsume. FP can't go down for this character (FP setter 427E50 ignores any decrease while it is set)<br/>
    /// Bit 5: IsNoStaminaConsume. Stamina can't go down for this character (stamina setter 427F00 ignores any decrease while it is set)<br/>
    /// </summary>
    [FieldOffset(0x189)]
    public byte Flags_189;
    public readonly bool IsStaminaLossDisabled => (Flags_189 >> 0 & 1) != 0;
    public readonly bool IsUnableToDie => (Flags_189 >> 1 & 1) != 0;
    public readonly bool IsNoDeath => (Flags_189 >> 2 & 1) != 0;
    public readonly bool IsNoFpConsume => (Flags_189 >> 4 & 1) != 0;
    public readonly bool IsNoStaminaConsume => (Flags_189 >> 5 & 1) != 0;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x230)]
    public ulong Unk_230;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x260)]
    public ulong Unk_260;
}
