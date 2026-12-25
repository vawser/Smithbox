using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldChrManImp. Every character of the loaded world: the character sets per map, the player, ghosts, allies and network copies</summary>
[GameClass("CS::WorldChrManImp", Vtable = 0x383DAE8, Size = 0xAF00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAF00)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First bytes of the memory that Areas points to</summary>
    [FieldOffset(0x10)]
    [Source("constructor 9793D0 clears 320h bytes here, room for 20 entries of 28h, and points Areas at them")]
    public nint AreaStorage;

    /// <summary>Not named yet. Seen: passed as rcx to 702AF0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt32); points to a table of 8-byte steps (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x320)]
    public ulong Unk_320;

    /// <summary>Not named yet. Seen: compared with -1; passed as rdx to 23E40A0; used in add with WorldChrMan&lt;CS::WorldChrManImp&gt;+328.</summary>
    [FieldOffset(0x328)]
    public ulong Unk_328;

    /// <summary>First bytes of the memory that Blocks points to</summary>
    [FieldOffset(0x330)]
    [Source("constructor 9793D0 clears 5C00h bytes here, room for 64 entries of 170h, and points Blocks at them")]
    public nint BlockStorage;

    /// <summary>Not named yet. Seen: shr 6.</summary>
    [FieldOffset(0x368)]
    public byte Unk_368;

    /// <summary>Not named yet. Seen: passed as rcx to 10E12A0; tested for 0.</summary>
    [FieldOffset(0x47F8)]
    public ulong Unk_47F8;

    /// <summary>First bytes of the memory that GridAreas points to</summary>
    [FieldOffset(0x5F30)]
    [Source("constructor 9793D0 clears 460h bytes here and points GridAreas at them")]
    public nint GridAreaStorage;

    /// <summary>List of the maps that make up the world</summary>
    [FieldOffset(0x6390)]
    [Source("constructor 9793D0 stores its second argument here; 982600 reads the number of blocks from its +190")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of ordinary map areas that hold characters</summary>
    [FieldOffset(0x6398)]
    [Source("constructor 9793D0 builds this many entries of Areas")]
    public int AreaCount;

    /// <summary>Array with the characters of each ordinary map area</summary>
    [FieldOffset(0x63A0)]
    [Source("constructor 9793D0 builds each entry as CS::WorldAreaChr")]
    public WorldAreaChr* Areas;

    /// <summary>Number of ordinary map blocks that hold characters</summary>
    [FieldOffset(0x63A8)]
    [Source("constructor 9793D0 builds this many entries of Blocks")]
    public int BlockCount;

    /// <summary>Array with the characters of each ordinary map block</summary>
    [FieldOffset(0x63B0)]
    [Source("constructor 9793D0 builds each entry as CS::WorldBlockChr")]
    public WorldBlockChr* Blocks;

    /// <summary>Number of map areas made of tiles</summary>
    [FieldOffset(0x63B8)]
    [Source("constructor 9793D0 builds this many entries of GridAreas")]
    public int GridAreaCount;

    /// <summary>Array with the characters of each tiled map area</summary>
    [FieldOffset(0x63C0)]
    [Source("constructor 9793D0 builds each entry as CS::WorldGridAreaChr")]
    public WorldGridAreaChr* GridAreas;

    /// <summary>Characters of map area 1</summary>
    [FieldOffset(0x63C8)]
    [Source("constructor 9793D0 builds it with 98D9C0 for the first area number in the table 37BCD58, 1, and adds it to AllAreas; null if the world has no such area")]
    public nint MapArea1Chrs;

    /// <summary>Characters of map area 95</summary>
    [FieldOffset(0x63D0)]
    [Source("constructor 9793D0 builds it with 98D9C0 for the second area number in the table 37BCD58, 95, and adds it to AllAreas; null if the world has no such area")]
    public nint MapArea95Chrs;

    /// <summary>First of up to 42 pointers to every area: ordinary ones, then the tiled ones, then the two at 63C8 and 63D0</summary>
    [FieldOffset(0x63D8)]
    [Source("97FFB0 searches it for an area number; constructor 9793D0 clears 150h bytes here")]
    public nint AllAreas;

    /// <summary>Number of areas in AllAreas</summary>
    [FieldOffset(0x6528)]
    [Source("97FFB0 loops over AllAreas this many times; constructor 9793D0 counts it up for each area")]
    public int AllAreaCount;

    /// <summary>Number of the map area that was looked up last</summary>
    [FieldOffset(0x6530)]
    [Source("97FFB0 stores the area number it has found and tries it first at the next call")]
    public int LastFoundAreaNumber;

    /// <summary>Place in AllAreas of the area that was looked up last</summary>
    [FieldOffset(0x6534)]
    [Source("97FFB0 stores the place of that area in AllAreas")]
    public int LastFoundAreaIndex;

    /// <summary>The local player and the other players of a session</summary>
    [FieldOffset(0x6538)]
    [Source("constructor 9793D0 builds CS::ChrSet here; 97D880 creates the main player in it")]
    public ChrSet PlayerChrSet;

    /// <summary>Ghosts and replays</summary>
    [FieldOffset(0x6590)]
    [Source("constructor 9793D0 builds CS::ChrSet here; 982600 registers it at the block count plus 2, the set of the ghosts in Elden Ring")]
    public ChrSet GhostChrSet;

    /// <summary>Characters made for testing</summary>
    [FieldOffset(0x65E8)]
    [Source("constructor 9793D0 builds CS::ChrSet here; 982600 registers it at the block count plus 3; 97D700 creates a character in it and adds it to DebugChrs")]
    public ChrSet DebugChrSet;

    /// <summary>Characters that don't belong to one map block, found by handle</summary>
    [FieldOffset(0x6640)]
    [Source("constructor 9793D0 builds CS::OpenFieldChrSet here; 982600 registers it at the block count plus 4")]
    public OpenFieldChrSet OpenFieldChrSet;

    /// <summary>Number of character sets in use</summary>
    [FieldOffset(0xA558)]
    [Source("985B50 adds one when it registers a set; 983A30 loops over ChrSetTable with it")]
    public int ChrSetCount;

    /// <summary>Memory source of ChrSetTable</summary>
    [FieldOffset(0xA560)]
    [Source("constructor 9793D0 allocates the 326 entries of ChrSetTable with it")]
    public nint ChrSetTableAllocator;

    /// <summary>First of 326 entries of the character sets in use, sorted by set index</summary>
    [FieldOffset(0xA568)]
    [Source("985B50 inserts an entry of 18h bytes with the set, its index and its map block; constructor 9793D0 makes room for 146h entries")]
    public nint ChrSetTable;

    /// <summary>End of ChrSetTable</summary>
    [FieldOffset(0xA570)]
    [Source("constructor 9793D0 sets it past the 326 entries")]
    public nint ChrSetTableEnd;

    /// <summary>End of the memory reserved for ChrSetTable</summary>
    [FieldOffset(0xA578)]
    [Source("constructor 9793D0, last member of the vector")]
    public nint ChrSetTableCapacityEnd;

    /// <summary>Memory source of ChrSetsByIndex</summary>
    [FieldOffset(0xA580)]
    [Source("constructor 9793D0 allocates the 326 pointers of ChrSetsByIndex with it")]
    public nint ChrSetsByIndexAllocator;

    /// <summary>First of 326 character set pointers by set index: one per block, then players, ghosts, test characters and the open field set</summary>
    [FieldOffset(0xA588)]
    [Source("97F470 takes the set of a character handle from it by set index; 985E50 clears one")]
    public nint ChrSetsByIndex;

    /// <summary>End of ChrSetsByIndex</summary>
    [FieldOffset(0xA590)]
    [Source("97F470 and 985E50 get the number of pointers from it")]
    public nint ChrSetsByIndexEnd;

    /// <summary>End of the memory reserved for ChrSetsByIndex</summary>
    [FieldOffset(0xA598)]
    [Source("constructor 9793D0, last member of the vector")]
    public nint ChrSetsByIndexCapacityEnd;

    /// <summary>Character of the local player.</summary>
    [FieldOffset(0xA5A0)]
    [Source("read as the local player all over the game, for example by 47B680 and 4828A0")]
    public PlayerIns* MainPlayer;

    [FieldOffset(0xA5A8)]
    public ulong Unk_A5A8;

    /// <summary>Not named yet. Seen: passed as rcx to B8F9E0.</summary>
    [FieldOffset(0xA5B0)]
    public byte Unk_A5B0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xA5B1)]
    public byte Unk_A5B1;

    /// <summary>Frames counted since the world was made</summary>
    [FieldOffset(0xA5B8)]
    [Source("988CD0 adds 1 each frame")]
    public int FrameCount;

    /// <summary>Number of the character whose turn is next when characters take turns, two in each frame</summary>
    [FieldOffset(0xA5BC)]
    [Source("9860E0 sets ChrIns+3B0 for two characters each frame, starting with the one that has this number, and moves it on; back to 0 at the end")]
    public int NextTurnChrIndex;

    /// <summary>Step of putting the characters back: 0 none, 1 asked for and waiting for their data, 2 characters are put back, 3 events were told, 4 finishing</summary>
    [FieldOffset(0xA5C0)]
    [Source("981FA0 sets 1 when it is 0; 985F40 waits at 1 until every area is ready (virtual 60), calls virtual 70 of the areas and sets 2; A9F9C0 calls A9E790 with the event manager and sets 3, then 4; 985F40 calls virtual 68 of the areas and sets 0")]
    public int RespawnState;

    /// <summary>Every character that should be active is loaded</summary>
    [FieldOffset(0xA5C4)]
    [Source("97C4A0 clears it when an active character's virtual 618 says it isn't ready")]
    public bool AreActiveChrsLoaded;

    /// <summary>Every active character has finished its preparation</summary>
    [FieldOffset(0xA5C5)]
    [Source("97C4A0 keeps it only while bit 0 of ChrIns+369 is set for every active character; the epilogue of a cutscene (11F1A20) waits for it")]
    public bool AreActiveChrsReady;

    /// <summary>Looks after the summoned AI allies.</summary>
    [FieldOffset(0xA5C8)]
    [Source("982600 creates it, 983A30 updates it every frame")]
    public nint SummonBuddyManager;

    /// <summary>Lua state of the characters' behaviour scripts</summary>
    [FieldOffset(0xA5D0)]
    [Source("constructor 9793D0 allocates D0h bytes and builds it with 95F0D0 under the name \"CSChrActLua\"; the behaviour functions 9608C0 and 960B70 use it")]
    public ChrActLua* ChrActLua;

    /// <summary>Would keep the enemies alike between the players of a session; it holds no data in this game</summary>
    [FieldOffset(0xA5F0)]
    [Source("inferred: stands in the place of Elden Ring's NetChrSync; constructor 9793D0 makes an object of 1 byte with 957E40, and what 985B50 calls on it, 958270, is empty")]
    public nint NetChrSync;

    /// <summary>SpEffects for the other players; it holds no data in this game</summary>
    [FieldOffset(0xA5F8)]
    [Source("inferred: constructor 9793D0 makes an object of 1 byte here, in the place of Elden Ring's queue")]
    public nint SpEffectSyncQueue;

    /// <summary>Object that takes in damage from the other players; it holds no data</summary>
    [FieldOffset(0xA600)]
    [Source("987CB0 reads the damage messages 15h and 0Fh with it")]
    public nint DamageReceiver;

    /// <summary>Gravity of falling characters</summary>
    [FieldOffset(0xA60C)]
    [Source("constructor 9793D0 copies TentativePlayerParam.MovementGravity; 83E7A0, 84E4E0 and 854680 use it as downward acceleration; A6C8A0, the warp code, writes it")]
    public float FallGravity;

    /// <summary>Highest falling speed, in km/h</summary>
    [FieldOffset(0xA610)]
    [Source("constructor 9793D0 copies TentativePlayerParam.FallMaxSpeedKMH; 83E7A0 multiplies by its scale and limits the fall with it")]
    public float MaxFallSpeed;

    /// <summary>No character is updated, as asked for by events and warps</summary>
    [FieldOffset(0xA614)]
    [Source("B01DF0, CSEventUtility::SetDisableAllChrUpdate, stores its argument; AF72E0 copies it into bit 3 of ChrIns+36B of every character")]
    public bool DisableAllChrUpdate;

    /// <summary>The slow motion after a death is over</summary>
    [FieldOffset(0xA615)]
    [Source("inferred: 753A60 sets it when the death of a character lets its slow motion end; the arena menus A62700 and 11122F0 stop waiting for NpcArenaGameEffectParam.slowWaitTime once it is set")]
    public bool IsDeathEffectFinished;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0xA617)]
    public byte Unk_A617;

    [FieldOffset(0xA618)]
    public ulong Unk_A618;

    /// <summary>Characters made active in the last pass</summary>
    [FieldOffset(0xA620)]
    [Source("97C4A0 adds one for each character it makes active, and stops at the limit held by the settings object 4E0F740, which the WorldChrMan constructor creates")]
    public int ActiveChrCount;

    /// <summary>Active characters that stand on ground whose groups are on</summary>
    [FieldOffset(0xA624)]
    [Source("97C4A0 adds one for each active character whose GroundGroups share a bit with the groups of its map block, and for those that are always active")]
    public int ActiveGroundGroupChrCount;

    /// <summary>Value the ally manager gets every frame; -1 when unset</summary>
    [FieldOffset(0xA628)]
    [Source("inferred: 983A30 hands it to SummonBuddyManager's update 745660 each frame, or 0 while a cutscene plays")]
    public int BuddySummonTarget;

    /// <summary>Characters left inactive in the last pass because their draw groups are off</summary>
    [FieldOffset(0xA62C)]
    [Source("97C4A0 adds one for each character that is not always drawn (73F8C0) and whose DisplayGroups share no bit with those in use; it then sets bit 0 of ChrIns+4274")]
    public int DrawGroupsOffChrCount;

    /// <summary>Characters that were left out for their draw groups alone</summary>
    [FieldOffset(0xA630)]
    [Source("97C4A0 adds one for each inactive character whose reasons in ChrIns+4274 are bits 0 and 3 only")]
    public int OnlyDrawGroupsOffChrCount;

    /// <summary>Memory source of DebugChrs</summary>
    [FieldOffset(0xA638)]
    [Source("first member of the vector that 97D700 adds to")]
    public nint DebugChrsAllocator;

    /// <summary>First entry of the list of characters made for testing</summary>
    [FieldOffset(0xA640)]
    [Source("97D700 adds a new test character to the vector that starts here")]
    public nint DebugChrsBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0xA648)]
    [Source("981D50 moves it back one when it takes a character out")]
    public nint DebugChrsEnd;

    /// <summary>End of the memory reserved for DebugChrs</summary>
    [FieldOffset(0xA650)]
    [Source("97D700 grows the list when DebugChrsEnd reaches it")]
    public nint DebugChrsCapacityEnd;

    /// <summary>Creates characters for testing</summary>
    [FieldOffset(0xA658)]
    [Source("constructor 9793D0 allocates 3F0h bytes and builds it with 9ACBE0; 988CD0 updates it")]
    public nint DebugChrCreator;

    /// <summary>Memory source of ReloadList</summary>
    [FieldOffset(0xA660)]
    [Source("980A20 frees the entries of ReloadList with it")]
    public nint ReloadListAllocator;

    /// <summary>Characters that wait for a reload.</summary>
    [FieldOffset(0xA668)]
    [Source("980B60 goes through it while ReloadCount isn't 0")]
    public nint ReloadList;

    /// <summary>Number of entries in ReloadList.</summary>
    [FieldOffset(0xA670)]
    [Source("980CA0 adds an entry for a character model name, 980A20 removes them and counts down; 980B60 stops at once when it is 0")]
    public long ReloadCount;

    /// <summary>Seconds until the next reload.</summary>
    [FieldOffset(0xA678)]
    [Source("980B60 counts it down with the frame time")]
    public float ReloadTimer;

    /// <summary>Leftover of a debug reload of the players' parts</summary>
    [FieldOffset(0xA67C)]
    [Source("inferred: 980F70 and 980EE0 use it with PlayerPartsReloadTimer to refresh the characters of every set except the players' own set index; nothing sets it")]
    public bool IsPlayerPartsReloading;

    /// <summary>Seconds left for that reload</summary>
    [FieldOffset(0xA680)]
    [Source("inferred: 980F70 counts it down and 980EE0 sets it to 0 with IsPlayerPartsReloading")]
    public float PlayerPartsReloadTimer;

    /// <summary>Not named yet. Seen: passed as rdx to 1DAC67.</summary>
    [FieldOffset(0xA684)]
    public byte Unk_A684;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xA685)]
    public byte Unk_A685;

    /// <summary>Where the models of the characters are drawn</summary>
    [FieldOffset(0xA688)]
    [Source("733590, 946D60 and B64290 (ChrIns virtual 4F8) and their partners at 510 pass it to the model code")]
    public ModelDrawHolder* ModelDrawHolder;

    /// <summary>Six planes of four numbers each: the planes of the camera's view</summary>
    [FieldOffset(0xA690)]
    [Source("74A7B0 tests a character's sphere and boxes against these six planes to see if it is on screen")]
    public fixed float CameraPlanes[24];

    /// <summary>The camera that follows the player</summary>
    [FieldOffset(0xA790)]
    [Source("988380 updates it; the pad code 71FD30 and the homing code 7D57C0 read it")]
    public ChrCam* ChrCam;

    /// <summary>Not named yet. Seen: passed as r9 to 6F2E90; passed as rcx to 6F2E90; set to CS::MoveMapStep+118 (CS::MoveMapStep+118*).</summary>
    [FieldOffset(0xA798)]
    public MoveMapStep_118* Unk_A798;

    /// <summary>Updates the camera target and the planes of the view</summary>
    [FieldOffset(0xA7A0)]
    [Source("runs 988380; 981FC0 runs it in the task group ChrIns_CalcUpdateInfo_PerfBegin (38h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan CalcUpdateInfoTask;

    /// <summary>Counts the frame, updates the test character creator and chooses which characters are active</summary>
    [FieldOffset(0xA7D0)]
    [Source("inferred: 988CD0 does this work and nothing else calls it; 981FC0 runs it in the task group WorldChrMan_PrePhysics (3Bh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan PrePhysicsTask;

    [FieldOffset(0xA800)]
    [Source("inferred: lies between PrePhysicsTask and PostPhysicsTask as in Elden Ring; 981FC0 doesn't run it")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan HavokBehaviorTask;

    /// <summary>Updates the paired animations, the lock-on points and the lock-on</summary>
    [FieldOffset(0xA830)]
    [Source("runs 988A60; 981FC0 runs it in the task group WorldChrMan_PostPhysics (6Eh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan PostPhysicsTask;

    /// <summary>Used in place of PrePhysicsTask in frames without a full character update</summary>
    [FieldOffset(0xA860)]
    [Source("runs 989370; 981FC0 runs it in the task group WorldChrMan_PrePhysics (3Bh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ReducedPrePhysicsTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xA890)]
    [Source("runs 989190, which is empty")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ReducedHavokBehaviorTask;

    /// <summary>Used in place of PostPhysicsTask in frames without a full character update</summary>
    [FieldOffset(0xA8C0)]
    [Source("runs 9891A0; 981FC0 runs it in the task group WorldChrMan_PostPhysics (6Eh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ReducedPostPhysicsTask;

    /// <summary>Prepares every active character for the frame and starts the AI</summary>
    [FieldOffset(0xA920)]
    [Source("runs 9888A0; 981FC0 runs it in the task group ChrIns_Prepare (3Ch)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPrepareTask;

    /// <summary>Calls virtual C0 of every active character</summary>
    [FieldOffset(0xA950)]
    [Source("runs 988790; 981FC0 runs it in the task group ChrIns_PreBehaviorSafe (45h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPreBehaviorSafeTask;

    /// <summary>Calls virtual D0 of every active character</summary>
    [FieldOffset(0xA980)]
    [Source("runs 988620; 981FC0 runs it in the task group ChrIns_BehaviorSafe (4Ah)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrBehaviorSafeTask;

    /// <summary>Calls virtual E0 of every active character</summary>
    [FieldOffset(0xA9B0)]
    [Source("runs 988870; 981FC0 runs it in the task group ChrIns_PreProxySafe (4Ch)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPreProxySafeTask;

    /// <summary>Moves the collision bodies of the characters</summary>
    [FieldOffset(0xA9E0)]
    [Source("runs 988650; 981FC0 runs it in the task group ChrIns_HavokProxy (4Dh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrHavokProxyTask;

    /// <summary>Calls virtual F0 of every active character</summary>
    [FieldOffset(0xAA10)]
    [Source("runs 988930; 981FC0 runs it in the task group ChrIns_ProxySafe (4Fh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrProxySafeTask;

    /// <summary>Last step of the characters before the physics</summary>
    [FieldOffset(0xAA40)]
    [Source("981FC0 runs it in the task group ChrIns_PrePhysicsSafe (51h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPrePhysicsSafeTask;

    /// <summary>Last step of the characters after the physics, with their sounds</summary>
    [FieldOffset(0xAAA0)]
    [Source("runs 988710; 981FC0 runs it in the task group ChrIns_PostPhysicsSafe (6Dh)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrPostPhysicsSafeTask;

    /// <summary>Step of the characters' ragdolls</summary>
    [FieldOffset(0xAAD0)]
    [Source("runs 988960; 981FC0 runs it in the task group ChrIns_RagdollBody (54h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrRagdollBodyTask;

    /// <summary>Calls virtual 110 of every active character, after the bullets' attack steps</summary>
    [FieldOffset(0xAB00)]
    [Source("runs 9889B0; 981FC0 runs it in the task group ChrIns_ShootSafe (63h)")]
    public CSEzUpdateTask_CSEzRabbitTask_WorldChrMan ChrShootSafeTask;

    /// <summary>Memory source of AiTasks</summary>
    [FieldOffset(0xAB30)]
    [Source("982600 adds the tasks to the vector that starts here")]
    public nint AiTasksAllocator;

    /// <summary>Start of the tasks that run the AI, one for each Lua state</summary>
    [FieldOffset(0xAB38)]
    [Source("982600 makes one task for each AI Lua state and puts it into the group ChrIns_AILogic (3Eh)")]
    public nint AiTasksBegin;

    /// <summary>End of the AI tasks in use</summary>
    [FieldOffset(0xAB40)]
    [Source("982600 takes the newest task from here")]
    public nint AiTasksEnd;

    /// <summary>First of six lists of the characters whose AI runs this frame, one for each Lua state</summary>
    [FieldOffset(0xAB50)]
    [Source("982240 adds a character to one of six lists of 20h bytes, chosen by 97D4E0; task function 988500 works one off")]
    public nint AiChrLists;

    /// <summary>Next of the AI lists to be worked off</summary>
    [FieldOffset(0xAC10)]
    [Source("988500 counts it up from several threads and takes the list with that number")]
    public int NextAiListIndex;

    /// <summary>The jobs that go through AiRequestChrs</summary>
    [FieldOffset(0xAC18)]
    [Source("inferred: 983390 starts one job on each thread with it, 9834E0 waits for them")]
    public CSEzWork* AiWork;

    /// <summary>Signal that lets the paused jobs go on</summary>
    [FieldOffset(0xAC20)]
    [Source("982100 waits on it while IsAiWorkPaused; 983530 resets it to pause and sets it to go on")]
    public nint AiWorkSignal;

    /// <summary>Lock of AiRequestChrs</summary>
    [FieldOffset(0xAC30)]
    [Source("982280 locks it while it adds a character")]
    public nint AiRequestLock;

    /// <summary>Jobs that wait or are done</summary>
    [FieldOffset(0xAC60)]
    [Source("982100 counts itself in when it waits and out when it goes on; 983530 waits for every thread to be in")]
    public int WaitingAiJobCount;

    /// <summary>Next entry of AiRequestChrs</summary>
    [FieldOffset(0xAC64)]
    [Source("982100 counts it up to take the next character")]
    public int NextAiRequestIndex;

    /// <summary>The jobs are held</summary>
    [FieldOffset(0xAC68)]
    [Source("983530 sets and clears it, 982100 waits while it is set")]
    public bool IsAiWorkPaused;

    /// <summary>Memory source of AiRequestChrs</summary>
    [FieldOffset(0xAC70)]
    [Source("982280 adds to the vector that starts here")]
    public nint AiRequestChrsAllocator;

    /// <summary>Start of the handles of characters whose AI asked for more work this frame</summary>
    [FieldOffset(0xAC78)]
    [Source("982280, called by the AI update 525670, adds a character's handle once; 982100 calls virtual 138 of each of them")]
    public nint AiRequestChrsBegin;

    /// <summary>End of those handles</summary>
    [FieldOffset(0xAC80)]
    [Source("9834E0 sets it back to AiRequestChrsBegin")]
    public nint AiRequestChrsEnd;

    /// <summary>Characters whose AI ran in the last pass, one count for each Lua state</summary>
    [FieldOffset(0xAC90)]
    [Source("988500 stores the number of characters it went through for each of AiChrLists")]
    public fixed int AiListCounts[6];

    /// <summary>Memory source of AiListIndexMap</summary>
    [FieldOffset(0xACA8)]
    [Source("first member of the map 97D4E0 searches")]
    public nint AiListIndexMapAllocator;

    /// <summary>Head node of the map from character handle to the AI list the character is fixed to</summary>
    [FieldOffset(0xACB0)]
    [Source("97D4E0 searches it for a character's handle and returns the byte beside it")]
    public nint AiListIndexMap;

    /// <summary>Characters with a fixed AI list</summary>
    [FieldOffset(0xACB8)]
    [Source("size beside the map head, set to 0 by constructor 9793D0")]
    public long AiListIndexCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0xACC0)]
    public ulong Unk_ACC0;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xACC8)]
    [Source("constructor 9793D0 puts it into the task group ChrIns_CalcUpdateInfo_PerfBegin (38h); it runs 989030, which is empty")]
    public CSEzVoidTask_CSEzTask CalcUpdateInfoBeginTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xACF0)]
    [Source("constructor 9793D0 puts it into the task group ChrIns_CalcUpdateInfo_PerfEnd (3Ah); it runs 989040, which is empty")]
    public CSEzVoidTask_CSEzTask CalcUpdateInfoEndTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xAD18)]
    [Source("constructor 9793D0 puts it into the task group ChrIns_AILogic_PerfBegin (3Dh); it runs 989010, which is empty")]
    public CSEzVoidTask_CSEzTask AiLogicBeginTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xAD40)]
    [Source("constructor 9793D0 puts it into the task group ChrIns_AILogic_PerfEnd (3Fh); it runs 989020, which is empty")]
    public CSEzVoidTask_CSEzTask AiLogicEndTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xAD68)]
    [Source("constructor 9793D0 puts it into the task group ChrIns_PreBehavior (43h); it runs 989070, which is empty")]
    public CSEzVoidTask_CSEzTask PreBehaviorPerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xAD90)]
    [Source("constructor 9793D0 puts it into the task group ChrIns_PreBehaviorSafe (45h); it runs 989080, which is empty")]
    public CSEzVoidTask_CSEzTask PreBehaviorSafePerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xADB8)]
    [Source("inferred: it runs 9890B0, which is empty, and stands between the tasks of ChrIns_PreBehaviorSafe and ChrIns_PrePhysicsSafe; its group is hidden in the constructor")]
    public CSEzVoidTask_CSEzTask PrePhysicsPerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xADE0)]
    [Source("constructor 9793D0 puts it into the task group ChrIns_PrePhysicsSafe (51h); it runs 9890C0, which is empty")]
    public CSEzVoidTask_CSEzTask PrePhysicsSafePerfTask;

    [FieldOffset(0xAE08)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0xAE30)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_AE30;

    [FieldOffset(0xAE58)]
    [Source("constructor 9793D0 puts it into the task group ChrIns_PostPhysics (6Ch)")]
    public CSEzVoidTask_CSEzTask PostPhysicsPerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xAE80)]
    [Source("constructor 9793D0 puts it into the task group ChrIns_PostPhysicsSafe (6Dh); it runs 989060, which is empty")]
    public CSEzVoidTask_CSEzTask PostPhysicsSafePerfTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xAEA8)]
    [Source("constructor 9793D0 puts it into the task group ChrIns_UpdateDraw_Begin (70h); it runs 9890D0, which is empty")]
    public CSEzVoidTask_CSEzTask UpdateDrawBeginTask;

    /// <summary>Does nothing in the released game</summary>
    [FieldOffset(0xAED0)]
    [Source("constructor 9793D0 puts it into the task group ChrIns_UpdateDraw_End (72h); it runs 9890E0, which is empty")]
    public CSEzVoidTask_CSEzTask UpdateDrawEndTask;
}
