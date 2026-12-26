using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventContactChrInfo. Characters that touch objects or the ground, for event conditions.</summary>
[GameClass("NS_SPRJ::SprjEventContactChrInfo", Vtable = 0x2991878, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjEventContactChrInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of contacts.</summary>
    [FieldOffset(0x10)]
    [Source("6D8170 adds a record")]
    public nint ContactsHead;

    [FieldOffset(0x18)]
    [Source("list size beside its head")]
    public long ContactCount;
}
