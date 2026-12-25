using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldAiManagerImp. Runs every character's AI: the Lua scripts, the battle and logic goals, AI sounds, platoons and the AI side of each loaded map.</summary>
[GameClass("CS::CSWorldAiManagerImp", Vtable = 0x2C06DD8, Size = 0x3A80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A80)]
public unsafe struct CSWorldAiManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>List of the maps the world can load; the arrays below have the same order and counts.</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument, its area, block and grid area counts size the three arrays below")]
    public WorldInfo* WorldInfo;

    [FieldOffset(0x18)]
    [Source("constructor builds that many CSWorldAreaAi, taken from the world info")]
    public int AreaCount;

    /// <summary>Array of AreaCount entries of 0x30 bytes, one for each legacy map area.</summary>
    [FieldOffset(0x20)]
    [Source("constructor builds CSWorldAreaAi here")]
    public CSWorldAreaAi* Areas;

    [FieldOffset(0x28)]
    [Source("constructor builds that many CSWorldBlockAi, taken from the world info")]
    public int BlockCount;

    /// <summary>Array of BlockCount entries of 0x40 bytes, one for each map block; holds the block's AI scripts and platoons.</summary>
    [FieldOffset(0x30)]
    [Source("same use as in ER, function 32DAF0")]
    public CSWorldBlockAi* Blocks;

    [FieldOffset(0x38)]
    [Source("constructor builds that many CSWorldGridAreaAi, taken from the world info")]
    public int GridAreaCount;

    /// <summary>Array of GridAreaCount entries of 0x40 bytes, one for each open world area.</summary>
    [FieldOffset(0x40)]
    [Source("constructor builds CSWorldGridAreaAi here")]
    public CSWorldGridAreaAi* GridAreas;

    /// <summary>Pointers to all CSWorldAreaAi and CSWorldGridAreaAi, AllAreaCount of them are used.</summary>
    [FieldOffset(0x2690)]
    [Source("constructor 32DAF0 fills it with the addresses of the areas, then of the grid areas; 334390 searches it by area number")]
    public fixed long AllAreas[30];

    /// <summary>How many entries of the pointer list before it (areas first, then grid areas) are used.</summary>
    [FieldOffset(0x2780)]
    [Source("constructor adds 1 for every area and grid area it lists at 2690")]
    public int AllAreaCount;

    /// <summary>AI area of the loaded open world map.</summary>
    [FieldOffset(0x2788)]
    [Source("334390 keeps the area found for area numbers 60 to 88 here and answers with it for 20 to 53 and 89")]
    public nint OpenWorldArea;

    [FieldOffset(0x2790)]
    [Source("allocator of the block queue that 330470 and 332460 read")]
    public nint AiLuasAllocator;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x2798)]
    public ulong Unk_2798;

    /// <summary>Table of the blocks that hold the pointers to the Lua states (CSAiLua).</summary>
    [FieldOffset(0x27A0)]
    [Source("332460 takes the entry of a given index from its blocks of two")]
    public nint AiLuaBlocks;

    [FieldOffset(0x27A8)]
    [Source("332460 wraps the block index with it, always a power of 2")]
    public long AiLuaBlockCount;

    [FieldOffset(0x27B0)]
    [Source("332460 adds the wanted index to it")]
    public long FirstAiLua;

    /// <summary>How many Lua states run the AI scripts.</summary>
    [FieldOffset(0x27B8)]
    [Source("332460 answers null for an index beyond it")]
    public long AiLuaCount;

    [FieldOffset(0x27C0)]
    [Source("vector allocator")]
    public nint FreeAiLuasAllocator;

    /// <summary>Lua states that no thread is using.</summary>
    [FieldOffset(0x27C8)]
    [Source("3320C0 puts the Lua state that a thread has used back into this vector")]
    public nint FreeAiLuasBegin;

    [FieldOffset(0x27D0)]
    public CSAiLua* AiLua;

    [FieldOffset(0x27D8)]
    [Source("vector end of storage, 3320C0")]
    public nint FreeAiLuasCapacityEnd;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x27E0)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x2810)]
    public nint DLNonCopyable_2810;

    /// <summary>Index of the Lua state whose memory is cleaned up next.</summary>
    [FieldOffset(0x2840)]
    [Source("330470 collects the garbage of the Lua state with this index and moves on to the next one")]
    public int NextGcLua;

    /// <summary>Index of the Lua state whose memory was cleaned up last.</summary>
    [FieldOffset(0x2844)]
    [Source("330470 stores the index it has just worked on, 332310 uses it afterwards; -1 for none")]
    public int GcLua;

    /// <summary>Table of the Lua globals each script file defined, so that they can be removed when the file is unloaded.</summary>
    [FieldOffset(0x2848)]
    [Source("same use as in ER, function 32F900")]
    public ScriptGlobalTable* ScriptGlobals;

    /// <summary>Lua globals that aiCommon.luabnd defined, so they can be removed when it is unloaded.</summary>
    [FieldOffset(0x2850)]
    [Source("332F70 stores what ScriptGlobals returned for aiCommon.luabnd, 32F900 removes the names again")]
    public nint CommonGlobals;

    /// <summary>The same for aiCommon_DLC01.luabnd.</summary>
    [FieldOffset(0x2858)]
    [Source("332F70 stores it for the second common file, aiCommon_DLC01.luabnd")]
    public nint CommonDlc01Globals;

    /// <summary>Script file whose goals are being registered, else null.</summary>
    [FieldOffset(0x2860)]
    [Source("28D6E0 puts the loaded script file here while it runs it; 333FE0 then adds the goal to that file instead of a map block")]
    public nint RegisteringScript;

    /// <summary>Set it to make the game read the AI scripts again from its files.</summary>
    [FieldOffset(0x2868)]
    [Source("331380 unloads and reads all AI scripts again when set, then clears it")]
    public bool ReloadRequested;

    /// <summary>The scripts are being read again; no character's AI is updated until this ends.</summary>
    [FieldOffset(0x2869)]
    [Source("331380 sets it when it starts the reload; characters' AI doesn't run while it is on")]
    public bool IsReloading;

    [FieldOffset(0x286A)]
    [Source("331380 sets it after running the reloaded luabnds")]
    public bool ReloadedScriptsRun;

    [FieldOffset(0x286B)]
    [Source("331380 sets it after giving every character its AI again")]
    public bool ReloadFinished;

    /// <summary>First script file still loading during a script reload.</summary>
    [FieldOffset(0x2870)]
    [Source("331380 hands it to each script file it starts to load and goes on when it is null again")]
    public nint PendingScriptLoads;

    /// <summary>File handle of aiCommon.luabnd, only during a script reload.</summary>
    [FieldOffset(0x2888)]
    [Source("331380 reads aiscript:/aiCommon.luabnd into it")]
    public nint CommonScriptFile;

    /// <summary>File handle of aiCommon_DLC01.luabnd, only during a script reload.</summary>
    [FieldOffset(0x2890)]
    [Source("331380 reads aiscript:/aiCommon_DLC01.luabnd into it")]
    public nint CommonDlc01ScriptFile;

    [FieldOffset(0x2898)]
    [Source("map allocator, 337650")]
    public nint CommonGoalsAllocator;

    /// <summary>Head of the map from goal ID to the goals that the common scripts registered.</summary>
    [FieldOffset(0x28A0)]
    [Source("332A30 searches it by goal ID after the current block's own goals, 3369F0 adds to it")]
    public nint CommonGoalsHead;

    [FieldOffset(0x28A8)]
    [Source("map size beside its head")]
    public long CommonGoalCount;

    [FieldOffset(0x28B0)]
    [Source("map allocator, 337590")]
    public nint CommonLogicAllocator;

    /// <summary>Head of the map from logic ID to the logic functions that the common scripts registered.</summary>
    [FieldOffset(0x28B8)]
    [Source("332A80 searches it by logic ID after the current block's own, 336DA0 adds 0x80 byte entries to it")]
    public nint CommonLogicHead;

    [FieldOffset(0x28C0)]
    [Source("map size beside its head")]
    public long CommonLogicCount;

    /// <summary>Time since each attack, for the characters that share it with all others of the same model.</summary>
    [FieldOffset(0x28C8)]
    [Source("333980 returns it, 26BC60 searches it by character model and attack")]
    public SharedAttackTimers SharedAttackTimers;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x34E0)]
    public nint DLNonCopyable_34E0;

    /// <summary>Act probabilities that characters learn while they fight; the AI Lua ...NPCActProb functions read and change them.</summary>
    [FieldOffset(0x3510)]
    [Source("AI Lua AddNPCActProb, GetNPCActProb and ResetNPCActProb work on it")]
    public NpcActProbabilityTables* NpcActProbability;

    /// <summary>The sounds that AIs can hear at the moment.</summary>
    [FieldOffset(0x3518)]
    [Source("debug menu text AI音管理, 302F60 adds sounds described by AiSoundParam")]
    public AiSoundManager* AiSounds;

    /// <summary>An enemy fighting the player, for each threat level. The battle music is picked from it.</summary>
    [FieldOffset(0x3520)]
    [Source("the update job 334610 has it filled by 517BF0 with the enemy whose best battle target is the main player, by threat level; 332EE0 answers 2 for it")]
    public fixed long BattleEnemies[32];

    /// <summary>An enemy with the player among its battle targets, for each threat level.</summary>
    [FieldOffset(0x3620)]
    [Source("334610 has it filled by 517BF0, the third of the three tables 335460 sets to -1")]
    public fixed long AnyBattleEnemies[32];

    /// <summary>An enemy that has noticed the player but doesn't fight yet, for each threat level.</summary>
    [FieldOffset(0x3720)]
    [Source("334610 has it filled by 517BF0; 332EE0 answers 1 for it and 2 for BattleEnemies")]
    public fixed long AlertedEnemies[32];

    /// <summary>Highest CSTargetingSystem.TargetState towards the player, for each threat level.</summary>
    [FieldOffset(0x3820)]
    [Source("335460 resets it with the target state value 2FEA10, 517BF0 raises it")]
    public fixed int ThreatTargetStates[32];

    /// <summary>How alarmed the enemies of each threat level are, 0 to 2, for the battle music.</summary>
    [FieldOffset(0x38A0)]
    [Source("335460 clears it, 334610 has it filled by 517BF0")]
    public fixed byte ThreatAlerts[32];

    /// <summary>Handle of the background job that fills the threat level tables.</summary>
    [FieldOffset(0x38C0)]
    [Source("the same handle type as CSDelayDeleteManImp WorkHandle, 32DAF0 and 32F900; stands behind the tables that the update job 334610 fills")]
    public nint UpdateWorkHandle;

    /// <summary>The navmesh costs changed by characters must be applied again.</summary>
    [FieldOffset(0x38E0)]
    [Source("45E5E0 of the character module for navmesh cost sets it, 3371B0 rebuilds the list below and clears it")]
    public bool NavimeshCostDirty;

    [FieldOffset(0x38E8)]
    [Source("vector allocator")]
    public nint NavimeshCostPartsAllocator;

    /// <summary>Pairs of map ID and navmesh index whose path cost is changed by a character at the moment; 8 bytes each.</summary>
    [FieldOffset(0x38F0)]
    [Source("3371B0 undoes the old entries, refills the list and applies the new ones")]
    public nint NavimeshCostPartsBegin;

    [FieldOffset(0x38F8)]
    [Source("end of the same vector")]
    public nint NavimeshCostPartsEnd;

    [FieldOffset(0x3900)]
    [Source("vector end of storage")]
    public nint NavimeshCostPartsCapacityEnd;

    [FieldOffset(0x3908)]
    [Source("same use as in ER, function 32DAF0")]
    public AiThinkPool* AiThinkPool;

    /// <summary>Pool of goal instances; each character's AI takes 32 at a time.</summary>
    [FieldOffset(0x3910)]
    [Source("6F9D5DC takes blocks of 32 goals from it")]
    public GoalPool* GoalPool;

    [FieldOffset(0x3918)]
    [Source("27D0B0 takes platoons from it, 27D1C0 their 32 members")]
    public PlatoonPool* PlatoonPool;

    /// <summary>Platoons of the players; a player's platoon ID is 30000 plus a number of the player.</summary>
    [FieldOffset(0x3920)]
    [Source("332660 picks it for platoon IDs 30000 to 39998 without a map")]
    public nint PlayerPlatoons;

    /// <summary>Platoons that belong to no map and to no player.</summary>
    [FieldOffset(0x3928)]
    [Source("332660 picks it for the other platoon IDs without a map")]
    public GlobalPlatoonList* GlobalPlatoons;

    /// <summary>Handles of platoons made at run time, which are not part of a map's own list.</summary>
    [FieldOffset(0x3930)]
    [Source("same use as in ER, function 32DAF0")]
    public RuntimePlatoonList* PlatoonList;

    [FieldOffset(0x3938)]
    [Source("map allocator")]
    public nint PlatoonByEntityIdAllocator;

    /// <summary>Head of the map from the entity ID of a platoon's MSB event to the platoon.</summary>
    [FieldOffset(0x3940)]
    [Source("same use as in ER, function 32DAF0")]
    public nint PlatoonByEntityIdHead;

    [FieldOffset(0x3948)]
    [Source("map size beside its head")]
    public long PlatoonByEntityIdCount;

    [FieldOffset(0x3950)]
    [Source("set allocator")]
    public nint StragglerPlatoonsAllocator;

    /// <summary>Head of the set of platoons that can be woken up as stragglers.</summary>
    [FieldOffset(0x3958)]
    [Source("334A90 walks it and compares each distance with GameSystemCommonParam.StragglerActivateDist")]
    public nint StragglerPlatoonsHead;

    [FieldOffset(0x3960)]
    [Source("set size beside its head")]
    public long StragglerPlatoonCount;

    [FieldOffset(0x3968)]
    [Source("vector allocator")]
    public nint NearStragglersAllocator;

    /// <summary>Platoon handles of 8 bytes; the player's state info 382 wakes these up.</summary>
    [FieldOffset(0x3970)]
    [Source("334A90 fills it with the stragglers within StragglerActivateDist of the player")]
    public nint NearStragglersBegin;

    [FieldOffset(0x3978)]
    [Source("end of the same vector")]
    public nint NearStragglersEnd;

    [FieldOffset(0x3980)]
    [Source("vector end of storage")]
    public nint NearStragglersCapacityEnd;

    [FieldOffset(0x3988)]
    [Source("vector allocator")]
    public nint FormationUpdatesAllocator;

    /// <summary>Platoon handles of 8 bytes that need a formation update this frame.</summary>
    [FieldOffset(0x3990)]
    [Source("330550 (BeginUpdateFormation) updates the formation of each platoon in it, then empties it")]
    public nint FormationUpdatesBegin;

    [FieldOffset(0x3998)]
    [Source("end of the same vector")]
    public nint FormationUpdatesEnd;

    [FieldOffset(0x39A0)]
    [Source("vector end of storage")]
    public nint FormationUpdatesCapacityEnd;

    /// <summary>Array of worker jobs of the formation update, null while none is running.</summary>
    [FieldOffset(0x39A8)]
    [Source("330550 allocates it and fills it with one job for each platoon")]
    public nint FormationJobs;

    [FieldOffset(0x39B0)]
    [Source("330550 counts the jobs it makes")]
    public int FormationJobCount;

    /// <summary>Handle of the background jobs that update the formations.</summary>
    [FieldOffset(0x39B8)]
    [Source("332360, the function of EndFormationTask, waits for it")]
    public nint FormationWorkHandle;

    [FieldOffset(0x39C0)]
    [Source("its function is 330550 with the text BeginUpdateFormation")]
    public CSEzVoidTask_CSEzTask BeginFormationTask;

    [FieldOffset(0x39E8)]
    [Source("its function waits for and frees FormationJobs")]
    public CSEzVoidTask_CSEzTask EndFormationTask;

    /// <summary>Not named yet. Seen: set to 10000h.</summary>
    [FieldOffset(0x3A10)]
    public byte Unk_3A10;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x3A12)]
    public byte Unk_3A12;

    /// <summary>Which debug texts to write for every AI, the same bits as CSAiThink.DebugTextFlags.</summary>
    [FieldOffset(0x3A18)]
    [Source("26F010 combines it with the flags of each AI")]
    public uint DebugTextFlags;

    /// <summary>Greatest distance for the AI debug texts of DebugTextFlags.</summary>
    [FieldOffset(0x3A20)]
    [Source("26F010 leaves out the debug texts of characters farther away; a value below 0 lifts the limit")]
    public float DebugTextDistance;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x3A24)]
    public byte Unk_3A24;

    /// <summary>Not named yet. Seen: compared with 0; set to 100h.</summary>
    [FieldOffset(0x3A34)]
    public byte Unk_3A34;

    /// <summary>AI jumps follow the arc described by the values below.</summary>
    [FieldOffset(0x3A35)]
    [Source("281810 takes an AI jump's position from 3309E0 when it is set")]
    public bool UseJumpArc;

    /// <summary>Where the highest point of a jump upwards lies, 0 at the start and 1 at the target.</summary>
    [FieldOffset(0x3A38)]
    [Source("3309E0 takes it when the target is higher than the start")]
    public float JumpUpApexRatio;

    /// <summary>Height of the arc above the target for a jump upwards.</summary>
    [FieldOffset(0x3A3C)]
    [Source("3309E0 adds the height difference to it")]
    public float JumpUpApexHeight;

    /// <summary>Where the highest point of a jump downwards lies, 0 at the start and 1 at the target.</summary>
    [FieldOffset(0x3A40)]
    [Source("3309E0 takes it when the target isn't higher than the start")]
    public float JumpDownApexRatio;

    /// <summary>Height of the arc above the start for a jump downwards.</summary>
    [FieldOffset(0x3A44)]
    [Source("3309E0")]
    public float JumpDownApexHeight;

    /// <summary>Gives a short jump between points of about the same height a flatter arc.</summary>
    [FieldOffset(0x3A48)]
    [Source("3309E0 uses the two values below only when it is set")]
    public bool AdjustLevelJumps;

    /// <summary>Up to this height difference a jump counts as level.</summary>
    [FieldOffset(0x3A4C)]
    [Source("3309E0 compares it with the height difference of start and target")]
    public float LevelJumpMaxHeight;

    /// <summary>Height of a level jump's arc, as a share of a quarter of its length.</summary>
    [FieldOffset(0x3A50)]
    [Source("3309E0 multiplies a quarter of the distance with it to get the arc's height")]
    public float LevelJumpArcScale;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x3A56)]
    public byte Unk_3A56;

    [FieldOffset(0x3A60)]
    [Source("map allocator, 27FA40")]
    public nint JumpRecordsAllocator;

    /// <summary>Head of the map of recorded AI jumps, for tests.</summary>
    [FieldOffset(0x3A68)]
    [Source("2805B0 adds the distance and height difference of a jump under the character's handle through 27FA40 while +3A34 is set")]
    public nint JumpRecordsHead;
}
