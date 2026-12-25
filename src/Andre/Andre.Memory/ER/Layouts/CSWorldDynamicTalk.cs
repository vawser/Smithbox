using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldDynamicTalk. Talk of characters that belong to no map.</summary>
[GameClass("CS::CSWorldDynamicTalk", Vtable = 0x2C05BB8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSWorldDynamicTalk
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("vector allocator, EAF4D0 frees with it")]
    public nint TalksAllocator;

    /// <summary>Array of pointers to the talks.</summary>
    [FieldOffset(0x10)]
    [Source("constructor makes a vector of pointers with room for 8, EAF8A0 and EAFA00 walk it")]
    public nint TalksBegin;

    [FieldOffset(0x18)]
    [Source("end of the same vector")]
    public nint TalksEnd;

    [FieldOffset(0x20)]
    [Source("vector end of storage")]
    public nint TalksCapacityEnd;
}
