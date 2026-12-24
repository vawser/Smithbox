using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PlayerGameData. Data of one player: hero, stats, runes, name, equipment, relics, inventory, face.</summary>
[GameClass("CS::PlayerGameData", Vtable = 0x2BE6E28, Size = 0x8A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8A0)]
public unsafe struct PlayerGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>ID of the player, -1 for none; 10000 to 10039 for the NPC player slots.</summary>
    [FieldOffset(0x8)]
    [Source("constructor argument, 1FA740 gives NPC slots 10000 plus the slot number")]
    public int PlayerId;

    /// <summary>HP the character is loaded with.</summary>
    [FieldOffset(0x10)]
    [Source("202670 fills it from MaxHp")]
    public int Hp;

    /// <summary>Maximum HP.</summary>
    [FieldOffset(0x14)]
    [Source("202670 fills it from BaseMaxHp")]
    public int MaxHp;

    /// <summary>Maximum HP from the hero and level alone.</summary>
    [FieldOffset(0x18)]
    [Source("202670 stores the result of 6C90E0")]
    public int BaseMaxHp;

    /// <summary>FP the character is loaded with.</summary>
    [FieldOffset(0x1C)]
    [Source("202670 fills it from MaxFp")]
    public int Fp;

    /// <summary>Maximum FP.</summary>
    [FieldOffset(0x20)]
    [Source("202670 fills it from BaseMaxFp")]
    public int MaxFp;

    /// <summary>Maximum FP from the hero and level alone.</summary>
    [FieldOffset(0x24)]
    [Source("202670 stores the result of 6C9180")]
    public int BaseMaxFp;

    /// <summary>Stamina the character is loaded with.</summary>
    [FieldOffset(0x28)]
    [Source("202670 fills it from MaxStamina")]
    public int Stamina;

    /// <summary>Maximum stamina.</summary>
    [FieldOffset(0x2C)]
    [Source("202670 fills it from BaseMaxStamina")]
    public int MaxStamina;

    /// <summary>Maximum stamina from the hero and level alone.</summary>
    [FieldOffset(0x30)]
    [Source("202670 stores the result of 6C9290")]
    public int BaseMaxStamina;

    [FieldOffset(0x34)]
    [Source("base stat, read when the effective stats are computed")]
    public int Vigor;

    [FieldOffset(0x38)]
    [Source("base stat, read when the effective stats are computed")]
    public int Mind;

    [FieldOffset(0x3C)]
    [Source("base stat, read when the effective stats are computed")]
    public int Endurance;

    [FieldOffset(0x40)]
    [Source("base stat, read when the effective stats are computed")]
    public int Strength;

    [FieldOffset(0x44)]
    [Source("base stat, read when the effective stats are computed")]
    public int Dexterity;

    [FieldOffset(0x48)]
    [Source("base stat, read when the effective stats are computed")]
    public int Intelligence;

    [FieldOffset(0x4C)]
    [Source("base stat, read when the effective stats are computed")]
    public int Faith;

    [FieldOffset(0x50)]
    [Source("base stat, read when the effective stats are computed")]
    public int Arcane;

    /// <summary>Starting value of Humanity.</summary>
    [FieldOffset(0x54)]
    [Source("202670 writes it with the other base stats")]
    public int BaseHumanity;

    [FieldOffset(0x58)]
    [Source("state machine player stat getter")]
    public int Humanity;

    /// <summary>Sovereign Sigils the player has.</summary>
    [FieldOffset(0x5C)]
    [Source("209970 adds to it")]
    public uint SovereignSigils;

    /// <summary>Sovereign Sigils ever received.</summary>
    [FieldOffset(0x60)]
    [Source("209970 adds only gains")]
    public uint TotalSovereignSigils;

    [FieldOffset(0x68)]
    [Source("state machine player stat getter")]
    public int Level;

    [FieldOffset(0x6C)]
    [Source("state machine player stat getter")]
    public int Runes;

    [FieldOffset(0x70)]
    [Source("state machine player stat getter")]
    public int TotalRunes;

    /// <summary>Remaining resistance to each status ailment, -1 for not set.</summary>
    [FieldOffset(0x78)]
    [Source("20A120 stores them, 20D090 sets -1")]
    public fixed int StatusBuildup[7];

    /// <summary>Name of the character: up to 16 letters and an end mark.</summary>
    [FieldOffset(0x9C)]
    [Source("20C540 puts the end mark at BC")]
    public fixed ushort CharacterName[17];

    [FieldOffset(0xBE)]
    [Source("state machine player stat getter")]
    public byte Gender;

    /// <summary>Covenant of the player.</summary>
    [FieldOffset(0xC0)]
    [Source("20D8A0 sets it; 202670, 20A120 and 20D090 reset it with 4D3910")]
    public byte Covenant;

    /// <summary>Voice of the character.</summary>
    [FieldOffset(0xC2)]
    [Source("202670, CharaInitParam.voiceType")]
    public byte VoiceType;

    /// <summary>Memory stones the player has.</summary>
    [FieldOffset(0xC5)]
    [Source("1F6E70 raises it to the number of goods 10030")]
    public byte MemoryStoneCount;

    /// <summary>Talisman slots added to the base number.</summary>
    [FieldOffset(0xC6)]
    [Source("1F6E70 raises it to the number of goods 10040; 1F1BA0 adds it to baseAccSlotNum, at most 4")]
    public byte ExtraTalismanSlots;

    /// <summary>Nightfarer the player uses.</summary>
    [FieldOffset(0xC7)]
    [Source("E87DF0 reads it from CharaInitParam.heroId; 2034F0 counts hero statistics by it")]
    public byte HeroId;

    /// <summary>Murk the player has.</summary>
    [FieldOffset(0xD0)]
    [Source("209730 adds to it")]
    public uint Murk;

    /// <summary>Item slots added by small pouches.</summary>
    [FieldOffset(0xD8)]
    [Source("1F6E70 raises it to the number of goods 10050, at most 4; 1F2370 adds it to the item slots")]
    public byte SmallPouchCount;

    /// <summary>More item slots, given by a second kind of small pouch.</summary>
    [FieldOffset(0xD9)]
    [Source("1F6E70 raises it to the number of goods 10055, at most 4; 1F2370")]
    public byte RelicSmallPouchCount;

    /// <summary>The last two Nightlords defeated.</summary>
    [FieldOffset(0xDC)]
    [Source("209790 shifts the older one down; 255 for none")]
    public fixed byte RecentBossWins[2];

    /// <summary>Item slots added over the normal limit.</summary>
    [FieldOffset(0xE4)]
    [Source("1F6E70 stores the number of goods 10060; 1F2370 adds it over maxNumberOfItemSlots, at most 10 in all")]
    public byte ExtraItemSlots;

    /// <summary>CharaInitParam row the player was set up from.</summary>
    [FieldOffset(0xE8)]
    [Source("202670 stores the row it applies")]
    public int CharaInitParamId;

    /// <summary>Number of owned items that protect from the curse.</summary>
    [FieldOffset(0xFE)]
    [Source("1F6E70 counts PlayerCommonParam.resistCurseItemId")]
    public byte ResistCurseItemCount;

    /// <summary>Crimson flask charges of the player.</summary>
    [FieldOffset(0xFF)]
    [Source("20D9D0 sets it, 202670 from CharaInitParam.HpEstMax; copied to the result record by BE61F0")]
    public byte MaxHpFlasks;

    /// <summary>Cerulean flask charges of the player.</summary>
    [FieldOffset(0x100)]
    [Source("20D9D0 sets it, 202670 from CharaInitParam.MpEstMax")]
    public byte MaxFpFlasks;

    /// <summary>Highest level reached in the expedition.</summary>
    [FieldOffset(0x10C)]
    [Source("209EF0 keeps the highest Level")]
    public int MaxLevel;

    /// <summary>Runes collected in the expedition, spent ones included.</summary>
    [FieldOffset(0x110)]
    [Source("2098C0 adds every rune gain")]
    public uint RunesCollected;

    /// <summary>Multiplayer password.</summary>
    [FieldOffset(0x118)]
    [Source("20C540 puts the end mark after 8 letters")]
    public fixed ushort MultiplayPassword[9];

    /// <summary>Five group passwords of 8 letters and an end mark each.</summary>
    [FieldOffset(0x12A)]
    [Source("20C540 puts five end marks")]
    public fixed ushort GroupPasswords[45];

    /// <summary>Near death level of the player, which decides how hard a revive is.</summary>
    [FieldOffset(0x187)]
    [Source("66F3B0 copies the player's near death level, 0 to 3")]
    public byte NearDeathCount;

    /// <summary>HP of the first family spirit of the Revenant, below 0 for none stored.</summary>
    [FieldOffset(0x188)]
    [Source("20D640 stores it from 3874F0, 20BD30 gives it back to 3864F0 when the spirit is made; 20D090 sets -1")]
    public int FirstSpiritHp;

    /// <summary>HP of the second family spirit of the Revenant, below 0 for none stored.</summary>
    [FieldOffset(0x18C)]
    [Source("20D640 and 20BD30, index 1; 20D090 sets -1")]
    public int SecondSpiritHp;

    /// <summary>HP of the third family spirit of the Revenant, below 0 for none stored.</summary>
    [FieldOffset(0x190)]
    [Source("20D640 and 20BD30, index 2; 20D090 sets -1")]
    public int ThirdSpiritHp;

    /// <summary>Murk ever received.</summary>
    [FieldOffset(0x198)]
    [Source("209730 adds only gains")]
    public uint TotalMurk;

    /// <summary>Rate used to match players for Deep of Night expeditions, in the low 24 bits. The top 8 bits hold something else.</summary>
    [FieldOffset(0x1A0)]
    [Source("B5D4B0 replaces the low 24 bits with the server's rate; B57150 puts them in the match settings; B4E5D0")]
    public int ChaosMatchRate;

    [FieldOffset(0x1B8)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveVigor;

    [FieldOffset(0x1BC)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveMind;

    [FieldOffset(0x1C0)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveEndurance;

    [FieldOffset(0x1C4)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveStrength;

    [FieldOffset(0x1C8)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveDexterity;

    [FieldOffset(0x1CC)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveIntelligence;

    [FieldOffset(0x1D0)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveFaith;

    [FieldOffset(0x1D4)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveArcane;

    /// <summary>Equipment and inventory of the player.</summary>
    [FieldOffset(0x1D8)]
    [Source("2087C0 constructs it; 202670")]
    public EquipGameData EquipGameData;

    /// <summary>Face of the character.</summary>
    [FieldOffset(0x588)]
    [Source("2087C0 constructs it (1F7CF0)")]
    public FaceData FaceData;

    /// <summary>Gestures the player has.</summary>
    [FieldOffset(0x6F0)]
    [Source("2087C0 creates it (206940)")]
    public GestureGameData* GestureGameData;

    /// <summary>Relics set for each Nightfarer.</summary>
    [FieldOffset(0x6F8)]
    [Source("2087C0 creates it (1DE980)")]
    public nint RelicLoadouts;

    /// <summary>Effects kept across map loads and saves. The number next to each ID is the part of the duration that is left, from 0 to 1.</summary>
    [FieldOffset(0x700)]
    [Source("20B580 stores the effects with SpEffectParam.saveCategory, 2099E0 applies them again; 96 pairs of SpEffect ID and float")]
    public nint SavedSpEffects;

    [FieldOffset(0x708)]
    public ulong Unk_708;

    /// <summary>True for the player's own data, false for others.</summary>
    [FieldOffset(0x710)]
    [Source("2087C0 constructor argument")]
    public bool IsLocalPlayer;

    [FieldOffset(0x718)]
    public ulong Unk_718;

    /// <summary>First of the effect lists the menu shows.</summary>
    [FieldOffset(0x830)]
    [Source("2087C0 creates it")]
    public MenuRefSpecialEffect* MenuSpecialEffect1;

    /// <summary>Second of the effect lists the menu shows.</summary>
    [FieldOffset(0x840)]
    [Source("2087C0 creates it")]
    public MenuRefSpecialEffect* MenuSpecialEffect2;

    /// <summary>Reinforcement level of the hero's equipment and abilities at the current level.</summary>
    [FieldOffset(0x848)]
    [Source("209E20, HeroStatusParam ability reinforcement of the level")]
    public byte EquipReinforceLevel;

    /// <summary>Level of the Revenant's summoned family.</summary>
    [FieldOffset(0x849)]
    [Source("209E20 copies it from the HeroStatusParam row")]
    public byte RevenantSummonLevel;

    /// <summary>Level of the Executor's beast form.</summary>
    [FieldOffset(0x84A)]
    [Source("209E20 copies it from the HeroStatusParam row")]
    public byte ExecutorBeastLevel;

    /// <summary>Attack multiplier of the hero at the current level.</summary>
    [FieldOffset(0x84C)]
    [Source("209E20 copies it from the HeroStatusParam row of the hero and level")]
    public float AttackRate;

    /// <summary>Second attack multiplier of the hero at the current level.</summary>
    [FieldOffset(0x850)]
    [Source("209E20 copies it from the HeroStatusParam row of the hero and level")]
    public float AttackRateSub;

    [FieldOffset(0x858)]
    public ulong Unk_858;

    /// <summary>CharaInitParam row used in place of the player's own, -1 for none.</summary>
    [FieldOffset(0x868)]
    [Source("200AF0 and 30C320 write it, 20D090 sets -1; 209BC0 and 60A100 read it")]
    public int CharaInitParamIdOverride;

    /// <summary>The data of this NPC player is synchronized.</summary>
    [FieldOffset(0x86E)]
    [Source("202670 copies a bit of CharaInitParam")]
    public bool IsSyncTarget;

    /// <summary>True keeps Covenant from being changed.</summary>
    [FieldOffset(0x891)]
    [Source("20D8A0 does nothing when set")]
    public bool IsCovenantLocked;
}
