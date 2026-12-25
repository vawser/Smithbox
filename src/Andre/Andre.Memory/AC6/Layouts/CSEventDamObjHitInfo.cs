using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventDamObjHitInfo. Objects hit by characters, for event conditions.</summary>
[GameClass("CS::CSEventDamObjHitInfo", Vtable = 0x3895B80, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventDamObjHitInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of hits.</summary>
    [FieldOffset(0x10)]
    [Source("B0A990 adds a record when a character hits an object")]
    public nint HitsHead;

    [FieldOffset(0x18)]
    [Source("list size beside its head")]
    public long HitCount;
}
