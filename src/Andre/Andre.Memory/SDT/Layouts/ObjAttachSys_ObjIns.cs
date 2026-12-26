using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ObjAttachSys&lt;NS_SPRJ::ObjIns&gt;. Its size isn't known: the struct ends at the last field found. Fires, bullets and SFX attached to an object</summary>
[GameClass("NS_SPRJ::ObjAttachSys<NS_SPRJ::ObjIns>", Vtable = 0x2A015F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct ObjAttachSys_ObjIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: used in sub with NS_SPRJ::ObjAttachSys&lt;NS_SPRJ::ObjIns&gt;+28.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: sub NS_SPRJ::ObjAttachSys&lt;NS_SPRJ::ObjIns&gt;+18.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Update entry of the object.</summary>
    [FieldOffset(0x38)]
    [Source("926B10 stores its argument; 882500 is called with it")]
    public ObjUpdateSlot* UpdateSlot;
}
