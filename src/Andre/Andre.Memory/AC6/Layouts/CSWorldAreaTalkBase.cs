using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldAreaTalkBase. Talk data of one map area, loaded and unloaded with the area</summary>
[GameClass("CS::CSWorldAreaTalkBase", Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSWorldAreaTalkBase
{
    /// <summary>Map area number</summary>
    [FieldOffset(0x8)]
    [Source("constructor 17AA930 copies it from the area entry")]
    public int AreaNo;

    /// <summary>0 loading, 1 loaded this frame, 2 in use, 3 about to be unloaded, 4 unloaded this frame, 5 not loaded</summary>
    [FieldOffset(0xC)]
    [Source("constructor 17AA930 starts with 5; 17ACA50, called for a change of the activation state, moves it on")]
    public int LoadState;
}
