using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventDamageInfo. Characters hurt by characters, for event conditions.</summary>
[GameClass("CS::CSEventDamageInfo", Vtable = 0x3895608, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventDamageInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of hits.</summary>
    [FieldOffset(0x10)]
    [Source("B0A1A0 adds a record when a character hurts another")]
    public nint HitsHead;

    [FieldOffset(0x18)]
    [Source("list size beside its head")]
    public long HitCount;
}
