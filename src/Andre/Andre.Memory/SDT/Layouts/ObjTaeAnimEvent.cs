using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ObjTaeAnimEvent. Runs the events of an object's animations</summary>
[GameClass("NS_SPRJ::ObjTaeAnimEvent", Vtable = 0x29E82F0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ObjTaeAnimEvent
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>The object it belongs to.</summary>
    [FieldOffset(0x10)]
    [Source("873190 stores its argument")]
    public ObjIns* Object;

    /// <summary>Not named yet. Seen: passed as r9 to 86A260; set to 0.</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;
}
