using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldAiManagerImp. Runs every character's AI: the Lua scripts, goals, regions that scripts watch, swarms and the AI side of each loaded map.</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp", Vtable = 0x296AEC0, Size = 0x4C6F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4C6F0)]
public unsafe struct CSWorldAiManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>List of the maps the world can load; the arrays below have the same order and counts.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 649510 stores its argument; the area and block counts are taken from it")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of entries of Areas, at most 20.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 649510 takes it from the world info and builds that many entries")]
    public int AreaCount;

    /// <summary>Array of AreaCount entries of 0x28 bytes, one for each map area.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 649510 points it at +40 and builds the entries with 650270")]
    public SprjWorldAreaAi* Areas;

    /// <summary>Number of entries of Blocks, at most 32.</summary>
    [FieldOffset(0x28)]
    [Source("constructor 649510 takes it from the world info and builds that many entries")]
    public int BlockCount;

    /// <summary>Array of BlockCount entries of 0xE0 bytes, one for each map block; holds the block's AI scripts and team AI.</summary>
    [FieldOffset(0x30)]
    [Source("constructor 649510 points it at +360 and builds the entries with 650AF0")]
    public SprjWorldBlockAi* Blocks;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Index of the map block whose AI scripts are being registered or looked up; -1 outside of that, which means the common scripts.</summary>
    [FieldOffset(0x1F64)]
    [Source("64AF50 sets it around running a map's luabnd; 64C1F0 looks a goal up in this block first, then in the common goals")]
    public int ScriptBlockIndex;

    /// <summary>The Lua state that all AI scripts share. A script reload makes a new one.</summary>
    [FieldOffset(0x1F68)]
    [Source("constructor 649510 makes a SprjAiLua; 64C840 runs aiCommon.luabnd in it")]
    public SprjAiLua* AiLua;

    /// <summary>Table of the Lua globals each script file defined, so that they can be removed when the file is unloaded.</summary>
    [FieldOffset(0x1F70)]
    [Source("constructor 649510 makes it with 647900; 64C840 adds the global names of each luabnd to it")]
    public ScriptGlobalTable* ScriptGlobals;

    /// <summary>Lua globals that aiCommon.luabnd defined, so they can be removed on a reload.</summary>
    [FieldOffset(0x1F78)]
    [Source("64C840 stores what ScriptGlobals returned for aiCommon.luabnd, 64AF50 takes the names out again")]
    public nint CommonGlobals;

    /// <summary>The same for the common script file of the DLC.</summary>
    [FieldOffset(0x1F80)]
    [Source("64C840 stores it for the second common file, its assertion calls it forCommonDlc")]
    public nint CommonDlc01Globals;

    /// <summary>Set it to make the game read the AI scripts again from its files.</summary>
    [FieldOffset(0x1F88)]
    [Source("the remote command RequestReloadScript (64E880) sets it; 64AF50 starts the reload and clears it")]
    public bool ReloadRequested;

    /// <summary>The script files are being read again.</summary>
    [FieldOffset(0x1F89)]
    [Source("64AF50 sets it when it starts the reload and clears it when the files are loaded and run")]
    public bool IsReloading;

    /// <summary>AI scripts were reloaded since the game started.</summary>
    [FieldOffset(0x1F8A)]
    [Source("64AF50 sets it after it ran the reloaded scripts and reset the characters' AI")]
    public bool ReloadFinished;

    /// <summary>Script files that are still loading during a script reload; null when all are there.</summary>
    [FieldOffset(0x1F90)]
    [Source("64AF50 hands it to the file loads it starts and goes on when it is null again")]
    public nint PendingScriptLoads;

    /// <summary>File of the common AI scripts from the last reload; null before the first.</summary>
    [FieldOffset(0x1FA8)]
    [Source("64AF50 stores the handle of aiscript:/aiCommon.luabnd in it, and gives the old one back on the next reload")]
    public nint CommonScriptFile;

    /// <summary>File of the map's AI scripts from the last reload; null before the first.</summary>
    [FieldOffset(0x1FB0)]
    [Source("64AF50 stores the handle of the current map's luabnd, from aiscript: or luascriptpatch:, in it and waits for its load state")]
    public nint MapScriptFile;

    [FieldOffset(0x1FB8)]
    [Source("constructor 649510 stores the map's allocator")]
    public nint CommonGoalsAllocator;

    /// <summary>Head of the map from goal ID to the goals that the common scripts registered.</summary>
    [FieldOffset(0x1FC0)]
    [Source("64C1F0 searches it by goal ID after the current block's own goals, 64EDC0 adds to it")]
    public nint CommonGoalsHead;

    [FieldOffset(0x1FC8)]
    [Source("map size beside its head; 64C1F0 skips the search when it is 0")]
    public long CommonGoalCount;

    [FieldOffset(0x1FD0)]
    [Source("constructor 649510 stores the map's allocator")]
    public nint CommonLogicAllocator;

    /// <summary>Head of the map from logic ID to the logic functions that the common scripts registered.</summary>
    [FieldOffset(0x1FD8)]
    [Source("64C2B0 searches it by logic ID after the current block's own, 64EFF0 adds to it")]
    public nint CommonLogicHead;

    [FieldOffset(0x1FE0)]
    [Source("map size beside its head; 64C2B0 skips the search when it is 0")]
    public long CommonLogicCount;

    /// <summary>Attack times that characters of the same kind share.</summary>
    [FieldOffset(0x1FE8)]
    [Source("constructor 649510 clears it with 649250; the attack history 5A0D40 reads it for an AI that shares its times")]
    public SharedAttackTimes SharedAttackTimes;

    /// <summary>Regions around characters that scripts registered to be told who enters and leaves them.</summary>
    [FieldOffset(0x2A00)]
    [Source("AI Lua RegisterTriggerRegion adds to it")]
    public AiTriggerRegions TriggerRegions;

    /// <summary>Characters that move together as a swarm.</summary>
    [FieldOffset(0x4AC10)]
    [Source("AI Lua RegisterBoidsUnit and SetBoidsCohesionRange act on it; its debug menu is called 群れ制御 (swarm control)")]
    public BoidsManager Boids;

    /// <summary>File of the common AI scripts from the developers' script folder.</summary>
    [FieldOffset(0x4C650)]
    [Source("64C640 stores the handle of dbgai:/aiCommon.luabnd in it")]
    public nint DebugCommonScriptFile;

    [FieldOffset(0x4C658)]
    [Source("constructor 649510 stores the vector's allocator")]
    public nint DebugScriptFilesAllocator;

    /// <summary>File handles of 8 bytes of single Lua files from the developers' script folder.</summary>
    [FieldOffset(0x4C660)]
    [Source("64C640 has 64E970 fill it, 64AF50 runs each file, 64CFE0 gives them back")]
    public nint DebugScriptFilesBegin;

    [FieldOffset(0x4C668)]
    [Source("end of the same vector")]
    public nint DebugScriptFilesEnd;

    [FieldOffset(0x4C670)]
    [Source("vector end of storage")]
    public nint DebugScriptFilesCapacityEnd;

    /// <summary>Held while an AI's goals are run or replaced and while interrupts are handed to them.</summary>
    [FieldOffset(0x4C678)]
    [Source("constructor 649510 builds it with 19FBEA0; 64D380 locks it and 64D390 unlocks it, called by 5AB530, 5AB6D0, 5AD7D0, 5ADA60 and 5ADC40")]
    public DLPlainLightMutex Lock;

    [FieldOffset(0x4C6A8)]
    [Source("64B7C0 makes the AI page of the debug menu and stores it, 64B550 removes it")]
    public nint DebugMenu;

    /// <summary>Debug menu page that lists the common goals.</summary>
    [FieldOffset(0x4C6B0)]
    [Source("64B7C0 makes the page; 64EDC0 adds a line for each goal that is registered")]
    public nint GoalDebugMenu;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x4C6B8)]
    public byte Unk_4C6B8;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x4C6B9)]
    public byte Unk_4C6B9;

    /// <summary>Update squads of enemies only from time to time instead of each frame; on by default.</summary>
    [FieldOffset(0x4C6BA)]
    [Source("debug menu text 小隊AIを省略更新するか; 630F10 leaves out an update until its timer has run down when set")]
    public bool ThrottlesTeamAi;

    /// <summary>Debug line for the time the scripts take.</summary>
    [FieldOffset(0x4C6C0)]
    [Source("64B7C0 makes the debug menu line AI Script Perf")]
    public nint ScriptPerfMenu;

    /// <summary>Debug line for the time the path search takes.</summary>
    [FieldOffset(0x4C6C8)]
    [Source("64B7C0 makes the debug menu line Path Perf")]
    public nint PathPerfMenu;

    /// <summary>Debug line for the time the whole AI takes.</summary>
    [FieldOffset(0x4C6D0)]
    [Source("64B7C0 makes the debug menu line AI Total Perf")]
    public nint TotalPerfMenu;

    /// <summary>
    /// Bit 0: DrawsBattleState. Draw the alert state over each character (debug menu Draw Battle State On Chr; 602430 draws the state for it)<br/>
    /// Bit 1: DrawsGoals. Draw the running goals over each character (debug menu Draw Goal On Chr; 602430 lists the goals for it)<br/>
    /// Bit 2: DrawsEntityIds. Draw the entity ID over each character (debug menu Draw Entity ID On Chr; 602430 draws the ID for it)<br/>
    /// Bit 3: DrawsDoorFlags (debug menu Draw Door Flg On Chr, toggled by 64D690)<br/>
    /// Bit 4: DrawsLadderFlags (debug menu Draw Ladder Flg On Chr, toggled by 64D690)<br/>
    /// Bit 6: DrawsAvoidState (debug menu Draw Avoid State On Chr, toggled by 64D690)<br/>
    /// </summary>
    [FieldOffset(0x4C6D8)]
    public byte Flags_4C6D8;
    public readonly bool DrawsBattleState => (Flags_4C6D8 >> 0 & 1) != 0;
    public readonly bool DrawsGoals => (Flags_4C6D8 >> 1 & 1) != 0;
    public readonly bool DrawsEntityIds => (Flags_4C6D8 >> 2 & 1) != 0;
    public readonly bool DrawsDoorFlags => (Flags_4C6D8 >> 3 & 1) != 0;
    public readonly bool DrawsLadderFlags => (Flags_4C6D8 >> 4 & 1) != 0;
    public readonly bool DrawsAvoidState => (Flags_4C6D8 >> 6 & 1) != 0;

    /// <summary>Up to which distance the texts over characters are drawn, in metres; below 0 for no limit, 100 by default.</summary>
    [FieldOffset(0x4C6E0)]
    [Source("debug menu Distance Draw on chr; 602430 leaves out characters farther from the camera character, unless it is below 0")]
    public float DebugDrawDistance;

    /// <summary>Leave out values that aren't set in the texts over characters.</summary>
    [FieldOffset(0x4C6E4)]
    [Source("debug menu Only Enable Draw on chr; 602430 leaves out entity IDs below 0 when set")]
    public bool DrawsOnlyValidValues;

    /// <summary>Category of trigger regions to draw, -1 for none.</summary>
    [FieldOffset(0x4C6E8)]
    [Source("debug menu Draw TriggerRegion; 64A9F0 draws the regions of this category")]
    public int DebugDrawTriggerRegion;

    /// <summary>Action that all AIs are made to choose, -1 for none.</summary>
    [FieldOffset(0x4C6EC)]
    [Source("debug menu All ForceAction; 608990 copies it into each character's AI when it is 0 or more")]
    public sbyte ForcedAction;

    /// <summary>Action that all AIs are made to choose when swords clash, -1 for none.</summary>
    [FieldOffset(0x4C6ED)]
    [Source("debug menu All ForceAction with the note 剣戟用 (for sword clashes); 608990 copies it into each character's AI when it is 0 or more")]
    public sbyte ForcedDeflectAction;
}
