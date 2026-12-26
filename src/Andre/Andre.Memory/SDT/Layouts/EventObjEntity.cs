using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EventObjEntity. Link between an object and the event scripts</summary>
[GameClass("NS_SPRJ::EventObjEntity", Vtable = 0x29AD2A8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct EventObjEntity
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Entity ID of the object.</summary>
    [FieldOffset(0x8)]
    [Source("757460 stores it")]
    public int EntityId;

    /// <summary>The object.</summary>
    [FieldOffset(0x10)]
    [Source("757460 stores it; 757740 and 757CC0 reach the object through it")]
    public ObjIns* Object;
}
