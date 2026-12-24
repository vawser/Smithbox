using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::GameDataMan. Holds the player's data, the data of other players and NPC players, the options, statistics, rewards and the state of the current expedition.</summary>
[GameClass("CS::GameDataMan", Size = 0x458)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x458)]
public unsafe struct GameDataMan
{
    /// <summary>
    /// Equipment collected so far, for the achievements.<br/>
    /// Points to a CS::TrophyEquipData<br/>
    /// </summary>
    [FieldOffset(0x0)]
    [Source("1FA740 creates it (215650)")]
    public nint TrophyEquipData;

    [FieldOffset(0x8)]
    [Source("every read of the player's own data goes through it")]
    public PlayerGameData* PlayerGameData;

    /// <summary>Data of the two other players of a session, one after another.</summary>
    [FieldOffset(0x10)]
    [Source("1FA740 creates 2 (text \"Net Player No:%d\"); 1FE530 allows index 0 and 1")]
    public PlayerGameData* NetPlayerGameData;

    /// <summary>What was received for each of the two net players, one byte each: 0 for a free slot, 31 when everything has arrived.</summary>
    [FieldOffset(0x18)]
    [Source("2 bytes, one per net player; 200AA0 sets bits, 1Fh is ready, 0 is free")]
    public nint NetPlayerSlotState;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    /// <summary>Array of 40 pointers to the data of NPC players, empty where unused.</summary>
    [FieldOffset(0x28)]
    [Source("1FA740 creates 40 pointers; text \"Player Game Data:NPC Player[%d]\"")]
    public nint NpcPlayerGameData;

    /// <summary>Items the player has obtained before.</summary>
    [FieldOffset(0x30)]
    [Source("1FA740 creates it; 1F0160 marks items in it")]
    public CSGaitemGameData* GaitemGameData;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Record of the running expedition and the history of finished ones.</summary>
    [FieldOffset(0x40)]
    [Source("1FA740 creates it (20F3F0); C3D3A0 updates it during an expedition")]
    public ResultGameData* ResultGameData;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Statistics of each Nightfarer.</summary>
    [FieldOffset(0x50)]
    [Source("1FA740 creates it; 2034F0 counts per PlayerGameData HeroId")]
    public CSHeroData* HeroData;

    /// <summary>
    /// Progress of the main story.<br/>
    /// Points to a CS::CSMainScenarioData<br/>
    /// </summary>
    [FieldOffset(0x58)]
    [Source("1FA740 creates it (1E6530)")]
    public nint MainScenarioData;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Progress of side stories.</summary>
    [FieldOffset(0x68)]
    [Source("1FA740 creates it (ctor 1ED5F0, vtable 1ED6F0)")]
    public CSSubstoryData* SubstoryData;

    /// <summary>Progress of the Remembrance missions.</summary>
    [FieldOffset(0x70)]
    [Source("1E78F0 state by mission ID, read by EcTestMissionState; 1E7510 reads MissionManagementParam")]
    public nint MissionData;

    /// <summary>Wins against each Nightlord.</summary>
    [FieldOffset(0x78)]
    [Source("1FA740 creates it; 1EDFF0 counts a win per boss")]
    public CSTargetBossStatisticsData* TargetBossStatistics;

    /// <summary>Entries unlocked in the archive.</summary>
    [FieldOffset(0x80)]
    [Source("1FA740 creates it")]
    public CSArchiveUnlockedData* ArchiveUnlockedData;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Game options of the profile, one byte each.</summary>
    [FieldOffset(0x98)]
    [Source("1FA740 allocates 140h bytes; the option getters read one byte per setting")]
    public nint GameOptions;

    /// <summary>Menu state shared by all characters.</summary>
    [FieldOffset(0xA0)]
    [Source("1FA740 creates it")]
    public CSMenuSystemSaveLoad* MenuSystemSaveLoad;

    /// <summary>Menu state of the character.</summary>
    [FieldOffset(0xA8)]
    [Source("1FA740 creates it")]
    public CSMenuProfileSaveLoad* MenuProfileSaveLoad;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>
    /// Summaries of the character slots shown in the load menu.<br/>
    /// Points to a CS::ProfileSummary<br/>
    /// </summary>
    [FieldOffset(0xB8)]
    [Source("1FA740 creates it")]
    public nint ProfileSummary;

    /// <summary>
    /// Graphics options of the PC version.<br/>
    /// Points to a CS::PcOptionData<br/>
    /// </summary>
    [FieldOffset(0xC0)]
    [Source("1FA740 creates it")]
    public nint PcOptionData;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>0 Roundtable Hold, 1 tutorial, 2 expedition, 3 a place reached by an event warp, 4 title and character select.</summary>
    [FieldOffset(0xD8)]
    [Source("EcTestGameMode compares it (1FE1C0); 0 set by 201040, 1 by 200AF0, 4 by MoveMapListStep")]
    public byte GameMode;

