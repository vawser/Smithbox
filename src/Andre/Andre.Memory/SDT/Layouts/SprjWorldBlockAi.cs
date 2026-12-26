using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldBlockAi. AI data of one map block: its scripts, goals, team AI and object actions</summary>
[GameClass("NS_SPRJ::SprjWorldBlockAi", Vtable = 0x296BFB8, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct SprjWorldBlockAi
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map block</summary>
    [FieldOffset(0x8)]
    [Source("constructor 650AF0 stores its argument; the map ID and the block index are read from it")]
    public nint BlockInfo;

    /// <summary>Map area the block belongs to</summary>
    [FieldOffset(0x10)]
    [Source("constructor 650AF0 stores its argument; 649510 passes the area")]
    public SprjWorldAreaAi* Area;

    /// <summary>0 loading, 1 waiting for the script file, 2 running the scripts one per frame, 3 in use, 4 unloading, 5 unloaded this frame, 6 not loaded</summary>
    [FieldOffset(0x18)]
    [Source("constructor 650AF0 starts it at 6; load 652150, unload 6521E0 and update 6537A0 move it on")]
    public int LoadState;

    /// <summary>True if the block is to be loaded again, asked for in the frame its unload ended</summary>
    [FieldOffset(0x1C)]
    [Source("652150 sets it in LoadState 5 (in state 4 it puts the block straight back to 3); 6537A0 starts the load once LoadState is 6")]
    public bool IsLoadRequested;

    /// <summary>True if the block is to be unloaded after its load</summary>
    [FieldOffset(0x1D)]
    [Source("6521E0 sets it while the script file is loading; 6537A0 starts the unload in state 2 or 3 and clears it")]
    public bool IsUnloadRequested;

    /// <summary>Number of AI scripts in the file of the block</summary>
    [FieldOffset(0x20)]
    [Source("643C50 sets it from the script file")]
    public int ScriptCount;

    /// <summary>Number of AI scripts that were run so far</summary>
    [FieldOffset(0x24)]
    [Source("6462E0 runs the next script and raises it; 6536E0 goes on to state 3 when it reaches ScriptCount")]
    public int ScriptsRun;

    /// <summary>True once the scripts of the block can be run</summary>
    [FieldOffset(0x28)]
    [Source("652220 sets it once the script file was opened for running; 6527F0 clears it")]
    public bool IsScriptFileOpened;

    /// <summary>The file with the AI scripts of the block; null once they were run</summary>
    [FieldOffset(0x30)]
    [Source("652F20 loads aiscript:/%s.luabnd, debug name m_pLuabndFileCap; 6536E0 gives it back once all scripts ran")]
    public nint ScriptFile;

    /// <summary>Allocator of Goals</summary>
    [FieldOffset(0x38)]
    [Source("6527F0 frees the nodes of Goals through it")]
    public nint GoalsAllocator;

    /// <summary>Ordered map from a goal ID to the goal, built in or from a script, a head node</summary>
    [FieldOffset(0x40)]
    [Source("651A30 makes each goal with 5C5C20, 651680 looks one up")]
    public nint Goals;

    /// <summary>Number of entries in Goals</summary>
    [FieldOffset(0x48)]
    [Source("second number of the ordered map at 40")]
    public ulong GoalCount;

    /// <summary>Allocator of Logics</summary>
    [FieldOffset(0x50)]
    [Source("6527F0 frees the nodes of Logics through it")]
    public nint LogicsAllocator;

    /// <summary>Ordered map from a logic ID to the AI logic of a script, a head node</summary>
    [FieldOffset(0x58)]
    [Source("651D50 adds the logic of a script; 6517F0 looks up the one named by NpcThinkParam.logicId (5AD450)")]
    public nint Logics;

    /// <summary>Number of entries in Logics</summary>
    [FieldOffset(0x60)]
    [Source("second number of the ordered map at 58")]
    public ulong LogicCount;

    /// <summary>Handle to the names of the Lua globals that the scripts of the block defined, so they can be removed again</summary>
    [FieldOffset(0x68)]
    [Source("652220 stores what 64C770 returns, debug name m_globalNameListRegistHandle; 6527F0 gives it back with 64CF70")]
    public nint ScriptGlobalsHandle;

    /// <summary>The team AIs of the block, which divide the fight between the enemies</summary>
    [FieldOffset(0x70)]
    [Source("652F20 makes four SprjTeamAi with 63EFE0, debug name m_apTeam; 652020 updates them")]
    public fixed ulong TeamAis[4];

    /// <summary>Allocator of AisBegin</summary>
    [FieldOffset(0x90)]
    [Source("651010 adds to the list through it")]
    public nint AisAllocator;

    /// <summary>AIs of the characters of the block, 8 bytes each</summary>
    [FieldOffset(0x98)]
    [Source("651010 makes the AI of a character and adds it; 651110 takes it out")]
    public nint AisBegin;

    /// <summary>End of the entries in AisBegin</summary>
    [FieldOffset(0xA0)]
    [Source("651010 raises it for each AI")]
    public nint AisEnd;

    /// <summary>End of the memory of AisBegin</summary>
    [FieldOffset(0xA8)]
    [Source("651010 makes the list larger when AisEnd reaches it")]
    public nint AisCapacityEnd;

    /// <summary>The groups of enemies that move together</summary>
    [FieldOffset(0xB0)]
    [Source("652F20 makes it with 63A3B0, debug name m_pAiPlatoonSet")]
    public AiPlatoonSet* PlatoonSet;

    /// <summary>The sounds the enemies of the block can hear</summary>
    [FieldOffset(0xB8)]
    [Source("652F20 makes it with 6111C0, debug name m_pSoundTargetMan")]
    public SoundTargetMan* SoundTargetMan;

    /// <summary>Object actions of the block that the AI can use</summary>
    [FieldOffset(0xC0)]
    [Source("652F20 makes it with 6ADE10, debug name m_pObjActCtrl")]
    public SprjObjActCtrl* ObjActCtrl;

    /// <summary>AI shown in the debug menu; -1 for none</summary>
    [FieldOffset(0xCC)]
    [Source("the debug menu entry Select AiVector Idx (6523C0) sets it; 651300 and 6513A0 use the AI at it")]
    public int DebugAiIndex;

    /// <summary>Debug menu entry of the block</summary>
    [FieldOffset(0xD0)]
    [Source("651560 makes it; 651420 removes it")]
    public nint DebugMenuNode;

    /// <summary>Debug menu entry with the scripts of the block</summary>
    [FieldOffset(0xD8)]
    [Source("652700 makes the entry Script List; 651420 removes it")]
    public nint ScriptListMenuNode;
}
