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

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; passed as rcx to E02480; passed as rdx to E01E60.</summary>
    [FieldOffset(0x708)]
    public ulong Unk_708;

    /// <summary>True for the player's own data, false for others.</summary>
    [FieldOffset(0x710)]
    [Source("2087C0 constructor argument")]
    public bool IsLocalPlayer;

    /// <summary>Voice chat option of another player.</summary>
    [FieldOffset(0x711)]
    [Source("getter 20C510 returns it for other players and always false for the local player")]
    public bool IsVoiceChatEnabled;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; passed as rcx to E02480; passed as rcx to 6EB18F1.</summary>
    [FieldOffset(0x718)]
    public ulong Unk_718;

    /// <summary>Code from the network part of the platform, always 1 in the Steam version. What it stands for is not shown.</summary>
    [FieldOffset(0x720)]
    [Source("login 187C60 and the creation of the data 1FA740 store the answer of the platform network code E09070, which always returns 1")]
    public int PlatformNetworkNumber;

    /// <summary>Defense against physical damage.</summary>
    [FieldOffset(0x728)]
    [Source("6721B0; 830460 shows it for other players")]
    public int PhysicalDefense;

    /// <summary>Attack power of the first left hand weapon.</summary>
    [FieldOffset(0x72C)]
    [Source("671700 stores it, 830460 reads it")]
    public int LeftWeapon1Attack;

    /// <summary>Attack power of the first right hand weapon.</summary>
    [FieldOffset(0x730)]
    [Source("671700")]
    public int RightWeapon1Attack;

    /// <summary>Attack power of the second left hand weapon.</summary>
    [FieldOffset(0x734)]
    [Source("671700")]
    public int LeftWeapon2Attack;

    /// <summary>Attack power of the second right hand weapon.</summary>
    [FieldOffset(0x738)]
    [Source("671700")]
    public int RightWeapon2Attack;

    /// <summary>Attack power of the third left hand weapon.</summary>
    [FieldOffset(0x73C)]
    [Source("671700")]
    public int LeftWeapon3Attack;

    /// <summary>Attack power of the third right hand weapon.</summary>
    [FieldOffset(0x740)]
    [Source("671700")]
    public int RightWeapon3Attack;

    /// <summary>Defense against magic damage.</summary>
    [FieldOffset(0x744)]
    [Source("6721B0")]
    public int MagicDefense;

    /// <summary>Most weight of all items together.</summary>
    [FieldOffset(0x748)]
    [Source("672390 stores the base from 6CF8B0 times the SpEffect rate (507380)")]
    public float MaxItemWeight;

    /// <summary>MaxItemWeight before effects.</summary>
    [FieldOffset(0x74C)]
    [Source("672390 stores 6CF8B0")]
    public float BaseMaxItemWeight;

    /// <summary>Most equipped weight the player can carry.</summary>
    [FieldOffset(0x750)]
    [Source("672390 stores 673060; 830460 copies it to the status page")]
    public float MaxEquipLoad;

    /// <summary>Defense against slash damage.</summary>
    [FieldOffset(0x754)]
    [Source("6721B0")]
    public int SlashDefense;

    /// <summary>Defense against strike damage.</summary>
    [FieldOffset(0x758)]
    [Source("6721B0")]
    public int StrikeDefense;

    /// <summary>Defense against pierce damage.</summary>
    [FieldOffset(0x75C)]
    [Source("6721B0")]
    public int PierceDefense;

    /// <summary>Defense against fire damage.</summary>
    [FieldOffset(0x760)]
    [Source("6721B0")]
    public int FireDefense;

    /// <summary>Defense against lightning damage.</summary>
    [FieldOffset(0x764)]
    [Source("6721B0")]
    public int LightningDefense;

    /// <summary>Defense against holy damage.</summary>
    [FieldOffset(0x768)]
    [Source("6721B0")]
    public int HolyDefense;

    /// <summary>Damage negations. Always 0.</summary>
    [FieldOffset(0x76C)]
    [Source("inferred: the status message B40C10 sends the eight numbers right after the eight defenses; nothing sets them but the constructor")]
    public fixed float DamageNegations[8];

    /// <summary>Remaining resistance to each status ailment, 0 while the ailment lasts.</summary>
    [FieldOffset(0x78C)]
    [Source("66FA30 stores the ailment gauge of the resist module, 0 while the ailment lasts; the HUD 7E0C20 draws it (20C1E0)")]
    public fixed int StatusGauges[7];

    /// <summary>Full resistance to each status ailment.</summary>
    [FieldOffset(0x7A8)]
    [Source("66FA30 and 6722E0 store the full gauge of the resist module (3D0320) through 20D7F0")]
    public fixed int MaxStatusGauges[7];

    /// <summary>Seconds each status ailment still lasts, -1 for none.</summary>
    [FieldOffset(0x7E0)]
    [Source("66FA30 stores the time left (507200) of the effect with each ailment's state through 20D800; the HUD 7E0C20 draws it")]
    public fixed float StatusTimesLeft[7];

    /// <summary>Seconds each status ailment lasts in all, -1 for none.</summary>
    [FieldOffset(0x7FC)]
    [Source("66FA30 stores the full time (507390) of the same effect through 20D7E0")]
    public fixed float StatusDurations[7];

    /// <summary>Status ailments that have triggered, one bit each in the order of StatusGauges.</summary>
    [FieldOffset(0x818)]
    [Source("66FA30 copies the resist module's answer for each ailment (42D9C0) through 20D810, which sets or clears one bit")]
    public uint TriggeredStatusBits;

    /// <summary>Bit 0: IsDead. The character is dead (66FA30 copies the death flag of the character (3D45A0); the HUD 7E0C20 hides the ailment gauges with it)</summary>
    [FieldOffset(0x81C)]
    public byte Flags_81C;
    public readonly bool IsDead => (Flags_81C >> 0 & 1) != 0;

    /// <summary>Super armor of the character.</summary>
    [FieldOffset(0x820)]
    [Source("66FA30 and 6722E0 store the super armor module's value")]
    public int SuperArmor;

    /// <summary>Poise.</summary>
    [FieldOffset(0x828)]
    [Source("66FA30 stores the toughness module's value (4978F0); the status message B40C10 sends it after the stats")]
    public float Poise;

    /// <summary>Item discovery.</summary>
    [FieldOffset(0x82C)]
    [Source("66FA30 stores 6C7E40")]
    public int ItemDiscovery;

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

    /// <summary>Special effects received from the other player, 64 entries.</summary>
    [FieldOffset(0x858)]
    [Source("20B6F0 allocates 200h bytes, 20D860 stores and 20C210 reads one of 64 entries of 8 bytes")]
    public nint SpEffectSyncEntries;

    /// <summary>Time from which the received effects count, in steps of 16 ms, as the sender gave it.</summary>
    [FieldOffset(0x860)]
    [Source("DE3010 stores it from the message, 672700 copies it to the character's member of this name")]
    public uint SpEffectSyncStartTime;

    /// <summary>Local time at which the effect data arrived, in steps of 16 ms.</summary>
    [FieldOffset(0x864)]
    [Source("DE3010 stores the clock (3CEFA0) when the message arrives, 672700 reads it")]
    public uint SpEffectSyncReceiveTime;

    /// <summary>CharaInitParam row used in place of the player's own, -1 for none.</summary>
    [FieldOffset(0x868)]
    [Source("200AF0 and 30C320 write it, 20D090 sets -1; 209BC0 and 60A100 read it")]
    public int CharaInitParamIdOverride;

    /// <summary>The other player has reported that the expedition's map is loaded.</summary>
    [FieldOffset(0x86C)]
    [Source("DDBBC0 sets it when the player's message arrives, matching step B590A0 waits for it, B5F190 clears it")]
    public bool HasLoadedMap;

    /// <summary>The data of this NPC player is synchronized.</summary>
    [FieldOffset(0x86E)]
    [Source("202670 copies a bit of CharaInitParam")]
    public bool IsSyncTarget;

    /// <summary>The data of this NPC player has arrived from the host.</summary>
    [FieldOffset(0x86F)]
    [Source("20A120 sets it after filling the data from a message, 669D70 then uses it for an NPC player with IsSyncTarget")]
    public bool HasSyncData;

    /// <summary>How the character's death is handled.</summary>
    [FieldOffset(0x871)]
    [Source("PlayerIns 66F2A0 stores it together with the character's own value; sent by DE3A10")]
    public byte DeathHandlingMode;

    /// <summary>Level of the expeditions a teammate has unlocked.</summary>
    [FieldOffset(0x874)]
    [Source("DF9830 stores a teammate's result of CSShareClearDataManager::CalcUnlockedModeLevel (B70D90)")]
    public int UnlockedModeLevel;

    /// <summary>The teammate is in an expedition or on the way into one.</summary>
    [FieldOffset(0x878)]
    [Source("inferred: DFC150 sends true outside the hub or while the matching steps run (B67000)")]
    public bool IsInMatching;

    /// <summary>How far a teammate has unlocked the changed maps.</summary>
    [FieldOffset(0x87C)]
    [Source("DF9830 stores a teammate's CSQuickMatchUtil::GetRareMapUnlockLevel (B474E0); B44EA0 compares it with 101")]
    public int RareMapUnlockLevel;

    /// <summary>Deep of Night rating of a teammate.</summary>
    [FieldOffset(0x884)]
    [Source("DF9830 stores the low 24 bits of the teammate's ChaosMatchRate (B4E5D0)")]
    public int MemberChaosMatchRate;

    /// <summary>The teammate owns the expansion.</summary>
    [FieldOffset(0x889)]
    [Source("DF9830 stores a teammate's result of the CSDlc check F4ADA0")]
    public bool HasDlc;

    /// <summary>How far a teammate has unlocked the changed maps of the expansion.</summary>
    [FieldOffset(0x88C)]
    [Source("DF9830 stores a teammate's CSQuickMatchUtil::GetDlcRareMapUnlockLevel (B47330)")]
    public int DlcRareMapUnlockLevel;

    /// <summary>The teammate's Remembrance mission needs its own map pattern.</summary>
    [FieldOffset(0x890)]
    [Source("DF9830 stores a teammate's 1FEBC0: MapPatternMapLotCondition.modifier1 of the running mission is 14")]
    public bool HasMissionMapPattern;

    /// <summary>True keeps Covenant from being changed.</summary>
    [FieldOffset(0x891)]
    [Source("20D8A0 does nothing when set")]
    public bool IsCovenantLocked;
}