    /// <summary>Game mode asked for next, with the values of GameMode.</summary>
    [FieldOffset(0xD9)]
    [Source("EcTestRequestGameMode (5A8780) reads it through 1FE9D0")]
    public byte RequestedGameMode;

    /// <summary>Kind of expedition: 0 normal, 2 Deep of Night, 3 none. 1 has reward rows of its own.</summary>
    [FieldOffset(0xDA)]
    [Source("EcTestPlayMode reads it through 1FE740; 1FD620 picks the reward row by it")]
    public byte PlayMode;

    /// <summary>Kind of expedition asked for next, with the values of PlayMode.</summary>
    [FieldOffset(0xDB)]
    [Source("C27870 reads it through 1FE9F0 and copies it to PlayMode when an expedition starts")]
    public byte RequestedPlayMode;

    /// <summary>Whether the expedition is played alone or with others.</summary>
    [FieldOffset(0xDC)]
    [Source("EcTestMultiplayState reads it through 1FE4F0; C27870 sets 1 outside expeditions")]
    public byte MultiplayState;

    /// <summary>Multiplayer state asked for next.</summary>
    [FieldOffset(0xDD)]
    [Source("EcTestRequestMultiplayState; copied to DC")]
    public byte RequestedMultiplayState;

    /// <summary>Phase of the expedition from 0 to 4, 5 when none of the phase flags is set.</summary>
    [FieldOffset(0xDE)]
    [Source("203250 (UpdatePlayPhase) sets it from event flags 7500, 7501, 7505, 7506 and 7510")]
    public byte PlayPhase;

    /// <summary>Nightlord of the expedition, as a NightBossMenuParam row, 255 for none.</summary>
    [FieldOffset(0xDF)]
    [Source("EcTestTargetBoss; NightBossMenuParam row; 1FEA90")]
    public byte TargetBoss;

    /// <summary>True when the Everdark Sovereign version of the Nightlord is fought.</summary>
    [FieldOffset(0xE0)]
    [Source("1FEBB0; E7D910 adds 10 to the NightBossMenuParam row when set")]
    public bool IsEverdarkSovereign;

    /// <summary>Section of the Remembrance the player is in, 0 for none.</summary>
    [FieldOffset(0xE2)]
    [Source("EcTestIsCurrentScenarioSection (5A2D20) compares it through 1FE100; saved")]
    public ushort ScenarioSection;

    /// <summary>True when all status ailments are cured at the next spawn.</summary>
    [FieldOffset(0xE4)]
    [Source("C38780 calls 670110 when set, then clears it; saved")]
    public bool IsStatusCureRequested;

    /// <summary>True when the player's equipment and its effects are set up again at the next spawn.</summary>
    [FieldOffset(0xE6)]
    [Source("C389E9 calls 670070 when set, then clears it; set by 200AF0 and 201040")]
    public bool IsEquipResetRequested;

    /// <summary>True when the message about lost levels still has to be shown.</summary>
    [FieldOffset(0xE7)]
    [Source("729200 sets it when a death takes levels; C3F5E0 shows the message and clears it")]
    public bool IsLevelLossMessagePending;

    [FieldOffset(0xE8)]
    public byte Unk_E8;

    /// <summary>True while an expedition is running.</summary>
    [FieldOffset(0xE9)]
    [Source("set when GameMode is 2 at the start, cleared by 201040 and GameClearOrOver (C322E0)")]
    public bool IsExpeditionRunning;

    /// <summary>Number of deaths of the character.</summary>
    [FieldOffset(0xEC)]
    [Source("1FD5D0 counts up in 6AE1F0; saved; sent in the play log next to the play time")]
    public uint DeathCount;

    /// <summary>Character type to restore at the next map load, -1 for none.</summary>
    [FieldOffset(0xF0)]
    [Source("saved copy of the character type, valid from -1 to 23; put back when the map is set up")]
    public int SavedCharacterType;

    [FieldOffset(0xF4)]
    public byte Unk_F4;

    /// <summary>Play time of the character in milliseconds.</summary>
    [FieldOffset(0xF8)]
    [Source("frame time added every frame, stopped at 999:59:59; 1FE760 divides by 1000")]
    public uint PlayTime;

    [FieldOffset(0xFC)]
    public byte Unk_FC;

    [FieldOffset(0x100)]
    public uint Unk_100;

    /// <summary>What protects the runes on this death, 0 for nothing.</summary>
    [FieldOffset(0x104)]
    [Source("set on death next to 108; read by the restart script 5C2770")]
    public int DeathPenaltyProtection;

    /// <summary>True when this death does not cost the runes.</summary>
    [FieldOffset(0x108)]
    [Source("set to \"DeathPenaltyProtection is not 0\" on death")]
    public bool HasDeathPenaltyProtection;

    [FieldOffset(0x109)]
    public byte Unk_109;

