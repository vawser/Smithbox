using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::PlayerGameData. Data of one player: pilot name, COAM, AC parts and inventory, emblem, decals and colors, OS tuning and online data. Some stats of older games are still in it.</summary>
[GameClass("CS::PlayerGameData", Vtable = 0x374EC60, Size = 0x16A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x16A0)]
public unsafe struct PlayerGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>ID of the player, -1 for none.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 48BFD0; 47CAE0 looks a player up by it, 14E3BC0 writes it for net players")]
    public int PlayerId;

    /// <summary>ID of the player within the session.</summary>
    [FieldOffset(0xC)]
    [Source("1130A40 takes the arena result of a player with it, 1156900 and 1267900 write it")]
    public int SessionPlayerId;

    /// <summary>AP the character is loaded with.</summary>
    [FieldOffset(0x10)]
    [Source("480380 fills it from the maximum when a character is made; 48FC60 refills it")]
    public int Hp;

    /// <summary>Maximum AP.</summary>
    [FieldOffset(0x14)]
    [Source("480380 copies it from BaseMaxHp")]
    public int MaxHp;

    /// <summary>Maximum AP from the parts alone.</summary>
    [FieldOffset(0x18)]
    [Source("480380 stores the result of BA0ED0, which adds up the parts; the debug text of 493040 calls it maximum HP")]
    public int BaseMaxHp;

    /// <summary>Magic points of older games. No use in this game is known.</summary>
    [FieldOffset(0x1C)]
    [Source("48FC60 refills it from MaxFp")]
    public int Fp;

    /// <summary>Maximum magic points.</summary>
    [FieldOffset(0x20)]
    [Source("480380 copies it from BaseMaxFp")]
    public int MaxFp;

    /// <summary>Maximum magic points before any change.</summary>
    [FieldOffset(0x24)]
    [Source("480380 stores the result of BA1680, which reads CharaInitParam overrideBaseMp")]
    public int BaseMaxFp;

    /// <summary>Stamina the character is loaded with.</summary>
    [FieldOffset(0x2C)]
    [Source("48FC60 refills it from MaxStamina")]
    public float Stamina;

    /// <summary>Maximum stamina.</summary>
    [FieldOffset(0x30)]
    [Source("480380 copies it from BaseMaxStamina")]
    public float MaxStamina;

    /// <summary>Maximum stamina from the parts alone.</summary>
    [FieldOffset(0x34)]
    [Source("480380 stores the result of BA1810; the debug text of 493040 calls it stamina")]
    public float BaseMaxStamina;

    /// <summary>EN the character is loaded with.</summary>
    [FieldOffset(0x3C)]
    [Source("48FC60 refills it from MaxEnergy")]
    public float Energy;

    /// <summary>Maximum EN.</summary>
    [FieldOffset(0x40)]
    [Source("480380 stores the result of BA0E20, which reads the generator and CharaInitParam overrideEnergyMax")]
    public float MaxEnergy;

    /// <summary>Stat of older games.</summary>
    [FieldOffset(0x44)]
    [Source("1595C60 copies CharaInitParam baseVit")]
    public int Vigor;

    /// <summary>Stat of older games.</summary>
    [FieldOffset(0x48)]
    [Source("1595C60 copies CharaInitParam baseWil")]
    public int Mind;

    /// <summary>Stat of older games.</summary>
    [FieldOffset(0x4C)]
    [Source("1595C60 copies CharaInitParam baseEnd")]
    public int Endurance;

    /// <summary>Stat of older games.</summary>
    [FieldOffset(0x50)]
    [Source("1595C60 copies CharaInitParam baseStr")]
    public int Strength;

    /// <summary>Stat of older games.</summary>
    [FieldOffset(0x54)]
    [Source("1595C60 copies CharaInitParam baseDex")]
    public int Dexterity;

    /// <summary>Stat of older games.</summary>
    [FieldOffset(0x58)]
    [Source("1595C60 copies CharaInitParam baseMag")]
    public int Intelligence;

    /// <summary>Stat of older games.</summary>
    [FieldOffset(0x5C)]
    [Source("1595C60 copies CharaInitParam baseFai")]
    public int Faith;

    /// <summary>Stat of older games.</summary>
    [FieldOffset(0x60)]
    [Source("1595C60 copies CharaInitParam baseLuc")]
    public int Arcane;

    /// <summary>Stat of older games.</summary>
    [FieldOffset(0x64)]
    [Source("1595C60 copies CharaInitParam baseHeroPoint")]
    public int Humanity;

    /// <summary>Stat of older games.</summary>
    [FieldOffset(0x6C)]
    [Source("1595C60 copies CharaInitParam baseDurability")]
    public int Vitality;

    /// <summary>Level of older games.</summary>
    [FieldOffset(0x70)]
    [Source("1595C60 copies CharaInitParam soulLv")]
    public int Level;

    /// <summary>Money of the player.</summary>
    [FieldOffset(0x74)]
    [Source("480380 sets it from CharaInitParam soul, 48DD70 adds to it and keeps it between 0 and 999999999")]
    public int Coam;

    /// <summary>Money earned in all.</summary>
    [FieldOffset(0x78)]
    [Source("480380 starts it at 0, 48DD70 adds earned money")]
    public long TotalCoam;

    /// <summary>Kind of player: 0 for the player in their own world.</summary>
    [FieldOffset(0x84)]
    [Source("4903A0 sets it, 48EDA0 reads it for the item and multiplayer code; 47DC00 gives 0 for a new character")]
    public int CharacterType;

    /// <summary>Name of the pilot, 18 letters and an end mark.</summary>
    [FieldOffset(0x88)]
    [Source("490670 sets it, 48F130 returns its address; the debug text of 491F70 calls it PlayerName")]
    public fixed ushort PilotName[19];

    /// <summary>Body type of the character, 0 or 1 as in CharaInitParam npcPlayerSex.</summary>
    [FieldOffset(0xAE)]
    [Source("480250 sets it through 490550 to 1 when CharaInitParam npcPlayerSex is 1, else 0")]
    public byte Gender;

    /// <summary>Starting data of the character.</summary>
    [FieldOffset(0xB2)]
    [Source("BA0E20 and BA1810 turn it into a CharaInitParam ID with 1595D30")]
    public byte StartingClass;

    /// <summary>Extra starting items, a leftover of older games.</summary>
    [FieldOffset(0xB4)]
    [Source("47E840 turns it into CharaInitParam 2400 plus the number (1595D70) and gives its items")]
    public byte KeepsakeId;

    /// <summary>The player has a multiplayer penalty for lost connections.</summary>
    [FieldOffset(0xB6)]
    [Source("3C4570 sets it when the points reach GameSystemParam NetPenaltyPointThreshold, 3C4300 clears it")]
    public bool IsNetPenalized;

    /// <summary>Covenant of older games.</summary>
    [FieldOffset(0xFD)]
    [Source("1595C60 copies it from CharaInitParam vowType")]
    public byte Covenant;

    /// <summary>A multiplayer session was started and has not ended yet. Kept in the save.</summary>
    [FieldOffset(0x119)]
    [Source("3C43A0 sets it (3C4680) when a session with players starts and clears it when the session ends; 3C4180 adds NetPenaltyPointReboot when it is still set after a load")]
    public bool IsSessionUnfinished;

    /// <summary>Points collected for lost connections.</summary>
    [FieldOffset(0x11A)]
    [Source("3C4570 adds the points of GameSystemParam (NetPenaltyPointReboot and others) and starts again at 0 when they reach NetPenaltyPointThreshold")]
    public ushort NetPenaltyPoints;

    /// <summary>Time left of the multiplayer penalty.</summary>
    [FieldOffset(0x11C)]
    [Source("3C4570 starts it at NetPenaltyForgiveItemLimitTime, 3C43A0 counts it down")]
    public float NetPenaltyTime;

    /// <summary>Effects kept across map loads and saves: 11 entries of 16 bytes, each a SpEffect ID (-1 for none) and the share of its time that is left.</summary>
    [FieldOffset(0x158)]
    [Source("constructor 48BE40 and 48E010 reset 11 entries, 490750 writes one, 48F190 returns one")]
    public fixed byte SavedSpEffects[176];

    /// <summary>The nine leftover stats with all bonuses, in the order of BA7C70 to BA7C80.</summary>
    [FieldOffset(0x208)]
    [Source("490AC0 fills them from the base stats plus the bonuses and keeps them at or below 99")]
    public fixed int EffectiveStats[9];

    /// <summary>Parts the player uses and owns.</summary>
    [FieldOffset(0x230)]
    [Source("constructor 48BFD0")]
    public EquipGameData EquipGameData;

    /// <summary>Face data, a leftover of older games.</summary>
    [FieldOffset(0xF50)]
    [Source("constructor 48BFD0")]
    public fixed byte FaceData[952];

    /// <summary>Second inventory, for stored items.</summary>
    [FieldOffset(0x1348)]
    [Source("constructor 48BFD0 creates it with 473550 for the local player only")]
    public EquipInventoryData* StorageBox;

    /// <summary>Extra equipment data of the local player.</summary>
    [FieldOffset(0x1350)]
    [Source("constructor 48BFD0 creates it with 4862C0 for the local player only")]
    public PlayerGameData_1350* LocalPlayerEquipData;

    /// <summary>Emblem of the pilot: 1 to 9999 a preset, 10000 to 19999 one of the player's own images.</summary>
    [FieldOffset(0x1358)]
    [Source("constructor 48BFD0; 48F110 and 48F1B0 read the emblem ID in it, 490590 sets it; CSPilotEmblemData.cpp")]
    public nint PilotEmblem;

    [FieldOffset(0x1360)]
    public CSRideGameData* RideGameData;

    /// <summary>OS tuning: the level of every upgrade and the points spent.</summary>
    [FieldOffset(0x1368)]
    [Source("constructor 48BFD0 creates it with 48A220; the debug text of 48A270 prints the points available, earned and spent; save section OsReinforce")]
    public OsTuning* OsTuning;

    /// <summary>Not named yet. Seen: set to a new object of 48h bytes; passed as rcx to 2921E60; tested for 0.</summary>
    [FieldOffset(0x1370)]
    public PlayerGameData_1370* Unk_1370;

    /// <summary>List of the player's own emblem images.</summary>
    [FieldOffset(0x1378)]
    [Source("constructor 48BFD0 creates it with 469090")]
    public nint UserEmblems;

    /// <summary>Current AC design: name, assembly, colors, decals and markings.</summary>
    [FieldOffset(0x1380)]
    [Source("constructor 48BFD0 builds it with 44CAA0, 490360 copies a design into it, 48EC90 and 48EE90 return the AC name in it")]
    public fixed byte AcDesign[80];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x13D8)]
    public ulong Unk_13D8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x13E0)]
    public ulong Unk_13E0;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x13F8)]
    public ulong Unk_13F8;

    /// <summary>AC design that is put on at the next map load.</summary>
    [FieldOffset(0x1410)]
    [Source("48DF60 applies it in the map load code 126A560")]
    public nint PendingAcDesign;

    /// <summary>True for the data of the player at this machine.</summary>
    [FieldOffset(0x1418)]
    [Source("constructor 48BFD0 argument; 48EF70 tests it before it shows the name")]
    public bool IsLocalPlayer;

    /// <summary>Voice chat is turned on for this player.</summary>
    [FieldOffset(0x1419)]
    [Source("490770 sets it for the other players, 48F380 returns the option for the local one")]
    public bool IsVoiceChatEnabled;

    /// <summary>Pilot name after the word check.</summary>
    [FieldOffset(0x1420)]
    [Source("constructor 48BFD0; 48EF70 takes the name from it for texts shown to others")]
    public nint CheckedPilotName;

    /// <summary>Online user ID of the player.</summary>
    [FieldOffset(0x1428)]
    [Source("constructor 48BFD0 builds it with 14F1470; 48F0B0 returns it, the debug text of 491F70 calls it OnlineID")]
    public fixed byte OnlineUserId[176];

    /// <summary>Name of the player's platform account.</summary>
    [FieldOffset(0x14D8)]
    [Source("constructor 48BFD0; 48F0B0 and the menu read it")]
    public nint AccountName;

    /// <summary>Rank in the online one-on-one arena: 0 the highest, 255 none.</summary>
    [FieldOffset(0x14E0)]
    [Source("EB3B90 takes it with EB3B60 from the first of the two entries, at CSArenaServerInterface 2D8, which 128BE90 uses for the solo nameplates; D358E0 stores it; save section GradeRank")]
    public byte SingleArenaRank;

    /// <summary>Points in the one-on-one rank. For the highest rank the place in the ranking, 0 when it is below 100th.</summary>
    [FieldOffset(0x14E4)]
    [Source("EB3B60: for rank 0 the ranking place when it is 100 or less, else 0; for the other ranks the number at 4C of the server's data")]
    public int SingleArenaPoints;

    /// <summary>Rank in the online team arena: 0 the highest, 255 none.</summary>
    [FieldOffset(0x14E8)]
    [Source("EB3B90 takes it with EB3B60 from the second entry, at CSArenaServerInterface 310, which 128BE90 uses for the team nameplates; D358E0 stores it")]
    public byte TeamArenaRank;

    /// <summary>Points in the team rank. For the highest rank the place in the ranking, 0 when it is below 100th.</summary>
    [FieldOffset(0x14EC)]
    [Source("EB3B60, called by EB3B90 for the second entry, the same way as SingleArenaPoints")]
    public int TeamArenaPoints;

    /// <summary>Code from the network part of the platform. What it stands for is not shown.</summary>
    [FieldOffset(0x14F8)]
    [Source("3C2010 copies it from CSPlatformNetworkMan, 14F7F80 takes the largest one of the session")]
    public int PlatformNetworkNumber;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1500)]
    public ulong Unk_1500;

    /// <summary>SpEffects that the menu counts for the shown stats.</summary>
    [FieldOffset(0x1630)]
    [Source("constructor 48BFD0; 48EC60 clears it, 48FCA0 fills it for the player")]
    public MenuRefSpecialEffect* MenuEffects;

    /// <summary>Second list of the same kind.</summary>
    [FieldOffset(0x1638)]
    [Source("constructor 48BFD0; 48EC60 clears it with MenuEffects")]
    public MenuRefSpecialEffect* SecondMenuEffects;

    [FieldOffset(0x1648)]
    [Source("constructor 48BFD0, first member of the vector")]
    public nint DamageSharesAllocator;

    /// <summary>First entry of the damage dealt to each opponent: 32 bytes with the player ID, the share of its AP, the damage and its maximum AP.</summary>
    [FieldOffset(0x1650)]
    [Source("48DB60 looks an opponent up in it and adds damage")]
    public nint DamageSharesBegin;

    /// <summary>End of the entries.</summary>
    [FieldOffset(0x1658)]
    [Source("48DB60 adds an entry here")]
    public nint DamageSharesEnd;

    [FieldOffset(0x1660)]
    [Source("48DB60 compares it before it adds an entry")]
    public nint DamageSharesCapacityEnd;

    /// <summary>Opponents destroyed in this arena match.</summary>
    [FieldOffset(0x166C)]
    [Source("48DD30 adds one in the arena result code 111EFE0 for the player who shared in a kill; 48ED70")]
    public int ArenaKills;

    /// <summary>Points earned in this arena match.</summary>
    [FieldOffset(0x1670)]
    [Source("48DD50 adds the points worked out by 111EFE0, 48ED90")]
    public int ArenaScore;

    /// <summary>Points the opponents earned by destroying this player.</summary>
    [FieldOffset(0x1674)]
    [Source("inferred: 48DD40 adds the same points for the player who was destroyed, 48ED80")]
    public int ArenaPointsLost;

    /// <summary>CharaInitParam ID the character was made from, -1 for none.</summary>
    [FieldOffset(0x168C)]
    [Source("480380 sets it through 490530 to the CharaInitParam ID; BA0E20 uses it instead of StartingClass when it is 0 or more")]
    public int AcAssemblyId;
}
