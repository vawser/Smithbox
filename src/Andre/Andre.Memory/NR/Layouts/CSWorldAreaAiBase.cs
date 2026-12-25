using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldAreaAiBase. AI data of one map area, loaded and unloaded with the area</summary>
[GameClass("CS::CSWorldAreaAiBase", Vtable = 0x2C07168, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSWorldAreaAiBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructor 337D60 stores its argument, the entry of the area in the world information")]
    public nint AreaInfo;

    /// <summary>Map area number</summary>
    [FieldOffset(0x10)]
    [Source("constructor 337D60 copies it from the area entry (+C)")]
    public int AreaNo;

    /// <summary>0 loading, 1 loaded this frame, 2 in use, 3 unloading, 4 unloaded this frame, 5 not loaded</summary>
    [FieldOffset(0x14)]
    [Source("load 337E10 and update 338040 move it on")]
    public int LoadState;

    /// <summary>True if the area is to be loaded again after its unload</summary>
    [FieldOffset(0x18)]
    [Source("337E10 sets it while the area is still unloading; 338040 starts the load once LoadState is 5")]
    public bool IsLoadRequested;

    /// <summary>True if the area is to be unloaded after its load</summary>
    [FieldOffset(0x19)]
    [Source("338040 starts the unload with it once LoadState is 2")]
    public bool IsUnloadRequested;
}
