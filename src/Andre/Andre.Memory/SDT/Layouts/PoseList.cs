using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjFD4LocationImp points to at 0x8. It has no vtable, so the game doesn't tell its name. The poses to update this frame</summary>
[GameClass("NS_SPRJ::SprjFD4LocationImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct PoseList
{
    /// <summary>Allocator of the list.</summary>
    [FieldOffset(0x0)]
    [Source("F35B20 asks it for memory")]
    public nint Allocator;

    /// <summary>Start of the pose pointers.</summary>
    [FieldOffset(0x8)]
    [Source("F38B60 updates each pose of the list, F35D70 releases them")]
    public nint Poses;

    /// <summary>End of the pose pointers.</summary>
    [FieldOffset(0x10)]
    [Source("F35E20 adds a pose here, F35D70 sets it back to the start")]
    public nint PosesEnd;

    /// <summary>End of the memory of the list.</summary>
    [FieldOffset(0x18)]
    [Source("F359F0 makes room for 12288 poses with it")]
    public nint PosesCapacityEnd;
}
