using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventObjSfxCtrl. Effects that event scripts create at assets (EMEVD 2006)</summary>
[GameClass("CS::CSEventObjSfxCtrl", Vtable = 0x2A79798, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEventObjSfxCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the list of asset effects</summary>
    [FieldOffset(0x8)]
    [Source("std::vector of pointers to 28h-byte objects made by 605F30")]
    public nint SfxListAllocator;

    /// <summary>First pointer of the list of running asset effects</summary>
    [FieldOffset(0x10)]
    [Source("walked each frame in 606050")]
    public nint SfxListBegin;

    /// <summary>End of the list</summary>
    [FieldOffset(0x18)]
    [Source("605F30 adds a new effect here")]
    public nint SfxListEnd;

    /// <summary>End of the list's memory</summary>
    [FieldOffset(0x20)]
    [Source("605F30 enlarges the list when reached")]
    public nint SfxListCapacityEnd;
}
