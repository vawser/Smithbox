using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventObjSfxCtrl. Effects that event scripts create at assets (EMEVD 2006)</summary>
[GameClass("CS::CSEventObjSfxCtrl", Vtable = 0x3897148, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEventObjSfxCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list of asset effects</summary>
    [FieldOffset(0x8)]
    [Source("std::vector of pointers to 30h-byte objects made by B0F700")]
    public nint SfxListAllocator;

    /// <summary>First pointer of the list of running asset effects</summary>
    [FieldOffset(0x10)]
    [Source("B0F3E0 walks it and deletes each entry; B0F320 looks in it for a target")]
    public nint SfxListBegin;

    /// <summary>End of the list</summary>
    [FieldOffset(0x18)]
    [Source("B0F700 adds a new effect here")]
    public nint SfxListEnd;

    /// <summary>End of the list's memory</summary>
    [FieldOffset(0x20)]
    [Source("B0F700 enlarges the list when reached")]
    public nint SfxListCapacityEnd;
}
