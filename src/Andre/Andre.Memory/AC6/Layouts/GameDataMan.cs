using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::GameDataMan. The character's save data and what belongs to it: player data of this player and of the others, parts and missions unlocked, records, options and play time.</summary>
[GameClass("CS::GameDataMan", Size = 0x188)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x188)]
public unsafe struct GameDataMan
{
    /// <summary>Parts counted for the collection achievements.</summary>
    [FieldOffset(0x0)]
    [Source("constructor 479C30 creates it with 499E30; save section TrophyEquipData")]
    public nint TrophyEquipData;

    /// <summary>Data of the local player.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 479C30; menu, shop and mission code reads the local player's data through it")]
    public PlayerGameData* PlayerGameData;

    /// <summary>Data of the other players in a session: 16 entries one after another.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 479C30 creates 16 in a row, 47CB60 multiplies the player number (0 to 15) by the size 16A0")]
    public PlayerGameData* NetPlayerGameData;

    /// <summary>State of the 16 net player slots, one byte each: 0 for a free slot, else four bits for the steps of taking the player over, 15 when all are done.</summary>
    [FieldOffset(0x18)]
    [Source("47ECC0 sets bit 0 of a player's byte, 481E90 bit 1, 481E60 bit 2, 47FAD0 bit 3; 47DAF0 tests for 0F, 4829B0 prints them")]
    public nint NetPlayerSlotState;

    /// <summary>State of the slots of the 16 team players, one byte each, 0 for a free slot.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 479C30 clears 16 bytes here one by one; the debug text of 4829B0 prints them as \"PlayerGameData(Team)\" beside the list of NetPlayerSlotState")]
    public fixed byte TeamPlayerSlotState[16];

    /// <summary>Array of 40 pointers to the data of NPC players.</summary>
    [FieldOffset(0x30)]
    [Source("constructor 479C30 allocates 40 pointers")]
    public nint NpcPlayerGameData;

    /// <summary>What the player has unlocked.</summary>
    [FieldOffset(0x38)]
    [Source("constructor 479C30 creates it with 128AF50; save section Unlock")]
    public UnlockData* UnlockData;

    /// <summary>Parts that the shop and the garage offer.</summary>
    [FieldOffset(0x40)]
    [Source("constructor 479C30 creates it with 4329F0; 434FC0 fills it from EquipmentLineupParam; save section EquipmentLineup")]
    public EquipmentLineup* EquipmentLineup;

    /// <summary>Records of the missions played.</summary>
    [FieldOffset(0x48)]
    [Source("constructor 479C30 creates it with 43EAF0; save section MissionRecord")]
    public MissionRecord* MissionRecord;

    /// <summary>Best result for each mission: 3 pointers to lists, for normal missions, hard mode and training.</summary>
    [FieldOffset(0x50)]
    [Source("constructor 479C30 creates it with 43C5D0; 10D3C20 picks one of its 3 lists by mission type and hard mode and names it GetMissionAchievement; save section MissionAchieve")]
    public MissionAchievements* MissionAchievements;

    /// <summary>Progress in the arena against AI opponents.</summary>
    [FieldOffset(0x58)]
    [Source("constructor 479C30 creates it with 445C40; save section NpcArena")]
    public NpcArena* NpcArena;

    /// <summary>Contribution points the player earned with the companies.</summary>
    [FieldOffset(0x60)]
    [Source("constructor 479C30 creates it with 481EE0; used by CSCompanyContributionService (9906A0, 991270); save section Contribution")]
    public Contribution* Contribution;

    /// <summary>Tokens (PartsTokenParam) the player earned in missions. They raise the mercenary rank.</summary>
    [FieldOffset(0x68)]
    [Source("constructor 479C30 creates it with 479B90; used by CSPartsTokenService (1199B60, 119A400); save section PartsToken")]
    public PartsTokens* PartsTokens;

