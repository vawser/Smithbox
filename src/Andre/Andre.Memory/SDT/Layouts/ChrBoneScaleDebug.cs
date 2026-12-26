using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ChrIns points to at 0x1FC0. It has no vtable, so the game doesn't tell its name. Debug: changes the size of single bones</summary>
[GameClass("NS_SPRJ::ChrIns+1FC0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct ChrBoneScaleDebug
{
    /// <summary>Skeleton whose bones are scaled.</summary>
    [FieldOffset(0x0)]
    [Source("constructor C16E50 stores its argument and takes the number of bones from it")]
    public nint Skeleton;

    /// <summary>Allocator of BoneScales.</summary>
    [FieldOffset(0x8)]
    [Source("constructor C16E50")]
    public nint BoneScalesAllocator;

    /// <summary>Debug: scale of each bone, as floats.</summary>
    [FieldOffset(0x10)]
    [Source("C17090 applies the values that aren't 1")]
    public nint BoneScales;

    /// <summary>End of the used part of BoneScales.</summary>
    [FieldOffset(0x18)]
    [Source("C17090 takes the number of values from it")]
    public nint BoneScalesEnd;

    /// <summary>End of the memory of BoneScales.</summary>
    [FieldOffset(0x20)]
    [Source("C16E50 compares the room with the number of bones")]
    public nint BoneScalesCapacity;
}
