using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXPlaneListVolume</summary>
[GameClass("GXBS::GXPlaneListVolume", Vtable = 0x305E0C8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXPlaneListVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 1C94460 stores its argument and allocates the list from it; 1C945B0 frees the list with it")]
    public nint Allocator;

    /// <summary>Number of planes in Planes.</summary>
    [FieldOffset(0x10)]
    [Source("1C94460 stores the number of planes it copied; 1C94950 goes through that many")]
    public ulong PlaneCount;

    /// <summary>List of the planes that bound the volume.</summary>
    [FieldOffset(0x18)]
    [Source("1C94460 copies planes of four floats each here; 1C94950 tests against them")]
    public nint Planes;
}
