using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrDataModule. HP, FP and stamina, and where the character comes from in the map</summary>
[GameClass("CS::CSChrDataModule", Vtable = 0x2A3A0C8, Size = 0x280)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x280)]
public unsafe struct CSChrDataModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The character's part in the map file; its PartData is null when the character wasn't placed by one.</summary>
    [FieldOffset(0x10)]
    [Source("vtable of an embedded CS::CSMsbPartsEne, whose own fields aren't traced")]
    public nint MsbPart;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +68 (UInt64).</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>The loaded map file (MSB) the character was placed by.</summary>
    [FieldOffset(0x60)]
    [Source("function 438CB0 stores it, 437770 looks the part up in it")]
    public nint MsbResource;

    /// <summary>Not named yet. Seen: passed as r8 to 5CD428C; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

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

    /// <summary>Same map as BlockId, in the form the game hands to its map functions.</summary>
    [FieldOffset(0x7C)]
    [Source("438CB0 copies BlockId into it part by part (1B76E0) and writes its bytes into the character's name as a map number")]
    public uint OwnBlockId;

    /// <summary>Same map as MsbBlockId, in the form the game hands to its map functions.</summary>
    [FieldOffset(0x80)]
    [Source("438CB0 copies MsbBlockId into it part by part (1B76E0); getter 4378A0")]
    public uint OwnMsbBlockId;

    /// <summary>Characters of the map block this character was placed for.</summary>
    [FieldOffset(0x88)]
    [Source("438CB0 stores what 5096D0 finds in the world's areas for MsbBlockId; 4E8730 reads the block info behind it")]
    public WorldBlockChr* WorldBlockChr;

    /// <summary>Allocator of the AnimSound map.</summary>
    [FieldOffset(0x90)]
    [Source("DLMap: allocator at the start, 436950 frees the head node with it")]
    public nint AnimSoundAllocator;

    /// <summary>Head node of the map of sound objects made by the character's animations.</summary>
    [FieldOffset(0x98)]
    [Source("std::map head of 48-byte nodes; 4395D0 sends the character's sound switches to each node's sound object at 28")]
    public nint AnimSoundHead;

    /// <summary>Number of sound objects in the AnimSound map.</summary>
    [FieldOffset(0xA0)]
    [Source("std::map size behind the head")]
    public long AnimSoundCount;

    /// <summary>Allocator of the Sound list.</summary>
    [FieldOffset(0xA8)]
    [Source("DLList: allocator at the start, 436950 frees the head node with it")]
    public nint SoundAllocator;

    /// <summary>Head node of the list of the character's other sound objects.</summary>
    [FieldOffset(0xB0)]
    [Source("std::list head; 437EC0 and 4395D0 send the sound switches to each node's sound object at 10")]
    public nint SoundHead;

    /// <summary>Number of sound objects in the Sound list.</summary>
    [FieldOffset(0xB8)]
    [Source("439480 lowers it when it takes a sound object out")]
    public long SoundCount;

    /// <summary>Number that names the same placed enemy for all players; 0 without a map part.</summary>
    [FieldOffset(0xC0)]
    [Source("438CB0 puts the character's model number (14 bits, with bit 28 set) above the part's instance number (14 bits); 4E8730 sends it to the other players and 495F20 finds the character by it")]
    public uint PartInstanceKey;

    /// <summary>Name the character was created with.</summary>
    [FieldOffset(0x108)]
    [Source("438CB0 copies it from its argument; the 32 characters in front of it (C8) are its own buffer")]
    public DLString CreationName;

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

    /// <summary>Part of RecoverableHp that doesn't drain until the delay is over.</summary>
    [FieldOffset(0x164)]
    [Source("439340 clears it together with the delay and drains RecoverableHp only down to it")]
    public float DelayedRecoverableHp;

    /// <summary>Time left before the recoverable HP starts to drain.</summary>
    [FieldOffset(0x168)]
    [Source("inferred: HP setter 4374E0 sets it to 4 times a rate on damage when it has run out; the countdown was not found")]
    public float RecoverableHpDelay;

    /// <summary>HP won back but not yet added to Hp; the part below 1 waits here.</summary>
    [FieldOffset(0x16C)]
    [Source("HP won back is added here, whole points move to Hp in 439340")]
    public float PendingHpRecovery;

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

    /// <summary>Maximum HP used to raise the current HP when the maximum grows; special effects that don't change the current HP are left out of it.</summary>
    [FieldOffset(0x18C)]
    [Source("437FA0 computes the maximum with 4FCD10's first argument set and heals by as much as it has grown")]
    public int ExpectedMaxHp;

    /// <summary>Maximum FP used to raise the current FP when the maximum grows.</summary>
    [FieldOffset(0x190)]
    [Source("4380B0 computes it from BaseMaxFp and raises Fp by as much as it has grown")]
    public int ExpectedMaxFp;

    /// <summary>Maximum stamina used to raise the current stamina when the maximum grows.</summary>
    [FieldOffset(0x194)]
    [Source("4381B0 computes it from BaseMaxStamina and raises Stamina by as much as it has grown")]
    public int ExpectedMaxStamina;

    /// <summary>Bit 0: IsSoundStateReset. The states below are read from the character again before they are sent to the sound engine (4395D0 works out all sound states anew while it is set, then clears it; the constructor sets it)</summary>
    [FieldOffset(0x198)]
    public byte Flags_198;
    public readonly bool IsSoundStateReset => (Flags_198 >> 0 & 1) != 0;

    /// <summary>Not named yet. Seen: set to the result of virtual 110 of CS::ChrIns; compared with the result of virtual 110 of CS::ChrIns; set to 0.</summary>
    [FieldOffset(0x199)]
    public byte Unk_199;

    /// <summary>
    /// Bit 0: IsSoundOccluded. The character stands in another sound occlusion area than the listener (4395D0 compares the character's EasyOcclusionId with the one of CSSoundImp)<br/>
    /// Bit 2: IsIndoor. The sounds of the character are played as indoors (4395D0 stores 3F3D90, the test of the character's OutdoorIndoorType)<br/>
    /// Bit 3: IsListenerIndoor. The listener is indoors (4395D0 copies whether OutdoorIndoor of CSSoundImp isn't 0)<br/>
    /// Bit 6: IsStaminaLossDisabled. Stamina can't go down while it is set, unless the caller forces it (stamina setter 438A80 ignores any decrease while it is set)<br/>
    /// Bit 7: IsUnableToDie. HP stops at 1 (can't-die check 437D30 (state machine 1101))<br/>
    /// </summary>
    [FieldOffset(0x19A)]
    public byte Flags_19A;
    public readonly bool IsSoundOccluded => (Flags_19A >> 0 & 1) != 0;
    public readonly bool IsIndoor => (Flags_19A >> 2 & 1) != 0;
    public readonly bool IsListenerIndoor => (Flags_19A >> 3 & 1) != 0;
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

    /// <summary>Name of the character for debugging.</summary>
    [FieldOffset(0x220)]
    [Source("438CB0 fills it with the map part's name, its map number or the creation name with an ending such as _Replay; the debug text 3F21D0 shows it")]
    public DLString Name;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 116780.</summary>
    [FieldOffset(0x250)]
    public ulong Unk_250;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x258)]
    public ulong Unk_258;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x270)]
    public ulong Unk_270;
}