    /// <summary>Backgrounds and other parts of the name plate the player owns.</summary>
    [FieldOffset(0x70)]
    [Source("constructor 479C30 creates it with 441A60; its debug menu 441EC0 lists NamePlateParam rows to add and remove; save section NamePlateParts")]
    public nint NameplateParts;

    /// <summary>Tutorials the player has seen.</summary>
    [FieldOffset(0x78)]
    [Source("constructor 479C30 creates it with 436BC0; save section Tutorial")]
    public nint TutorialData;

    /// <summary>Tutorials seen since the save was loaded.</summary>
    [FieldOffset(0x80)]
    [Source("constructor 479C30 creates a second object of the class of TutorialData; cleared at each load and not saved")]
    public nint SessionTutorialData;

    /// <summary>ID of the current story mission.</summary>
    [FieldOffset(0x88)]
    [Source("47E840 sets the first mission 9001 for a new game, 5068D0 compares it with MissionParam mstID, B98430 saves it")]
    public int StoryMissionId;

    /// <summary>Not named yet. Seen: returned by 47DBE0; set to argument rcx; set to 0.</summary>
    [FieldOffset(0x8C)]
    public byte Unk_8C;

    /// <summary>Leftover place of a bloodstain. The game only clears it.</summary>
    [FieldOffset(0x90)]
    [Source("47BE70 clears its positions and IDs")]
    public nint BloodstainPosition;

    /// <summary>Not named yet. Seen: returned by 47C970; set to -1.</summary>
    [FieldOffset(0x98)]
    public uint Unk_98;

    /// <summary>Not named yet. Seen: returned by 47DBF0; set to argument rcx; set to 0.</summary>
    [FieldOffset(0x9C)]
    public byte Unk_9C;

    /// <summary>Leftover second place of a bloodstain. The game only clears it.</summary>
    [FieldOffset(0xA0)]
    [Source("47BE70 clears it when it exists")]
    public nint SecondBloodstainPosition;

    /// <summary>The options from the settings menu.</summary>
    [FieldOffset(0xA8)]
    [Source("constructor 479C30 creates it with 489310; 4893F0 fills it with the defaults of the settings Game.Option")]
    public GameOptions* GameOptions;

    /// <summary>Not named yet. Seen: points to an object: reads its +C (UInt32); points to an object: reads its +C (UInt8); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>
    /// Short description of the save for the title screen.<br/>
    /// Points to a CS::ProfileSummary<br/>
    /// </summary>
    [FieldOffset(0xB8)]
    [Source("constructor 479C30 creates it with 495A80; 47D730 hands it to the title and save code")]
    public nint ProfileSummary;

    /// <summary>The save file with the player's own colors.</summary>
    [FieldOffset(0xC0)]
    [Source("constructor 497F30 makes it for save file type 1, named \"ユーザーカラー\"; getter 47D160")]
    public nint UserColorsFile;

    /// <summary>The five tabs with saved ACs as a whole. The files themselves are at AssemblyTabFiles.</summary>
    [FieldOffset(0xC8)]
    [Source("constructor 4962C0; its text at 496660 names it CSProfSharedAssemData; getter 47CCD0")]
    public nint AssemblyTabsData;

    /// <summary>Addresses of the 5 tabs with saved AC assemblies. Each has its own save file.</summary>
    [FieldOffset(0xD0)]
    [Source("constructor 479C30 creates 5 with 496300 for the save file types 2 to 6; getter 47CDF0 takes the number")]
    public fixed ulong AssemblyTabFiles[5];

    /// <summary>The save file with the logs of online battles.</summary>
    [FieldOffset(0xF8)]
    [Source("constructor 479C30 creates it with 4976D0 for save file type 8; getter 47CF20 for 496D60 and the menu EA9C00")]
    public nint BattleLogFile;

    /// <summary>The save file that keeps the downloaded regulation.</summary>
    [FieldOffset(0x100)]
    [Source("constructor 479C30 creates it with 497E70 for save file type 10; getter 47D040 for DE2C80")]
    public nint RegulationFile;

