using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXPlaneListVolume</summary>
[GameClass("GXBS::GXPlaneListVolume", Vtable = 0x3FB6FC0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXPlaneListVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 268B870 stores its argument and allocates the list from it; 268B9C0 frees the list with it")]
    public nint Allocator;

    /// <summary>Number of planes in Planes.</summary>
    [FieldOffset(0x10)]
    [Source("268B870 stores the number of planes it copied; 268BD60 goes through that many")]
    public ulong PlaneCount;

    /// <summary>List of the planes that bound the volume.</summary>
    [FieldOffset(0x18)]
    [Source("268B870 copies planes of four floats each here; 268BD60 tests against them")]
    public nint Planes;
}
