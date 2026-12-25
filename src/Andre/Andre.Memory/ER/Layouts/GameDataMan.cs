using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GameDataMan. Its size isn't known: the struct ends at the last field found. Holds the player's data, the data of other players and NPC players, the options, and per-character counters that are stored in the save.</summary>
[GameClass("CS::GameDataMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x931)]
public unsafe struct GameDataMan
{
    /// <summary>
    /// Equipment collected so far, for the collection achievements.<br/>
    /// Points to a CS::TrophyEquipData<br/>
    /// </summary>
    [FieldOffset(0x0)]
    [Source("class name of the object created here")]
    public nint TrophyEquipData;

    [FieldOffset(0x8)]
    [Source("every read of the player's own data goes through it")]
    public PlayerGameData* PlayerGameData;

    /// <summary>Data of the other players in a session: 5 entries one after another.</summary>
    [FieldOffset(0x10)]
    [Source("array of 5 created together; indexed by player number 0 to 4")]
    public PlayerGameData* NetPlayerGameData;

    /// <summary>Not named yet. Seen: copied to GameDataMan&lt;CS::GameDataMan&gt;+10 NetPlayerGameData; copied to GameDataMan&lt;CS::GameDataMan&gt;+14 NetPlayerGameData+4; set to the result of 688870.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>State of the 5 net player slots, one byte each: 0 free, 15 fully received.</summary>
    [FieldOffset(0x20)]
    [Source("one byte for each of the 5 net players; a slot is free at 0 and ready at 15")]
    public nint NetPlayerSlotState;

    /// <summary>Array of 40 pointers to the data of NPC players, empty where unused.</summary>
    [FieldOffset(0x28)]
    [Source("debug text \"Player Game Data:NPC Player[%d]\"; 40 pointers, the first empty one is used")]
    public nint NpcPlayerGameData;

    [FieldOffset(0x30)]
    [Source("class name of the object created here; saved with the character")]
    public CSGaitemGameData* GaitemGameData;

    /// <summary>Tutorials already shown.</summary>
    [FieldOffset(0x38)]
    [Source("class name of the object created here; saved with the character")]
    public CSTutorialData* TutorialData;

    /// <summary>True when the player has lost runes lying somewhere.</summary>
    [FieldOffset(0x40)]
    [Source("saved flag that guards BloodstainInfo; read by CSEventBloodStainCtrl")]
    public bool HasBloodstain;

    /// <summary>Data of the player's bloodstain (lost runes).</summary>
    [FieldOffset(0x48)]
    [Source("40h bytes, saved only when HasBloodstain is set")]
    public nint BloodstainInfo;

    /// <summary>Game options of the profile, one byte each.</summary>
    [FieldOffset(0x58)]
    [Source("read by all option getters; one byte per setting")]
    public nint GameOptions;

    /// <summary>Menu state shared by all characters.</summary>
    [FieldOffset(0x60)]
    [Source("class name of the object created here")]
    public CSMenuSystemSaveLoad* MenuSystemSaveLoad;

    /// <summary>Menu state of the character: world map state, markers and bookmarks.</summary>
    [FieldOffset(0x68)]
    [Source("class name of the object created here")]
    public CSMenuProfileSaveLoad* MenuProfileSaveLoad;

    /// <summary>Points to a CS::CSKeyConfigSaveLoad</summary>
    [FieldOffset(0x70)]
    [Source("class name of the object created here")]
    public nint KeyConfigSaveLoad;

    /// <summary>
    /// Summaries of the character slots shown in the load menu.<br/>
    /// Points to a CS::ProfileSummary<br/>
    /// </summary>
    [FieldOffset(0x78)]
    [Source("class name of the object created here")]
    public nint ProfileSummary;

    /// <summary>Graphics options of the PC version.</summary>
    [FieldOffset(0x80)]
    [Source("class name of the object created here")]
    public PcOptionData* PcOptionData;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x88)]
    public uint Unk_88;

    /// <summary>True when all status ailments are cured at the next spawn.</summary>
    [FieldOffset(0x8C)]
    [Source("saved flag; the next player setup cures all status ailments and clears it")]
    public bool IsStatusCureRequested;

    /// <summary>True when the player is healed fully at the next spawn.</summary>
    [FieldOffset(0x8D)]
    [Source("saved flag; the next player setup restores HP, FP and stamina and clears it")]
    public bool IsFullHealRequested;

    /// <summary>True when the player gets the PlayerCommonParam systemEnchant_BigRune effect at the next revive.</summary>
    [FieldOffset(0x8E)]
    [Source("state 327 sets it, rune arc activation clears it; the revive script then applies PlayerCommonParam.systemEnchant_BigRune if no rune arc is active; saved")]
    public bool IsBigRuneEnchantPending;

    /// <summary>The next map start gives the player the invasion item that comes with a Great Rune.</summary>
    [FieldOffset(0x8F)]
    [Source("AFAE50 gives the goods of GameSystemCommonParam.bigRuneGreaterDemonBreakInGoodsId through 255190, then clears it")]
    public bool IsBigRuneInvasionItemPending;

    /// <summary>The next map start gives the player the item for invading again.</summary>
    [FieldOffset(0x90)]
    [Source("AFAE50 gives the re-invasion goods through 2553F0, then clears it")]
    public bool IsRebreakInItemPending;

    /// <summary>Number of deaths of the character.</summary>
    [FieldOffset(0x94)]
    [Source("goes up by 1 in the death and restart script; saved; sent in the play log next to the play time")]
    public uint DeathCount;

    /// <summary>Character type to restore at the next map load, -1 for none.</summary>
    [FieldOffset(0x98)]
    [Source("saved copy of the character type; put back into PlayerGameData when the map is set up, then reset")]
    public int SavedCharacterType;

    /// <summary>SavedCharacterType holds a value that still has to be put back.</summary>
    [FieldOffset(0x9C)]
    [Source("256BB0 puts SavedCharacterType back only when it is set, 67D070 clears it")]
    public bool HasSavedCharacterType;

    /// <summary>The player is in a multiplayer session.</summary>
    [FieldOffset(0x9D)]
    [Source("CSNetworkFlowStep online mode stores the multiplayer session test, saved with the game")]
    public bool IsInOnlineSession;

    /// <summary>Play time of the character in milliseconds.</summary>
    [FieldOffset(0xA0)]
    [Source("frame time added every frame, stopped at 999:59:59")]
    public uint PlayTime;

    /// <summary>Points for leaving multiplayer without ending the session.</summary>
    [FieldOffset(0xA4)]
    [Source("inferred: goes up by 100 when the save is loaded with the session flag at 9D set, down by 1 every 10 seconds, 0 to 2000; saved")]
    public int DisconnectPenalty;

    /// <summary>Seconds since the last point was taken off.</summary>
    [FieldOffset(0xA8)]
    [Source("reaches 10 before a point is taken from DisconnectPenalty")]
    public float DisconnectPenaltyTimer;

    /// <summary>Length of the current boss fight, in seconds.</summary>
    [FieldOffset(0xB0)]
    [Source("runs while IsBossFightActive is set; reported with the boss result")]
    public FD4Time BossFightTime;

    /// <summary>True while a boss health bar is active.</summary>
    [FieldOffset(0xC0)]
    [Source("set when EMEVD 2003[11] shows a boss health bar, cleared when the boss is beaten or the player dies")]
    public bool IsBossFightActive;

    /// <summary>Not named yet. Seen: returned by 78A5F0; set through 78AA30 to std::_Func_impl_no_alloc&lt;&lt;lambda_7f6a63fe7fa588c5e0d9470273d5e334&gt;,void&gt;+169, by 7E3860; set to argument rcx.</summary>
    [FieldOffset(0xC1)]
    public byte Unk_C1;

    /// <summary>Not named yet. Seen: returned by 78A7D0; set to argument rcx.</summary>
    [FieldOffset(0xC2)]
    public byte Unk_C2;

    /// <summary>Not named yet. Seen: returned by 78A6B0; set through 78AB00 to std::_Func_impl_no_alloc&lt;&lt;lambda_7f6a63fe7fa588c5e0d9470273d5e334&gt;,void&gt;+16A, by 7E3860; set through 78AB00 to CharMakeMenuListItemParam.value, by 78AC30.</summary>
    [FieldOffset(0xC3)]
    public byte Unk_C3;

    /// <summary>Number of the party taken when the boss fight started.</summary>
    [FieldOffset(0xC4)]
    [Source("255AB0 copies it from the party data with IsBossFightActive, 257C90 resets it, A31AF0 writes it in the play log")]
    public int BossFightPartyNumber;

    /// <summary>Entity ID of the current boss, 0 for none.</summary>
    [FieldOffset(0xC8)]
    [Source("entity ID given to EMEVD 2003[11] Display Boss Health Bar")]
    public int BossEntityId;

    /// <summary>NpcParam ID of the current boss.</summary>
    [FieldOffset(0xCC)]
    [Source("NpcParam ID of the character given to EMEVD 2003[11]")]
    public int BossNpcParamId;

    /// <summary>What protects the runes on this death: 0 nothing, 1 event restriction, 2 Sacrificial Twig, 3 crystal tear.</summary>
    [FieldOffset(0xD4)]
    [Source("State Info trace of the player's death; read by the restart script")]
    public int DeathPenaltyProtection;

    /// <summary>True when this death does not cost the runes.</summary>
    [FieldOffset(0xD8)]
    [Source("set to \"DeathPenaltyProtection is not 0\" on death")]
    public bool HasDeathPenaltyProtection;

    /// <summary>The restart after a death plays the other start animation.</summary>
    [FieldOffset(0xD9)]
    [Source("death restart 59FB20 reads it through 256B70 and uses event 50 instead of 5")]
    public bool HasOtherDeathStart;

    /// <summary>Version of the game the character was created with, not the running version.</summary>
    [FieldOffset(0xE0)]
    [Source("set from the version constant of the exe on creation, replaced by the saved value on load and written back unchanged")]
    public int CreatedGameVersion;

    /// <summary>Version of the game that last wrote the save, up to the first load by a different version; not updated after that.</summary>
    [FieldOffset(0xE4)]
    [Source("set to the running version at each save while IsSingleGameVersion is set; compared with the running version on load")]
    public int SavedGameVersion;

    /// <summary>True while the character has only been played with one version of the game.</summary>
    [FieldOffset(0xE8)]
    [Source("starts at 1, saved; cleared on load when SavedGameVersion is not the running version")]
    public bool IsSingleGameVersion;

    /// <summary>False when the save belongs to another account.</summary>
    [FieldOffset(0xF0)]
    [Source("compares the 8-byte account ID in the save with the current user's")]
    public bool IsSaveOwnerMatching;

    /// <summary>False when the save needs DLC that is not installed.</summary>
    [FieldOffset(0xF1)]
    [Source("result of the CSDlc check of the DLC list in the save")]
    public bool IsSaveDlcOwned;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0xF8)]
    [Source("first member of the vector at 100")]
    public nint MissingDlcAllocator;

    /// <summary>First entry of the list of DLC numbers the save needs that are not installed.</summary>
    [FieldOffset(0x100)]
    [Source("the CSDlc check adds each DLC number the save lists and InstalledDlc does not have; the load menu reads one entry for its message")]
    public nint MissingDlcBegin;

    /// <summary>End of the list of missing DLC numbers.</summary>
    [FieldOffset(0x108)]
    [Source("end of the list the load menu reads")]
    public nint MissingDlcEnd;

    [FieldOffset(0x110)]
    [Source("end of the memory of the vector at 100")]
    public nint MissingDlcCapacityEnd;

    /// <summary>True while the player is penalized for bad connections; not used by the retail params.</summary>
    [FieldOffset(0x118)]
    [Source("State Info 317 trace: set when the net penalty points reach the limit")]
    public bool IsNetPenalized;

    /// <summary>A session with other players has started and hasn't ended normally yet. Kept in the save.</summary>
    [FieldOffset(0x119)]
    [Source("set by 1CF4B0 at the start of a session with players, read on load by 1CF180")]
    public bool IsNetSessionUnfinished;

    /// <summary>Network penalty points.</summary>
    [FieldOffset(0x11A)]
    [Source("State Info 317 trace: GameSystemCommonParam netPenaltyPoint values are added here")]
    public ushort NetPenaltyPoints;

    /// <summary>Time left of the network penalty, in seconds.</summary>
    [FieldOffset(0x11C)]
    [Source("State Info 317 trace: starts at netPenaltyForgiveItemLimitTime")]
    public float NetPenaltyTime;

    /// <summary>Number of finished playthroughs (0 for the first journey).</summary>
    [FieldOffset(0x120)]
    [Source("goes up by 1 when New Game Plus starts, at most 9999; selects the ClearCountCorrectParam row; saved")]
    public int ClearCount;

    /// <summary>Random slot that decides which random enemies appear.</summary>
    [FieldOffset(0x124)]
    [Source("rolled 0 to 99 for each playthrough; RandomAppearParam trace; saved")]
    public int RandomAppearSlot;

    /// <summary>Clear count of the host's world.</summary>
    [FieldOffset(0x128)]
    [Source("received from the host; used in place of ClearCount in the host's world")]
    public int HostClearCount;

    /// <summary>Random enemy slot of the host's world.</summary>
    [FieldOffset(0x12C)]
    [Source("received from the host together with HostClearCount")]
    public int HostRandomAppearSlot;

    /// <summary>The player's own clear count while in another world.</summary>
    [FieldOffset(0x130)]
    [Source("copy of ClearCount kept while the host's is used; written to the save instead of it")]
    public int OwnClearCount;

    /// <summary>The player's own random enemy slot while in another world.</summary>
    [FieldOffset(0x134)]
    [Source("copy of RandomAppearSlot kept while the host's is used")]
    public int OwnRandomAppearSlot;

    /// <summary>True when HostClearCount waits to be used.</summary>
    [FieldOffset(0x138)]
    [Source("set when the host's values arrive, cleared once they are used")]
    public bool HasHostClearCount;

    /// <summary>True while ClearCount holds the host's value.</summary>
    [FieldOffset(0x139)]
    [Source("set when the host's values replace the player's own")]
    public bool IsUsingHostClearCount;

    /// <summary>Debug menu object for the player data.</summary>
    [FieldOffset(0x140)]
    [Source("inferred: made with the texts \"Player Game Data\" of the debug menu")]
    public nint DebugMenu;

    /// <summary>CharaInitParam ID last applied to the player.</summary>
    [FieldOffset(0x14C)]
    [Source("debug text \"Game.InitEquipParamId\" is the default")]
    public int AppliedCharaInitId;

    /// <summary>Fixed random enemy slot, -1 to roll one.</summary>
    [FieldOffset(0x150)]
    [Source("used as RandomAppearSlot when not negative")]
    public int RandomAppearSlotOverride;

    /// <summary>Not named yet. Seen: returned by 787B40; passed as rcx to 24E3D0.</summary>
    [FieldOffset(0x8D0)]
    public ulong Unk_8D0;

    /// <summary>Not named yet. Seen: used in mulss with GameDataMan&lt;CS::GameDataMan&gt;+101 MissingDlcBegin+1.</summary>
    [FieldOffset(0x924)]
    public float Unk_924;

    /// <summary>Not named yet. Seen: used in add with a calculation with GameDataMan&lt;CS::GameDataMan&gt;+101 MissingDlcBegin+1.</summary>
    [FieldOffset(0x928)]
    public byte Unk_928;

    /// <summary>Not named yet. Seen: used in mulss with GameDataMan&lt;CS::GameDataMan&gt;+102 MissingDlcBegin+2.</summary>
    [FieldOffset(0x92C)]
    public float Unk_92C;

    /// <summary>Not named yet. Seen: used in add with a calculation with GameDataMan&lt;CS::GameDataMan&gt;+102 MissingDlcBegin+2.</summary>
    [FieldOffset(0x930)]
    public byte Unk_930;
}
