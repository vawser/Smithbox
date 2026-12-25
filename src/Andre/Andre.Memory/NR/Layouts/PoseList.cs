using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSFD4LocationImp points to at 0x8. It has no vtable, so the game doesn't tell its name. The poses to update this frame</summary>
[GameClass("CS::CSFD4LocationImp+8", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct PoseList
{
    /// <summary>Allocator of the list.</summary>
    [FieldOffset(0x0)]
    [Source("C93B10 gives the old memory back to it")]
    public nint Allocator;

    /// <summary>Start of the pose pointers.</summary>
    [FieldOffset(0x8)]
    [Source("C93B10 moves the entries from here to larger memory")]
    public nint Poses;

    /// <summary>End of the pose pointers.</summary>
    [FieldOffset(0x10)]
    [Source("C93D50 adds a pose here")]
    public nint PosesEnd;

    /// <summary>End of the memory of the list.</summary>
    [FieldOffset(0x18)]
    [Source("C93D50 makes room when the end reaches it")]
    public nint PosesCapacityEnd;
}
