using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldAreaAi. AI data of one map area, loaded and unloaded with the area</summary>
[GameClass("NS_SPRJ::SprjWorldAreaAi", Vtable = 0x296BBE0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjWorldAreaAi
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructor 650270 stores its argument; 6503D0 prints its area number")]
    public nint AreaInfo;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x10)]
    [Source("constructor 650270 stores it; 650480 walks that many blocks")]
    public int BlockCount;

    /// <summary>AI data of the blocks of the area, one after the other</summary>
    [FieldOffset(0x18)]
    [Source("constructor 650270 stores it; 650480 walks it in steps of E0h")]
    public SprjWorldBlockAi* Blocks;

    /// <summary>0 loading, 1 loaded this frame, 2 in use, 3 unloading, 4 unloaded this frame, 5 not loaded</summary>
    [FieldOffset(0x20)]
    [Source("constructor 650270 starts it at 5; load 650320, unload 6503A0 and update 650500 move it on")]
    public int LoadState;

    /// <summary>True if the area is to be loaded again, asked for in the frame its unload ended</summary>
    [FieldOffset(0x24)]
    [Source("650320 sets it in LoadState 4 (in state 3 it puts the area straight back to 2); 650500 starts the load once LoadState is 5")]
    public bool IsLoadRequested;

    /// <summary>True if the area is to be unloaded again, asked for in the frame its load ended</summary>
    [FieldOffset(0x25)]
    [Source("6503A0 sets it in LoadState 1; 650500 starts the unload once LoadState is 2")]
    public bool IsUnloadRequested;
}
