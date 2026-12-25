using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldAreaTalkBase. Talk data of one map area, loaded and unloaded with the area</summary>
[GameClass("CS::CSWorldAreaTalkBase", Vtable = 0x2CDEE98, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSWorldAreaTalkBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructor FE4480 stores its argument, the entry of the area in the world information")]
    public nint AreaInfo;

    /// <summary>Map area number</summary>
    [FieldOffset(0x10)]
    [Source("constructor FE4480 copies it from the area entry (+C)")]
    public int AreaNo;

    /// <summary>0 loading, 1 loaded this frame, 2 in use, 3 unloading, 4 unloaded this frame, 5 not loaded</summary>
    [FieldOffset(0x14)]
    [Source("constructor FE4480 starts it at 5; update FE4E10 moves it on")]
    public int LoadState;

    /// <summary>Not named yet. Seen: address passed as rcx to 27F3C70; address passed as rcx to 27F3710; address passed as rcx to 27F35D0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
