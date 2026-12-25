using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldAiManagerImp. Its size isn't known: the struct ends at the last field found. Runs every character's AI: the Lua scripts, the battle and logic goals, AI sounds, platoons and the AI side of each loaded map.</summary>
[GameClass("CS::CSWorldAiManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4C41C)]
public unsafe struct CSWorldAiManager
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSWorldAiManagerImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>List of the maps the world can load; the arrays below have the same order and counts.</summary>
    [FieldOffset(0x10)]
    [Source("604D131 takes the map lists from it when an AI is made")]
    public WorldInfo* WorldInfo;

    [FieldOffset(0x18)]
    [Source("65ACE0 and 654CD0 walk Areas with it")]
    public int AreaCount;

    /// <summary>Array of AreaCount entries of 0x38 bytes, one for each legacy map area.</summary>
    [FieldOffset(0x20)]
    [Source("65ACE0 and 654CD0 step through it by 0x38")]
    public CSWorldAreaAi* Areas;

    [FieldOffset(0x28)]
    [Source("658D30, 658B40 and 6564A5 test block indices against it")]
    public int BlockCount;

    /// <summary>Array of BlockCount entries of 0xB0 bytes, one for each map block; holds the block's AI scripts and platoons.</summary>
    [FieldOffset(0x30)]
    [Source("658D30, 658B40 and 654CD0 step through it by 0xB0")]
    public CSWorldBlockAi* Blocks;

    [FieldOffset(0x38)]
    [Source("654CD0 walks GridAreas with it")]
    public int GridAreaCount;

    /// <summary>Array of GridAreaCount entries of 0x50 bytes, one for each open world area.</summary>
    [FieldOffset(0x40)]
    [Source("654CD0 and 655D60 step through it by 0x50")]
    public CSWorldGridAreaAi* GridAreas;

    /// <summary>Two more area AIs that lie outside the lists above.</summary>
    [FieldOffset(0x48)]
    [Source("6564A5 asks both for the area of a map ID when the area is neither in Areas nor in GridAreas; 654CD0 frees both")]
    public fixed long ExtraAreas[2];

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public uint Unk_80;

    /// <summary>Pointers to all CSWorldAreaAi and CSWorldGridAreaAi, AllAreaCount of them are used.</summary>
    [FieldOffset(0x3700)]
    [Source("659430, 6564A5 search it by area number, the update 65B9E0 updates each entry")]
    public fixed long AllAreas[34];

    /// <summary>How many entries of AllAreas are used.</summary>
    [FieldOffset(0x3850)]
    [Source("6564A5 walks AllAreas with it")]
    public int AllAreaCount;

    /// <summary>Index of the map block whose AI scripts are being registered or looked up; -1 outside of that, which means the common scripts.</summary>
    [FieldOffset(0x3854)]
    [Source("55AD20 and 55B180 set it around finding a goal script and put -1 back")]
    public int ScriptBlockIndex;

    /// <summary>Not named yet. Seen: is an index into a table; passed as rcx to 652BC0; tested for 0.</summary>
    [FieldOffset(0x3868)]
    public ulong Unk_3868;

    /// <summary>Not named yet. Seen: is an index into a table; add; used in sub with a calculation with CSWorldAiManager&lt;CS::CSWorldAiManagerImp&gt;+3870.</summary>
    [FieldOffset(0x3870)]
    public ulong Unk_3870;

    /// <summary>Not named yet. Seen: used in add with CSWorldAiManager&lt;CS::CSWorldAiManagerImp&gt;+3880 AiLuaCount; shr 1; and.</summary>
    [FieldOffset(0x3878)]
    public ulong Unk_3878;

    /// <summary>How many Lua states run the AI scripts.</summary>
    [FieldOffset(0x3880)]
    [Source("658729 answers null for an index beyond it; debug text AiLua(%u)")]
    public long AiLuaCount;

    /// <summary>Lock held while an AI script asks for a path or changes its platoon.</summary>
    [FieldOffset(0x38E0)]
    [Source("the path commands of the AI scripts, for example 5A7820, take and release it through its virtual functions")]
    public nint PathQueryLock;

    /// <summary>Not named yet. Seen: passed as rcx to 175C210; passed as rcx to 175C330; passed as rcx to 18A32C1.</summary>
    [FieldOffset(0x38F0)]
    public ulong Unk_38F0;

    [FieldOffset(0x38F8)]
    public float Unk_38F8;

    /// <summary>Table of the Lua globals each script file defined, so that they can be removed when the file is unloaded.</summary>
    [FieldOffset(0x3900)]
    [Source("657660 removes the names of each script file from it on a reload")]
    public ScriptGlobalTable* ScriptGlobals;

    /// <summary>Lua globals that aiCommon.luabnd defined, so they can be removed when it is unloaded.</summary>
    [FieldOffset(0x3908)]
    [Source("657660 gives it to 650DA0, which takes the names out again")]
    public nint CommonGlobals;

    /// <summary>The same for the script file of the map.</summary>
    [FieldOffset(0x3910)]
    [Source("657660 gives it to 650DA0 after CommonGlobals, for the file in MapScriptFile")]
    public nint MapGlobals;

    /// <summary>Script file whose goals are being registered, else null.</summary>
    [FieldOffset(0x3918)]
    [Source("56C150 sets it around running a script file, 65AAE0 reads it")]
    public nint RegisteringScript;

    [FieldOffset(0x3920)]
    [Source("657660 starts a script reload when it is set and clears it")]
    public bool IsReloadRequested;

    /// <summary>Not named yet. Seen: passed as rdx to 743110; set to -1.</summary>
    [FieldOffset(0x3924)]
    public uint Unk_3924;

    /// <summary>A reload of the AI scripts is running.</summary>
    [FieldOffset(0x3928)]
    [Source("657660 sets it for the whole reload")]
    public bool IsReloading;

    /// <summary>A reload of the AI scripts has ended.</summary>
    [FieldOffset(0x3929)]
    [Source("657660 sets it when it clears IsReloading")]
    public bool HasReloaded;

    /// <summary>First script file still loading during a script reload.</summary>
    [FieldOffset(0x3930)]
    [Source("657660 hands it to each script file it starts to load and goes on when it is null again")]
    public nint PendingScriptLoads;

    /// <summary>File handle of aiCommon.luabnd, only during a script reload.</summary>
    [FieldOffset(0x3948)]
    [Source("657660 reads aiscript:/aiCommon.luabnd into it")]
    public nint CommonScriptFile;

    /// <summary>File handle of the script file of the map, only during a script reload.</summary>
    [FieldOffset(0x3950)]
    [Source("657660 reads aiscript:/%s.luabnd or luascriptpatch:/%s.luabnd into it")]
    public nint MapScriptFile;

    [FieldOffset(0x3958)]
    [Source("map allocator beside CommonGoalsHead")]
    public nint CommonGoalsAllocator;

    /// <summary>Head of the map from goal ID to the goals that the common scripts registered.</summary>
    [FieldOffset(0x3960)]
    [Source("658B40 searches it by goal ID after the current block's own goals, 65EB10 adds to it")]
    public nint CommonGoalsHead;

    [FieldOffset(0x3968)]
    [Source("map size beside its head")]
    public long CommonGoalCount;

    [FieldOffset(0x3970)]
    [Source("map allocator beside CommonOperationsHead")]
    public nint OperationsAllocator;

    /// <summary>Head of the map from operation ID to the operations that the common scripts registered.</summary>
    [FieldOffset(0x3978)]
    [Source("658E20 searches it by ID after the block's own map (666080) for the operation functions 545030, 545200 and 547550")]
    public nint CommonOperationsHead;

    [FieldOffset(0x3980)]
    [Source("map size beside its head")]
    public long CommonOperationCount;

    [FieldOffset(0x3988)]
    [Source("map allocator beside CommonLogicHead")]
    public nint CommonLogicAllocator;

    /// <summary>Head of the map from logic ID to the logic functions that the common scripts registered.</summary>
    [FieldOffset(0x3990)]
    [Source("658C30 searches it by logic ID, 65ED50 adds to it")]
    public nint CommonLogicHead;

    [FieldOffset(0x3998)]
    [Source("map size beside its head")]
    public long CommonLogicCount;

    /// <summary>How many operation parameter sets are in use.</summary>
    [FieldOffset(0x421A8)]
    [Source("debug text Operation Param UseMax :%d; 546FA0 takes no more than 1000")]
    public int OperationParamCount;

    /// <summary>How many attacks are in the list that AIs with a shared attack history use.</summary>
    [FieldOffset(0x42208)]
    [Source("659EA0 and 65B9E0 walk the entries behind it with this count")]
    public int SharedAttackCount;

    /// <summary>First entry of the shared attack list.</summary>
    [FieldOffset(0x4220C)]
    [Source("50DEDF compares the attack and the character group of each entry of 0x14 bytes")]
    public SharedAttack FirstSharedAttack;

    /// <summary>File handle of the debug version of the common scripts.</summary>
    [FieldOffset(0x42C18)]
    [Source("659910 reads dbgai:/aiCommon.luabnd into it")]
    public nint DebugCommonScript;

    /// <summary>Array of the debug script files of the maps.</summary>
    [FieldOffset(0x42C28)]
    [Source("657660 runs each entry after the common debug scripts")]
    public nint DebugScriptsBegin;

    [FieldOffset(0x42C30)]
    [Source("end of the same vector")]
    public nint DebugScriptsEnd;

    /// <summary>Handle of the enemy that decides EnemyBattleState.</summary>
    [FieldOffset(0x42CA0)]
    [Source("debug text AI BattleState Enemy: %s [chr:%s]")]
    public long BattleEnemyHandle;

    /// <summary>How alert normal enemies are to the player: 0 normal, 1 searching, 2 in battle.</summary>
    [FieldOffset(0x42CA8)]
    [Source("sound states Set_State_Enemy_%s, 6588E0 returns the highest of the three")]
    public sbyte EnemyBattleState;

    /// <summary>Handle of the strong enemy that decides StrongEnemyBattleState.</summary>
    [FieldOffset(0x42CB0)]
    [Source("debug text AI BattleState StrongEnemy: %s [chr:%s]")]
    public long BattleStrongEnemyHandle;

    /// <summary>How alert strong enemies are to the player: 0 normal, 1 searching, 2 in battle.</summary>
    [FieldOffset(0x42CB8)]
    [Source("sound states Set_State_StrongEnemy_%s")]
    public sbyte StrongEnemyBattleState;

    /// <summary>Handle of the boss that decides BossBattleState.</summary>
    [FieldOffset(0x42CC0)]
    [Source("debug text AI BattleState Boss: %s [chr:%s]")]
    public long BattleBossHandle;

    /// <summary>How alert bosses are to the player: 0 normal, 1 searching, 2 in battle.</summary>
    [FieldOffset(0x42CC8)]
    [Source("sound states Set_State_Boss_%s")]
    public sbyte BossBattleState;

    /// <summary>Search state the sound engine was told last.</summary>
    [FieldOffset(0x42D48)]
    [Source("sound state AIState_Search is set again when it differs from HighestSearchState")]
    public sbyte SearchSoundState;

    /// <summary>Highest search state of all AIs in this frame.</summary>
    [FieldOffset(0x42D49)]
    [Source("51C0D0 answers 0 to 4 for each AI, the highest stays")]
    public sbyte HighestSearchState;

    /// <summary>First of 32 targets that AIs tell each other about.</summary>
    [FieldOffset(0x42D60)]
    [Source("654CD0 and 5F6710 use 32 entries of 0x230 bytes")]
    public SharedTarget FirstSharedTarget;

    /// <summary>First of another 32 shared targets.</summary>
    [FieldOffset(0x47390)]
    [Source("same entries as at FirstSharedTarget, with a free list of their own")]
    public SharedTarget FirstSharedTarget2;

    /// <summary>Not named yet. Seen: compared with -1; address passed as rdx to 97F220; set to -1.</summary>
    [FieldOffset(0x4B9F8)]
    public uint Unk_4B9F8;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt32); points to a table of 8-byte steps (UInt8); passed as r9 to 658440.</summary>
    [FieldOffset(0x4C3C8)]
    public ulong Unk_4C3C8;

    /// <summary>Not named yet. Seen: compared with -1; passed as rdx to 658440; add CSWorldAiManager&lt;CS::CSWorldAiManagerImp&gt;+4C3D0.</summary>
    [FieldOffset(0x4C3D0)]
    public ulong Unk_4C3D0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x4C3E8)]
    public byte Unk_4C3E8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x4C3EA)]
    public byte Unk_4C3EA;

    /// <summary>What debug drawing shows for all AIs.</summary>
    [FieldOffset(0x4C408)]
    [Source("5158F0 adds the flags of the AI to it; bit 2 is Draw Entity ID On Chr, bit 7 Draw Group Entity ID On Chr")]
    public uint DebugDrawFlags;

    /// <summary>Distance up to which debug drawing shows an AI, in metres.</summary>
    [FieldOffset(0x4C410)]
    [Source("5158F0 draws nothing for characters farther away; 100 at first")]
    public float DebugDrawDistance;

    [FieldOffset(0x4C414)]
    public byte Unk_4C414;

    /// <summary>Trigger region that is drawn for debugging; -1 for none.</summary>
    [FieldOffset(0x4C418)]
    [Source("debug text Draw TriggerRegion:%d; -1 at first")]
    public int DebugTriggerRegion;
}
