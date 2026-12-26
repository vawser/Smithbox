using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXPlaneListVolume</summary>
[GameClass("GXBS::GXPlaneListVolume", Vtable = 0x3268A48, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXPlaneListVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("destructor 3E1510 frees Planes through it")]
    public nint Allocator;

    /// <summary>Number of planes in Planes.</summary>
    [FieldOffset(0x10)]
    [Source("3E1BA0 and 3E1900 test this many planes; destructor 3E1510 clears it")]
    public ulong PlaneCount;

    /// <summary>List of the planes that bound the volume, 10h bytes each, facing outwards.</summary>
    [FieldOffset(0x18)]
    [Source("3E1BA0 answers \"outside\" when a point lies in front of one of them; destructor 3E1510 frees it")]
    public nint Planes;
}
