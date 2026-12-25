using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldBlockAi. Its size isn't known: the struct ends at the last field found. AI data of one map block: its scripts, team AI and object actions</summary>
[GameClass("CS::CSWorldBlockAi")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSWorldBlockAi
{
    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as rcx to 50CE45.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Map ID of the block</summary>
    [FieldOffset(0x18)]
    [Source("constructor 665310 copies it from BlockInfo")]
    public int MapId;

    /// <summary>0 loading, 1 loaded this frame, 2 in use, 3 about to be unloaded, 4 unloaded this frame, 5 not loaded</summary>
    [FieldOffset(0x1C)]
    [Source("load 6670A0, unload 667140 and update 6688C0 move it on")]
    public int LoadState;

    /// <summary>True if the block is to be loaded again after its unload</summary>
    [FieldOffset(0x20)]
    [Source("6670A0 sets it at LoadState 4; 6688C0 starts the load once LoadState is 5")]
    public bool IsLoadRequested;

    /// <summary>True if the block is to be unloaded after its load</summary>
    [FieldOffset(0x21)]
    [Source("667140 sets it at LoadState 1; 6688C0 unloads the block at state 2 when it is set and clears it")]
    public bool IsUnloadRequested;

    /// <summary>True once the AI scripts of the block were run</summary>
    [FieldOffset(0x22)]
    [Source("668000 sets it after 659A40 ran the scripts of the block")]
    public bool AreScriptsRun;

    /// <summary>The file with the AI scripts of the block</summary>
    [FieldOffset(0x28)]
    [Source("6670A0 asks for aiscript:/%s.luabnd and keeps the file here")]
    public nint ScriptFile;
}
