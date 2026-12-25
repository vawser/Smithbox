using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldAreaTalkBase. Talk data of one map area, loaded and unloaded with the area</summary>
[GameClass("CS::CSWorldAreaTalkBase", Vtable = 0x2C054E8, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSWorldAreaTalkBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructor EACD00 stores its argument, the entry of the area in the world information")]
    public nint AreaInfo;

    /// <summary>Map area number</summary>
    [FieldOffset(0x10)]
    [Source("constructor EACD00 copies it from the area entry")]
    public int AreaNo;

    /// <summary>0 loading, 1 loaded this frame, 2 in use, 3 unloading, 4 unloaded this frame, 5 not loaded</summary>
    [FieldOffset(0x14)]
    [Source("constructor EACD00 starts it at 5; update EAD6F0 moves it on")]
    public int LoadState;

    /// <summary>Not named yet. Seen: address passed as rcx to 266FC40; address passed as rcx to 266FDE0; address passed as rcx to 2670260.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
