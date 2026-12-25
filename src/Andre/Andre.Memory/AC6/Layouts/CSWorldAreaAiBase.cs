using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldAreaAiBase. AI data of one map area, loaded and unloaded with the area</summary>
[GameClass("CS::CSWorldAreaAiBase", Vtable = 0x37BD400, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSWorldAreaAiBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>0 loading, 1 loaded this frame, 2 in use, 3 about to be unloaded, 4 unloaded this frame, 5 not loaded</summary>
    [FieldOffset(0x14)]
    [Source("constructor 6636A0 sets 5; the update 663B80 moves it on")]
    public int LoadState;

    /// <summary>True if the area is to be loaded again after its unload</summary>
    [FieldOffset(0x18)]
    [Source("663B80 clears it at state 5 and starts the load")]
    public bool IsLoadRequested;

    /// <summary>True if the area is to be unloaded after its load</summary>
    [FieldOffset(0x19)]
    [Source("663B80 unloads the area when it is set and clears it")]
    public bool IsUnloadRequested;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 5; returned by 6688C0.</summary>
    [FieldOffset(0x1C)]
    public int Unk_1C;
}
