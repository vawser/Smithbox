using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventFlagAllocListImp. Its size isn't known: the struct ends at the last field found. Which block of event flags lies where in the flag memory.</summary>
[GameClass("CS::CSEventFlagAllocListImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventFlagAllocListImp
{
    [FieldOffset(0x0)]
    [Source("vector allocator")]
    public nint Allocator;

    /// <summary>Sorted entries of 16 bytes.</summary>
    [FieldOffset(0x8)]
    [Source("5E0630 searches from here by block")]
    public nint EntriesBegin;

    /// <summary>End of the same vector.</summary>
    [FieldOffset(0x10)]
    [Source("5E0630 takes the entry count from it")]
    public nint EntriesEnd;

    [FieldOffset(0x18)]
    [Source("vector end of the allocated memory")]
    public nint EntriesCapacityEnd;
}
