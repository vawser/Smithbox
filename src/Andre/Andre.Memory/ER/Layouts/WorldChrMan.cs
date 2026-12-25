using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldChrManImp. Every character of the loaded world: the character sets per map, the player, ghosts, spirit ashes and network copies</summary>
[GameClass("CS::WorldChrManImp", Vtable = 0x2A509D0, Size = 0x1F3F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F3F0)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First bytes of the memory that Areas points to</summary>
    [FieldOffset(0x10)]
    [Source("constructor 504D20 clears 460h bytes here and points Areas at them")]
    public nint AreaStorage;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>Not named yet. Seen: passed as rcx to 3C6D40.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: points to an object: reads its +E8 (UInt64).</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>Not named yet. Seen: shr 2.</summary>
    [FieldOffset(0x1C8)]
    public byte Unk_1C8;

    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    /// <summary>First bytes of the memory that Blocks points to</summary>
    [FieldOffset(0x470)]
    [Source("constructor 504D20 clears 10800h bytes here and points Blocks at them")]
    public nint BlockStorage;

    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;

    /// <summary>First bytes of the memory that GridAreas points to</summary>
    [FieldOffset(0x10C70)]
    [Source("constructor 504D20 clears 120h bytes here and points GridAreas at them")]
    public nint GridAreaStorage;

    /// <summary>List of the maps that make up the world</summary>
    [FieldOffset(0x10D90)]
    [Source("constructor argument from AEEFF0; 50E5F0 numbers the special character sets after its block count")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of ordinary map areas that hold characters</summary>
    [FieldOffset(0x10D98)]
    [Source("constructor 504D20 builds this many entries of Areas")]
    public int AreaCount;

    /// <summary>Array with the characters of each ordinary map area</summary>
    [FieldOffset(0x10DA0)]
    [Source("constructor 504D20 builds each entry as CS::WorldAreaChr")]
    public WorldAreaChr* Areas;

    /// <summary>Number of ordinary map blocks that hold characters</summary>
    [FieldOffset(0x10DA8)]
    [Source("constructor 504D20 builds this many entries of Blocks")]
    public int BlockCount;

    /// <summary>Array with the characters of each ordinary map block</summary>
    [FieldOffset(0x10DB0)]
    [Source("constructor 504D20 builds each entry as CS::WorldBlockChr")]
    public WorldBlockChr* Blocks;

    /// <summary>Number of map areas made of tiles, such as the open world</summary>
    [FieldOffset(0x10DB8)]
    [Source("constructor 504D20 builds this many entries of GridAreas")]
    public int GridAreaCount;

    /// <summary>Array with the characters of each tiled map area</summary>
    [FieldOffset(0x10DC0)]
    [Source("constructor 504D20 builds each entry as CS::WorldGridAreaChr")]
    public WorldGridAreaChr* GridAreas;

    /// <summary>First of up to 34 pointers to every area, ordinary ones first, then the tiled ones</summary>
    [FieldOffset(0x10DC8)]
    [Source("function 509650 searches it for an area number")]
    public nint AllAreas;

    /// <summary>Number of areas in AllAreas</summary>
    [FieldOffset(0x10ED8)]
    [Source("function 509650 loops over AllAreas this many times")]
    public int AllAreaCount;

    /// <summary>The local player and the other players of a session, six slots</summary>
    [FieldOffset(0x10EE0)]
    [Source("functions 507FD0 and 508070 create the player and the network players in it")]
    public ChrSet PlayerChrSet;

    /// <summary>Ghosts of other players and bloodstain replays, 15 slots</summary>
    [FieldOffset(0x10F38)]
    [Source("functions 507F60 and 5080E0 create CS::ReplayGhostIns in it, WanderGhostDrawSwitcher reads it")]
    public ChrSet GhostChrSet;

    /// <summary>Summoned spirit ashes, 80 slots</summary>
    [FieldOffset(0x10F90)]
    [Source("handed to the SummonBuddyManager constructor 4B6250; 507F80 creates its characters")]
    public ChrSet SummonBuddyChrSet;

    /// <summary>Characters made for testing and from replays</summary>
    [FieldOffset(0x10FE8)]
    [Source("50BEC0 registers it at the block count plus 3, the place it has in Nightreign; 50B5C0 takes characters out of it")]
    public ChrSet DebugChrSet;

    /// <summary>Characters of the open world, found by handle and not by map block</summary>
    [FieldOffset(0x11040)]
    [Source("constructor 504D20 builds CS::OpenFieldChrSet here")]
    public OpenFieldChrSet OpenFieldChrSet;

    /// <summary>Number of character sets in use</summary>
    [FieldOffset(0x1CC58)]
    [Source("function 50E5F0 adds one when it registers a set")]
    public int ChrSetCount;

    /// <summary>First of 197 entries of the character sets in use, sorted by set index</summary>
    [FieldOffset(0x1CC60)]
    [Source("50E5F0 inserts an entry of 18h bytes with the set, its index and 8 bytes of order data")]
    public nint ChrSetTable;

    /// <summary>Not named yet. Seen: sub argument rdx; set to -1.</summary>
    [FieldOffset(0x1CC68)]
    public uint Unk_1CC68;

    /// <summary>Not named yet. Seen: copied to WorldChrMan&lt;CS::WorldChrManImp&gt;+1CC58 ChrSetCount; passed as xmm1 to 4DF090; passed as xmm3 to 4DF090.</summary>
    [FieldOffset(0x1CC70)]
    public ulong Unk_1CC70;

    /// <summary>First of 197 character set pointers by set index: one per block, then players, ghosts, spirit ashes, one more set and the open world</summary>
    [FieldOffset(0x1DED8)]
    [Source("constructor clears 197 pointers, 50E5F0 fills them by set index")]
    public nint ChrSetsByIndex;

    /// <summary>The loaded open world area; 0 when none is loaded</summary>
    [FieldOffset(0x1E500)]
    [Source("function 50C3C0 stores the area here when 516B40 finds its map number between 50 and 88")]
    public nint OpenWorldArea;

    [FieldOffset(0x1E508)]
    [Source("SpEffect give and character reload traces")]
    public PlayerIns* MainPlayer;

    /// <summary>The replay ghost built last; 0 when there is none</summary>
    [FieldOffset(0x1E510)]
    [Source("the constructor of CS::ReplayGhostIns stores itself here, its destructor clears it")]
    public ReplayGhostIns* ReplayGhost;

    [FieldOffset(0x1E518)]
    [Source("512180 stores each frame whether the player has no HP left and no SpEffect that keeps it alive (437B10)")]
    public bool IsMainPlayerDead;

    /// <summary>Map the update budgets were last chosen for</summary>
    [FieldOffset(0x1E51C)]
    [Source("510570 compares it with the map ID of CS::FieldArea and loads the update budgets again when it differs")]
    public int CurrentMapId;

    /// <summary>Frames counted, used to decide whose turn it is when characters are updated less often</summary>
    [FieldOffset(0x1E520)]
    [Source("512180 adds 1 each frame; 5113A0 divides it by a character's update interval")]
    public int FrameCount;

    /// <summary>Step of putting the characters back after resting, a fade warp or a change of time: 0 none, 1 asked for, 2 waiting for the unload, 3 characters are back, 4 events are reset, 5 finishing</summary>
    [FieldOffset(0x1E524)]
    [Source("50B800 sets 1, 50F220 moves it on to 2 and 3 and back to 0, 50B460 sets 4, 50B480 sets 5")]
    public int RespawnState;

    /// <summary>Working value for AreActiveChrsLoaded while the characters are checked</summary>
    [FieldOffset(0x1E528)]
    [Source("510070 sets 1; 510BF0 and 50FC60 set 0 when a character that should be active has not loaded its files")]
    public int AllActiveChrsLoadedFlag;

    /// <summary>Working value for AreActiveChrsSetUp while the characters are checked</summary>
    [FieldOffset(0x1E52C)]
    [Source("510070 sets 1; 510BF0 and 50FC60 set 0 when a character that should be active is not set up")]
    public int AllActiveChrsSetUpFlag;

    /// <summary>Every character that should be active has its files loaded</summary>
    [FieldOffset(0x1E530)]
    [Source("50FC60 copies the working value; getter 509D50 is waited on by the map loading 622100")]
    public bool AreActiveChrsLoaded;

    /// <summary>Every character that should be active is set up in the world</summary>
    [FieldOffset(0x1E531)]
    [Source("50FC60 copies the working value; getter 509D60 is waited on by the fade warp and MoveMapStep::STEP_HorseWait")]
    public bool AreActiveChrsSetUp;

    [FieldOffset(0x1E538)]
    [Source("FromSoftware class name from the behaviour traces")]
    public SummonBuddyManager* SummonBuddyManager;

    /// <summary>Characters that fade out and are put back at their start position</summary>
    [FieldOffset(0x1E540)]
    [Source("302BB0 of CS::CSGoalFadeWarpToInitPos adds characters, 4C72F0 updates it")]
    public ChrFadeInitWarp* ChrFadeInitWarp;

    /// <summary>Four numbers, the first two being the most characters that may be made active in a frame and how many were</summary>
    [FieldOffset(0x1E548)]
    [Source("50CD60 stores MaxValidateCount in its first number and clears the second each frame, then hands it to every character")]
    public nint ValidateCounter;

    /// <summary>Character draw mask of the block the player stands in, everything visible in an open world block</summary>
    [FieldOffset(0x1E550)]
    [Source("function 50CB60 copies the mask of the block the player stands in")]
    public nint PlayerChrMask;

    /// <summary>The player carries an item that collects sleep</summary>
    [FieldOffset(0x1E558)]
    [Source("512180 stores 24CCA0, which looks for an item with EquipParamGoods.isSleepCollectionItem")]
    public bool HasSleepCollectionItem;

    /// <summary>Seconds the notice of a remote player nearby lasts, one timer for each RoleParam threat level; -1 when unused</summary>
    [FieldOffset(0x1E55C)]
    [Source("function 5075C0 sets the one of RoleParam.threatLv to GameSystemCommonParam.remotePlayerThreatLvNotify_NotifyTime")]
    public fixed float ThreatNotifyTimers[32];

    /// <summary>Keeps the enemies alike between the players of a session</summary>
    [FieldOffset(0x1E5E0)]
    [Source("function 4DF090 makes a CS::NetChrSetSync here for each character set")]
    public NetChrSync* NetChrSync;

    /// <summary>Not named yet. Seen: set to a pointer to SpEffectSyncQueue&lt;CS::WorldChrManImp+1E5F0&gt;+0; set to the result of 1EBD430; tested for 0.</summary>
    [FieldOffset(0x1E5E8)]
    public SpEffectSyncQueue* Unk_1E5E8;

    /// <summary>SpEffects waiting to be sent to the other players</summary>
    [FieldOffset(0x1E5F0)]
    [Source("function 507450 queues here, called by the SpEffect sync sender 3F6000")]
    public SpEffectSyncQueue* SpEffectSyncQueue;

    /// <summary>Not named yet. Seen: set to the result of 1EBD430; tested for 0; set to 0.</summary>
    [FieldOffset(0x1E5F8)]
    public ulong Unk_1E5F8;

    /// <summary>Object that takes in damage from the other players; it holds no data</summary>
    [FieldOffset(0x1E600)]
    [Source("50F520 reads the damage messages 15h and 0Fh with it")]
    public nint DamageReceiver;

    /// <summary>Object that takes in poise damage from the other players; it holds no data</summary>
    [FieldOffset(0x1E608)]
    [Source("C9BD30 reads message 57h with it and hands the value to the super armour module")]
    public nint SuperArmorDamageReceiver;

    /// <summary>Takes in hit effects from the other players</summary>
    [FieldOffset(0x1E610)]
    [Source("C9B220 reads message 1Ch with it and plays the hit effect (4404D0)")]
    public HitEffectReceiver* HitEffectReceiver;

    /// <summary>Number of players the enemies were last scaled for</summary>
    [FieldOffset(0x1E618)]
    [Source("50FAA0 compares it with the current number and then changes the enemies' SpEffects for multiplayer")]
    public int MultiplayCount;

    /// <summary>At least one other player is in the world</summary>
    [FieldOffset(0x1E61C)]
    [Source("50CE70 sets it when a session runs, another player is in PlayerChrSet and the game is online")]
    public bool IsInMultiplay;

    /// <summary>One of the players is a cooperator; only set while IsInMultiplay is set</summary>
    [FieldOffset(0x1E61D)]
    [Source("50CE70 sets it when a player of PlayerChrSet has a role marked as cooperator in the role table (4C8700)")]
    public bool HasCooperator;

    /// <summary>Not named yet. Seen: set to a pointer to SpEffectSyncQueue&lt;CS::WorldChrManImp+1E5F0&gt;+0; set to 0.</summary>
    [FieldOffset(0x1E620)]
    public SpEffectSyncQueue* Unk_1E620;

    /// <summary>Number of characters made active in this frame</summary>
    [FieldOffset(0x1E628)]
    [Source("510070 clears it; 510BF0 and 50FC60 add 1 for each character made active and stop at the limits of WorldChrManDbg")]
    public int ValidatedChrCount;

    /// <summary>Number of those whose display group is on</summary>
    [FieldOffset(0x1E62C)]
    [Source("50FC60 adds 1 when the character made active has ChrIns.IsInMapDisplayGroup set")]
    public int ValidatedPriorityChrCount;

    /// <summary>Most characters that may be made active, from the game property WorldChrMan.MaxValidateNum</summary>
    [FieldOffset(0x1E630)]
    [Source("constructor reads the game property WorldChrMan.MaxValidateNum into it, 50CD60 copies it")]
    public int MaxValidateCount;

    /// <summary>Memory source of DebugChrs</summary>
    [FieldOffset(0x1E638)]
    [Source("first member of the list that 50B5C0 takes characters out of")]
    public nint DebugChrsAllocator;

    /// <summary>First entry of the list of characters made for testing</summary>
    [FieldOffset(0x1E640)]
    [Source("5098C0 walks it to DebugChrsEnd")]
    public nint DebugChrsBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x1E648)]
    [Source("50B5C0 moves it back one when it takes a character out")]
    public nint DebugChrsEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x1E650)]
    [Source("cleared beside the other two by constructor 504D20")]
    public nint DebugChrsCapacityEnd;

    /// <summary>Creates characters for testing</summary>
    [FieldOffset(0x1E658)]
    [Source("constructor 504D20 makes it with 1C0h bytes; 50F220 runs its virtual 10 each frame")]
    public CSDebugChrCreator* DebugChrCreator;

    /// <summary>Leftover of a debug display that marks chosen characters</summary>
    [FieldOffset(0x1E668)]
    [Source("inferred: constructor 504D20 makes it with 28h bytes; same place and use as in Nightreign")]
    public WorldChrMan_1E668* DebugChrMarker;

    /// <summary>Memory source of ReloadList</summary>
    [FieldOffset(0x1E670)]
    [Source("stands before ReloadList, set by constructor 504D20")]
    public nint ReloadListAllocator;

    [FieldOffset(0x1E678)]
    [Source("character reload trace")]
    public nint ReloadList;

    [FieldOffset(0x1E680)]
    [Source("character reload trace")]
    public long ReloadCount;

    [FieldOffset(0x1E688)]
    [Source("character reload trace")]
    public float ReloadTimer;

    /// <summary>Leftover of a debug reload of the players' equipment models</summary>
    [FieldOffset(0x1E68C)]
    [Source("inferred: 50A1F0 and 50A160 use it with PlayerPartsReloadTimer to refresh every player; nothing sets it")]
    public bool IsPlayerPartsReloading;

    /// <summary>Seconds left for that reload</summary>
    [FieldOffset(0x1E690)]
    [Source("inferred: 50A1F0 counts it down and refreshes the players of every set except the ghosts")]
    public float PlayerPartsReloadTimer;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1E694)]
    public byte Unk_1E694;

    /// <summary>Every character looks for the ground under it again in the next frame</summary>
    [FieldOffset(0x1E695)]
    [Source("5F5B00 and 5F5D00 set it when an event turns collision on; 5113A0 then sets ChrIns.IsGroundResetRequested on every updated character")]
    public bool IsGroundResetRequested;

    /// <summary>First node of a chain: the character, then the next node</summary>
    [FieldOffset(0x1E698)]
    [Source("5113A0 adds a node at the end for each character updated in this frame")]
    public nint UpdatedChrsFirst;

    /// <summary>Last node of that chain</summary>
    [FieldOffset(0x1E6A0)]
    [Source("5113A0 hangs the next node onto it")]
    public nint UpdatedChrsLast;

    /// <summary>First node of the characters skipped in this frame</summary>
    [FieldOffset(0x1E6A8)]
    [Source("5113A0 adds characters here whose update interval says it is not their turn")]
    public nint SkippedChrsFirst;

    /// <summary>Last node of that chain</summary>
    [FieldOffset(0x1E6B0)]
    [Source("5113A0 hangs the next node onto it")]
    public nint SkippedChrsLast;

    /// <summary>First node of the characters that are not updated at all</summary>
    [FieldOffset(0x1E6B8)]
    [Source("5113A0 adds characters here whose UpdateFrequency is -1")]
    public nint NotUpdatedChrsFirst;

    /// <summary>Last node of that chain</summary>
    [FieldOffset(0x1E6C0)]
    [Source("5113A0 hangs the next node onto it")]
    public nint NotUpdatedChrsLast;

    /// <summary>First of 197 pointers to the nodes of the three chains, one per character set</summary>
    [FieldOffset(0x1E6C8)]
    [Source("50D790 allocates one array per character set and 511F10 frees them all at the end of the frame")]
    public nint ChrListNodes;

    /// <summary>The camera that follows the player</summary>
    [FieldOffset(0x1ECF0)]
    [Source("the camera code 3D24F0 reads CS::ChrCam from it")]
    public ChrCam* ChrCam;

    /// <summary>Puts characters back after resting and removes characters queued for deletion</summary>
    [FieldOffset(0x1ECF8)]
    [Source("runs 50F220 in the task group WorldChrMan_Respawn (36h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan RespawnTask;

    /// <summary>Collects every character into AllChrs</summary>
    [FieldOffset(0x1ED28)]
    [Source("runs 512400 in the task group WorldChrMan_Prepare (37h)")]
    public CSEzVoidTask_CSEzTask PrepareTask;

    /// <summary>Counts the frame and refreshes the multiplayer flags</summary>
    [FieldOffset(0x1ED50)]
    [Source("runs 512180 in the task group WorldChrMan_PrePhysics (3Bh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan PrePhysicsTask;

    /// <summary>Fills the budgets for characters updated often</summary>
    [FieldOffset(0x1ED80)]
    [Source("runs 510570 in the task group WorldChrMan_CalcOmissionLevel_Begin (3Ch)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan OmissionLevelBeginTask;

    /// <summary>Memory source of OmissionTasks</summary>
    [FieldOffset(0x1EDB0)]
    [Source("first member of the list 50E940 fills with 6 tasks")]
    public nint OmissionTasksAllocator;

    /// <summary>First of the tasks that choose how often each character is updated</summary>
    [FieldOffset(0x1EDB8)]
    [Source("50E940 makes 6 tasks that run 510120; 50B820 starts them in the group WorldChrMan_CalcOmissionLevel")]
    public nint OmissionTasksBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x1EDC0)]
    [Source("50B820 walks the list up to it")]
    public nint OmissionTasksEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x1EDC8)]
    [Source("50E940 grows the list when the end reaches it")]
    public nint OmissionTasksCapacityEnd;

    /// <summary>Shares out what is left of the budgets</summary>
    [FieldOffset(0x1EDD0)]
    [Source("runs 510880 in the task group WorldChrMan_CalcOmissionLevel_End (3Eh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan OmissionLevelEndTask;

    /// <summary>Sorts the characters into updated, skipped and not updated</summary>
    [FieldOffset(0x1EE00)]
    [Source("runs 5113A0 in the task group WorldChrMan_ConstructUpdateList (3Fh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ConstructUpdateListTask;

    /// <summary>Handles the character messages from other players</summary>
    [FieldOffset(0x1EE30)]
    [Source("runs 511320 in the task group WorldChrMan_ChrNetwork (40h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrNetworkTask;

    [FieldOffset(0x1EE60)]
    [Source("runs 511E70 in the task group HavokBehavior (4Ah)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan HavokBehaviorTask;

    /// <summary>Frees the nodes of the update chains</summary>
    [FieldOffset(0x1EE90)]
    [Source("runs 511F10 in the task group WorldChrMan_PostPhysics (75h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan PostPhysicsTask;

    /// <summary>Used in place of PrePhysicsTask in frames without a full character update</summary>
    [FieldOffset(0x1EEC0)]
    [Source("runs 512810 in the task group WorldChrMan_PrePhysics (3Bh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ReducedPrePhysicsTask;

    /// <summary>Used in place of HavokBehaviorTask in frames without a full character update</summary>
    [FieldOffset(0x1EEF0)]
    [Source("runs 5126C0 in the task group HavokBehavior (4Ah)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ReducedHavokBehaviorTask;

    /// <summary>Used in place of PostPhysicsTask in frames without a full character update</summary>
    [FieldOffset(0x1EF20)]
    [Source("runs 512760 in the task group WorldChrMan_PostPhysics (75h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ReducedPostPhysicsTask;

    /// <summary>Clears the counters before characters are made active</summary>
    [FieldOffset(0x1EF50)]
    [Source("runs 510070 in the task group WorldChrMan_Update_BackreadRequestPre (7Fh)")]
    public CSEzVoidTask_CSEzTask BackreadRequestPreTask;

    /// <summary>Makes the best candidates active, up to the limit</summary>
    [FieldOffset(0x1EF78)]
    [Source("runs 50FC60 in the task group WorldChrMan_Update_BackreadRequestPost (81h)")]
    public CSEzVoidTask_CSEzTask BackreadRequestPostTask;

    /// <summary>Looks for a mount the player can get on</summary>
    [FieldOffset(0x1EFA0)]
    [Source("runs 50FB90 in the task group WorldChrMan_Update_RideCheck (56h)")]
    public CSEzVoidTask_CSEzTask RideCheckTask;

    /// <summary>Memory source of BackreadTasks</summary>
    [FieldOffset(0x1EFC8)]
    [Source("first member of the list 50E940 fills with 5 tasks")]
    public nint BackreadTasksAllocator;

    /// <summary>First of the tasks that work out each character's distance and whether it should be active</summary>
    [FieldOffset(0x1EFD0)]
    [Source("50E940 adds 3 tasks that run 510EC0 (group ChrIns_CalcUpdateInfo) and 2 that run 510BF0 (group ChrIns_Update_BackreadRequest)")]
    public nint BackreadTasksBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x1EFD8)]
    [Source("50E940 moves it on for each task")]
    public nint BackreadTasksEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x1EFE0)]
    [Source("50E940 grows the list when the end reaches it")]
    public nint BackreadTasksCapacityEnd;

    [FieldOffset(0x1EFE8)]
    [Source("runs 511160 in the task group ChrIns_Prepare (41h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPrepareTask;

    [FieldOffset(0x1F018)]
    [Source("runs 510F90 in the task group ChrIns_PreBehaviorSafe (48h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPreBehaviorSafeTask;

    [FieldOffset(0x1F048)]
    [Source("runs 510E90 in the task group ChrIns_BehaviorSafe (4Ch)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrBehaviorSafeTask;

    /// <summary>Resets NextChrIndex</summary>
    [FieldOffset(0x1F078)]
    [Source("runs 511140 in the task group ChrIns_PrePhysics_Begin (4Dh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPrePhysicsBeginTask;

    /// <summary>Memory source of ChrPrePhysicsTasks</summary>
    [FieldOffset(0x1F0A8)]
    [Source("first member of the list 50E940 fills with 6 tasks")]
    public nint ChrPrePhysicsTasksAllocator;

    /// <summary>First of the tasks that move the characters</summary>
    [FieldOffset(0x1F0B0)]
    [Source("50E940 makes 6 tasks that run 510FF0; 50B820 starts them in the group ChrIns_PrePhysics")]
    public nint ChrPrePhysicsTasksBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x1F0B8)]
    [Source("50B820 walks the list up to it")]
    public nint ChrPrePhysicsTasksEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x1F0C0)]
    [Source("50E940 grows the list when the end reaches it")]
    public nint ChrPrePhysicsTasksCapacityEnd;

    /// <summary>Resets NextChrIndex</summary>
    [FieldOffset(0x1F0C8)]
    [Source("runs 511150 in the task group ChrIns_PrePhysics_End (4Fh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPrePhysicsEndTask;

    [FieldOffset(0x1F0F8)]
    [Source("runs 5110C0 in the task group ChrIns_PrePhysicsSafe (51h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPrePhysicsSafeTask;

    [FieldOffset(0x1F128)]
    [Source("runs 5112A0 in the task group ChrIns_RagdollSafe (52h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrRagdollSafeTask;

    [FieldOffset(0x1F158)]
    [Source("runs 510FC0 in the task group ChrIns_PreClothSafe (65h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPreClothSafeTask;

    [FieldOffset(0x1F188)]
    [Source("runs 510F60 in the task group ChrIns_PostPhysicsSafe (72h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPostPhysicsSafeTask;

    /// <summary>Next entry of AllChrs that a parallel task takes</summary>
    [FieldOffset(0x1F1B8)]
    [Source("the parallel tasks 510120 and 510FF0 take the next number from it, 512640 and 511140 reset it")]
    public int NextChrIndex;

    /// <summary>Memory source of AllChrs</summary>
    [FieldOffset(0x1F1C0)]
    [Source("first member of the list 512400 fills")]
    public nint AllChrsAllocator;

    /// <summary>First entry of the list of all characters</summary>
    [FieldOffset(0x1F1C8)]
    [Source("512400 empties the list each frame and adds every character of every set")]
    public nint AllChrsBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x1F1D0)]
    [Source("512400 moves it on for each character")]
    public nint AllChrsEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x1F1D8)]
    [Source("constructor 504D20 reserves room for 2048 entries")]
    public nint AllChrsCapacityEnd;

    /// <summary>Memory source of ValidateCandidates</summary>
    [FieldOffset(0x1F1E0)]
    [Source("first member of the list 510BF0 fills")]
    public nint ValidateCandidatesAllocator;

    /// <summary>First entry of the characters that could be made active in this frame</summary>
    [FieldOffset(0x1F1E8)]
    [Source("510BF0 adds entries of 10h bytes with a character, its score and a kind; 50FC60 sorts them")]
    public nint ValidateCandidatesBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x1F1F0)]
    [Source("510070 moves it back to the start each frame")]
    public nint ValidateCandidatesEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x1F1F8)]
    [Source("constructor 504D20 reserves room for 256 entries")]
    public nint ValidateCandidatesCapacityEnd;

    /// <summary>Lock for ValidateCandidates and OmissionCandidates</summary>
    [FieldOffset(0x1F200)]
    [Source("510BF0 and 510120 enter it around adding to the two candidate lists")]
    public nint CandidateLock;

    /// <summary>Memory source of OmissionCandidates</summary>
    [FieldOffset(0x1F210)]
    [Source("first member of the list 510120 fills")]
    public nint OmissionCandidatesAllocator;

    /// <summary>First entry of the characters waiting for a share of the update budgets</summary>
    [FieldOffset(0x1F218)]
    [Source("510120 adds characters whose update rate is not settled; 510880 settles them")]
    public nint OmissionCandidatesBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x1F220)]
    [Source("510570 moves it back to the start each frame")]
    public nint OmissionCandidatesEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x1F228)]
    [Source("constructor 504D20 reserves room for 80 entries")]
    public nint OmissionCandidatesCapacityEnd;

    /// <summary>How many more characters may be updated every frame</summary>
    [FieldOffset(0x1F230)]
    [Source("510570 fills it from the table of WorldChrManDbg, 510120 and 510880 take from it")]
    public int FullRateBudget;

    /// <summary>How many more characters may be updated every second frame</summary>
    [FieldOffset(0x1F234)]
    [Source("510570 fills it from the table of WorldChrManDbg, 510120 and 510880 take from it")]
    public int HalfRateBudget;

    /// <summary>Memory source of the deletion queue</summary>
    [FieldOffset(0x1F238)]
    [Source("first member of the queue, set by constructor 504D20")]
    public nint DeleteQueueAllocator;

    /// <summary>Nodes of the queue of characters waiting to be deleted; each holds a character and the next index</summary>
    [FieldOffset(0x1F240)]
    [Source("5071A0 and 50F220 index 10h byte nodes from it")]
    public nint DeleteQueueNodes;

    /// <summary>Index of the first free node, with a change counter in the upper half</summary>
    [FieldOffset(0x1F248)]
    [Source("5071A0 takes a node off it, 50F220 puts it back")]
    public ulong DeleteQueueFreeHead;

    /// <summary>Index of the node to read next, with a change counter in the upper half</summary>
    [FieldOffset(0x1F250)]
    [Source("50F220 takes characters from here and deletes them with 50B5C0")]
    public ulong DeleteQueueHead;

    /// <summary>Index of the last node, with a change counter in the upper half</summary>
    [FieldOffset(0x1F258)]
    [Source("5071A0 adds characters here, 508320 exchanges it")]
    public ulong DeleteQueueTail;

    /// <summary>Resets NextChrIndex</summary>
    [FieldOffset(0x1F260)]
    [Source("runs 512640 in the task group ChrIns_CalcUpdateInfo_PerfBegin (38h)")]
    public CSEzVoidTask_CSEzTask CalcUpdateInfoBeginTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x1F288)]
    [Source("runs 512650 in the task group ChrIns_CalcUpdateInfo_PerfEnd (3Ah)")]
    public CSEzVoidTask_CSEzTask CalcUpdateInfoEndTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x1F2B0)]
    [Source("runs 512620 in the task group ChrIns_AILogic_PerfBegin (43h)")]
    public CSEzVoidTask_CSEzTask AiLogicBeginTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x1F2D8)]
    [Source("runs 512630 in the task group ChrIns_AILogic_PerfEnd (45h)")]
    public CSEzVoidTask_CSEzTask AiLogicEndTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x1F300)]
    [Source("runs 512680 in the task group ChrIns_PreBehavior (47h)")]
    public CSEzVoidTask_CSEzTask PreBehaviorPerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x1F328)]
    [Source("runs 512690 in the task group ChrIns_PreBehaviorSafe (48h)")]
    public CSEzVoidTask_CSEzTask PreBehaviorSafePerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x1F350)]
    [Source("runs 5126A0 in the task group ChrIns_PreCloth (64h)")]
    public CSEzVoidTask_CSEzTask PreClothPerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x1F378)]
    [Source("runs 5126B0 in the task group ChrIns_PreClothSafe (65h)")]
    public CSEzVoidTask_CSEzTask PreClothSafePerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x1F3A0)]
    [Source("runs 512660 in the task group ChrIns_PostPhysics (71h)")]
    public CSEzVoidTask_CSEzTask PostPhysicsPerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0x1F3C8)]
    [Source("runs 512670 in the task group ChrIns_PostPhysicsSafe (72h)")]
    public CSEzVoidTask_CSEzTask PostPhysicsSafePerfTask;
}
