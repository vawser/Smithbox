using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSFD4LocationImp points to at 0x8. It has no vtable, so the game doesn't tell its name. The poses to update this frame</summary>
[GameClass("CS::CSFD4LocationImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct PoseList
{
    /// <summary>Allocator of the list.</summary>
    [FieldOffset(0x0)]
    [Source("1306AC0 asks it for memory")]
    public nint Allocator;

    /// <summary>Start of the pose pointers.</summary>
    [FieldOffset(0x8)]
    [Source("12DBF00 updates each pose of the list, 1306D10 releases them")]
    public nint Poses;

    /// <summary>End of the pose pointers.</summary>
    [FieldOffset(0x10)]
    [Source("1306DC0 adds a pose here, 1306D10 sets it back to the start")]
    public nint PosesEnd;

    /// <summary>End of the memory of the list.</summary>
    [FieldOffset(0x18)]
    [Source("1306A10 makes room for 12288 poses with it")]
    public nint PosesCapacityEnd;
}
