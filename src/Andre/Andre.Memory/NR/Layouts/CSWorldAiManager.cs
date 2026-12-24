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

    /// <summary>
    /// Array of BlockCount entries of 0x40 bytes, one for each map block; holds the block's AI scripts and platoons.<br/>
    /// Points to a CS::CSWorldBlockAi<br/>
    /// </summary>
    [FieldOffset(0x30)]
    [Source("same use as in ER, function 32DAF0")]
    public nint Blocks;

    [FieldOffset(0x38)]
    [Source("constructor builds that many CSWorldGridAreaAi, taken from the world info")]
    public int GridAreaCount;

    /// <summary>Array of GridAreaCount entries of 0x40 bytes, one for each open world area.</summary>
    [FieldOffset(0x40)]
    [Source("constructor builds CSWorldGridAreaAi here")]
    public CSWorldGridAreaAi* GridAreas;

    [FieldOffset(0x2690)]
    public ulong Unk_2690;

    /// <summary>How many entries of the pointer list before it (areas first, then grid areas) are used.</summary>
    [FieldOffset(0x2780)]
    [Source("constructor adds 1 for every area and grid area it lists at 2690")]
    public int AllAreaCount;

    [FieldOffset(0x2788)]
    public ulong Unk_2788;

    [FieldOffset(0x2790)]
    public ulong Unk_2790;

    [FieldOffset(0x2798)]
    public ulong Unk_2798;

    [FieldOffset(0x27A0)]
    public ulong Unk_27A0;

    [FieldOffset(0x27A8)]
    public ulong Unk_27A8;

    [FieldOffset(0x27B0)]
    public ulong Unk_27B0;

    [FieldOffset(0x27B8)]
    public ulong Unk_27B8;

    [FieldOffset(0x27C0)]
    public ulong Unk_27C0;

    [FieldOffset(0x27C8)]
    public ulong Unk_27C8;

    [FieldOffset(0x27D0)]
    public CSAiLua* AiLua;

    [FieldOffset(0x27D8)]
    public ulong Unk_27D8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x27E0)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x2810)]
    public nint DLNonCopyable_2810;

    [FieldOffset(0x2840)]
    public uint Unk_2840;

    [FieldOffset(0x2844)]
    public uint Unk_2844;

    /// <summary>Table of the Lua globals each script file defined, so that they can be removed when the file is unloaded.</summary>
    [FieldOffset(0x2848)]
    [Source("same use as in ER, function 32F900")]
    public ScriptGlobalTable* ScriptGlobals;

    [FieldOffset(0x2860)]
    public ulong Unk_2860;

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

    [FieldOffset(0x2870)]
    public ulong Unk_2870;

    /// <summary>File handle of aiCommon.luabnd, only during a script reload.</summary>
    [FieldOffset(0x2888)]
    [Source("331380 reads aiscript:/aiCommon.luabnd into it")]
    public nint CommonScriptFile;

    /// <summary>File handle of aiCommon_DLC01.luabnd, only during a script reload.</summary>
    [FieldOffset(0x2890)]
    [Source("331380 reads aiscript:/aiCommon_DLC01.luabnd into it")]
    public nint CommonDlc01ScriptFile;

    [FieldOffset(0x2898)]
    public ulong Unk_2898;

    /// <summary>Head of the map from goal ID to the goals that the common scripts registered.</summary>
    [FieldOffset(0x28A0)]
    [Source("332A30 searches it by goal ID after the current block's own goals, 3369F0 adds to it")]
    public nint CommonGoalsHead;

    [FieldOffset(0x28A8)]
    [Source("map size beside its head")]
    public long CommonGoalCount;

    [FieldOffset(0x28B0)]
    public ulong Unk_28B0;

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

    [FieldOffset(0x3520)]
    public ulong Unk_3520;

    [FieldOffset(0x3720)]
    public ulong Unk_3720;

    /// <summary>The navmesh costs changed by characters must be applied again.</summary>
    [FieldOffset(0x38E0)]
    [Source("45E5E0 of the character module for navmesh cost sets it, 3371B0 rebuilds the list below and clears it")]
    public bool NavimeshCostDirty;

    [FieldOffset(0x38E8)]
    public ulong Unk_38E8;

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
    public ulong Unk_3938;

    /// <summary>Head of the map from the entity ID of a platoon's MSB event to the platoon.</summary>
    [FieldOffset(0x3940)]
    [Source("same use as in ER, function 32DAF0")]
    public nint PlatoonByEntityIdHead;

    [FieldOffset(0x3948)]
    public ulong Unk_3948;

    [FieldOffset(0x3950)]
    public ulong Unk_3950;

    /// <summary>Head of the set of platoons that can be woken up as stragglers.</summary>
    [FieldOffset(0x3958)]
    [Source("334A90 walks it and compares each distance with GameSystemCommonParam.StragglerActivateDist")]
    public nint StragglerPlatoonsHead;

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

    [FieldOffset(0x39C0)]
    [Source("its function is 330550 with the text BeginUpdateFormation")]
    public CSEzVoidTask_CSEzTask BeginFormationTask;

    [FieldOffset(0x39E8)]
    [Source("its function waits for and frees FormationJobs")]
    public CSEzVoidTask_CSEzTask EndFormationTask;

    [FieldOffset(0x3A10)]
    public byte Unk_3A10;

    [FieldOffset(0x3A12)]
    public byte Unk_3A12;

    /// <summary>Which debug texts to write for every AI, the same bits as CSAiThink.DebugTextFlags.</summary>
    [FieldOffset(0x3A18)]
    [Source("26F010 combines it with the flags of each AI")]
    public uint DebugTextFlags;

    [FieldOffset(0x3A20)]
    public float Unk_3A20;

    [FieldOffset(0x3A24)]
    public byte Unk_3A24;

    [FieldOffset(0x3A34)]
    public byte Unk_3A34;

    [FieldOffset(0x3A35)]
    public byte Unk_3A35;

    [FieldOffset(0x3A38)]
    public ulong Unk_3A38;

    [FieldOffset(0x3A40)]
    public float Unk_3A40;

    [FieldOffset(0x3A44)]
    public float Unk_3A44;

    [FieldOffset(0x3A48)]
    public byte Unk_3A48;

    [FieldOffset(0x3A4C)]
    public float Unk_3A4C;

    [FieldOffset(0x3A50)]
    public ulong Unk_3A50;

    [FieldOffset(0x3A60)]
    public ulong Unk_3A60;

    [FieldOffset(0x3A68)]
    public ulong Unk_3A68;
}