    /// <summary>The player starts the next map completely restored.</summary>
    [FieldOffset(0x108)]
    [Source("47E840 sets it for a new game, B05860 and 111B960 at other fresh starts; STEP 1272F90 then refills the player through B6B530, resets the HUD gauges and clears it; saved by 47B680")]
    public bool IsPlayerResetRequested;

    /// <summary>The player is in a multiplayer session.</summary>
    [FieldOffset(0x111)]
    [Source("14EA410 sets it when other players are in the session (1150790), B97FB0 clears it; 47B970 adds 100 to DisconnectPoints when the save was written with it set; 47B680 saves it")]
    public bool IsInOnlineSession;

    /// <summary>Play time of the character in milliseconds, at most 999:59:59.</summary>
    [FieldOffset(0x114)]
    [Source("47C1C0 adds the frame time and stops at D693A018; the debug text of 4829B0 prints it as \"Play Time\"")]
    public uint PlayTime;

    /// <summary>Points for sessions that ended by a lost connection, 0 to 2000.</summary>
    [FieldOffset(0x118)]
    [Source("47BDB0 adds and limits to 2000, 47C140 takes 1 off every 10 seconds; the debug text of 4829B0 calls it \"LanCutPoint\"; saved")]
    public int DisconnectPoints;

    /// <summary>Seconds since the last point was taken off.</summary>
    [FieldOffset(0x11C)]
    [Source("47C140 counts it up to 10; shown as timer by 4829B0")]
    public float DisconnectPointsTimer;

    /// <summary>Length of the current boss fight, in seconds.</summary>
    [FieldOffset(0x128)]
    [Source("47C1C0 adds the frame time while IsBossFightActive is set; the debug text of 4829B0 prints it")]
    public float BossFightTime;

    /// <summary>True while a boss fight is timed.</summary>
    [FieldOffset(0x130)]
    [Source("47C010 sets it when the fight starts, 47ED10 clears it")]
    public bool IsBossFightActive;

    /// <summary>Party number of the multiplayer data when the boss fight started.</summary>
    [FieldOffset(0x134)]
    [Source("47C010 copies it from the multiplayer data B90040 with IsBossFightActive, 47ED10 resets it")]
    public int BossFightPartyNumber;

    /// <summary>ID that names the boss of the fight, all zero and -1 for none.</summary>
    [FieldOffset(0x138)]
    [Source("B010B0 (EMEVD function A713D0, boss health bar) sets it through 47FA10, 47ED10 resets it")]
    public fixed byte BossPoint[12];

    /// <summary>Not named yet. Seen: returned by 47C77C; set through 47FAB0 to 1, by B6D330 virtual CS::PlayerIns[270]; set to argument rcx.</summary>
    [FieldOffset(0x144)]
    public uint Unk_144;

    /// <summary>Not named yet. Seen: returned by 47DB30; set through 47FA90 to 0, by AA6AD0; set to argument rcx.</summary>
    [FieldOffset(0x148)]
    public byte Unk_148;

    /// <summary>Not named yet. Seen: returned by 47D740; copied to another object.</summary>
    [FieldOffset(0x15C)]
    public Vector4 Unk_15C;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0x16C)]
    public byte Unk_16C;

    [FieldOffset(0x16D)]
    public byte Unk_16D;

    /// <summary>How many times the game was finished, 0 in the first playthrough. Effects of the playthrough stop growing at 7.</summary>
    [FieldOffset(0x170)]
    [Source("47E840 sets it to 0 for a new game, AF3DB0 adds one when the game is finished, at most 9999; saved")]
    public int PlaythroughNumber;

    /// <summary>Debug menu for this data.</summary>
    [FieldOffset(0x178)]
    [Source("constructor 479C30; 483000 fills it with \"Player Game Data:LocalPlayer\" and \"NetPlayer\"")]
    public nint DebugMenu;
}