    /// <summary>Version of the game the character was created with, not the running version.</summary>
    [FieldOffset(0x10C)]
    [Source("1FA740 sets it from a constant of the exe; saved")]
    public int CreatedGameVersion;

    /// <summary>Version of the game that last wrote the save, up to the first load by a different version.</summary>
    [FieldOffset(0x110)]
    [Source("201F90 writes the running version while 114 is set; 2000D0 compares it on load")]
    public int SavedGameVersion;

    /// <summary>True while the character has only been played with one version of the game.</summary>
    [FieldOffset(0x114)]
    [Source("starts at 1; 2000D0 clears it when SavedGameVersion is not the running version")]
    public bool IsSingleGameVersion;

    /// <summary>False when the save belongs to another account.</summary>
    [FieldOffset(0x11C)]
    [Source("2001C0 compares the account ID in the save with the current user's")]
    public bool IsSaveOwnerMatching;

    /// <summary>False when the save needs DLC that is not installed.</summary>
    [FieldOffset(0x11D)]
    [Source("200120 stores the result of the CSDlc check F4ADB0")]
    public bool IsSaveDlcOwned;

    /// <summary>
    /// Allocator of the list of missing DLC numbers.<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x120)]
    [Source("1FA740; frees the list after it")]
    public nint MissingDlcAllocator;

    /// <summary>First entry of the list of DLC numbers the save needs that are not installed.</summary>
    [FieldOffset(0x128)]
    [Source("the CSDlc check in 1FED40 adds the DLC numbers the save lists and that are not installed")]
    public nint MissingDlcBegin;

    /// <summary>End of the list of missing DLC numbers.</summary>
    [FieldOffset(0x130)]
    [Source("end of the same list, moved when 1FED40 adds an entry")]
    public nint MissingDlcEnd;

    [FieldOffset(0x138)]
    [Source("end of the memory of the same list, freed in 1FB7B0")]
    public nint MissingDlcCapacityEnd;

    /// <summary>True while the player is penalized for bad connections.</summary>
    [FieldOffset(0x140)]
    [Source("set when NetPenaltyPoints reaches the limit")]
    public bool IsNetPenalized;

    [FieldOffset(0x141)]
    public byte Unk_141;

    /// <summary>Network penalty points.</summary>
    [FieldOffset(0x142)]
    [Source("GameSystemCommonParam netPenaltyPoint values are added")]
    public ushort NetPenaltyPoints;

    /// <summary>Time left of the network penalty, in seconds.</summary>
    [FieldOffset(0x144)]
    [Source("starts at netPenaltyForgiveItemLimitTime")]
    public float NetPenaltyTime;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x158)]
    public byte Unk_158;

    [FieldOffset(0x159)]
    public byte Unk_159;

    [FieldOffset(0x15A)]
    public byte Unk_15A;

    /// <summary>Random slot that decides which random enemies appear.</summary>
    [FieldOffset(0x15C)]
    [Source("200230 rolls 0 to 99 for each expedition")]
    public int RandomAppearSlot;

    /// <summary>Event flag of the shop stock chosen for this expedition.</summary>
    [FieldOffset(0x160)]
    [Source("200230 picks a flag from GameSystemCommonParam shopVariationStartFlag to shopVariationEndFlag; 200480 turns it on")]
    public int ShopVariationFlagId;

    [FieldOffset(0x164)]
    public uint Unk_164;

    /// <summary>Statistics of the character over all expeditions.</summary>
    [FieldOffset(0x168)]
    [Source("1FEA80 returns it to the statistics page 89F440; saved")]
    public ExpeditionStatistics Statistics;

    /// <summary>Rewards collected for the current expedition.</summary>
    [FieldOffset(0x368)]
    [Source("1FB320, 1FD180 and 1FD620")]
    public ExpeditionRewards Rewards;

    [FieldOffset(0x3D8)]
    public ulong Unk_3D8;

    /// <summary>First entry of the rewards shown on the result screen.</summary>
    [FieldOffset(0x3E0)]
    [Source("1FDAB0 clears and fills the list")]
    public nint RewardViewItemsBegin;

    /// <summary>End of the rewards shown on the result screen.</summary>
    [FieldOffset(0x3E8)]
    [Source("1FDAB0")]
    public nint RewardViewItemsEnd;

    [FieldOffset(0x3F0)]
    public ulong Unk_3F0;

    [FieldOffset(0x3F8)]
    public Vector4 Unk_3F8;

    [FieldOffset(0x440)]
    public ulong Unk_440;

    /// <summary>CharaInitParam ID last applied to the player.</summary>
    [FieldOffset(0x44C)]
    [Source("1FA740 sets the default 9000; debug text \"Game.InitEquipParamId\"")]
    public int AppliedCharaInitId;

    /// <summary>Fixed random enemy slot, -1 to roll one.</summary>
    [FieldOffset(0x450)]
    [Source("200230 uses it for RandomAppearSlot when not negative")]
    public int RandomAppearSlotOverride;
}
