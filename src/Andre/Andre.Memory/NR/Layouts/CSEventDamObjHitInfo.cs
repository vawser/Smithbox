using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventDamObjHitInfo. Objects hit by characters, for event conditions.</summary>
[GameClass("CS::CSEventDamObjHitInfo", Vtable = 0x2C2BB80, Size = 0x20)]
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
    [Source("6110C0 adds a record when a character hits an object")]
    public nint HitsHead;

    /// <summary>Number of hits in the list.</summary>
    [FieldOffset(0x18)]
    [Source("6110C0 checks it against the greatest size before it adds a hit")]
    public long HitCount;
}
