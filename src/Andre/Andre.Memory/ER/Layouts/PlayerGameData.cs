using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::PlayerGameData. Data of one player: stats, runes, name, equipment, inventory, face.</summary>
[GameClass("CS::PlayerGameData", Vtable = 0x29EAFA8, Size = 0xAF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAF0)]
public unsafe struct PlayerGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>ID of the player, -1 for none; 10000000 to 10000039 for the NPC player slots.</summary>
    [FieldOffset(0x8)]
    [Source("constructor argument, saved; NPC player slots set it to 10000000 plus the slot number; set to -1 when a net player slot is freed")]
    public int PlayerId;

    /// <summary>HP the character is loaded with.</summary>
    [FieldOffset(0x10)]
    [Source("written on spawn from the maximum; saved")]
    public int Hp;

    /// <summary>Maximum HP.</summary>
    [FieldOffset(0x14)]
    [Source("copied from the base value when a class is applied; Hp is filled from it")]
    public int MaxHp;

    /// <summary>Maximum HP from the stats alone.</summary>
    [FieldOffset(0x18)]
    [Source("result of the maximum HP calculation from the stats")]
    public int BaseMaxHp;

    /// <summary>FP the character is loaded with.</summary>
    [FieldOffset(0x1C)]
    [Source("written on spawn from the maximum; saved")]
    public int Fp;

    /// <summary>Maximum FP.</summary>
    [FieldOffset(0x20)]
    [Source("copied from the base value when a class is applied; Fp is filled from it")]
    public int MaxFp;

    /// <summary>Maximum FP from the stats alone.</summary>
    [FieldOffset(0x24)]
    [Source("result of the maximum FP calculation from the stats")]
    public int BaseMaxFp;

    /// <summary>Stamina the character is loaded with.</summary>
    [FieldOffset(0x2C)]
    [Source("written with Hp and Fp; saved")]
    public int Stamina;

    /// <summary>Maximum stamina.</summary>
    [FieldOffset(0x30)]
    [Source("copied from the base value when a class is applied")]
    public int MaxStamina;

    /// <summary>Maximum stamina from the stats alone.</summary>
    [FieldOffset(0x34)]
    [Source("result of the maximum stamina calculation from the stats")]
    public int BaseMaxStamina;

    [FieldOffset(0x3C)]
    [Source("base stat, read when the effective stats are computed")]
    public int Vigor;

    [FieldOffset(0x40)]
    [Source("base stat, read when the effective stats are computed")]
    public int Mind;

    [FieldOffset(0x44)]
    [Source("base stat, read when the effective stats are computed")]
    public int Endurance;

    [FieldOffset(0x48)]
    [Source("base stat, read when the effective stats are computed")]
    public int Strength;

    [FieldOffset(0x4C)]
    [Source("base stat, read when the effective stats are computed")]
    public int Dexterity;

    [FieldOffset(0x50)]
    [Source("base stat, read when the effective stats are computed")]
    public int Intelligence;

    [FieldOffset(0x54)]
    [Source("base stat, read when the effective stats are computed")]
    public int Faith;

    [FieldOffset(0x58)]
    [Source("base stat, read when the effective stats are computed")]
    public int Arcane;

    /// <summary>Starting value of Humanity; not used by the retail game.</summary>
    [FieldOffset(0x5C)]
    [Source("CharaInitParam.baseHeroPoint is written here with the other base stats")]
    public int BaseHumanity;

    [FieldOffset(0x60)]
    [Source("state machine player stat getter")]
    public int Humanity;

    [FieldOffset(0x64)]
    [Source("base stat, read when the effective stats are computed")]
    public int Vitality;

    [FieldOffset(0x68)]
    [Source("state machine player stat getter")]
    public int Level;

    [FieldOffset(0x6C)]
    [Source("state machine player stat getter")]
    public int Runes;

    [FieldOffset(0x70)]
    [Source("state machine player stat getter")]
    public int TotalRunes;

    /// <summary>Remaining gauge of the 7 status ailments kept over a load, -1 for full.</summary>
    [FieldOffset(0x78)]
    [Source("state trace of the player's status ailment slots; -1 when a class is applied; saved")]
    public fixed int StatusBuildup[7];

    /// <summary>Runes earned from bosses that are still to be paid out.</summary>
    [FieldOffset(0x94)]
    [Source("GameAreaParam trace: rune rewards are added here before they are paid out")]
    public int RuneMemory;

    /// <summary>Kind of player: host, white phantom, invader and so on.</summary>
    [FieldOffset(0x98)]
    [Source("read by every \"what kind of player is this\" check, -1 or 0 to 22; restored by the return routine")]
    public int CharacterType;

    /// <summary>Name of the character.</summary>
    [FieldOffset(0x9C)]
    [Source("wide string of 16 letters and an end mark, set from the character menu")]
    public fixed ushort CharacterName[17];

    [FieldOffset(0xBE)]
    [Source("state machine player stat getter")]
    public byte Gender;

    /// <summary>Starting class of the character.</summary>
    [FieldOffset(0xBF)]
    [Source("last two digits of the CharaInitParam ID of the class; checked against the save")]
    public byte StartingClass;

    /// <summary>Covenant of the player; not used by the retail game.</summary>
    [FieldOffset(0xC0)]
    [Source("CharaInitParam.vowType; passed to the RoleParam lookup as the vow")]
    public byte Covenant;

    /// <summary>Voice of the character.</summary>
    [FieldOffset(0xC2)]
    [Source("CharaInitParam.voiceType")]
    public byte VoiceType;

    /// <summary>Keepsake chosen at character creation.</summary>
    [FieldOffset(0xC3)]
    [Source("character creation 78AB00 sets it, 258850 then gives the starting items with it")]
    public byte KeepsakeId;

    /// <summary>Number of Memory Stones the player has had.</summary>
    [FieldOffset(0xC5)]
    [Source("raised to the number of goods 10030 in the inventory by the inventory load; never lowered there")]
    public byte MemoryStoneCount;

    /// <summary>Talisman slots gained from Talisman Pouches, on top of the base number.</summary>
    [FieldOffset(0xC6)]
    [Source("added to PlayerCommonParam.baseAccSlotNum, sum capped at 4; raised to the number of goods 10040 owned")]
    public byte ExtraTalismanSlots;

    /// <summary>Highest reinforcement level of any weapon the player has had, used for matching.</summary>
    [FieldOffset(0xC7)]
    [Source("249310 keeps the highest reinforcement level among the weapons owned; sent to the other players")]
    public byte MaxWeaponReinforceLevel;

    [FieldOffset(0xDF)]
    [Source("state info trace")]
    public byte FurlcallingFingerRemedyActive;

    /// <summary>The item for the host mode was spent and nobody has joined yet.</summary>
    [FieldOffset(0xE0)]
    [Source("inferred: C98CA0 sets it when the host mode starts, C98EE0 clears it once a guest is there, or gives the item back while it is still set")]
    public bool IsHostModeItemUsed;

    /// <summary>The host mode ended and this still has to be handled: its item is given back when nobody joined.</summary>
    [FieldOffset(0xE1)]
    [Source("C98C00 sets it when the host mode (+DF) is over, C98EE0 then gives the item back if IsHostModeItemUsed is still set and clears both")]
    public bool HasHostModeEnded;

    /// <summary>Weapon level used for matching with other players.</summary>
    [FieldOffset(0xE2)]
    [Source("691030 compares it with the machingWeaponLevelUpper limits of GameSystemCommonParam, at most 25")]
    public byte MatchingWeaponLevel;

    /// <summary>White cipher ring is on in the own world.</summary>
    [FieldOffset(0xE3)]
    [Source("A5EB50 sets it for a player in the own world; elsewhere CSNetManImp+B8 holds it")]
    public bool IsWhiteCipherRingActive;

    /// <summary>Blue cipher ring is on in the own world.</summary>
    [FieldOffset(0xE4)]
    [Source("A5E9E0 sets it for a player in the own world; elsewhere CSNetManImp+B8 holds it")]
    public bool IsBlueCipherRingActive;

    /// <summary>How the player joined the current world.</summary>
    [FieldOffset(0xE5)]
    [Source("written from the join role when the map starts; 14 selects the Yellow Monk flask rates")]
    public byte JoinType;

    /// <summary>Points that allow being invaded while alone.</summary>
    [FieldOffset(0xF4)]
    [Source("GameAreaParam soloBreakInPoint values are added, up to GameSystemCommonParam.soloBreakInMaxPoint")]
    public uint SoloInvasionPoints;

    /// <summary>Scadutree Blessing level.</summary>
    [FieldOffset(0xFC)]
    [Source("CharaInitParam.scadutreeBlessing")]
    public byte ScadutreeBlessing;

    /// <summary>Revered Spirit Ash Blessing level.</summary>
    [FieldOffset(0xFD)]
    [Source("CharaInitParam.reveredSpiritAshBlessing")]
    public byte SpiritAshBlessing;

    /// <summary>Number of curse-resisting items the player carries.</summary>
    [FieldOffset(0xFE)]
    [Source("written with the number of PlayerCommonParam.resistCurseItemId items owned; the player's effects are then refreshed")]
    public byte ResistCurseItemCount;

    [FieldOffset(0xFF)]
    [Source("state info trace")]
    public byte RuneArcActive;

    /// <summary>Crimson flask charges assigned to the player.</summary>
    [FieldOffset(0x101)]
    [Source("flask allocation menu and CharaInitParam.HpEstMax apply it")]
    public byte MaxHpFlasks;

    /// <summary>Cerulean flask charges assigned to the player.</summary>
    [FieldOffset(0x102)]
    [Source("flask allocation menu and CharaInitParam.MpEstMax apply it")]
    public byte MaxFpFlasks;

    [FieldOffset(0x109)]
    [Source("set when TotalRunes equals its limit")]
    public bool IsTotalRunesCapped;

    /// <summary>HP kept while the player is in another world.</summary>
    [FieldOffset(0x110)]
    [Source("taken with the world return state, put back on return")]
    public int StoredHp;

    /// <summary>FP kept while the player is in another world.</summary>
    [FieldOffset(0x114)]
    [Source("taken with the world return state, put back on return")]
    public int StoredFp;

    /// <summary>Multiplayer password, 8 letters and an end mark.</summary>
    [FieldOffset(0x118)]
    [Source("wide string set by the multiplayer settings; a change resets the player's signs")]
    public fixed ushort MultiplayPassword[9];

    /// <summary>Five group passwords of 8 letters and an end mark each.</summary>
    [FieldOffset(0x12A)]
    [Source("the setter takes an index 0 to 4 and copies 8 letters")]
    public fixed ushort GroupPasswords[45];

    /// <summary>Crimson flask charges kept while the player is in another world.</summary>
    [FieldOffset(0x184)]
    [Source("taken with StoredHp")]
    public byte StoredHpFlasks;

    /// <summary>Cerulean flask charges kept while the player is in another world.</summary>
    [FieldOffset(0x185)]
    [Source("taken with StoredHp")]
    public byte StoredFpFlasks;

    /// <summary>Effects kept across map loads and saves, one per save category: 13 entries of 16 bytes, each a SpEffect ID (-1 for none) and the share of its time that is left (1 for effects without an end).</summary>
    [FieldOffset(0x1B8)]
    [Source("respawn code 65BC30 stores the effects 4F7290 lists by SpEffectParam.saveCategory, with RemainingTime divided by effectEndurance; 65E2E0 applies them again; saved; -1 in all entries when a class is applied")]
    public fixed byte SavedSpEffects[208];

    [FieldOffset(0x288)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveVigor;

    [FieldOffset(0x28C)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveMind;

    [FieldOffset(0x290)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveEndurance;

    [FieldOffset(0x294)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveVitality;

    [FieldOffset(0x298)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveStrength;

    [FieldOffset(0x29C)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveDexterity;

    [FieldOffset(0x2A0)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveIntelligence;

    [FieldOffset(0x2A4)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveFaith;

    [FieldOffset(0x2A8)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveArcane;

    [FieldOffset(0x2B0)]
    public EquipGameData EquipGameData;

    [FieldOffset(0x760)]
    public FaceData FaceData;

    /// <summary>Items in the storage box at a grace.</summary>
    [FieldOffset(0x8D0)]
    [Source("the state trace of item counting reads the inventory first and this second")]
    public EquipInventoryData* StorageBox;

    [FieldOffset(0x8D8)]
    [Source("class name of the object created here")]
    public GestureGameData* GestureGameData;

    /// <summary>
    /// Saved state of the mount.<br/>
    /// Points to a CS::CSRideGameData<br/>
    /// </summary>
    [FieldOffset(0x8E0)]
    [Source("class name of the object created here")]
    public nint RideGameData;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; passed as rcx to CBE210; passed as rcx to CBDB00.</summary>
    [FieldOffset(0x8E8)]
    public ulong Unk_8E8;

    /// <summary>True for the player's own data, false for net and NPC players.</summary>
    [FieldOffset(0x8F0)]
    [Source("the constructor is given 1 only for the player's own data")]
    public bool IsLocalPlayer;

    /// <summary>Voice chat option of another player.</summary>
    [FieldOffset(0x8F1)]
    [Source("3D6940 stores it from the other player's network data; for the local player 25FF90 asks the game options instead")]
    public bool IsVoiceChatEnabled;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; passed as rcx to CBE230; passed as rcx to CBDB00.</summary>
    [FieldOffset(0x8F8)]
    public ulong Unk_8F8;

    /// <summary>Online user ID as text, 16 letters and an end mark.</summary>
    [FieldOffset(0x900)]
    [Source("the constructor copies the platform's user ID text for the local player, CA5B30 the one a guest sends")]
    public fixed ushort OnlineUserId[17];

    /// <summary>Share of the crimson flask charges that may be used in this world.</summary>
    [FieldOffset(0x924)]
    [Source("PlayerCommonParam Yellow Monk flask allocation rate; charges are MaxHpFlasks x rate + offset")]
    public float HpFlaskRate;

    /// <summary>Charges added after HpFlaskRate.</summary>
    [FieldOffset(0x928)]
    [Source("PlayerCommonParam Yellow Monk flask allocation offset")]
    public int HpFlaskOffset;

    /// <summary>Share of the cerulean flask charges that may be used in this world.</summary>
    [FieldOffset(0x92C)]
    [Source("PlayerCommonParam Yellow Monk flask allocation rate for FP")]
    public float FpFlaskRate;

    /// <summary>Charges added after FpFlaskRate.</summary>
    [FieldOffset(0x930)]
    [Source("PlayerCommonParam Yellow Monk flask allocation offset for FP")]
    public int FpFlaskOffset;

    /// <summary>Code from the network part of the platform, always 1 in the Steam version. What it stands for is not shown.</summary>
    [FieldOffset(0x934)]
    [Source("254650 copies CSNetManImp+8, the answer of the platform network code CC53A0, which always returns 1; sent with the looks (25F810); CB2800 takes the largest of the session, 0 if anyone has 0")]
    public int PlatformNetworkNumber;

    /// <summary>List of area numbers the player has unlocked for invasions, 4 bytes each.</summary>
    [FieldOffset(0x938)]
    [Source("saved; A05CC0 copies the list to search for invasion targets; sent with the player's status")]
    public nint InvasionAreasBegin;

    [FieldOffset(0x940)]
    [Source("end of the same vector")]
    public nint InvasionAreasEnd;

    [FieldOffset(0x948)]
    [Source("vector end of storage, 256 entries are reserved")]
    public nint InvasionAreasCapacityEnd;

    /// <summary>FieldIns handle of the player's mount, -1 for none.</summary>
    [FieldOffset(0x950)]
    [Source("659ED0 stores it, steed whistle 65ACB0 calls the mount through it")]
    public ulong MountHandle;

    /// <summary>FieldIns handle of the mount kept for after the session, -1 for none.</summary>
    [FieldOffset(0x958)]
    [Source("session clean-up CB6B00 moves it back to MountHandle and sets -1")]
    public ulong StoredMountHandle;

    /// <summary>Defense against physical damage.</summary>
    [FieldOffset(0x964)]
    [Source("65DD90 with type 3")]
    public int PhysicalDefense;

    /// <summary>Attack power of the first left hand weapon.</summary>
    [FieldOffset(0x968)]
    [Source("65D420 stores the attack powers in the order left and right per slot; sent with the status message")]
    public int LeftWeapon1Attack;

    /// <summary>Attack power of the first right hand weapon.</summary>
    [FieldOffset(0x96C)]
    [Source("65D420")]
    public int RightWeapon1Attack;

    /// <summary>Attack power of the second left hand weapon.</summary>
    [FieldOffset(0x970)]
    [Source("65D420")]
    public int LeftWeapon2Attack;

    /// <summary>Attack power of the second right hand weapon.</summary>
    [FieldOffset(0x974)]
    [Source("65D420")]
    public int RightWeapon2Attack;

    /// <summary>Attack power of the third left hand weapon.</summary>
    [FieldOffset(0x978)]
    [Source("65D420")]
    public int LeftWeapon3Attack;

    /// <summary>Attack power of the third right hand weapon.</summary>
    [FieldOffset(0x97C)]
    [Source("65D420")]
    public int RightWeapon3Attack;

    /// <summary>Defense against magic damage.</summary>
    [FieldOffset(0x980)]
    [Source("65DD90")]
    public int MagicDefense;

    /// <summary>Most weight of all items together.</summary>
    [FieldOffset(0x984)]
    [Source("65DF70 stores the base from 68E340 times the SpEffect rate (4F8F80)")]
    public float MaxItemWeight;

    /// <summary>MaxItemWeight before effects.</summary>
    [FieldOffset(0x988)]
    [Source("65DF70 stores 68E340, always 10000")]
    public float BaseMaxItemWeight;

    /// <summary>Most equipped weight the player can carry.</summary>
    [FieldOffset(0x98C)]
    [Source("65DF70 stores 65ED20; 688030 compares the equipped weight with it")]
    public float MaxEquipLoad;

    /// <summary>Defense against slash damage.</summary>
    [FieldOffset(0x994)]
    [Source("65DD90 with type 0")]
    public int SlashDefense;

    /// <summary>Defense against strike damage.</summary>
    [FieldOffset(0x998)]
    [Source("65DD90 with type 1")]
    public int StrikeDefense;

    /// <summary>Defense against pierce damage.</summary>
    [FieldOffset(0x99C)]
    [Source("65DD90 with type 2")]
    public int PierceDefense;

    /// <summary>Defense against fire damage.</summary>
    [FieldOffset(0x9A0)]
    [Source("65DD90")]
    public int FireDefense;

    /// <summary>Defense against lightning damage.</summary>
    [FieldOffset(0x9A4)]
    [Source("65DD90")]
    public int LightningDefense;

    /// <summary>Defense against holy damage.</summary>
    [FieldOffset(0x9A8)]
    [Source("65DD90")]
    public int HolyDefense;

    /// <summary>Damage negations. Always 0.</summary>
    [FieldOffset(0x9AC)]
    [Source("inferred: the status message A3A860 sends the eight numbers right after the eight defenses; nothing sets them but the constructor")]
    public fixed float DamageNegations[8];

    /// <summary>Remaining resistance to each status ailment, 0 while the ailment lasts.</summary>
    [FieldOffset(0x9CC)]
    [Source("65A2C0 stores the ailment gauge of the resist module, 0 while the ailment lasts; the HUD 77BA90 draws it")]
    public fixed int StatusGauges[7];

    /// <summary>Full resistance to each status ailment.</summary>
    [FieldOffset(0x9E8)]
    [Source("65A2C0 stores the full gauge of the resist module; 77BA90 draws it, 7CC7E0 shows it as resistance")]
    public fixed int MaxStatusGauges[7];

    /// <summary>Seconds each status ailment still lasts, -1 for none.</summary>
    [FieldOffset(0xA20)]
    [Source("65A2C0 stores the time left (4F8DC0) of the effect with each ailment's state")]
    public fixed float StatusTimesLeft[7];

    /// <summary>Seconds each status ailment lasts in all, -1 for none.</summary>
    [FieldOffset(0xA3C)]
    [Source("65A2C0 stores the full time (4F8FD0) of the same effect")]
    public fixed float StatusDurations[7];

    /// <summary>Status ailments that have triggered, one bit each in the order of StatusGauges.</summary>
    [FieldOffset(0xA58)]
    [Source("65A2C0 copies the resist module's bits for ailments that triggered")]
    public uint TriggeredStatusBits;

    /// <summary>Bit 0: IsDead. The character is dead (65A2C0 copies the death flag of the character (3F4740); the HUD hides the ailment gauges with it)</summary>
    [FieldOffset(0xA5C)]
    public byte Flags_A5C;
    public readonly bool IsDead => (Flags_A5C >> 0 & 1) != 0;

    /// <summary>Super armor of the character.</summary>
    [FieldOffset(0xA60)]
    [Source("65A2C0 stores the super armor module's value (47E2E0)")]
    public int SuperArmor;

    /// <summary>Uses a spell takes, in thirds: 3 for the normal cost.</summary>
    [FieldOffset(0xA64)]
    [Source("687600 gives 2 with state 194, 6 with state 203 and 3 otherwise")]
    public int SpellUseCostThirds;

    /// <summary>Players a Berserker has defeated in this invasion.</summary>
    [FieldOffset(0xA68)]
    [Source("593600 adds one when the player defeats someone as a Berserker invader; 5960C0 makes it equal to the target at the end")]
    public byte BerserkerKillCount;

    /// <summary>Players a Berserker has to defeat in this invasion.</summary>
    [FieldOffset(0xA69)]
    [Source("261360 sets it from the number of players in the world, 1 to 3; 5A3750 shows what is left")]
    public byte BerserkerKillTarget;

    /// <summary>The player has won the invasion as a Berserker.</summary>
    [FieldOffset(0xA6A)]
    [Source("5960C0 sets it on success for the character types 6, 18 and 20; 593A00 picks another message then")]
    public bool HasBerserkerWon;

    /// <summary>Points of the player in the running colosseum match.</summary>
    [FieldOffset(0xA6B)]
    [Source("25FBD0 adds one for a defeated opponent, 595810 clears it at the start; EMEVD condition EcTestBattleRoyalCompareScore compares it")]
    public byte ColosseumScore;

    /// <summary>Poise.</summary>
    [FieldOffset(0xA70)]
    [Source("65A2C0 stores the toughness module's value (486FD0); sent next to the equip load")]
    public float Poise;

    /// <summary>Item discovery.</summary>
    [FieldOffset(0xA74)]
    [Source("65A2C0 stores 6877E0")]
    public int ItemDiscovery;

    /// <summary>Memory slots for spells.</summary>
    [FieldOffset(0xA78)]
    [Source("65A2C0 stores 250580")]
    public int MagicSlots;

    /// <summary>First of three effect lists the status menu calculates with.</summary>
    [FieldOffset(0xA80)]
    [Source("class name of the object created here; refreshed from the player's effects")]
    public MenuRefSpecialEffect* MenuSpecialEffect1;

    /// <summary>Second of three effect lists the status menu calculates with.</summary>
    [FieldOffset(0xA88)]
    [Source("class name of the object created here; refreshed with the first")]
    public MenuRefSpecialEffect* MenuSpecialEffect2;

    /// <summary>Third of three effect lists the status menu calculates with.</summary>
    [FieldOffset(0xA90)]
    [Source("class name of the object created here")]
    public MenuRefSpecialEffect* MenuSpecialEffect3;

    /// <summary>The invasion was started with a Festering Bloody Finger.</summary>
    [FieldOffset(0xA98)]
    [Source("654590 sets it when goods 111 is used and clears it for goods 102")]
    public bool IsFesteringFingerUsed;

    /// <summary>Local time at which the effect data arrived, in steps of 16 ms.</summary>
    [FieldOffset(0xA9C)]
    [Source("CA5B30 stores the clock (3EF070) when the data of the player arrives; 65E2E0 hands it to the character next to SpEffectSyncStartTime; NR +864")]
    public uint SpEffectSyncReceiveTime;

    /// <summary>Team type the player fights under in a colosseum match.</summary>
    [FieldOffset(0xAA0)]
    [Source("A481A0 and A48CA0 give each player 2 or 72 before a match, A4E630 compares it")]
    public byte ColosseumTeamType;

    /// <summary>Share of the start area, 0 to 1, where the player starts in a colosseum match.</summary>
    [FieldOffset(0xAA4)]
    [Source("A40920 makes evenly spread shares, CA2840 gives one to each player of a team and C9E020 receives it")]
    public float ColosseumSpawnRate;

    /// <summary>Ranking points for colosseum duels.</summary>
    [FieldOffset(0xAA8)]
    [Source("login reply A3CE00 and ranking result A4F3D0 set it, the latter for match type 0 (A3E0A0)")]
    public ushort ColosseumDuelPoints;

    /// <summary>Ranking points for the other colosseum matches.</summary>
    [FieldOffset(0xAAA)]
    [Source("same, for match types 1 to 9")]
    public ushort ColosseumPoints;

    /// <summary>Ranking points for colosseum matches with the second setting, which allows spirit ashes.</summary>
    [FieldOffset(0xAAC)]
    [Source("same, for match types 10 to 19 (A3E070)")]
    public ushort ColosseumSpiritAshPoints;

    /// <summary>Rank in colosseum duels.</summary>
    [FieldOffset(0xAAE)]
    [Source("set with ColosseumDuelPoints; 73E220 shows it")]
    public byte ColosseumDuelRank;

    /// <summary>Rank in the other colosseum matches.</summary>
    [FieldOffset(0xAAF)]
    [Source("set with ColosseumPoints")]
    public byte ColosseumRank;

    /// <summary>Rank in colosseum matches with spirit ashes.</summary>
    [FieldOffset(0xAB0)]
    [Source("set with ColosseumSpiritAshPoints")]
    public byte ColosseumSpiritAshRank;

    /// <summary>The player leads the running colosseum match.</summary>
    [FieldOffset(0xAB1)]
    [Source("host step A46740 sets it for the player whose score beats all others and tells everyone (CA1570)")]
    public bool IsColosseumLeader;

    /// <summary>The map was loaded for a colosseum match.</summary>
    [FieldOffset(0xAB2)]
    [Source("inferred: A447D0 sets it when the map load ends while a colosseum match waits for it")]
    public bool IsEnteringColosseum;

    /// <summary>The player is in a colosseum match.</summary>
    [FieldOffset(0xAB3)]
    [Source("host step A46B70 sets it, A45570 clears it; sent to the others")]
    public bool IsInColosseumMatch;

    /// <summary>The player has reported ready for the colosseum match.</summary>
    [FieldOffset(0xAB4)]
    [Source("C9D7C0 sets it when the player's message arrives, A47E10 waits for it, A4B680 clears it")]
    public bool IsColosseumReady;

    /// <summary>Team the player asked for in a colosseum match, 0 while not known.</summary>
    [FieldOffset(0xAB5)]
    [Source("match menu A4E8E0 stores the choice, guests send it (CA18B0), A481A0 makes the teams from it")]
    public byte WantedColosseumTeam;

    /// <summary>The player was taken out of the session because they are on the block list.</summary>
    [FieldOffset(0xAB6)]
    [Source("CB5FE0, step 3 of joining: the host removes a player that CSBlockPlayerListImp (C92450) lists and sets it, a player who passes gets 0; OnLeavePlayer 58E880 then switches event flag 2100 on only when 2101 is on")]
    public bool WasRemovedAsBlocked;

    /// <summary>IsLevelSyncJoin of GameMan as the other player sent it.</summary>
    [FieldOffset(0xAB7)]
    [Source("inferred: CA6890 sends the flag of GameMan with this name (67B270), CA5B30 stores it")]
    public bool IsLevelSyncJoin;

    [FieldOffset(0xAB8)]
    [Source("CharaInitParam.isSyncTarget")]
    public bool IsSyncTarget;

    /// <summary>The player owns the expansion.</summary>
    [FieldOffset(0xABA)]
    [Source("CA6890 sends 5EF0E0, 5EEF50 spreads event flag 7680 with it")]
    public bool HasDlc;

    /// <summary>The player has the pre-order gift of the expansion.</summary>
    [FieldOffset(0xABB)]
    [Source("CA6890 sends 5EF390, 5EF140 uses event flag 7681 with it")]
    public bool HasDlcPreOrderGift;

    /// <summary>Scadutree Blessing level used in the host's world.</summary>
    [FieldOffset(0xABC)]
    [Source("returned in place of ScadutreeBlessing while the flag after it is set; cleared when the player's own clear count is restored")]
    public byte HostScadutreeBlessing;

    /// <summary>True while the host's Scadutree Blessing level is used.</summary>
    [FieldOffset(0xABD)]
    [Source("chooses HostScadutreeBlessing over ScadutreeBlessing")]
    public bool IsUsingHostBlessing;

    /// <summary>HP kept while the player is in the second kind of world trip.</summary>
    [FieldOffset(0xAC0)]
    [Source("AFEED0 stores the HP here instead of in StoredHp when the second return state is used, AFD940 gives it back")]
    public int ColosseumStoredHp;

    /// <summary>FP kept during the second kind of world trip.</summary>
    [FieldOffset(0xAC4)]
    [Source("same as ColosseumStoredHp")]
    public int ColosseumStoredFp;

    /// <summary>Crimson flask charges kept during the second kind of world trip.</summary>
    [FieldOffset(0xAC8)]
    [Source("AFEED0 stores the flasks with suppleType 1")]
    public byte ColosseumStoredHpFlasks;

    /// <summary>Cerulean flask charges kept during the second kind of world trip.</summary>
    [FieldOffset(0xAC9)]
    [Source("AFEED0 stores the flasks with suppleType 2")]
    public byte ColosseumStoredFpFlasks;

    [FieldOffset(0xAD0)]
    [Source("class name of the object created here")]
    public CSExtparamResolver_forPlayerGameData* ExtparamResolver;

    /// <summary>Test switch for the duel points.</summary>
    [FieldOffset(0xAD8)]
    [Source("CA6890 sends ColosseumDuelPointsOverride while it is set; nothing sets it but the constructor")]
    public bool UseDuelPointsOverride;

    /// <summary>Test switch for the points of the other matches.</summary>
    [FieldOffset(0xAD9)]
    [Source("CA6890, same for ColosseumPoints")]
    public bool UsePointsOverride;

    /// <summary>Test switch for the points with spirit ashes.</summary>
    [FieldOffset(0xADA)]
    [Source("CA6890, same for ColosseumSpiritAshPoints")]
    public bool UseSpiritAshPointsOverride;

    /// <summary>Test switch for the duel rank.</summary>
    [FieldOffset(0xADB)]
    [Source("CA6890, same for ColosseumDuelRank")]
    public bool UseDuelRankOverride;

    /// <summary>Test switch for the rank of the other matches.</summary>
    [FieldOffset(0xADC)]
    [Source("25F9E0, same for ColosseumRank")]
    public bool UseRankOverride;

    /// <summary>Test switch for the rank with spirit ashes.</summary>
    [FieldOffset(0xADD)]
    [Source("CA6890, same for ColosseumSpiritAshRank")]
    public bool UseSpiritAshRankOverride;

    /// <summary>Duel points used while the test switch is on.</summary>
    [FieldOffset(0xADE)]
    [Source("CA6890")]
    public ushort DuelPointsOverride;

    /// <summary>Points of the other matches used while the test switch is on.</summary>
    [FieldOffset(0xAE0)]
    [Source("CA6890")]
    public ushort PointsOverride;

    /// <summary>Points with spirit ashes used while the test switch is on.</summary>
    [FieldOffset(0xAE2)]
    [Source("CA6890")]
    public ushort SpiritAshPointsOverride;

    /// <summary>Duel rank used while the test switch is on.</summary>
    [FieldOffset(0xAE4)]
    [Source("CA6890")]
    public byte DuelRankOverride;

    /// <summary>Rank of the other matches used while the test switch is on.</summary>
    [FieldOffset(0xAE5)]
    [Source("25F9E0")]
    public byte RankOverride;

    /// <summary>Rank with spirit ashes used while the test switch is on.</summary>
    [FieldOffset(0xAE6)]
    [Source("CA6890")]
    public byte SpiritAshRankOverride;

    /// <summary>True keeps Covenant from being changed.</summary>
    [FieldOffset(0xAE7)]
    [Source("the covenant setter does nothing when set")]
    public bool IsCovenantLocked;
}
