using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GameDataMan. Holds the player's data, the data of other players and NPC players, the options, and per-character counters that are stored in the save.</summary>
[GameClass("NS_SPRJ::GameDataMan", Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct GameDataMan
{
    /// <summary>
    /// Items collected so far, for the achievements.<br/>
    /// Points to a NS_SPRJ::TrophyEquipData<br/>
    /// </summary>
    [FieldOffset(0x0)]
    [Source("class name of the object 7B04E0 creates")]
    public nint TrophyEquipData;

    [FieldOffset(0x8)]
    [Source("every read of the player's own data goes through it")]
    public PlayerGameData* PlayerGameData;

    /// <summary>Data of the other players in a session: 5 entries one after another.</summary>
    [FieldOffset(0x10)]
    [Source("7B04E0 creates 5 together; 7B2980 indexes them by player number 0 to 4")]
    public PlayerGameData* NetPlayerGameData;

    /// <summary>State of the 5 net player slots, one byte each: 0 free, 31 fully received.</summary>
    [FieldOffset(0x20)]
    [Source("7B04E0 clears 5 bytes; 7B2230 looks for the first 0 and 7B3280 tests for 1F hex")]
    public nint NetPlayerSlotState;

    /// <summary>Array of 40 pointers to the data of NPC players, empty where unused.</summary>
    [FieldOffset(0x28)]
    [Source("7B04E0 clears 40 pointers; 7B2C80 looks a player up in them")]
    public nint NpcPlayerGameData;

    /// <summary>The player has lost sen lying somewhere; left over from Dark Souls.</summary>
    [FieldOffset(0x30)]
    [Source("7B3440 returns it, 7B8E20 sets it on death; saved")]
    public bool HasBloodstain;

    /// <summary>Where and with how much sen the player died.</summary>
    [FieldOffset(0x38)]
    [Source("44 hex bytes made by 7B04E0; 6D7570 fills it on death; text \"m_pMyBloodStainInfo\"")]
    public BloodstainInfo* BloodstainInfo;

    /// <summary>Map part the player died on.</summary>
    [FieldOffset(0x40)]
    [Source("6D7570 stores the ID of the ground the character stands on, -1 for none; saved next to BloodstainInfo")]
    public int BloodstainGroundPartId;

    /// <summary>Same as HasBloodstain for the old humanity count.</summary>
    [FieldOffset(0x44)]
    [Source("saved flag that guards the second blood stain, 7B3880 and 7B3450")]
    public bool HasHumanityBloodstain;

    /// <summary>Second blood stain, for the old humanity count.</summary>
    [FieldOffset(0x48)]
    [Source("text \"m_pMyBloodStainInfo_HeroPoint\" in 7B28E0; saved")]
    public BloodstainInfo* HumanityBloodstainInfo;

    /// <summary>Game options of the profile, one byte each.</summary>
    [FieldOffset(0x50)]
    [Source("80 hex bytes made by 7BC470; 7B2BD0 returns it; debug menu \"OptionData\" 7BC950")]
    public GameOptions* GameOptions;

    /// <summary>Menu state shared by all characters.</summary>
    [FieldOffset(0x58)]
    [Source("class name of the object 7B04E0 creates")]
    public CSMenuSystemSaveLoad* MenuSystemSaveLoad;

    /// <summary>
    /// Summaries of the character slots shown in the load menu.<br/>
    /// Points to a NS_SPRJ::ProfileSummary<br/>
    /// </summary>
    [FieldOffset(0x60)]
    [Source("class name of the object 7B04E0 creates; 7B2D30 returns it")]
    public nint ProfileSummary;

    /// <summary>Graphics options of the PC version.</summary>
    [FieldOffset(0x68)]
    [Source("class name of the object 7B04E0 creates; 7B2BF0 returns it")]
    public PcOptionData* PcOptionData;

    /// <summary>Number of finished playthroughs, 0 for the first journey.</summary>
    [FieldOffset(0x70)]
    [Source("\"ClearCount\" in the debug menu 7B9B80; 674390 adds one, at most 9999; saved")]
    public int ClearCount;

    /// <summary>Ending reached in this playthrough: 0 none, 1 good, 2 bad.</summary>
    [FieldOffset(0x74)]
    [Source("\"ClearState[none,good,bad]\" in the debug menu 7B9B80; set by A71190")]
    public int ClearState;

    /// <summary>The player is recovered completely at the next spawn.</summary>
    [FieldOffset(0x78)]
    [Source("\"FullRecover\" in the debug menu 7B9B80; Lua RequestFullRecover sets it, A73430 recovers the player and clears it")]
    public bool IsFullRecoverRequested;

    /// <summary>HP is filled at the next spawn, as after a successful session.</summary>
    [FieldOffset(0x79)]
    [Source("\"IsMultiSuccessRecover\" in the debug menu 7B9B80; 68CEA0 sets it for the Lua mission success code 698740; A73430 sets the HP to the maximum (BD64E0) and clears it")]
    public bool IsFullHealRequested;

    /// <summary>The player becomes a Lord of Cinder; left over from Dark Souls III.</summary>
    [FieldOffset(0x7A)]
    [Source("\"LoadOfCinderRequest\" in the debug menu 7B9B80; A36CC0 and 68CE70 set it")]
    public bool IsLordOfCinderRequested;

    /// <summary>The inventory is refilled from the storage at the next spawn.</summary>
    [FieldOffset(0x7B)]
    [Source("\"AutoReplenish\" in the debug menu 7B9B80; 6795F0 sets it on travel; A73430 refills (7A95B0) and clears it")]
    public bool IsAutoReplenishRequested;

    /// <summary>Counter of the old item collection. Seems unused.</summary>
    [FieldOffset(0x7C)]
    [Source("\"ItemComplete\" in the debug menu 7B9B80; saved and loaded, nothing was found that raises it")]
    public uint ItemsCompleted;

    /// <summary>Times the player has helped as a white phantom.</summary>
    [FieldOffset(0x80)]
    [Source("\"RescueWhite\" in the debug menu 7B9B80; Lua AddHelpWhiteGhost adds to it")]
    public uint WhitePhantomRescues;

    /// <summary>Invaders the player has defeated.</summary>
    [FieldOffset(0x84)]
    [Source("\"KillBlack\" in the debug menu 7B9B80; Lua AddKillBlackGhost adds to it")]
    public uint BlackPhantomKills;

    /// <summary>What the player has is kept before a Reflection of Strength.</summary>
    [FieldOffset(0x88)]
    [Source("A8F3D0 sets it when a Reflection of Strength starts; 7B8D60, called at the end of the player setup A73430, fills PlayerGameData ReflectionBackup and clears it")]
    public bool IsReflectionBackupRequested;

    /// <summary>Meant to mark a true death. Seems unused: true deaths are counted in PlayerGameData DragonrotCount.</summary>
    [FieldOffset(0x89)]
    [Source("\"TrueDeath\" in the debug menu 7B9B80; saved and loaded, nothing was found that sets it")]
    public bool HasDiedTruly;

    /// <summary>Meant for the number of true deaths. Seems unused: true deaths are counted in PlayerGameData DragonrotCount.</summary>
    [FieldOffset(0x8C)]
    [Source("\"True Death Num\" in the debug menu 7B9B80; saved and loaded, nothing was found that raises it")]
    public int TrueDeathCount;

    /// <summary>Number of deaths of the character.</summary>
    [FieldOffset(0x90)]
    [Source("\"Death Num\" in the debug menu 7B9B80; the death script 69D310 adds one with Lua AddDeathCount (7B1850); saved")]
    public uint DeathCount;

    /// <summary>Character type to restore at the next map load, -1 for none.</summary>
    [FieldOffset(0x94)]
    [Source("7B2BB0 returns it for the player setup A73430; saved")]
    public int SavedCharacterType;

    /// <summary>The save was written in another player's world.</summary>
    [FieldOffset(0x98)]
    [Source("saved flag; 833C90 then asks for a full recovery and for the return when a save is loaded")]
    public bool IsReturnFromOtherWorldDue;

    /// <summary>The player is in a multiplayer session.</summary>
    [FieldOffset(0x99)]
    [Source("online step 1060670 stores the session test 8E4750 here, 7B3880 writes it to the save and 7B3450 reads it back")]
    public bool IsInOnlineSession;

    /// <summary>Play time of the character in milliseconds.</summary>
    [FieldOffset(0x9C)]
    [Source("7B1A00 adds the frame time, stopped at 999:59:59")]
    public uint PlayTime;

    /// <summary>Points for leaving multiplayer without ending the session.</summary>
    [FieldOffset(0xA0)]
    [Source("7B3450 adds 100 when the save was written during a session; 7B1890 takes 1 off every 10 seconds, 0 to 2000; saved")]
    public int DisconnectPenalty;

    /// <summary>Seconds since the last point was taken off.</summary>
    [FieldOffset(0xA4)]
    [Source("7B1890 counts it up to 10 before a point is taken from DisconnectPenalty")]
    public float DisconnectPenaltyTimer;

    /// <summary>Length of the current boss fight, in seconds.</summary>
    [FieldOffset(0xA8)]
    [Source("vtable of an embedded FD4::FD4Time, whose own fields aren't traced")]
    public nint BossFightTime;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss GameDataMan&lt;NS_SPRJ::GameDataMan&gt;+B0); set to 0.</summary>
    [FieldOffset(0xB0)]
    public float Unk_B0;

    /// <summary>A boss fight is running.</summary>
    [FieldOffset(0xB8)]
    [Source("\"in a boss fight\" in the debug menu 7B9B80; 7B17F0 sets it, 7B4480 clears it")]
    public bool IsBossFightActive;

    /// <summary>Number of partners when the boss fight started.</summary>
    [FieldOffset(0xBC)]
    [Source("\"number of partners at the start of the boss fight\" in the debug menu 7B9B80; 7B17F0 copies it from PartyMemberInfo; nothing else was found that reads it")]
    public int BossFightPartnerCount;

    /// <summary>Entity ID of the character whose boss gauge was shown last, -1 for none.</summary>
    [FieldOffset(0xC0)]
    [Source("67C7C0 stores the entity ID given to EMEVD 2003[11]; 7B4480 sets -1; nothing was found that reads it")]
    public int BossEntityId;

    /// <summary>Not named yet. Seen: returned by 7B21B0; set to argument rcx; set to 0.</summary>
    [FieldOffset(0xC4)]
    public uint Unk_C4;

    /// <summary>What protects the sen on this death: 0 nothing, 1 to 3 the kinds of special effect. Kinds 2 and 3 also use up a ring; left over from Dark Souls III.</summary>
    [FieldOffset(0xC8)]
    [Source("A30800 stores the kind of protection when the player dies; Lua GetDeathState 6899F0 returns it")]
    public int DeathPenaltyProtection;

    /// <summary>This death does not cost the player anything.</summary>
    [FieldOffset(0xCC)]
    [Source("A30800 sets it to \"a protection was found\"")]
    public bool HasDeathPenaltyProtection;

    /// <summary>One flag for each of the 5 net players: the player left the session in the regular way.</summary>
    [FieldOffset(0xCD)]
    [Source("Lua ReqularLeavePlayer sets one, 7B4450 clears it, 7B33F0 returns it")]
    public fixed bool HasLeftRegularly[5];

    /// <summary>Three counters of resurrections. Seem unused.</summary>
    [FieldOffset(0xD4)]
    [Source("\"revive counter [0]\" to \"[2]\" in the debug menu 7B9B80; saved and loaded, nothing was found that raises them")]
    public fixed int ReviveCounts[3];

    /// <summary>Version of the game the character was created with.</summary>
    [FieldOffset(0xE0)]
    [Source("\"version when the save was made\" in the debug menu 7B9B80; 7B04E0 sets it from the constant 7CA450; saved")]
    public int CreatedGameVersion;

    /// <summary>Version of the game that last wrote the save, up to a conversion.</summary>
    [FieldOffset(0xE4)]
    [Source("7B3880 sets it to the running version at each save while IsSingleGameVersion is set; \"original version before conversion\" in the debug menu 7B9B80")]
    public int SavedGameVersion;

    /// <summary>SavedGameVersion still follows the running version.</summary>
    [FieldOffset(0xE8)]
    [Source("\"sent the conversion log to the server\" in the debug menu 7B9B80; starts at 1; 7B3880 keeps SavedGameVersion up to date only while it is set; saved")]
    public bool IsSingleGameVersion;

    /// <summary>False when the save belongs to another account.</summary>
    [FieldOffset(0xF0)]
    [Source("7B3450 compares the 8-byte account ID in the save with the current user's, or sets it when IgnoreSaveOwner is on")]
    public bool IsSaveOwnerMatching;

    /// <summary>False when the save needs DLC that is not installed.</summary>
    [FieldOffset(0xF1)]
    [Source("7B3450 stores the result of the CSDlc check 1148A80 of the DLC list in the save")]
    public bool IsSaveDlcOwned;

    /// <summary>
    /// Allocator of the list of missing DLC.<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0xF8)]
    [Source("first member of the list, made by 7B04E0")]
    public nint MissingDlcAllocator;

    /// <summary>First entry of the list of DLC numbers the save needs that are not installed.</summary>
    [FieldOffset(0x100)]
    [Source("7B3450 empties the list and 1148A80 fills it; 7B4300 reads an entry")]
    public nint MissingDlcBegin;

    /// <summary>End of the list of missing DLC numbers.</summary>
    [FieldOffset(0x108)]
    [Source("7B2D00 counts the entries with it")]
    public nint MissingDlcEnd;

    /// <summary>End of the memory of the list.</summary>
    [FieldOffset(0x110)]
    [Source("7B04E0 reserves the memory")]
    public nint MissingDlcCapacityEnd;

    /// <summary>
    /// Allocator of the save data blocks.<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x118)]
    [Source("A94140 stores its argument here and builds three groups of save data blocks after it")]
    public nint SaveDataAllocator;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>What is written to the save: the character, the recorded replays, and the profile list with the options.</summary>
    [FieldOffset(0x128)]
    [Source("838330, 833640 and 7B45B0 use groups 0, 30 and 60 of three groups of 30 hex bytes")]
    public nint SaveDataGroups;

    /// <summary>Not named yet. Seen: compared with a calculation with GameDataMan&lt;NS_SPRJ::GameDataMan&gt;+128 SaveDataGroups; compared with GameDataMan&lt;NS_SPRJ::GameDataMan&gt;+128 SaveDataGroups; set to 0.</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>The last game was not ended through its menu.</summary>
    [FieldOffset(0x140)]
    [Source("loaded with the options by SaveDataOption A99E50 from GameMan IsQuitMarkMissing; 7B2D50 returns it")]
    public bool WasQuitMarkMissing;

    /// <summary>Account ID in the options file.</summary>
    [FieldOffset(0x148)]
    [Source("the load of the options A99E50 stores the account ID of the file (7B46D0)")]
    public long OptionsOwnerId;

    /// <summary>Seconds until the statistics may be reported again.</summary>
    [FieldOffset(0x150)]
    [Source("7B3880 reports the statistics when it is 0 and sets 180; 7B1A00 counts it down")]
    public float StatsReportDelay;

    /// <summary>Defeated enemies in the last report to the platform, -1 for none yet.</summary>
    [FieldOffset(0x154)]
    [Source("7B3880 compares it with PlayerGameData TotalKillCount and reports changes")]
    public int ReportedKillCount;

    /// <summary>Total sen in the last report to the platform, -1 for none yet.</summary>
    [FieldOffset(0x158)]
    [Source("7B3880 compares it with PlayerGameData TotalSen and reports changes")]
    public int ReportedTotalSen;

    /// <summary>Attack Power in the last report to the platform, -1 for none yet.</summary>
    [FieldOffset(0x15C)]
    [Source("7B3880 compares it with PlayerGameData EffectiveAttackPower and reports changes")]
    public int ReportedAttackPower;

    /// <summary>Debug option: NPC players get their own debug menu.</summary>
    [FieldOffset(0x160)]
    [Source("\"Use NPC Player Debug Menu\" in the debug menu 7B9B80")]
    public bool UseNpcPlayerDebugMenu;

    /// <summary>Debug option: the account ID in the save is not compared.</summary>
    [FieldOffset(0x161)]
    [Source("\"ignore the Steam ID check when a profile is loaded\" in the debug menu 7B9B80; 7B3450 skips the check")]
    public bool IgnoreSaveOwner;

    /// <summary>CharaInitParam ID last applied to the player, -1 for none.</summary>
    [FieldOffset(0x164)]
    [Source("\"ChrAsm information ID loaded last\" in the debug menu 7B9B80; 7B4100 stores it")]
    public int AppliedCharaInitId;
}
