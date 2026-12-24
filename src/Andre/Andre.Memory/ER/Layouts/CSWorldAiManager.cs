using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldAiManagerImp. Runs every character's AI: the Lua scripts, the battle and logic goals, AI sounds, platoons and the AI side of each loaded map.</summary>
[GameClass("CS::CSWorldAiManagerImp", Vtable = 0x2A287E8, Size = 0x7BB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7BB0)]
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

    /// <summary>Array of AreaCount entries of 0x38 bytes, one for each legacy map area.</summary>
    [FieldOffset(0x20)]
    [Source("constructor builds CSWorldAreaAi here")]
    public CSWorldAreaAi* Areas;

    [FieldOffset(0x28)]
    [Source("constructor builds that many CSWorldBlockAi, taken from the world info")]
    public int BlockCount;

    /// <summary>Array of BlockCount entries of 0x80 bytes, one for each map block; holds the block's AI scripts and platoons.</summary>
    [FieldOffset(0x30)]
    [Source("constructor builds CSWorldBlockAi here, 37C600 prints their m%02d_%02d name")]
    public CSWorldBlockAi* Blocks;

    [FieldOffset(0x38)]
    [Source("constructor builds that many CSWorldGridAreaAi, taken from the world info")]
    public int GridAreaCount;

    /// <summary>Array of GridAreaCount entries of 0x48 bytes, one for each open world area.</summary>
    [FieldOffset(0x40)]
    [Source("constructor builds CSWorldGridAreaAi here")]
    public CSWorldGridAreaAi* GridAreas;

    [FieldOffset(0x6820)]
    public ulong Unk_6820;

    /// <summary>How many entries of the pointer list before it (areas first, then grid areas) are used.</summary>
    [FieldOffset(0x6930)]
    [Source("constructor adds 1 for every area and grid area it lists at 6820")]
    public int AllAreaCount;

    /// <summary>Index of the map block whose AI scripts are being registered or looked up; -1 outside of that, which means the common scripts.</summary>
    [FieldOffset(0x6934)]
    [Source("37B530 sets it around running a block's luabnd, 31A640 around finding a goal script")]
    public int ScriptBlockIndex;

    /// <summary>The Lua state that all AI scripts share.</summary>
    [FieldOffset(0x6938)]
    [Source("constructor makes a CSAiLua, aiCommon.luabnd is run in it")]
    public CSAiLua* AiLua;

    /// <summary>Table of the Lua globals each script file defined, so that they can be removed when the file is unloaded.</summary>
    [FieldOffset(0x6940)]
    [Source("constructor gives it the Lua state of AiLua, 37CF30 asks it for the globals of each luabnd")]
    public ScriptGlobalTable* ScriptGlobals;

    [FieldOffset(0x6960)]
    public ulong Unk_6960;

    /// <summary>Set it to make the game read the AI scripts again from its files.</summary>
    [FieldOffset(0x6968)]
    [Source("37B530 unloads and reads all AI scripts again when set, then clears it")]
    public bool ReloadRequested;

    /// <summary>The scripts are being read again; no character's AI is updated until this ends.</summary>
    [FieldOffset(0x6969)]
    [Source("37B530 sets it when it starts the reload; characters' AI doesn't run while it is on")]
    public bool IsReloading;

    [FieldOffset(0x696A)]
    [Source("37B530 sets it after running the reloaded luabnds")]
    public bool ReloadedScriptsRun;

    [FieldOffset(0x696B)]
    [Source("37B530 sets it after giving every character its AI again")]
    public bool ReloadFinished;

    [FieldOffset(0x6970)]
    public ulong Unk_6970;

    /// <summary>File handle of aiCommon.luabnd, only during a script reload.</summary>
    [FieldOffset(0x6988)]
    [Source("37B530 reads aiscript:/aiCommon.luabnd into it")]
    public nint CommonScriptFile;

    /// <summary>File handle of aiCommon_DLC01.luabnd, only during a script reload.</summary>
    [FieldOffset(0x6990)]
    [Source("37B530 reads aiscript:/aiCommon_DLC01.luabnd into it")]
    public nint CommonDlc01ScriptFile;

    /// <summary>File handle of aiCommon_DLC02.luabnd, only during a script reload.</summary>
    [FieldOffset(0x6998)]
    [Source("37B530 reads aiscript:/aiCommon_DLC02.luabnd into it")]
    public nint CommonDlc02ScriptFile;

    /// <summary>File handle of the current map's luabnd, only during a script reload.</summary>
    [FieldOffset(0x69A0)]
    [Source("37B530 reads aiscript:/%s.luabnd of the current map into it")]
    public nint MapScriptFile;

    [FieldOffset(0x69A8)]
    public ulong Unk_69A8;

    /// <summary>Head of the map from goal ID to the goals that the common scripts registered.</summary>
    [FieldOffset(0x69B0)]
    [Source("37C7F0 searches it by goal ID after the current block's own goals, 37FAB0 adds to it")]
    public nint CommonGoalsHead;

    [FieldOffset(0x69B8)]
    [Source("map size beside its head")]
    public long CommonGoalCount;

    [FieldOffset(0x69C0)]
    public ulong Unk_69C0;

    /// <summary>Head of the map from logic ID to the logic functions that the common scripts registered.</summary>
    [FieldOffset(0x69C8)]
    [Source("37C8A0 searches it by logic ID after the current block's own, 37FCB0 adds 0x80 byte entries to it")]
    public nint CommonLogicHead;

    [FieldOffset(0x69D0)]
    [Source("map size beside its head")]
    public long CommonLogicCount;

    [FieldOffset(0x75F0)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Act probabilities that characters learn while they fight; the AI Lua ...NPCActProb functions read and change them.</summary>
    [FieldOffset(0x7620)]
    [Source("AI Lua AddNPCActProb, GetNPCActProb and ResetNPCActProb work on it")]
    public NpcActProbabilityTables* NpcActProbability;

    /// <summary>The sounds that AIs can hear at the moment.</summary>
    [FieldOffset(0x7628)]
    [Source("debug menu text AI音管理, 34A1B0 adds sounds described by AiSoundParam")]
    public AiSoundManager* AiSounds;

    [FieldOffset(0x7630)]
    public ulong Unk_7630;

    [FieldOffset(0x7830)]
    public ulong Unk_7830;

    [FieldOffset(0x79D2)]
    public byte Unk_79D2;

    [FieldOffset(0x79D3)]
    public byte Unk_79D3;

    [FieldOffset(0x79D4)]
    public byte Unk_79D4;

    [FieldOffset(0x79F8)]
    public ulong Unk_79F8;

    [FieldOffset(0x7A00)]
    public ulong Unk_7A00;

    /// <summary>The navmesh costs changed by characters must be applied again.</summary>
    [FieldOffset(0x7A10)]
    [Source("458510 of the character module for navmesh cost sets it, 380210 rebuilds the list below and clears it")]
    public bool NavimeshCostDirty;

    [FieldOffset(0x7A18)]
    public ulong Unk_7A18;

    /// <summary>Pairs of map ID and navmesh index whose path cost is changed by a character at the moment; 8 bytes each.</summary>
    [FieldOffset(0x7A20)]
    [Source("380210 undoes the old entries, refills the list and applies the new ones")]
    public nint NavimeshCostPartsBegin;

    [FieldOffset(0x7A28)]
    [Source("end of the same vector")]
    public nint NavimeshCostPartsEnd;

    [FieldOffset(0x7A30)]
    [Source("vector end of storage")]
    public nint NavimeshCostPartsCapacityEnd;

    [FieldOffset(0x7A38)]
    [Source("37B3E0 takes a character's 0xF0D0 byte CSAiThink from it, 37BED0 gives it back")]
    public AiThinkPool* AiThinkPool;

    /// <summary>Pool of goal instances; each character's AI takes 32 at a time.</summary>
    [FieldOffset(0x7A40)]
    [Source("2D5950 takes blocks of 32 goals from it")]
    public GoalPool* GoalPool;

    [FieldOffset(0x7A48)]
    [Source("360FA0 takes platoons from it, 351AA0 their 32 members")]
    public PlatoonPool* PlatoonPool;

    /// <summary>Platoons of the players; a player's platoon ID is 30000 plus a number of the player.</summary>
    [FieldOffset(0x7A50)]
    [Source("37C3A0 picks it for platoon IDs 30000 to 39998 without a map")]
    public PlayerPlatoonList* PlayerPlatoons;

    /// <summary>Platoons that belong to no map and to no player.</summary>
    [FieldOffset(0x7A58)]
    [Source("37C3A0 picks it for the other platoon IDs without a map")]
    public GlobalPlatoonList* GlobalPlatoons;

    /// <summary>Handles of platoons made at run time, which are not part of a map's own list.</summary>
    [FieldOffset(0x7A60)]
    [Source("50B5C0 takes a removed enemy out of the platoons in it, 3858B0 removes the platoons of an unloaded block")]
    public RuntimePlatoonList* PlatoonList;

    [FieldOffset(0x7A68)]
    public ulong Unk_7A68;

    /// <summary>Head of the map from the entity ID of a platoon's MSB event to the platoon.</summary>
    [FieldOffset(0x7A70)]
    [Source("3540D0 adds a platoon under the number that CF5FA0 reads from its MSB event, which is the entity ID of the event data; 37C290 searches it")]
    public nint PlatoonByEntityIdHead;

    [FieldOffset(0x7A80)]
    public ulong Unk_7A80;

    /// <summary>Head of the set of platoons that can be woken up as stragglers.</summary>
    [FieldOffset(0x7A88)]
    [Source("37E3F0 walks it and compares each distance with GameSystemCommonParam.StragglerActivateDist")]
    public nint StragglerPlatoonsHead;

    [FieldOffset(0x7A98)]
    public ulong Unk_7A98;

    /// <summary>Platoon handles of 8 bytes; the player's state info 382 wakes these up.</summary>
    [FieldOffset(0x7AA0)]
    [Source("37E3F0 fills it with the stragglers within StragglerActivateDist of the player")]
    public nint NearStragglersBegin;

    [FieldOffset(0x7AA8)]
    [Source("end of the same vector")]
    public nint NearStragglersEnd;

    [FieldOffset(0x7AB0)]
    [Source("vector end of storage")]
    public nint NearStragglersCapacityEnd;

    [FieldOffset(0x7AB8)]
    public ulong Unk_7AB8;

    /// <summary>Platoon handles of 8 bytes that need a formation update this frame.</summary>
    [FieldOffset(0x7AC0)]
    [Source("37A7A0 (BeginUpdateFormation) updates the formation of each platoon in it, then empties it")]
    public nint FormationUpdatesBegin;

    [FieldOffset(0x7AC8)]
    [Source("end of the same vector")]
    public nint FormationUpdatesEnd;

    [FieldOffset(0x7AD0)]
    [Source("vector end of storage")]
    public nint FormationUpdatesCapacityEnd;

    /// <summary>Array of worker jobs of the formation update, null while none is running.</summary>
    [FieldOffset(0x7AD8)]
    [Source("37A7A0 allocates it and fills it with one job for each platoon")]
    public nint FormationJobs;

    [FieldOffset(0x7AE0)]
    [Source("37A7A0 counts the jobs it makes")]
    public int FormationJobCount;

    [FieldOffset(0x7AF0)]
    [Source("its function is 37A7A0 with the text BeginUpdateFormation")]
    public CSEzVoidTask_CSEzTask BeginFormationTask;

    [FieldOffset(0x7B18)]
    [Source("its function waits for and frees FormationJobs")]
    public CSEzVoidTask_CSEzTask EndFormationTask;

    [FieldOffset(0x7B40)]
    public byte Unk_7B40;

    [FieldOffset(0x7B42)]
    public byte Unk_7B42;

    [FieldOffset(0x7B64)]
    public byte Unk_7B64;

    [FieldOffset(0x7B65)]
    public byte Unk_7B65;

    [FieldOffset(0x7B68)]
    public ulong Unk_7B68;

    [FieldOffset(0x7B70)]
    public float Unk_7B70;

    [FieldOffset(0x7B74)]
    public float Unk_7B74;

    [FieldOffset(0x7B78)]
    public byte Unk_7B78;

    [FieldOffset(0x7B7C)]
    public float Unk_7B7C;

    [FieldOffset(0x7B80)]
    public ulong Unk_7B80;

    [FieldOffset(0x7B90)]
    public ulong Unk_7B90;

    [FieldOffset(0x7B98)]
    public ulong Unk_7B98;
}
