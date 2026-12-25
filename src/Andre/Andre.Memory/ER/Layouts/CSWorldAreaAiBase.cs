using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldAreaAiBase. AI data of one map area, loaded and unloaded with the area</summary>
[GameClass("CS::CSWorldAreaAiBase", Vtable = 0x2A28E10, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSWorldAreaAiBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructor 382C70 stores its argument, the entry of the area in the world information")]
    public nint AreaInfo;

    /// <summary>Map area number</summary>
    [FieldOffset(0x10)]
    [Source("constructor 382C70 copies it from the area entry; 37C600 prints it as the mXX number")]
    public int AreaNo;

    /// <summary>0 loading, 1 loaded this frame, 2 in use, 3 unloading, 4 unloaded this frame, 5 not loaded</summary>
    [FieldOffset(0x14)]
    [Source("load 382D50, unload 382E70 and update 3830D0 move it on")]
    public int LoadState;

    /// <summary>True if the area is to be loaded again after its unload</summary>
    [FieldOffset(0x18)]
    [Source("382D50 sets it while the area is still unloading; 3830D0 starts the load once LoadState is 5")]
    public bool IsLoadRequested;

    /// <summary>True if the area is to be unloaded after its load</summary>
    [FieldOffset(0x19)]
    [Source("382E70 sets it while the area is still loading; 3830D0 starts the unload once LoadState is 2")]
    public bool IsUnloadRequested;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 5; returned by 386650.</summary>
    [FieldOffset(0x1C)]
    public int Unk_1C;
}
