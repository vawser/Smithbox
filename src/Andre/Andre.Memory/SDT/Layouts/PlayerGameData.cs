using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PlayerGameData. Data of one player: stats, sen, skill experience, resurrection, name, equipment, inventory and face.</summary>
[GameClass("NS_SPRJ::PlayerGameData", Vtable = 0x29CC9A0, Size = 0xA10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA10)]
public unsafe struct PlayerGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of this record, -1 for none; 10000000 to 10000039 for the NPC player slots.</summary>
    [FieldOffset(0x10)]
    [Source("\"PlayerNo\" in the debug menu 7C15E0; constructor argument 7BFE80; compared in the lookup 7B2C80; NPC player slots set it to 10000000 plus the slot number")]
    public int PlayerNumber;

    /// <summary>Online ID of the player.</summary>
    [FieldOffset(0x14)]
    [Source("\"PlayerId\" in the debug menu 7C15E0; written by the session code 8D8680")]
    public int PlayerId;

    /// <summary>HP the character is loaded with.</summary>
    [FieldOffset(0x18)]
    [Source("A2E690 copies the character's HP, no more than MaxHp; saved")]
    public int Hp;

    /// <summary>Maximum HP with special effects.</summary>
    [FieldOffset(0x1C)]
    [Source("A2E690 copies the character's maximum HP")]
    public int MaxHp;

    /// <summary>Maximum HP from Vitality alone.</summary>
    [FieldOffset(0x20)]
    [Source("D59CE0 stores the result of 843D40 (CalcCorrectGraph 500 of EffectiveVitality)")]
    public int BaseMaxHp;

    /// <summary>FP the character is loaded with.</summary>
    [FieldOffset(0x24)]
    [Source("A2E690 copies the character's FP, no more than MaxFp; saved")]
    public int Fp;

    /// <summary>Maximum FP.</summary>
    [FieldOffset(0x28)]
    [Source("A2E690 copies the character's maximum FP")]
    public int MaxFp;

    /// <summary>Maximum FP from the old Attunement stat.</summary>
    [FieldOffset(0x2C)]
    [Source("D59CE0 stores the result of 843DC0 (CalcCorrectGraph 101 of EffectiveAttunement)")]
    public int BaseMaxFp;

    /// <summary>Posture the character is loaded with.</summary>
    [FieldOffset(0x34)]
    [Source("A2E690 copies the character's stamina, which is posture in this game; saved")]
    public int Stamina;

    /// <summary>Maximum posture with special effects.</summary>
    [FieldOffset(0x38)]
    [Source("A2E690 copies the character's maximum stamina")]
    public int MaxStamina;

    /// <summary>Maximum posture from Vitality alone.</summary>
    [FieldOffset(0x3C)]
    [Source("D59CE0 stores the result of 843E20 (CalcCorrectGraph 501, Posture, of EffectiveVitality)")]
    public int BaseMaxStamina;

    /// <summary>Vitality from prayer necklaces, counted from 1: the menu shows 9 more.</summary>
    [FieldOffset(0x44)]
    [Source("CharaInitParam.baseBody (10B8530); 843D40 and 843E20 turn the effective value into maximum HP and posture; the status menu E234A0 shows it plus 9")]
    public int Vitality;

    /// <summary>Attack Power of the player, raised with memories. A Reflection of Strength uses a fixed value of its own.</summary>
    [FieldOffset(0x48)]
    [Source("CharaInitParam.baseTaikan (10B8530); A3E500 gives SpEffect 160000 plus this value, the \"Attack Power n\" effects; in a Reflection of Strength it takes TentativePlayerParam.rematchAttackPower instead")]
    public int AttackPower;

    /// <summary>Left over from Dark Souls III; does not set the maximum HP in this game.</summary>
    [FieldOffset(0x4C)]
    [Source("CharaInitParam.baseVit (10B8530), named Life Force in the debug menu 7C15E0; 843D40 works from Vitality instead")]
    public int Vigor;

    /// <summary>Old stat; the maximum FP still comes from it.</summary>
    [FieldOffset(0x50)]
    [Source("CharaInitParam.baseWil (10B8530), named Willpower in the debug menu 7C15E0")]
    public int Attunement;

    /// <summary>Left over from Dark Souls III; the maximum posture comes from Vitality.</summary>
    [FieldOffset(0x54)]
    [Source("CharaInitParam.baseEnd (10B8530), named Endure in the debug menu 7C15E0")]
    public int Endurance;

    /// <summary>Left over from Dark Souls. Set by the class; the game has no level-up that raises it.</summary>
    [FieldOffset(0x58)]
    [Source("CharaInitParam.baseStr (10B8530); only the talk script command 11C15A0 and the old level-up menu D5A9A0 change it")]
    public int Strength;

    /// <summary>Left over from Dark Souls. Set by the class; the game has no level-up that raises it.</summary>
    [FieldOffset(0x5C)]
    [Source("CharaInitParam.baseDex (10B8530); only the talk script command 11C15A0 and the old level-up menu D5A9A0 change it")]
    public int Dexterity;

    /// <summary>Left over from Dark Souls. Set by the class; the game has no level-up that raises it.</summary>
    [FieldOffset(0x60)]
    [Source("CharaInitParam.baseMag (10B8530); only the talk script command 11C15A0 and the old level-up menu D5A9A0 change it")]
    public int Intelligence;

    /// <summary>Left over from Dark Souls. Set by the class; the game has no level-up that raises it.</summary>
    [FieldOffset(0x64)]
    [Source("CharaInitParam.baseFai (10B8530); only the talk script command 11C15A0 and the old level-up menu D5A9A0 change it")]
    public int Faith;

    /// <summary>Left over from Dark Souls. Set by the class; the game has no level-up that raises it. Item drops still depend on EffectiveLuck.</summary>
    [FieldOffset(0x68)]
    [Source("CharaInitParam.baseLuc (10B8530); only the talk script command 11C15A0 and the old level-up menu D5A9A0 change it")]
    public int Luck;

    /// <summary>Starting value of Humanity.</summary>
    [FieldOffset(0x6C)]
    [Source("CharaInitParam.baseHeroPoint is written here by 10B8530")]
    public int BaseHumanity;

    /// <summary>Old humanity count of the player.</summary>
    [FieldOffset(0x70)]
    [Source("HeroPoint in the debug menu 7C15E0; talk script getter 11C0F30 and setter 11C15A0; the HUD E34F40 still hands it on")]
    public int Humanity;

    /// <summary>Left over from Dark Souls III, where it is Vitality.</summary>
    [FieldOffset(0x74)]
    [Source("CharaInitParam.baseDurability (10B8530), written as body strength in the debug menu 7C15E0")]
    public int Durability;

    /// <summary>Soul level of the class. The skill levels of this game are counted in SkillLevel.</summary>
    [FieldOffset(0x78)]
    [Source("CharaInitParam.soulLv; set by 8DC7F0; talk script getter 11C0F30")]
    public int Level;

    /// <summary>Sen the player carries.</summary>
    [FieldOffset(0x7C)]
    [Source("66DA00 returns it, 66DA30 sets it between 0 and the limit; the HUD E34F40 shows it")]
    public int Sen;

    /// <summary>All sen ever gained.</summary>
    [FieldOffset(0x80)]
    [Source("7C1190 adds every gain, up to 4294967295; saved")]
    public long TotalSen;

    /// <summary>Stat points spent on level-ups in all.</summary>
    [FieldOffset(0x88)]
    [Source("\"TotalAddParam\" in the debug menu 7C15E0; saved")]
    public int TotalStatPoints;

    /// <summary>Kind of player: 0 for the player in their own world, other numbers for the old online roles.</summary>
    [FieldOffset(0x8C)]
    [Source("7C2A50 returns it, 7C4220 sets it; -1 for unknown; debug menu 7C15E0")]
    public int CharacterType;

    /// <summary>Name of the character.</summary>
    [FieldOffset(0x90)]
    [Source("wide string of 16 letters and an end mark, debug menu 7C15E0")]
    public fixed ushort CharacterName[17];

    /// <summary>Gender of the player: 1 for male, 0 for female.</summary>
    [FieldOffset(0xB2)]
    [Source("written as \"is male\" in the debug menu 7C15E0; talk script getter 11C0F30; A361C0 hands it to the part loader E7B000")]
    public byte Gender;

    /// <summary>Voice of the character.</summary>
    [FieldOffset(0xB3)]
    [Source("CharaInitParam.voiceType; debug menu 7C15E0")]
    public byte VoiceType;

    /// <summary>Shop level of the old covenant system.</summary>
    [FieldOffset(0xB4)]
    [Source("\"ShopLv\" in the debug menu 7C15E0, whose entry 7BF3E0 is one for 16-bit numbers; saved")]
    public ushort ShopLevel;

    /// <summary>Starting class of the character.</summary>
    [FieldOffset(0xB6)]
    [Source("\"ArcheType\" in the debug menu 7C15E0; E5DDF0 loads its CharaInitParam row")]
    public byte StartingClass;

    /// <summary>Base face chosen when the character was made.</summary>
    [FieldOffset(0xB7)]
    [Source("character creation choice in the debug menu 7C15E0; shown on the load screen, 7C95D0")]
    public byte Appearance;

    /// <summary>Gift chosen when the character was made.</summary>
    [FieldOffset(0xB8)]
    [Source("\"Gift\" in the debug menu 7C15E0; set by the character menu D5A0A0")]
    public byte StartingGift;

    /// <summary>Points in covenant 9, at most 100.</summary>
    [FieldOffset(0xB9)]
    [Source("debug menu 7C15E0; 7C2F20 and 7C4400 with number 9")]
    public byte Covenant9Points;

    /// <summary>A multiplayer penalty is in force; left over from Dark Souls III.</summary>
    [FieldOffset(0xBA)]
    [Source("\"IsNetPenalized\" in the debug menu 7C15E0; 781410 sets it when NetPenaltyPoints reaches GameSystemParam.NetPenaltyPointThreshold, 781310 tests it and 7812A0 clears it")]
    public bool IsNetPenalized;

    /// <summary>Highest reinforcement level of any weapon owned.</summary>
    [FieldOffset(0xBB)]
    [Source("79FB80 raises it to the reinforcement level of an added weapon; sent by 8DA6D0")]
    public byte MaxWeaponLevel;

    /// <summary>Times the player has joined another world.</summary>
    [FieldOffset(0xBC)]
    [Source("debug menu 7C15E0; saved")]
    public int MultiplayCount;

    /// <summary>Successful co-op sessions.</summary>
    [FieldOffset(0xC0)]
    [Source("debug menu 7C15E0; talk script getter 11C0F30")]
    public int CoopSuccessCount;

    /// <summary>Successful invasions.</summary>
    [FieldOffset(0xC4)]
    [Source("debug menu 7C15E0; talk script getter 11C0F30")]
    public int InvasionSuccessCount;

    /// <summary>Points with rank S, left over from Dark Souls.</summary>
    [FieldOffset(0xC8)]
    [Source("\"Player Rank S\" in the debug menu 7C51A0; sent to other players by 8DA6D0")]
    public int RankSPoints;

    /// <summary>Points with rank A, left over from Dark Souls.</summary>
    [FieldOffset(0xCC)]
    [Source("\"Player Rank A\" in the debug menu 7C51A0; sent to other players by 8DA6D0")]
    public int RankAPoints;

    /// <summary>Points for an old ranking, left over from Dark Souls III.</summary>
    [FieldOffset(0xD0)]
    [Source("\"Rosaria ranking points\" in the debug menu 7C15E0; sent to other players by 8DA6D0; the game start step A89110 clears it")]
    public int RosariaRankingPoints;

    /// <summary>Points with rank C, left over from Dark Souls.</summary>
    [FieldOffset(0xD4)]
    [Source("\"Player Rank C\" in the debug menu 7C51A0; sent to other players by 8DA6D0; saved")]
    public byte RankCPoints;

    /// <summary>Points in covenants 1 to 7, at most 100 each.</summary>
    [FieldOffset(0xD5)]
    [Source("debug menu 7C15E0; 7C2F20 and 7C4400 with numbers 1 to 7")]
    public fixed byte CovenantPoints[7];

    /// <summary>Enemies the player has defeated.</summary>
    [FieldOffset(0xDC)]
    [Source("debug menu 7C15E0; copied to the save header 7B3880")]
    public int TotalKillCount;

    /// <summary>Points for the old bounty ranking.</summary>
    [FieldOffset(0xE0)]
    [Source("bounty ranking points in the debug menu 7C15E0; sent by 8DA6D0")]
    public int BountyPoints;

    /// <summary>Sen from beaten bosses that is still to be paid out.</summary>
    [FieldOffset(0xE4)]
    [Source("Lua GetClearBonus 689890 and 6742B0 pay it as sen and set it to 0")]
    public float ClearBonusSen;

    /// <summary>Souls held by the egg on the head; left over from Dark Souls.</summary>
    [FieldOffset(0xE8)]
    [Source("\"EggSoul\" in the debug menu 7C15E0")]
    public int EggSoul;

    /// <summary>What is left of the poison resistance.</summary>
    [FieldOffset(0xEC)]
    [Source("A2E690 stores the poison value of the resist module (9F0B80 with 0); -1 for full; saved")]
    public int PoisonResist;

    /// <summary>What is left of the burn resistance.</summary>
    [FieldOffset(0xF0)]
    [Source("A2E690 stores the value for blood (9F0B80 with 2), which is burn in this game; saved")]
    public int BurnResist;

    /// <summary>What is left of the terror resistance.</summary>
    [FieldOffset(0xF4)]
    [Source("A2E690 stores the value for illness (9F0B80 with 1), which is terror in this game; saved")]
    public int TerrorResist;

    /// <summary>What is left of the enfeeblement resistance.</summary>
    [FieldOffset(0xF8)]
    [Source("A2E690 stores the value for curse (9F0B80 with 3), which is enfeeblement in this game; saved")]
    public int EnfeebleResist;

    /// <summary>What is left of the shock resistance.</summary>
    [FieldOffset(0xFC)]
    [Source("A2E690 stores the value for frost (9F0B80 with 4), which is shock in this game")]
    public int ShockResist;

    /// <summary>Marked by event scripts as having the clear item.</summary>
    [FieldOffset(0x100)]
    [Source("Lua SetClearItem 68D680 and IsClearItem 68A9B0")]
    public bool IsClearItemOn;

    /// <summary>The old soul steal is due.</summary>
    [FieldOffset(0x101)]
    [Source("\"ResvSoulSteal\" in the debug menu 7C15E0; 7C4A20 sets it when a session is joined (678440); Lua CheckPenalty 675990 takes sen and one Humanity for it, 7C1470 clears it")]
    public bool IsSenLossReserved;

    /// <summary>The old soul penalty is due. Never set in this game.</summary>
    [FieldOffset(0x102)]
    [Source("\"ResvSoulPenalty\" in the debug menu 7C15E0; Lua CheckPenalty 675990 tests it (7C2FD0), 7C1470 clears it; nothing was found that sets it")]
    public bool IsSenPenaltyReserved;

    /// <summary>Covenant of the old online play.</summary>
    [FieldOffset(0x103)]
    [Source("A2E690 copies EquipParamAccessory.vowType of the covenant slot, 4 when InvadeType is 6")]
    public byte Covenant;

    /// <summary>Face chosen in the character menu.</summary>
    [FieldOffset(0x104)]
    [Source("debug menu 7C15E0; set by the character menu D5A080")]
    public byte FaceType;

    /// <summary>Hair chosen in the character menu.</summary>
    [FieldOffset(0x105)]
    [Source("debug menu 7C15E0")]
    public byte HairType;

    /// <summary>Hair and eye color chosen in the character menu.</summary>
    [FieldOffset(0x106)]
    [Source("hair and eye color in the debug menu 7C15E0")]
    public byte HairColor;

    /// <summary>Curse level left over from Dark Souls.</summary>
    [FieldOffset(0x107)]
    [Source("6D7570 raises it on each cursed death, up to 4; debug menu 7C15E0")]
    public byte CurseLevel;

    /// <summary>How the player joined the current world.</summary>
    [FieldOffset(0x108)]
    [Source("debug menu 7C15E0; sent by 8DA6D0; Lua GetLocalPlayerInvadeType")]
    public byte InvadeType;

    /// <summary>Meant to stop invasions of the player. Has no effect in this game.</summary>
    [FieldOffset(0x109)]
    [Source("\"IsNoInvade\" in the debug menu 7C15E0, the only code found that uses it")]
    public bool IsInvasionDisabled;

    /// <summary>Old hollowing level of the player.</summary>
    [FieldOffset(0x10A)]
    [Source("shown by the debug menu 7C15E0; read and written by A36CC0")]
    public short DeceasedLevel;

    /// <summary>The player is a Lord of Cinder; left over from Dark Souls III.</summary>
    [FieldOffset(0x10C)]
    [Source("\"IsLoadOfCinder\" in the debug menu 7C15E0; 68CE70 returns it")]
    public bool IsLordOfCinder;

    /// <summary>The player stops being a Lord of Cinder at the next map start; left over from Dark Souls III.</summary>
    [FieldOffset(0x10D)]
    [Source("\"RequestReleaseLoadOfCinder\" in the debug menu 7C15E0; 7C1450 clears IsLordOfCinder when it is set, called by A73430")]
    public bool IsLordOfCinderEndRequested;

    /// <summary>HP flask charges assigned to the player in the old flask menu.</summary>
    [FieldOffset(0x10E)]
    [Source("D57180 reads it for the flask menu; 7C4600 sets it and gives the player this number times HpFlaskRate plus HpFlaskOffset")]
    public byte MaxHpFlasks;

    /// <summary>FP flask charges assigned to the player in the old flask menu.</summary>
    [FieldOffset(0x10F)]
    [Source("D57180 reads it for the flask menu; 7C4600 sets it and gives the player this number times FpFlaskRate plus FpFlaskOffset")]
    public byte MaxFpFlasks;

    /// <summary>Sin points, left over from Dark Souls III. Seem unused.</summary>
    [FieldOffset(0x110)]
    [Source("\"sinnerPoint\" in the debug menu 7C15E0; saved with the block around it; nothing was found that uses it")]
    public int SinnerPoints;

    /// <summary>Points for strength arts, left over from development.</summary>
    [FieldOffset(0x114)]
    [Source("debug menu 7C15E0; restored by A73430")]
    public byte StrengthArtsPoints;

    /// <summary>Points for dexterity arts, left over from development.</summary>
    [FieldOffset(0x115)]
    [Source("debug menu 7C15E0; handed to the HUD by E34F40")]
    public byte DexterityArtsPoints;

    /// <summary>Points for magic arts, left over from development.</summary>
    [FieldOffset(0x116)]
    [Source("debug menu 7C15E0; restored by A73430")]
    public byte MagicArtsPoints;

    /// <summary>Points for miracle arts, left over from development.</summary>
    [FieldOffset(0x117)]
    [Source("debug menu 7C15E0; restored by A73430")]
    public byte MiracleArtsPoints;

    /// <summary>The player is hollow; left over from Dark Souls III.</summary>
    [FieldOffset(0x118)]
    [Source("debug menu 7C15E0; A35010 draws the character as dead when set")]
    public bool IsDeceased;

    /// <summary>Old mark of an invasion, left over from Dark Souls III. Seems unused.</summary>
    [FieldOffset(0x119)]
    [Source("\"InvadeMyWorld\" in the debug menu 7C15E0, whose text asks if the player invaded from their own world; saved with the block around it; nothing was found that uses it")]
    public bool HasInvadedOwnWorld;

    /// <summary>Failed draws for the giant seed, left over from Dark Souls III. Seems unused.</summary>
    [FieldOffset(0x11A)]
    [Source("\"times the giant seed draw failed\" in the debug menu 7C15E0; saved with the block around it; nothing was found that uses it")]
    public byte GiantSeedMissCount;

    /// <summary>Level-ups still to be had from hollowing, left over from Dark Souls III.</summary>
    [FieldOffset(0x11B)]
    [Source("debug menu 7C15E0; 904CC0 stores it between 0 and 99; the old menu code E5C770 reads it")]
    public byte DeceasedLevelUpsLeft;

    /// <summary>ID the game server gave the character.</summary>
    [FieldOffset(0x11C)]
    [Source("\"Char ID\" in E95C10; the login job E99AB0 stores the server's answer")]
    public int OnlineCharacterId;

    /// <summary>Points in covenant 8, at most 100.</summary>
    [FieldOffset(0x120)]
    [Source("debug menu 7C15E0; 7C2F20 and 7C4400 with number 8")]
    public byte Covenant8Points;

    /// <summary>A session is running that costs penalty points when the game is closed in it; left over from Dark Souls III.</summary>
    [FieldOffset(0x121)]
    [Source("\"IsNetPenaltyChecking\" in the debug menu 7C15E0; 781340 sets it during a session and clears it afterwards; 781100 adds GameSystemParam.NetPenaltyPointReboot when it is still set in a loaded save")]
    public bool IsNetPenaltyChecking;

    /// <summary>Points towards the multiplayer penalty; left over from Dark Souls III.</summary>
    [FieldOffset(0x122)]
    [Source("\"NetPenaltyPoint\" in the debug menu 7C15E0; 781410 adds to it, starts the penalty at GameSystemParam.NetPenaltyPointThreshold and sets it back to 0")]
    public ushort NetPenaltyPoints;

    /// <summary>Time left until the item that lifts the penalty can appear; left over from Dark Souls III.</summary>
    [FieldOffset(0x124)]
    [Source("\"NetPenaltyForgiveItemTime\" in the debug menu 7C15E0; starts at GameSystemParam.NetPenaltyForgiveItemLimitTime, 781340 counts it down and 7812D0 tests it for the event condition 74ACD0")]
    public float NetPenaltyForgiveItemTime;

    /// <summary>Invaders defeated.</summary>
    [FieldOffset(0x128)]
    [Source("\"DarkSpiritDefeat Count\" in the debug menu 7C51A0; the game start step A89110 clears it with the other online counts")]
    public int DarkSpiritDefeatCount;

    /// <summary>Hosts defeated.</summary>
    [FieldOffset(0x12C)]
    [Source("\"HostDefeatCount\" in the debug menu 7C51A0; A89110 clears it with the count before it")]
    public int HostDefeatCount;

    /// <summary>Points that allow being invaded while alone; an invasion uses them up.</summary>
    [FieldOffset(0x130)]
    [Source("7C10D0 adds points up to GameSystemParam.SoloBreakInMaxPoint, after a boss (68D470) and in the online scripts; 9ACC30 sets it to 0 when an invader comes and the points were full")]
    public uint SoloInvasionPoints;

    /// <summary>HP kept while the player is in another world.</summary>
    [FieldOffset(0x134)]
    [Source("832E20 stores it, 831BB0 returns it for A73430")]
    public int StoredHp;

    /// <summary>FP kept while the player is in another world.</summary>
    [FieldOffset(0x138)]
    [Source("832E50 stores it, 831BF0 returns it for A73430")]
    public int StoredFp;

    /// <summary>HP flask charges kept while the player is in another world.</summary>
    [FieldOffset(0x13C)]
    [Source("832DE0 stores it, 831B70 returns it for A73430")]
    public byte StoredHpFlasks;

    /// <summary>FP flask charges kept while the player is in another world.</summary>
    [FieldOffset(0x13D)]
    [Source("832E00 stores it, 831B90 returns it for A73430")]
    public byte StoredFpFlasks;

    /// <summary>Arts points kept while the player is in another world: strength, dexterity, magic, miracle.</summary>
    [FieldOffset(0x13E)]
    [Source("832D80 stores one of four, 831B10 returns one for A73430")]
    public fixed byte StoredArtsPoints[4];

    /// <summary>Region of the player's game version.</summary>
    [FieldOffset(0x142)]
    [Source("\"Region\" in the debug menu 7C15E0")]
    public byte Region;

    /// <summary>The total of an old save had reached its former limit.</summary>
    [FieldOffset(0x143)]
    [Source("\"Total Soul Over for Old\" in the debug menu 7C15E0")]
    public bool IsOldTotalSenCapped;

    /// <summary>TotalSen has reached its limit.</summary>
    [FieldOffset(0x144)]
    [Source("\"Total Soul Over\" in the debug menu 7C15E0; set when TotalSen reaches its limit")]
    public bool IsTotalSenCapped;

    /// <summary>An extra step goes with the clear bonus; the step does nothing in this game.</summary>
    [FieldOffset(0x145)]
    [Source("Lua GetClearBonus 689890 and 6742B0 clear it and call an empty player function (A2DA00) when it was set")]
    public bool IsClearBonusFollowUpDue;

    /// <summary>Most Spirit Emblems the player can carry.</summary>
    [FieldOffset(0x146)]
    [Source("7C39F0 copies EquipParamGoods.maxNum of the Spirit Emblem (goods 1000); 10BF330 returns it as the limit of that item")]
    public ushort MaxSpiritEmblems;

    /// <summary>True deaths counted for the chance of dragonrot.</summary>
    [FieldOffset(0x148)]
    [Source("11D3430 raises it on a true death and 843030 looks up the chance of dragonrot from it (CalcCorrectGraph 620); EMEVD 2003[94] sets it to 0")]
    public int DragonrotCount;

    /// <summary>Counter for the price of protecting a resurrection; seems unused.</summary>
    [FieldOffset(0x14C)]
    [Source("\"Protect Life Counter\" in the debug menu 7C15E0; EMEVD 2003[84] sets it to 0; nothing was found that raises it")]
    public int ProtectLifeCount;

    /// <summary>Progress towards the next resurrection charge, 0 to 100.</summary>
    [FieldOffset(0x150)]
    [Source("\"Revive Recast Point\" in the debug menu 7C15E0; A23730 adds to it between 0 and 100; 7A1B60 sets it to 0 when a resurrection item changes; the menu E234A0 tests for more than 0")]
    public float ReviveRecastPoints;

    /// <summary>Skill levels gained; each one gives a skill point.</summary>
    [FieldOffset(0x154)]
    [Source("7C0EF0 adds one each time SkillExperience reaches the next level and gives item lot (1000 + level) x 10; the HUD E34F40 shows it")]
    public int SkillLevel;

    /// <summary>All skill experience ever gained.</summary>
    [FieldOffset(0x158)]
    [Source("7C0EF0 adds every gain, up to 4294967295; saved")]
    public long TotalSkillExperience;

    /// <summary>Skill experience towards the next skill point.</summary>
    [FieldOffset(0x160)]
    [Source("7C0EF0 adds each gain and takes off the price of a level; TentativePlayerParam.SkillPointLostRate lowers it on death (11D3430)")]
    public int SkillExperience;

    /// <summary>Skill experience from beaten bosses that is still to be paid out.</summary>
    [FieldOffset(0x164)]
    [Source("Lua GetClearBonus 689890 and 6742B0 pay it as skill experience and set it to 0")]
    public float ClearBonusExperience;

    /// <summary>Resurrection charges the player can hold.</summary>
    [FieldOffset(0x168)]
    [Source("\"Revival Max Num\" in the debug menu 7C15E0; 7C0DE0 changes it between 0 and 99, EMEVD 2003[85] adds to it; 10BF330 returns it as the limit of goods 1100 (Regenerative Power)")]
    public int MaxResurrections;

    /// <summary>Treasure Carp Scales traded at each of the three scale shops.</summary>
    [FieldOffset(0x16C)]
    [Source("\"ScaleTrade Num Shop0\" to \"Shop2\" in the debug menu 7C15E0; 7C2EB0 and 7C4330 with number 0 to 2")]
    public fixed int ScaleTradeCounts[3];

    /// <summary>Sen, items and spirit emblems kept while a Reflection of Strength runs.</summary>
    [FieldOffset(0x190)]
    [Source("7C4A30 fills it before a Reflection of Strength, 7C3C80 puts it back; own player only")]
    public ReflectionBackup* ReflectionBackup;

    /// <summary>Special effects kept over loading: 11 entries of 16 bytes, each a SpEffect ID (-1 for none) and the time left.</summary>
    [FieldOffset(0x198)]
    [Source("7BFE80 builds 11 entries and 7C3EF0 saves B0 hex bytes")]
    public fixed byte SavedSpEffects[176];

    /// <summary>Vitality with special effects, from which maximum HP and posture are worked out.</summary>
    [FieldOffset(0x248)]
    [Source("7C47B0: Vitality plus the active SpEffects' change, at most 99; read by 843D40 and 843E20")]
    public int EffectiveVitality;

    /// <summary>Attack Power as the status menu shows it. The damage uses AttackPower itself.</summary>
    [FieldOffset(0x24C)]
    [Source("7C47B0: AttackPower plus the active SpEffects' change, at most 99; the status menu E234A0 shows it")]
    public int EffectiveAttackPower;

    /// <summary>Vigor with special effects.</summary>
    [FieldOffset(0x250)]
    [Source("7C47B0: Vigor plus the active SpEffects' change, at most 99")]
    public int EffectiveVigor;

    /// <summary>Attunement with special effects.</summary>
    [FieldOffset(0x254)]
    [Source("7C47B0: Attunement plus the active SpEffects' change, at most 99; 843DC0 makes the maximum FP from it")]
    public int EffectiveAttunement;

    /// <summary>Endurance with special effects.</summary>
    [FieldOffset(0x258)]
    [Source("7C47B0: Endurance plus the active SpEffects' change, at most 99")]
    public int EffectiveEndurance;

    /// <summary>Durability with special effects.</summary>
    [FieldOffset(0x25C)]
    [Source("7C47B0: Durability plus the active SpEffects' change, at most 99")]
    public int EffectiveDurability;

    /// <summary>Strength with special effects.</summary>
    [FieldOffset(0x260)]
    [Source("7C47B0: Strength plus the active SpEffects' change, at most 99; read by 84DCE0 and 843F90")]
    public int EffectiveStrength;

    /// <summary>Dexterity with special effects.</summary>
    [FieldOffset(0x264)]
    [Source("7C47B0: Dexterity plus the active SpEffects' change, at most 99; read by 843F90")]
    public int EffectiveDexterity;

    /// <summary>Intelligence with special effects.</summary>
    [FieldOffset(0x268)]
    [Source("7C47B0: Intelligence plus the active SpEffects' change, at most 99; read by 843F90")]
    public int EffectiveIntelligence;

    /// <summary>Faith with special effects.</summary>
    [FieldOffset(0x26C)]
    [Source("7C47B0: Faith plus the active SpEffects' change, at most 99; read by 843F90")]
    public int EffectiveFaith;

    /// <summary>Luck with special effects, which item drops depend on.</summary>
    [FieldOffset(0x270)]
    [Source("7C47B0: Luck plus the active SpEffects' change, at most 99; 843080 makes the item drop number from it (CalcCorrectGraph 140)")]
    public int EffectiveLuck;

    /// <summary>Equipment and inventory.</summary>
    [FieldOffset(0x278)]
    [Source("constructor 7BFE80; the item code works on it, 79E0F0")]
    public EquipGameData EquipGameData;

    /// <summary>Face of the character.</summary>
    [FieldOffset(0x740)]
    [Source("constructor 7BFE80; copied for the load screen by 7C2E40")]
    public FaceData FaceData;

    /// <summary>Items kept in the storage: what does not fit in the inventory goes here.</summary>
    [FieldOffset(0x858)]
    [Source("constructor 7BFE80 makes it with 2048 entries; 7C4A30 counts the stored Spirit Emblems in it")]
    public EquipInventoryData* StorageBox;

    /// <summary>Gestures of the player.</summary>
    [FieldOffset(0x860)]
    [Source("class name of the object created by 7BFE80")]
    public GestureGameData* GestureGameData;

    /// <summary>Name of the character after the word filter.</summary>
    [FieldOffset(0x868)]
    [Source("7C2E20 reads the name through it")]
    public nint CheckedName;

    /// <summary>True for the player's own data, false for net and NPC players.</summary>
    [FieldOffset(0x870)]
    [Source("the constructor 7BFE80 is given 1 only for the player's own data")]
    public bool IsLocalPlayer;

    /// <summary>Voice chat option of another player.</summary>
    [FieldOffset(0x871)]
    [Source("7C2FF0 returns it, 7C43F0 sets it; constructor 7BFE80")]
    public bool IsVoiceChatEnabled;

    /// <summary>Name shown to other players after the word filter.</summary>
    [FieldOffset(0x878)]
    [Source("7C2E30 reads the name through it for sending, 8DA6D0; \"PlayerName/forNetwork\"")]
    public nint CheckedNetName;

    /// <summary>Online user ID as text, 16 letters and an end mark.</summary>
    [FieldOffset(0x880)]
    [Source("\"GamerTag\" in the debug menu 7C15E0; 7BFE80 copies the platform's user ID text for the local player")]
    public fixed ushort OnlineUserId[17];

    /// <summary>Share of the HP flask charges that may be used in this world.</summary>
    [FieldOffset(0x8A4)]
    [Source("debug menu 7C15E0; A73430 sets it from the flask rates of TentativePlayerParam, or to 1: together with FpFlaskRate (7C4690) or alone (7C4730)")]
    public float HpFlaskRate;

    /// <summary>Charges added after HpFlaskRate.</summary>
    [FieldOffset(0x8A8)]
    [Source("debug menu 7C15E0; A73430 sets it with HpFlaskRate, 0 in most cases; 7C4600 adds it")]
    public int HpFlaskOffset;

    /// <summary>Share of the FP flask charges that may be used in this world.</summary>
    [FieldOffset(0x8AC)]
    [Source("debug menu 7C15E0; A73430 sets it from the flask rates of TentativePlayerParam, or to 1: together with HpFlaskRate (7C4690) or alone (7C4770)")]
    public float FpFlaskRate;

    /// <summary>Charges added after FpFlaskRate.</summary>
    [FieldOffset(0x8B0)]
    [Source("debug menu 7C15E0; A73430 sets it with FpFlaskRate, 0 in most cases; 7C4600 adds it")]
    public int FpFlaskOffset;

    /// <summary>NAT type of the player's connection.</summary>
    [FieldOffset(0x8B4)]
    [Source("\"NatType\" in the debug menu 7C15E0; the session code 8E7610 sends it")]
    public int NatType;

    /// <summary>List of play region numbers the player has been in, 4 bytes each.</summary>
    [FieldOffset(0x8B8)]
    [Source("played regions in the debug menu 7C71B0; 9F5820 adds the area when the player enters another map part (7C0D10)")]
    public nint VisitedAreasBegin;

    /// <summary>End of the list of visited areas.</summary>
    [FieldOffset(0x8C0)]
    [Source("7C0D10 adds at this end")]
    public nint VisitedAreasEnd;

    /// <summary>End of the room of the list of visited areas.</summary>
    [FieldOffset(0x8C8)]
    [Source("7C0D10 makes the list longer when the end reaches it")]
    public nint VisitedAreasCapacityEnd;

    /// <summary>Defense against physical damage.</summary>
    [FieldOffset(0x8D0)]
    [Source("A31F30 stores the defense of attack type 4, standard")]
    public int PhysicalDefense;

    /// <summary>Attack power of the weapon in each weapon slot.</summary>
    [FieldOffset(0x8D4)]
    [Source("A315E0 stores the attack power of the six weapon slots")]
    public fixed int WeaponAttackPowers[6];

    /// <summary>Defense against magic damage.</summary>
    [FieldOffset(0x8EC)]
    [Source("A31F30")]
    public int MagicDefense;

    /// <summary>Most weight of all items together; no real limit.</summary>
    [FieldOffset(0x8F0)]
    [Source("A2E690 stores the constant 999999 of 844020 as a whole number; nothing was found that reads it")]
    public int MaxItemWeight;

    /// <summary>Most weight of the equipment with special effects.</summary>
    [FieldOffset(0x8F4)]
    [Source("A322D0 stores the base times the SpEffect rate")]
    public float MaxEquipWeight;

    /// <summary>Most weight of the equipment without special effects.</summary>
    [FieldOffset(0x8F8)]
    [Source("A322D0 stores the constant 10000 of 84D460")]
    public float BaseMaxEquipWeight;

    /// <summary>Weight of the equipment.</summary>
    [FieldOffset(0x8FC)]
    [Source("A322D0 stores the result of A34A80, the worn weight times the SpEffect rate")]
    public float EquipWeight;

    /// <summary>Defense against slash damage.</summary>
    [FieldOffset(0x904)]
    [Source("A31F30 stores the defense of attack type 1")]
    public int SlashDefense;

    /// <summary>Defense against strike damage.</summary>
    [FieldOffset(0x908)]
    [Source("A31F30 stores the defense of attack type 2")]
    public int StrikeDefense;

    /// <summary>Defense against thrust damage.</summary>
    [FieldOffset(0x90C)]
    [Source("A31F30 stores the defense of attack type 3")]
    public int PierceDefense;

    /// <summary>Defense against fire damage.</summary>
    [FieldOffset(0x910)]
    [Source("A31F30")]
    public int FireDefense;

    /// <summary>Defense against lightning damage.</summary>
    [FieldOffset(0x914)]
    [Source("A31F30")]
    public int LightningDefense;

    /// <summary>Defense against dark damage.</summary>
    [FieldOffset(0x918)]
    [Source("A31F30")]
    public int DarkDefense;

    /// <summary>Share of standard damage that gets through.</summary>
    [FieldOffset(0x91C)]
    [Source("A31F30 multiplies EquipParamProtector.neutralDamageCutRate of the armor with the SpEffect rate")]
    public float NeutralDamageRate;

    /// <summary>Share of slash damage that gets through.</summary>
    [FieldOffset(0x920)]
    [Source("A31F30 multiplies EquipParamProtector.slashDamageCutRate of the armor with the SpEffect rate")]
    public float SlashDamageRate;

    /// <summary>Share of strike damage that gets through.</summary>
    [FieldOffset(0x924)]
    [Source("A31F30 multiplies EquipParamProtector.lightHitDamageCutRate of the armor with the SpEffect rate")]
    public float StrikeDamageRate;

    /// <summary>Share of thrust damage that gets through.</summary>
    [FieldOffset(0x928)]
    [Source("A31F30 multiplies EquipParamProtector.thrustDamageCutRate of the armor with the SpEffect rate")]
    public float PierceDamageRate;

    /// <summary>Share of magic, fire, lightning and dark damage that gets through.</summary>
    [FieldOffset(0x92C)]
    [Source("A31F30 multiplies the four element rates of the armor with those of the SpEffects")]
    public Vector4 ElementDamageRates;

    /// <summary>Remaining resistance to poison, terror, burn, enfeeblement and shock, 0 while the ailment lasts.</summary>
    [FieldOffset(0x93C)]
    [Source("A2E690 stores what is left of each resistance, 0 while the ailment lasts; 8BA880 hands it to the HUD")]
    public fixed int StatusGauges[5];

    /// <summary>Resistance to poison from armor and stats.</summary>
    [FieldOffset(0x950)]
    [Source("A31F30 stores 8474A0 with 0")]
    public int PoisonResistance;

    /// <summary>Resistance to burn from armor and stats.</summary>
    [FieldOffset(0x954)]
    [Source("A31F30 stores 8474A0 with 2")]
    public int BurnResistance;

    /// <summary>Resistance to enfeeblement from armor and stats.</summary>
    [FieldOffset(0x958)]
    [Source("A31F30 stores 8474A0 with 3")]
    public int EnfeebleResistance;

    /// <summary>Resistance to shock from armor and stats.</summary>
    [FieldOffset(0x95C)]
    [Source("A31F30 stores 8474A0 with 4")]
    public int ShockResistance;

    /// <summary>Time left of poison, terror, burn, enfeeblement and shock; the fourth is always -1 or 999.</summary>
    [FieldOffset(0x960)]
    [Source("A2E690 stores the time left of the effects with stateInfo 2, 5, 6 and 260 (BFD220), -1 for none")]
    public fixed float StatusTimesLeft[5];

    /// <summary>Full time of poison, terror, burn, enfeeblement and shock; the fourth is always -1 or 1000.</summary>
    [FieldOffset(0x974)]
    [Source("A2E690 stores the full time of the same effects (BFD450), -1 for none")]
    public fixed float StatusDurations[5];

    /// <summary>
    /// Bit 0: IsPoisoned. The poison resistance has been used up (A2E690 stores BDA010 with 0; the HUD reads it in 8BA880)<br/>
    /// Bit 1: IsTerrorTriggered. The terror resistance has been used up (A2E690 stores BDA010 with 1)<br/>
    /// Bit 2: IsBurning. The burn resistance has been used up (A2E690 stores BDA010 with 2)<br/>
    /// Bit 3: IsEnfeebled. The enfeeblement resistance has been used up (A2E690 stores BDA010 with 3)<br/>
    /// Bit 4: IsShocked. The shock resistance has been used up (A2E690 stores BDA010 with 4)<br/>
    /// Bit 6: IsDrawnLordOfCinder. The character is drawn as a Lord of Cinder; left over from Dark Souls III ("does it look like a Lord of Cinder" in the debug menu 7C7330; 7CCFD0 sets it with the LoadOfCinder effects of TentativePlayerParam, A36CC0 clears it; 9F6B20 draws the character with it)<br/>
    /// Bit 7: IsDrawnDeceased. The character is drawn as dead (A2E690 stores A35010, which tests IsDeceased and the character's draw type)<br/>
    /// </summary>
    [FieldOffset(0x988)]
    public byte Flags_988;
    public readonly bool IsPoisoned => (Flags_988 >> 0 & 1) != 0;
    public readonly bool IsTerrorTriggered => (Flags_988 >> 1 & 1) != 0;
    public readonly bool IsBurning => (Flags_988 >> 2 & 1) != 0;
    public readonly bool IsEnfeebled => (Flags_988 >> 3 & 1) != 0;
    public readonly bool IsShocked => (Flags_988 >> 4 & 1) != 0;
    public readonly bool IsDrawnLordOfCinder => (Flags_988 >> 6 & 1) != 0;
    public readonly bool IsDrawnDeceased => (Flags_988 >> 7 & 1) != 0;

    /// <summary>Full resistance to poison, terror, burn, enfeeblement and shock.</summary>
    [FieldOffset(0x98C)]
    [Source("A2E690 stores the full value of each resistance (9F0000); 8BA880 hands it to the HUD")]
    public fixed int MaxStatusGauges[5];

    /// <summary>Maximum super armor.</summary>
    [FieldOffset(0x9A0)]
    [Source("A2E690 stores the saDurability sum of the armor (A24CE0, 843EA0) plus SprjChrSuperArmorModule MaxSuperArmorBonus; 8BD420 copies it into the menu numbers of MenuMan")]
    public int MaxSuperArmor;

    /// <summary>Uses a spell takes, in thirds: 3 for the normal cost. Left over from Dark Souls.</summary>
    [FieldOffset(0x9A4)]
    [Source("A2E690 stores 842C50, which gives 2 with special effect state 194, 6 with state 203 and 3 otherwise; the spell code 7AD2F0 compares the same number with three times Magic.maxQuantity; nothing was found that reads this copy")]
    public int SpellUseCostThirds;

    /// <summary>Players a Berserker has defeated in this invasion.</summary>
    [FieldOffset(0x9A8)]
    [Source("Lua DeadInfoMsg_BerserkerRed 69FC10 compares it with the target")]
    public byte BerserkerKillCount;

    /// <summary>Players a Berserker has to defeat in this invasion.</summary>
    [FieldOffset(0x9A9)]
    [Source("Lua SummonInfoMsg_BerserkerRed 6A3550 shows it")]
    public byte BerserkerKillTarget;

    /// <summary>Most strength arts points.</summary>
    [FieldOffset(0x9AC)]
    [Source("A2E690 stores 843F90 with 0, from EffectiveStrength, at most 99")]
    public byte MaxStrengthArtsPoints;

    /// <summary>Most dexterity arts points.</summary>
    [FieldOffset(0x9AD)]
    [Source("A2E690 stores 843F90 with 1, from EffectiveDexterity, at most 99")]
    public byte MaxDexterityArtsPoints;

    /// <summary>Most magic arts points.</summary>
    [FieldOffset(0x9AE)]
    [Source("A2E690 stores 843F90 with 2, from EffectiveIntelligence, at most 99")]
    public byte MaxMagicArtsPoints;

    /// <summary>Most miracle arts points.</summary>
    [FieldOffset(0x9AF)]
    [Source("A2E690 stores 843F90 with 3, from EffectiveFaith, at most 99")]
    public byte MaxMiracleArtsPoints;

    /// <summary>Item discovery, 100 for normal. The drops use the number it is made from.</summary>
    [FieldOffset(0x9B4)]
    [Source("A2E690 stores 843060, 100 times the item drop number 843080 makes from EffectiveLuck (CalcCorrectGraph 140) and SpEffectParam.itemDropRate; nothing was found that reads this copy")]
    public int ItemDiscovery;

    /// <summary>Slots for spells, left over from Dark Souls.</summary>
    [FieldOffset(0x9B8)]
    [Source("A2E690 stores 7ACE60, the slots 843150 gives for EffectiveAttunement plus SpEffectParam.changeMagicSlot; nothing was found that reads this copy")]
    public int MagicSlots;

    /// <summary>First of two effect lists the menus calculate with.</summary>
    [FieldOffset(0x9C0)]
    [Source("7C3C50 returns it; 7C1280 refreshes it from the player's effects")]
    public MenuRefSpecialEffect* MenuSpecialEffect1;

    /// <summary>Second of two effect lists the menus calculate with.</summary>
    [FieldOffset(0x9C8)]
    [Source("7C1280 refreshes it with the first")]
    public MenuRefSpecialEffect* MenuSpecialEffect2;

    /// <summary>An item has to be taken for the invasion that was started.</summary>
    [FieldOffset(0x9D0)]
    [Source("\"IsUseConsumeInvadeType\" in the debug menu 7C15E0; A70020 takes one goods 111 for it and clears it")]
    public bool IsInvasionItemUsed;

    /// <summary>Team of the player in the old arena. Seems unused.</summary>
    [FieldOffset(0x9D1)]
    [Source("\"Quick Match Team Type\" in the debug menu 7C51A0, the only code found that uses it")]
    public byte QuickMatchTeam;

    /// <summary>The player was matched by a password.</summary>
    [FieldOffset(0x9E4)]
    [Source("debug menu 7C15E0")]
    public bool IsKeywordMatch;

    /// <summary>Skill experience needed for the next skill point.</summary>
    [FieldOffset(0x9E8)]
    [Source("7C0EF0 stores 842CC0 (CalcCorrectGraph 600) of the next level; the HUD E34F40 shows it")]
    public long NextSkillPrice;

    /// <summary>Skill experience gained since the HUD last looked.</summary>
    [FieldOffset(0x9F0)]
    [Source("7C0EF0 adds each gain; the HUD E34F40 reads it and sets it to 0")]
    public int NewExperience;

    /// <summary>Highest skill level.</summary>
    [FieldOffset(0xA00)]
    [Source("7C0EF0 stops giving levels at this value; the constructor 7BFE80 sets 999")]
    public int MaxSkillLevel;

    /// <summary>Offset of the skill level in the price curve.</summary>
    [FieldOffset(0xA04)]
    [Source("added to the level in the price lookup 842CC0 by 7C0EF0; the constructor 7BFE80 sets 69")]
    public int SkillLevelOffset;

    /// <summary>Skill experience the debug menu adds at once.</summary>
    [FieldOffset(0xA08)]
    [Source("amount of the debug menu entry that adds skill experience, 7C6500")]
    public int DebugExperienceAmount;

    /// <summary>Skill experience of the last gain. Only the debug menu shows it.</summary>
    [FieldOffset(0xA0C)]
    [Source("7C0EF0 stores each gain; \"Last Acquired Skill Point\" in the debug menu 7C15E0")]
    public int LastExperienceGain;
}
