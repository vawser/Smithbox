using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventRigidHitInfo. Not used in this game: nothing adds to its list.</summary>
[GameClass("NS_SPRJ::SprjEventRigidHitInfo", Vtable = 0x2992488, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjEventRigidHitInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of hits, always empty.</summary>
    [FieldOffset(0x10)]
    [Source("6DC8B0 only clears it")]
    public nint HitsHead;

    [FieldOffset(0x18)]
    [Source("list size beside its head")]
    public long HitCount;
}
