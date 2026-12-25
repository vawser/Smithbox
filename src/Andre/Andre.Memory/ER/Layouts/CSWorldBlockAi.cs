using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldBlockAi. AI data of one map block: its scripts, team AI and object actions</summary>
[GameClass("CS::CSWorldBlockAi", Vtable = 0x2A29410, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSWorldBlockAi
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map block</summary>
    [FieldOffset(0x8)]
    [Source("constructor 383F00 stores its argument; the map ID is read from it")]
    public nint BlockInfo;

    /// <summary>Map area the block belongs to</summary>
    [FieldOffset(0x10)]
    [Source("constructor 383F00 stores its argument; 388400 passes the area")]
    public CSWorldAreaAiBase* Area;

    /// <summary>Map ID of the block</summary>
    [FieldOffset(0x18)]
    [Source("constructor 383F00 copies it from BlockInfo")]
    public int MapId;

    /// <summary>0 loading, 1 loaded this frame, 2 in use, 3 unloading, 4 unloaded this frame, 5 not loaded</summary>
    [FieldOffset(0x1C)]
    [Source("load 3855C0, unload 385660 and update 386650 move it on")]
    public int LoadState;

    /// <summary>True if the block is to be loaded again after its unload</summary>
    [FieldOffset(0x20)]
    [Source("3855C0 sets it while the block is still unloading; 386650 starts the load once LoadState is 5")]
    public bool IsLoadRequested;

    /// <summary>True if the block is to be unloaded after its load</summary>
    [FieldOffset(0x21)]
    [Source("385660 sets it while the block is still loading; 386650 starts the unload once LoadState is 2")]
    public bool IsUnloadRequested;

    /// <summary>True once the AI scripts of the block were run</summary>
    [FieldOffset(0x22)]
    [Source("385F00 sets it after 37CF30 ran the scripts of the block")]
    public bool AreScriptsRun;

    /// <summary>The file with the AI scripts of the block</summary>
    [FieldOffset(0x28)]
    [Source("3855C0 asks for aiscript:/%s.luabnd and keeps the file here")]
    public nint ScriptFile;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 3856E0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: set to the result of 3856E0; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 385690.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: set to the result of 385690; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Team AI of the block</summary>
    [FieldOffset(0x68)]
    [Source("3860A0 makes it with 34E3F0; 3858B0 frees it")]
    public CSTeamAi* TeamAi;

    /// <summary>Not named yet. Seen: set to a new object of 28h bytes; passed as rcx to E1D770; passed as rcx to 360E30.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Object actions of the block that the AI can use</summary>
    [FieldOffset(0x78)]
    [Source("3860A0 makes it with 5B8460; 3858B0 frees it")]
    public CSObjActCtrl* ObjActCtrl;
}
