using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldChrManImp. Every character of the loaded world: the character sets per map, the player, ghosts, spirit ashes and network copies</summary>
[GameClass("CS::WorldChrManImp", Vtable = 0x2C1B930, Size = 0x17E50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x17E50)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First bytes of the memory that Areas points to</summary>
    [FieldOffset(0x10)]
    [Source("constructor 514E70 points Areas here")]
    public nint AreaStorage;

    /// <summary>Not named yet. Seen: passed as rcx to 39BA60.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +E8 (UInt64).</summary>
    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>Not named yet. Seen: shr 4.</summary>
    [FieldOffset(0x1F6)]
    public byte Unk_1F6;

    /// <summary>First bytes of the memory that Blocks points to</summary>
    [FieldOffset(0x330)]
    [Source("constructor 514E70 points Blocks here")]
    public nint BlockStorage;

    /// <summary>First bytes of the memory that GridAreas points to</summary>
    [FieldOffset(0x9730)]
    [Source("constructor 514E70 points GridAreas here")]
    public nint GridAreaStorage;

    /// <summary>List of the maps that make up the world</summary>
    [FieldOffset(0x9910)]
    [Source("constructor argument from C2ADC0; its block count at +120 numbers the special character sets")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of ordinary map areas that hold characters</summary>
    [FieldOffset(0x9918)]
    [Source("constructor 514E70 builds this many entries of Areas")]
    public int AreaCount;

    /// <summary>Array with the characters of each ordinary map area</summary>
    [FieldOffset(0x9920)]
    [Source("constructor 514E70 builds each entry as CS::WorldAreaChr")]
    public WorldAreaChr* Areas;

    /// <summary>Number of ordinary map blocks that hold characters</summary>
    [FieldOffset(0x9928)]
    [Source("constructor 514E70 builds this many entries of Blocks")]
    public int BlockCount;

    /// <summary>Array with the characters of each ordinary map block</summary>
    [FieldOffset(0x9930)]
    [Source("constructor 514E70 builds each entry as CS::WorldBlockChr")]
    public WorldBlockChr* Blocks;

    /// <summary>Number of map areas made of tiles, such as the open world</summary>
    [FieldOffset(0x9938)]
    [Source("constructor 514E70 builds this many entries of GridAreas")]
    public int GridAreaCount;

    /// <summary>Array with the characters of each tiled map area</summary>
    [FieldOffset(0x9940)]
    [Source("constructor 514E70 builds each entry as CS::WorldGridAreaChr")]
    public WorldGridAreaChr* GridAreas;

    /// <summary>First of up to 34 pointers to every area, ordinary ones first, then the tiled ones</summary>
    [FieldOffset(0x9948)]
    [Source("function 5199B0 searches it for an area number")]
    public nint AllAreas;

    /// <summary>Number of areas in AllAreas</summary>
    [FieldOffset(0x9A38)]
    [Source("function 5199B0 loops over AllAreas this many times")]
    public int AllAreaCount;

    /// <summary>The local player and the other players of a session, three slots</summary>
    [FieldOffset(0x9A40)]
    [Source("51BBC0 sets it up with 4AE430, which makes 3 slots; 518230 creates the main player in it")]
    public ChrSet PlayerChrSet;

    /// <summary>Ghosts of other players and bloodstain replays, 45 slots</summary>
    [FieldOffset(0x9A98)]
    [Source("51BBC0 sets it up with 4AE510, which makes 45 slots")]
    public ChrSet GhostChrSet;

    /// <summary>Summoned characters, 60 slots</summary>
    [FieldOffset(0x9AF0)]
    [Source("51BBC0 sets it up with 4AE340, which makes 60 slots; 5181C0 creates its characters")]
    public ChrSet SummonBuddyChrSet;

    /// <summary>Characters made by the debug character creator, 76 slots</summary>
    [FieldOffset(0x9B48)]
    [Source("51BBC0 sets it up with 4AE250, which makes 76 slots; only 5180B0, called from the code of CS::CSDebugChrCreator, creates characters in it")]
    public ChrSet DebugChrSet;

    /// <summary>Characters of the open world, found by handle and not by map block</summary>
    [FieldOffset(0x9BA0)]
    [Source("constructor 514E70 builds CS::OpenFieldChrSet here")]
    public OpenFieldChrSet OpenFieldChrSet;

    /// <summary>Number of character sets in use</summary>
    [FieldOffset(0x16438)]
    [Source("function 51DE60 adds one when it registers a set")]
    public int ChrSetCount;

    /// <summary>First of 133 entries of the character sets in use, sorted by set index</summary>
    [FieldOffset(0x16440)]
    [Source("51DE60 inserts entries of 18h bytes with the set and its index; 517BF0 walks them")]
    public nint ChrSetTable;

    /// <summary>Not named yet. Seen: sub argument rdx; set to -1.</summary>
    [FieldOffset(0x16448)]
    public uint Unk_16448;

    /// <summary>Not named yet. Seen: copied to WorldChrMan&lt;CS::WorldChrManImp&gt;+16438 ChrSetCount; passed as xmm0 to 4EAA70; passed as xmm1 to 4EAA70.</summary>
    [FieldOffset(0x16450)]
    public uint Unk_16450;

    /// <summary>First of 133 character set pointers by set index: one per block, then players, ghosts, summoned characters, debug characters and the open world</summary>
    [FieldOffset(0x170B8)]
    [Source("51DE60 stores the set at its index and refuses an index above 132")]
    public nint ChrSetsByIndex;

    /// <summary>The loaded open world area; 0 when none is loaded</summary>
    [FieldOffset(0x174E0)]
    [Source("function 51C080 stores the area here when 527C90 finds its map number between 50 and 88")]
    public nint OpenWorldArea;

    [FieldOffset(0x174E8)]
    [Source("SpEffect give and character reload traces")]
    public PlayerIns* MainPlayer;

    /// <summary>The replay ghost built last; 0 when there is none</summary>
    [FieldOffset(0x174F0)]
    [Source("the constructor of CS::ReplayGhostIns stores itself here, its destructor clears it")]
    public ReplayGhostIns* ReplayGhost;

    /// <summary>Map the update budgets were last chosen for</summary>
    [FieldOffset(0x174F8)]
    [Source("521130 compares it with the map ID of CS::FieldArea and loads the update budgets again when it differs")]
    public int CurrentMapId;

    /// <summary>Frames counted, used to decide whose turn it is when characters are updated less often</summary>
    [FieldOffset(0x174FC)]
    [Source("523540 adds 1 each frame")]
    public int FrameCount;

    /// <summary>Step of putting the characters back after resting, a fade warp or a change of time: 0 none, 1 asked for, 2 waiting for the unload, 3 characters are back, 4 events are reset, 5 finishing</summary>
    [FieldOffset(0x17500)]
    [Source("51B4F0 sets 1, 51E620 moves it on to 2 and 3 and back to 0, 51B070 sets 4, 51B090 sets 5")]
    public int RespawnState;

    /// <summary>Working value for AreActiveChrsLoaded while the characters are checked</summary>
    [FieldOffset(0x17504)]
    [Source("520C80 sets 1; 520680 sets 0 when a character that should be active has not loaded its files")]
    public int AllActiveChrsLoadedFlag;

    /// <summary>Working value for AreActiveChrsSetUp while the characters are checked</summary>
    [FieldOffset(0x17508)]
    [Source("520C80 sets 1; 520680 sets 0 when a character that should be active is not set up")]
    public int AllActiveChrsSetUpFlag;

    /// <summary>Every character that should be active has its files loaded</summary>
    [FieldOffset(0x1750C)]
    [Source("520680 copies the working value; getter 51A190; 51C2A0 sets it and the next byte to 1")]
    public bool AreActiveChrsLoaded;

    /// <summary>Every character that should be active is set up</summary>
    [FieldOffset(0x1750D)]
    [Source("520680 copies the working value; 51C2A0 sets it together with AreActiveChrsLoaded")]
    public bool AreActiveChrsSetUp;

    /// <summary>Characters that fade out and are put back at their start position</summary>
    [FieldOffset(0x17510)]
    [Source("523540 updates it with 4D0130, which names CS::CSChrFadeInitWarp::Update")]
    public ChrFadeInitWarp* ChrFadeInitWarp;

    /// <summary>Two numbers: the most characters that may be made active, and a counter that starts at 0 each frame</summary>
    [FieldOffset(0x17518)]
    [Source("51CAD0 stores MaxValidateCount in its first number and clears the second each frame, then hands it to every character")]
    public nint ValidateCounter;

    /// <summary>Character draw mask of the block the player stands in, everything visible in an open world block</summary>
    [FieldOffset(0x17520)]
    [Source("function 51C8C0 copies the mask of the block the player stands in")]
    public nint PlayerChrMask;

    /// <summary>The characters are being removed from the world</summary>
    [FieldOffset(0x17528)]
    [Source("51C2A0 sets it before it empties the character sets, 51BBC0 clears it; the camera analysis 3EAF90 does nothing while it is set")]
    public bool IsUnloading;

    /// <summary>Keeps the enemies alike between the players of a session</summary>
    [FieldOffset(0x17530)]
    [Source("function 4EAA70 makes a CS::NetChrSetSync here for each character set")]
    public NetChrSync* NetChrSync;

    /// <summary>SpEffects waiting to be sent to the other players</summary>
    [FieldOffset(0x17538)]
    [Source("same use as in ER, function 514E70")]
    public SpEffectSyncQueue* SpEffectSyncQueue;

    /// <summary>Object that takes in SpEffects from the other players; it holds no data</summary>
    [FieldOffset(0x17540)]
    [Source("DDBFC0 and DDB120 read messages 26h and 24h with it and give the SpEffects to the characters")]
    public nint SpEffectReceiver;

    /// <summary>Not named yet. Seen: set to the result of 214E8D0; tested for 0; set to 0.</summary>
    [FieldOffset(0x17548)]
    public ulong Unk_17548;

    /// <summary>Not named yet. Seen: set to the result of 214E8D0; tested for 0; set to 0.</summary>
    [FieldOffset(0x17550)]
    public ulong Unk_17550;

    /// <summary>Number of players the enemies were last scaled for</summary>
    [FieldOffset(0x17558)]
    [Source("521FF0 compares it with the current number, at least 1, and then runs _UpdateMultiDoping on the characters")]
    public int MultiplayCount;

    /// <summary>At least one other player is in the world</summary>
    [FieldOffset(0x1755C)]
    [Source("51CBA0 sets it when a session runs, another player is in PlayerChrSet and the game is online; 6D12A0 allows spells with Magic.enable_multi_only only then")]
    public bool IsInMultiplay;

    /// <summary>Not named yet. Seen: set to a pointer to SpEffectSyncQueue&lt;CS::WorldChrManImp+17538&gt;+0; passed as rdx to 4D3E40; set to 0.</summary>
    [FieldOffset(0x17560)]
    public SpEffectSyncQueue* Unk_17560;

    /// <summary>Number of characters made active in this frame</summary>
    [FieldOffset(0x17568)]
    [Source("520C80 clears it, 520680 adds 1 for each character it makes active")]
    public int ValidatedChrCount;

    /// <summary>Number of those whose display group is on</summary>
    [FieldOffset(0x1756C)]
    [Source("520680 adds 1 when the character made active has ChrIns.IsInMapDisplayGroup set")]
    public int ValidatedPriorityChrCount;

    /// <summary>Most characters that may be made active, from the game property WorldChrMan.MaxValidateNum</summary>
    [FieldOffset(0x17570)]
    [Source("constructor reads the game property WorldChrMan.MaxValidateNum into it, 51CAD0 copies it")]
    public int MaxValidateCount;

    /// <summary>Memory source of DebugChrs</summary>
    [FieldOffset(0x17578)]
    [Source("stands before DebugChrsBegin, set by constructor 514E70")]
    public nint DebugChrsAllocator;

    /// <summary>First entry of the list of characters made by the debug creator</summary>
    [FieldOffset(0x17580)]
    [Source("519E60 walks it to DebugChrsEnd; 5180B0 adds a character it created in DebugChrSet")]
    public nint DebugChrsBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x17588)]
    [Source("5180B0 stores the new character here and moves it on, 51B2B0 takes one out")]
    public nint DebugChrsEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x17590)]
    [Source("5180B0 grows the list when DebugChrsEnd reaches it")]
    public nint DebugChrsCapacityEnd;

    /// <summary>Creates characters for testing</summary>
    [FieldOffset(0x17598)]
    [Source("constructor 514E70 makes it with 540130, beside the functions of CS::CSDebugChrCreator")]
    public CSDebugChrCreator* DebugChrCreator;

    /// <summary>Debug display that marks chosen characters</summary>
    [FieldOffset(0x175A8)]
    [Source("3D2120 hands it each character through 4D3CA0")]
    public DebugChrMarker* DebugChrMarker;

    /// <summary>An enemy with the character ID 4460 is near</summary>
    [FieldOffset(0x175B0)]
    [Source("517BF0 sets it when a character with the ID 4460 is closer to the main player than PlayerCommonParam.unknown_51")]
    public bool IsC4460Near;

    /// <summary>Memory source of ReloadList</summary>
    [FieldOffset(0x175B8)]
    [Source("stands before ReloadList, set by constructor 514E70")]
    public nint ReloadListAllocator;

    /// <summary>Linked list of the characters to reload.</summary>
    [FieldOffset(0x175C0)]
    [Source("51A440 and 51A530 walk it; 514E70 creates it")]
    public nint ReloadList;

    /// <summary>Number of entries in ReloadList.</summary>
    [FieldOffset(0x175C8)]
    [Source("51A440 takes 1 off for each entry it removes")]
    public long ReloadCount;

    /// <summary>Time left for the running character reload, in seconds.</summary>
    [FieldOffset(0x175D0)]
    [Source("51A530 counts it down while ReloadList has entries; 51A670 sets 10")]
    public float ReloadTimer;

    /// <summary>Leftover of a debug reload of the players' equipment models</summary>
    [FieldOffset(0x175D4)]
    [Source("inferred: 51A950 and 51A8C0 use it with PlayerPartsReloadTimer to refresh every player; nothing sets it")]
    public bool IsPlayerPartsReloading;

    /// <summary>Seconds left for that reload</summary>
    [FieldOffset(0x175D8)]
    [Source("inferred: 51A950 counts it down and refreshes the players")]
    public float PlayerPartsReloadTimer;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x175DC)]
    public byte Unk_175DC;

    /// <summary>Every character looks for the ground under it again in the next frame</summary>
    [FieldOffset(0x175DD)]
    [Source("6087D0 and 6089B0 set it when an event turns collision on, 522F40 clears it")]
    public bool IsGroundResetRequested;

    /// <summary>First character updated in this frame; the next one is at the character's +10h</summary>
    [FieldOffset(0x175E0)]
    [Source("522D80 clears it, 5229C0 fills it; 521BA0 and the other character tasks start here")]
    public nint UpdatedChrsFirst;

    /// <summary>Last character of that chain</summary>
    [FieldOffset(0x175E8)]
    [Source("522D80 clears it beside UpdatedChrsFirst")]
    public nint UpdatedChrsLast;

    /// <summary>First character skipped in this frame</summary>
    [FieldOffset(0x175F0)]
    [Source("522D80 clears it; 521DF0 walks it after UpdatedChrsFirst")]
    public nint SkippedChrsFirst;

    /// <summary>Last character of that chain</summary>
    [FieldOffset(0x175F8)]
    [Source("522D80 clears it beside SkippedChrsFirst")]
    public nint SkippedChrsLast;

    /// <summary>First character that is not updated at all</summary>
    [FieldOffset(0x17600)]
    [Source("522F40 puts a character here when the chain is empty and gives it the state 2")]
    public nint NotUpdatedChrsFirst;

    /// <summary>Last character of that chain</summary>
    [FieldOffset(0x17608)]
    [Source("522F40 hangs the next character onto it")]
    public nint NotUpdatedChrsLast;

    /// <summary>The camera that follows the player</summary>
    [FieldOffset(0x17610)]
    [Source("the camera code 3ABEF0 reads CS::ChrCam from it")]
    public ChrCam* ChrCam;

    /// <summary>Six planes, four numbers each, that decide whether a character is in view</summary>
    [FieldOffset(0x17620)]
    [Source("inferred: 3DC730 tests each character's box against six planes here with 21A27F0; the code that fills them was not found")]
    public fixed float ViewPlanes[24];

    /// <summary>Puts characters back after resting and removes characters queued for deletion</summary>
    [FieldOffset(0x17680)]
    [Source("runs 51E620 in the task group WorldChrMan_Respawn (2Ah)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan RespawnTask;

    /// <summary>Collects every character into AllChrs</summary>
    [FieldOffset(0x176B0)]
    [Source("runs 5237C0 in the task group WorldChrMan_Prepare (2Bh)")]
    public CSEzVoidTask_CSEzTask PrepareTask;

    /// <summary>Counts the frame and refreshes the multiplayer flag</summary>
    [FieldOffset(0x176D8)]
    [Source("runs 523540 in the task group WorldChrMan_PrePhysics (2Dh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan PrePhysicsTask;

    /// <summary>Fills the budgets for characters updated often</summary>
    [FieldOffset(0x17708)]
    [Source("runs 521130 in the task group WorldChrMan_CalcOmissionLevel_Begin (2Eh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan OmissionLevelBeginTask;

    /// <summary>Memory source of OmissionTasks</summary>
    [FieldOffset(0x17738)]
    [Source("first member of the list 51DF50 fills")]
    public nint OmissionTasksAllocator;

    /// <summary>First of the tasks that choose how often each character is updated</summary>
    [FieldOffset(0x17740)]
    [Source("51DF50 makes tasks that run 520D30; 51B510 starts them in the group WorldChrMan_CalcOmissionLevel")]
    public nint OmissionTasksBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x17748)]
    [Source("51DF50 moves it on for each task")]
    public nint OmissionTasksEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x17750)]
    [Source("51DF50 grows the list when the end reaches it")]
    public nint OmissionTasksCapacityEnd;

    /// <summary>Shares out what is left of the budgets</summary>
    [FieldOffset(0x17758)]
    [Source("runs 521460 in the task group WorldChrMan_CalcOmissionLevel_End (30h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan OmissionLevelEndTask;

    /// <summary>Clears the chains of updated and skipped characters</summary>
    [FieldOffset(0x17788)]
    [Source("runs 522D80 in the task group WorldChrMan_ConstructUpdateList_Begin (31h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ConstructUpdateListBeginTask;

    /// <summary>Memory source of ConstructUpdateListTasks</summary>
    [FieldOffset(0x177B8)]
    [Source("first member of the list 51DF50 fills")]
    public nint ConstructUpdateListTasksAllocator;

    /// <summary>First of the tasks that sort the characters into updated, skipped and not updated</summary>
    [FieldOffset(0x177C0)]
    [Source("51DF50 makes tasks that run 5229C0; 51B510 starts them in the group WorldChrMan_ConstructUpdateList")]
    public nint ConstructUpdateListTasksBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x177C8)]
    [Source("51DF50 moves it on for each task")]
    public nint ConstructUpdateListTasksEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x177D0)]
    [Source("51DF50 grows the list when the end reaches it")]
    public nint ConstructUpdateListTasksCapacityEnd;

    /// <summary>Sorts the characters that ride a mount into the chains</summary>
    [FieldOffset(0x177D8)]
    [Source("runs 522F40 in the task group WorldChrMan_ConstructUpdateList_End (33h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ConstructUpdateListEndTask;

    /// <summary>Changes the enemies' SpEffects when the number of players changes</summary>
    [FieldOffset(0x17808)]
    [Source("runs 521FF0 in the task group WorldChrMan_ChrNetwork (34h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrNetworkTask;

    [FieldOffset(0x17838)]
    [Source("runs 523240 in the task group HavokBehavior (3Eh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan HavokBehaviorTask;

    /// <summary>Updates the paired animations</summary>
    [FieldOffset(0x17868)]
    [Source("runs 5232E0 in the task group WorldChrMan_PairAnim (65h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan PairAnimTask;

    /// <summary>Memory source of StatusSyncTasks</summary>
    [FieldOffset(0x17898)]
    [Source("first member of the list 51DF50 fills")]
    public nint StatusSyncTasksAllocator;

    /// <summary>First of the tasks that work out the status of each character for the other players</summary>
    [FieldOffset(0x178A0)]
    [Source("51DF50 makes tasks that run 523930; 51B510 starts them in the group WorldChrMan_StatusData_Sync")]
    public nint StatusSyncTasksBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x178A8)]
    [Source("51DF50 moves it on for each task")]
    public nint StatusSyncTasksEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x178B0)]
    [Source("51DF50 grows the list when the end reaches it")]
    public nint StatusSyncTasksCapacityEnd;

    /// <summary>Handles character messages and updates action points and lock-on</summary>
    [FieldOffset(0x178B8)]
    [Source("runs 523390 in the task group WorldChrMan_PostPhysics (67h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan PostPhysicsTask;

    /// <summary>Used in place of PrePhysicsTask in frames without a full character update</summary>
    [FieldOffset(0x178E8)]
    [Source("runs 523F30 in the task group WorldChrMan_PrePhysics (2Dh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ReducedPrePhysicsTask;

    /// <summary>Used in place of HavokBehaviorTask in frames without a full character update</summary>
    [FieldOffset(0x17918)]
    [Source("runs 523DF0 in the task group HavokBehavior (3Eh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ReducedHavokBehaviorTask;

    /// <summary>Used in place of PostPhysicsTask in frames without a full character update</summary>
    [FieldOffset(0x17948)]
    [Source("runs 523E90 in the task group WorldChrMan_PostPhysics (67h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ReducedPostPhysicsTask;

    /// <summary>Clears the counters before characters are made active</summary>
    [FieldOffset(0x17978)]
    [Source("runs 520C80 in the task group WorldChrMan_Update_BackreadRequestPre (72h)")]
    public CSEzVoidTask_CSEzTask BackreadRequestPreTask;

    /// <summary>Makes the best candidates active, up to the limit</summary>
    [FieldOffset(0x179A0)]
    [Source("runs 520680 in the task group WorldChrMan_Update_BackreadRequestPost (74h)")]
    public CSEzVoidTask_CSEzTask BackreadRequestPostTask;

    /// <summary>Memory source of BackreadTasks</summary>
    [FieldOffset(0x179C8)]
    [Source("first member of the list 51DF50 fills")]
    public nint BackreadTasksAllocator;

    /// <summary>First of the tasks that work out each character's distance and whether it should be active</summary>
    [FieldOffset(0x179D0)]
    [Source("51DF50 adds tasks that run 521AC0 (group ChrIns_CalcUpdateInfo) and 5217F0 (group ChrIns_Update_BackreadRequest)")]
    public nint BackreadTasksBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x179D8)]
    [Source("51DF50 moves it on for each task")]
    public nint BackreadTasksEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x179E0)]
    [Source("51DF50 grows the list when the end reaches it")]
    public nint BackreadTasksCapacityEnd;

    [FieldOffset(0x179E8)]
    [Source("runs 521DF0 in the task group ChrIns_Prepare (35h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPrepareTask;

    [FieldOffset(0x17A18)]
    [Source("runs 521BA0 in the task group ChrIns_PreBehaviorSafe (3Ch)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPreBehaviorSafeTask;

    [FieldOffset(0x17A48)]
    [Source("runs 521A80 in the task group ChrIns_BehaviorSafe (40h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrBehaviorSafeTask;

    /// <summary>Resets NextChrIndex</summary>
    [FieldOffset(0x17A78)]
    [Source("runs 521DD0 in the task group ChrIns_PrePhysics_Begin (41h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPrePhysicsBeginTask;

    /// <summary>Memory source of ChrPrePhysicsTasks</summary>
    [FieldOffset(0x17AA8)]
    [Source("first member of the list 51DF50 fills")]
    public nint ChrPrePhysicsTasksAllocator;

    /// <summary>First of the tasks that move the characters</summary>
    [FieldOffset(0x17AB0)]
    [Source("51DF50 makes tasks that run 521C20; 51B510 starts them in the group ChrIns_PrePhysics")]
    public nint ChrPrePhysicsTasksBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x17AB8)]
    [Source("51DF50 moves it on for each task")]
    public nint ChrPrePhysicsTasksEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x17AC0)]
    [Source("51DF50 grows the list when the end reaches it")]
    public nint ChrPrePhysicsTasksCapacityEnd;

    /// <summary>Resets NextChrIndex</summary>
    [FieldOffset(0x17AC8)]
    [Source("runs 521DE0 in the task group ChrIns_PrePhysics_End (43h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPrePhysicsEndTask;

    [FieldOffset(0x17AF8)]
    [Source("runs 521CE0 in the task group ChrIns_PrePhysicsSafe (45h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPrePhysicsSafeTask;

    [FieldOffset(0x17B28)]
    [Source("runs 521BE0 in the task group ChrIns_PreClothSafe (56h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPreClothSafeTask;

    [FieldOffset(0x17B58)]
    [Source("runs 521B60 in the task group ChrIns_PostPhysicsSafe (63h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPostPhysicsSafeTask;

    /// <summary>Next entry of AllChrs that a parallel task takes</summary>
    [FieldOffset(0x17B88)]
    [Source("the parallel tasks 520D30 and 5229C0 take the next number from it, 521DD0 and 5237C0 reset it")]
    public int NextChrIndex;

    /// <summary>Memory source of AllChrs</summary>
    [FieldOffset(0x17B90)]
    [Source("first member of the list 5237C0 fills")]
    public nint AllChrsAllocator;

    /// <summary>First entry of the list of all characters</summary>
    [FieldOffset(0x17B98)]
    [Source("5237C0 empties the list each frame and adds every character of every set")]
    public nint AllChrsBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x17BA0)]
    [Source("5237C0 moves it on for each character")]
    public nint AllChrsEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x17BA8)]
    [Source("constructor 514E70 reserves room for 2048 entries")]
    public nint AllChrsCapacityEnd;

    /// <summary>Memory source of ValidateCandidates</summary>
    [FieldOffset(0x17BB0)]
    [Source("first member of the list, set by constructor 514E70")]
    public nint ValidateCandidatesAllocator;

    /// <summary>First entry of the characters that could be made active in this frame</summary>
    [FieldOffset(0x17BB8)]
    [Source("520C80 empties the list each frame; 520680 walks it and makes the best ones active")]
    public nint ValidateCandidatesBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x17BC0)]
    [Source("520C80 moves it back to the start each frame")]
    public nint ValidateCandidatesEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x17BC8)]
    [Source("constructor 514E70 reserves room for 256 entries")]
    public nint ValidateCandidatesCapacityEnd;

    /// <summary>Lock for ValidateCandidates and OmissionCandidates</summary>
    [FieldOffset(0x17BD0)]
    [Source("520D30 enters it around adding to OmissionCandidates")]
    public nint CandidateLock;

    /// <summary>Memory source of OmissionCandidates</summary>
    [FieldOffset(0x17BE0)]
    [Source("first member of the list 520D30 fills")]
    public nint OmissionCandidatesAllocator;

    /// <summary>First entry of the characters waiting for a share of the update budgets</summary>
    [FieldOffset(0x17BE8)]
    [Source("520D30 adds characters whose update rate is not settled; 521460 settles them")]
    public nint OmissionCandidatesBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x17BF0)]
    [Source("521130 moves it back to the start each frame")]
    public nint OmissionCandidatesEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x17BF8)]
    [Source("constructor 514E70 reserves room for 80 entries")]
    public nint OmissionCandidatesCapacityEnd;

    /// <summary>How many more characters may be updated every frame</summary>
    [FieldOffset(0x17C00)]
    [Source("521130 fills it from the table of WorldChrManDbg, 520D30 and 521460 take from it")]
    public int FullRateBudget;

    /// <summary>How many more characters may be updated every second frame</summary>
    [FieldOffset(0x17C04)]
    [Source("521130 fills it from the table of WorldChrManDbg, 520D30 and 521460 take from it")]
    public int HalfRateBudget;

    /// <summary>Memory source of the deletion queue</summary>
    [FieldOffset(0x17C08)]
    [Source("first member of the queue, set by constructor 514E70")]
    public nint DeleteQueueAllocator;

    /// <summary>Nodes of the queue of characters waiting to be deleted; each holds a character and the next index</summary>
    [FieldOffset(0x17C10)]
    [Source("51E620 indexes 10h byte nodes from it")]
    public nint DeleteQueueNodes;

    /// <summary>Index of the first free node, with a change counter in the upper half</summary>
    [FieldOffset(0x17C18)]
    [Source("51E620 puts a node back here after reading it")]
    public ulong DeleteQueueFreeHead;

    /// <summary>Index of the node to read next, with a change counter in the upper half</summary>
    [FieldOffset(0x17C20)]
    [Source("51E620 takes characters from here and deletes them with 51B2B0")]
    public ulong DeleteQueueHead;

    /// <summary>Index of the last node, with a change counter in the upper half</summary>
    [FieldOffset(0x17C28)]
    [Source("51E620 compares it with DeleteQueueHead to see whether the queue is empty")]
    public ulong DeleteQueueTail;

    /// <summary>Memory source of the rider queue</summary>
    [FieldOffset(0x17C30)]
    [Source("first member of the queue, set by constructor 514E70")]
    public nint RiderQueueAllocator;

    /// <summary>Nodes of the queue of characters that ride a mount; each holds a character and the next index</summary>
    [FieldOffset(0x17C38)]
    [Source("5229C0 and 522F40 index 10h byte nodes from it")]
    public nint RiderQueueNodes;

    /// <summary>Index of the first free node, with a change counter in the upper half</summary>
    [FieldOffset(0x17C40)]
    [Source("5229C0 takes a node off it when a character's ride state is 2, 522F40 puts it back")]
    public ulong RiderQueueFreeHead;

    /// <summary>Index of the node to read next, with a change counter in the upper half</summary>
    [FieldOffset(0x17C48)]
    [Source("522F40 takes riders from here and gives them the update rate of their mount")]
    public ulong RiderQueueHead;

    /// <summary>Index of the last node, with a change counter in the upper half</summary>
    [FieldOffset(0x17C50)]
    [Source("522F40 compares it with RiderQueueHead to see whether the queue is empty")]
    public ulong RiderQueueTail;

    /// <summary>Not named yet. Seen: set to a pointer to SpEffectSyncQueue&lt;CS::WorldChrManImp+17538&gt;+0; set to a new object of 40h bytes; passed as rcx to 4CF510.</summary>
    [FieldOffset(0x17C58)]
    public SpEffectSyncQueue* Unk_17C58;

    /// <summary>Tells when the work on the landing positions is done</summary>
    [FieldOffset(0x17C60)]
    [Source("517870 starts CS::CSUpdateLandingPositionFragmaent with it, 518520 waits on it")]
    public nint LandingPositionWork;

    /// <summary>Starts CS::CSUpdateLandingPositionFragmaent on another thread</summary>
    [FieldOffset(0x17C68)]
    [Source("runs 517870 in the task group WorldChrMan_BeginUpdateLandingPosition (7Ah)")]
    public CSEzVoidTask_CSEzTask BeginLandingPositionTask;

    /// <summary>Waits until that work is done</summary>
    [FieldOffset(0x17C90)]
    [Source("runs 518520 in the task group WorldChrMan_EndUpdateLandingPosition (7Bh)")]
    public CSEzVoidTask_CSEzTask EndLandingPositionTask;

    /// <summary>Tells when the work on the camera targets is done</summary>
    [FieldOffset(0x17CB8)]
    [Source("5177A0 starts CS::CSAnalyzeCamTargetCalcFragmaent with it, 5184F0 waits on it")]
    public nint AnalyzeCamTargetWork;

    /// <summary>Starts CS::CSAnalyzeCamTargetCalcFragmaent on another thread</summary>
    [FieldOffset(0x17CC0)]
    [Source("runs 5177A0 in the task group WorldChrMan_BeginAnalyzeCamTargetCalc (7Ch)")]
    public CSEzVoidTask_CSEzTask BeginAnalyzeCamTargetTask;

    /// <summary>Waits until that work is done</summary>
    [FieldOffset(0x17CE8)]
    [Source("runs 5184F0 in the task group WorldChrMan_EndAnalyzeCamTargetCalc (7Dh)")]
    public CSEzVoidTask_CSEzTask EndAnalyzeCamTargetTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x17D10)]
    [Source("runs 523D70 in the task group ChrIns_AILogic_PerfBegin (37h)")]
    public CSEzVoidTask_CSEzTask AiLogicBeginTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x17D38)]
    [Source("runs 523D80 in the task group ChrIns_AILogic_PerfEnd (39h)")]
    public CSEzVoidTask_CSEzTask AiLogicEndTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x17D60)]
    [Source("runs 523DB0 in the task group ChrIns_PreBehavior (3Bh)")]
    public CSEzVoidTask_CSEzTask PreBehaviorPerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x17D88)]
    [Source("runs 523DC0 in the task group ChrIns_PreBehaviorSafe (3Ch)")]
    public CSEzVoidTask_CSEzTask PreBehaviorSafePerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x17DB0)]
    [Source("runs 523DD0 in the task group ChrIns_PreCloth (55h)")]
    public CSEzVoidTask_CSEzTask PreClothPerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x17DD8)]
    [Source("runs 523DE0 in the task group ChrIns_PreClothSafe (56h)")]
    public CSEzVoidTask_CSEzTask PreClothSafePerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x17E00)]
    [Source("runs 523D90 in the task group ChrIns_PostPhysics (62h)")]
    public CSEzVoidTask_CSEzTask PostPhysicsPerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x17E28)]
    [Source("runs 523DA0 in the task group ChrIns_PostPhysicsSafe (63h)")]
    public CSEzVoidTask_CSEzTask PostPhysicsSafePerfTask;
}
