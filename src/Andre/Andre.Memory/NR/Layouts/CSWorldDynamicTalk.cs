using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldDynamicTalk. Its size isn't known: the struct ends at the last field found. Talk of characters that belong to no map.</summary>
[GameClass("CS::CSWorldDynamicTalk", Vtable = 0x2CDF108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSWorldDynamicTalk
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("vector allocator, FE7590 frees with it")]
    public nint TalksAllocator;

    /// <summary>Array of pointers to the talks.</summary>
    [FieldOffset(0x10)]
    [Source("FE7BD0 and FE7840 walk it")]
    public nint TalksBegin;

    [FieldOffset(0x18)]
    [Source("end of the same vector")]
    public nint TalksEnd;

    [FieldOffset(0x20)]
    [Source("vector end of storage")]
    public nint TalksCapacityEnd;
}
