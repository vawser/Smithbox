using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFD4LocationImp points to at 0x8. It has no vtable, so the game doesn't tell its name. The poses to update this frame</summary>
[GameClass("CS::CSFD4LocationImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct PoseList
{
    /// <summary>Allocator of the list.</summary>
    [FieldOffset(0x0)]
    [Source("B52460 asks it for memory")]
    public nint Allocator;

    /// <summary>Start of the pose pointers.</summary>
    [FieldOffset(0x8)]
    [Source("B41B40 updates each pose of the list, B526B0 releases them")]
    public nint Poses;

    /// <summary>End of the pose pointers.</summary>
    [FieldOffset(0x10)]
    [Source("B52760 adds a pose here, B526B0 sets it back to the start")]
    public nint PosesEnd;

    /// <summary>End of the memory of the list.</summary>
    [FieldOffset(0x18)]
    [Source("B523B0 makes room for 12288 poses with it")]
    public nint PosesCapacityEnd;
}
