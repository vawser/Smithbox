using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrDataModule. HP, FP and stamina, and where the character comes from in the map</summary>
[GameClass("CS::CSChrDataModule", Vtable = 0x2C10B88, Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct CSChrDataModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The character's part in the map file; its PartData is null when the character wasn't placed by one.</summary>
    [FieldOffset(0x10)]
    [Source("vtable of an embedded CS::CSMsbPartsEne, whose own fields aren't traced")]
    public nint MsbPart;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +68 (UInt64); points to an object: reads its +70 (UInt64).</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>The loaded map file (MSB) the character was placed by.</summary>
    [FieldOffset(0x60)]
    [Source("function 427FB0 stores it and looks the enemy parts up in it")]
    public nint MsbResource;

    /// <summary>Not named yet. Seen: passed as r8 to E35620 sets up or destroys CS::CSMsbPartsEne; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Index of the character's part in its map file; -1 when it wasn't placed by one.</summary>
    [FieldOffset(0x70)]
    [Source("function 427FB0 stores it; E3D910 subtracts the start of the MSB's enemy parts from it")]
    public int MsbPartIndex;

    /// <summary>Characters of the map block this character was placed for.</summary>
    [FieldOffset(0x78)]
    [Source("427FB0 stores what 519A70 finds in the world's areas for MsbBlockId; 4F4130 reads the block info behind it")]
    public WorldBlockChr* WorldBlockChr;

    /// <summary>The map the character counts as being in, as bytes: the highest byte is the area.</summary>
    [FieldOffset(0x80)]
    [Source("function 427FB0 splits it for the text [%02d %02d %d]; getter 426EF0")]
    public uint BlockId;

    /// <summary>The map the character was placed for, before BlockId is moved to the open-world block the part names.</summary>
    [FieldOffset(0x84)]
    [Source("function 427FB0 stores the block it is given before BlockId may be replaced by the one of the MSB part; getter 426E10")]
    public uint MsbBlockId;

    /// <summary>Same map as BlockId, in the form the game hands to its map functions.</summary>
    [FieldOffset(0x88)]
    [Source("427FB0 copies BlockId into it part by part and writes its bytes into the character's name as a map number; getter 426F80")]
    public uint OwnBlockId;

    /// <summary>Same map as MsbBlockId, in the form the game hands to its map functions.</summary>
    [FieldOffset(0x8C)]
    [Source("427FB0 copies MsbBlockId into it part by part; getter 426E30")]
    public uint OwnMsbBlockId;

    /// <summary>Not named yet. Seen: passed as r8 to 6AE4C0; set to 0.</summary>
    [FieldOffset(0x94)]
    public byte Unk_94;

    /// <summary>Allocator of the AnimSound map.</summary>
    [FieldOffset(0x98)]
    [Source("DLMap: allocator at the start, 425F80 frees the head node with it")]
    public nint AnimSoundAllocator;

    /// <summary>Head node of the map of sound objects made by the character's animations.</summary>
    [FieldOffset(0xA0)]
    [Source("std::map head of 48-byte nodes; 428F10 sends the character's sound switches to each node's sound object at 28")]
    public nint AnimSoundHead;

    /// <summary>Number of sound objects in the AnimSound map.</summary>
    [FieldOffset(0xA8)]
    [Source("std::map size behind the head")]
    public long AnimSoundCount;

    /// <summary>Allocator of the Sound list.</summary>
    [FieldOffset(0xB0)]
    [Source("DLList: allocator at the start, 425F80 frees the head node with it")]
    public nint SoundAllocator;

    /// <summary>Head node of the list of the character's other sound objects.</summary>
    [FieldOffset(0xB8)]
    [Source("std::list head; 4274C0 and 428F10 send the sound switches to each node's sound object at 10")]
    public nint SoundHead;

    /// <summary>Number of sound objects in the Sound list.</summary>
    [FieldOffset(0xC0)]
    [Source("428B30 lowers it when it takes a sound object out")]
    public long SoundCount;

    /// <summary>Number that names the same placed enemy for all players; 0 without a map part.</summary>
    [FieldOffset(0xC8)]
    [Source("427FB0 puts the character's model number (14 bits, with bit 28 set) above the part's instance number (14 bits); 4F4130 sends it to the other players and 4AEC50 finds the character by it")]
    public uint PartInstanceKey;

    /// <summary>Name the character was created with.</summary>
    [FieldOffset(0x110)]
    [Source("427FB0 copies it from its argument; the 32 characters in front of it (D0) are its own buffer")]
    public DLString CreationName;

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

    /// <summary>Maximum FP used to raise the current FP when the maximum grows.</summary>
    [FieldOffset(0x17C)]
    [Source("428BF0 computes it from BaseMaxFp and raises Fp by as much as it has grown")]
    public int ExpectedMaxFp;

    /// <summary>Maximum stamina used to raise the current stamina when the maximum grows.</summary>
    [FieldOffset(0x180)]
    [Source("428BF0 computes it from BaseMaxStamina and raises Stamina by as much as it has grown")]
    public int ExpectedMaxStamina;

    /// <summary>Not named yet. Seen: set to the result of virtual 110 of CS::ChrIns; compared with the result of virtual 110 of CS::ChrIns; set to 0.</summary>
    [FieldOffset(0x184)]
    public byte Unk_184;

    /// <summary>HeroId the character's sounds are chosen by.</summary>
    [FieldOffset(0x185)]
    [Source("428F10 stores HeroId of the player's PlayerGameData (virtual 178) and sends it to the sound engine when it changes; 0 for enemies")]
    public byte SoundHeroId;

    /// <summary>Last two digits of the player's CharaInitParam row, for the choice of sounds.</summary>
    [FieldOffset(0x186)]
    [Source("428F10 stores the last two digits of the player's CharaInitParam row (virtual 180) when SoundHeroId isn't 0")]
    public byte SoundHeroVariant;

    /// <summary>
    /// Bit 0: IsSoundStateReset. The states below are read from the character again before they are sent to the sound engine (428F10 works out all sound states anew while it is set, then clears it; the constructor sets it)<br/>
    /// Bit 1: IsSoundOccluded. The character stands in another sound occlusion area than the listener (428F10 compares the character's EasyOcclusionId with the one of CSSoundImp)<br/>
    /// Bit 2: IsNotMainPlayer. The sounds belong to another character than the main player (428F10 sets it unless the character is WorldChrManImp's MainPlayer (3D4180))<br/>
    /// Bit 3: IsIndoor. The sounds of the character are played as indoors (function 428F10 stores 3D3D60, the test of the character's OutdoorIndoorType)<br/>
    /// Bit 4: IsListenerIndoor. The listener is indoors (428F10 copies whether OutdoorIndoor of CSSoundImp isn't 0)<br/>
    /// </summary>
    [FieldOffset(0x187)]
    public byte Flags_187;
    public readonly bool IsSoundStateReset => (Flags_187 >> 0 & 1) != 0;
    public readonly bool IsSoundOccluded => (Flags_187 >> 1 & 1) != 0;
    public readonly bool IsNotMainPlayer => (Flags_187 >> 2 & 1) != 0;
    public readonly bool IsIndoor => (Flags_187 >> 3 & 1) != 0;
    public readonly bool IsListenerIndoor => (Flags_187 >> 4 & 1) != 0;

    /// <summary>The sound engine's LocalPlayerState is 3.</summary>
    [FieldOffset(0x188)]
    [Source("428F10 compares LocalPlayerState of CSSoundImp with 3")]
    public bool IsLocalPlayerState3;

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

    /// <summary>Name of the character for debugging.</summary>
    [FieldOffset(0x210)]
    [Source("427FB0 fills it with the map part's name, its map number or the creation name with an ending such as _Wander or _Display; the debug text 3D2120 shows it")]
    public DLString Name;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to AC9A06.</summary>
    [FieldOffset(0x240)]
    public ulong Unk_240;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x248)]
    public ulong Unk_248;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x260)]
    public ulong Unk_260;
}
