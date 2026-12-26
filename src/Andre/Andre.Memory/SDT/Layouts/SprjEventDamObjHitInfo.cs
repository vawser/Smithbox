using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventDamObjHitInfo. Objects hit by characters, for event conditions.</summary>
[GameClass("NS_SPRJ::SprjEventDamObjHitInfo", Vtable = 0x2991BF0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjEventDamObjHitInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of hits.</summary>
    [FieldOffset(0x10)]
    [Source("6D90F0 adds a record when a character hits an object")]
    public nint HitsHead;

    [FieldOffset(0x18)]
    [Source("list size beside its head")]
    public long HitCount;
}
