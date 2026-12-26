using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventObjSfxCtrl. Effects that event scripts create at objects (EMEVD 2006)</summary>
[GameClass("NS_SPRJ::SprjEventObjSfxCtrl", Vtable = 0x29921E8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjEventObjSfxCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list of object effects</summary>
    [FieldOffset(0x8)]
    [Source("std::vector of pointers to 28h-byte objects made by 6DB2E0")]
    public nint SfxListAllocator;

    /// <summary>First pointer of the list of running object effects</summary>
    [FieldOffset(0x10)]
    [Source("6DB200 goes through the list to end an object's effects; 6DB140 removes those with a given number at +20")]
    public nint SfxListBegin;

    /// <summary>End of the list</summary>
    [FieldOffset(0x18)]
    [Source("6DB2E0 adds a new effect here")]
    public nint SfxListEnd;

    /// <summary>End of the list's memory</summary>
    [FieldOffset(0x20)]
    [Source("6DB2E0 enlarges the list when reached")]
    public nint SfxListCapacityEnd;
}
